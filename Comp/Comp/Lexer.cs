using System;
using System.IO;

namespace Lab10
{
    public class Lexer
    {
        private StreamReader reader;
        private char currentChar;
        private int lineNumber;
        private int columnNumber;
        private bool endOfFileReached;

        public char CurrentChar
        {
            get 
            { 
                return currentChar; 
            }
        }

        public int LineNumber
        {
            get 
            { 
                return lineNumber; 
            }
        }

        public int ColumnNumber
        {
            get 
            { 
                return columnNumber; 
            }
        }

        public bool EndOfFile
        {
            get 
            { 
                return endOfFileReached; 
            }
        }

        public Lexer(string filePath)
        {
            if (!Validator.FileExists(filePath))
            {
                throw new FileNotFoundException(Validator.GetErrorMessage(ErrorCode.FileNotFound));
            }

            try
            {
                reader = new StreamReader(filePath);
            }
            catch (Exception)
            {
                throw new IOException(Validator.GetErrorMessage(ErrorCode.FileNotOpened));
            }

            lineNumber = 1;
            columnNumber = 0;
            endOfFileReached = false;
            NextCh();
        }

        // Чтение следующего символа
        public void NextCh()
        {
            if (endOfFileReached)
            {
                currentChar = '\0';
                return;
            }

            try
            {
                int intChar = reader.Read();

                if (intChar == -1)
                {
                    endOfFileReached = true;
                    currentChar = '\0';
                    reader.Close();
                    return;
                }

                currentChar = (char)intChar;

                if (currentChar == '\n')
                {
                    lineNumber++;
                    columnNumber = 0;
                }
                else
                {
                    columnNumber++;
                }
            }
            catch (Exception)
            {
                throw new IOException(Validator.GetErrorMessage(ErrorCode.ReadError));
            }
        }

        // Закрытие файла
        public void Close()
        {
            if (reader != null)
            {
                reader.Close();
                reader = null;
            }
        }

        // Пропуск пробелов, табуляций и переводов строк
        private void SkipWhitespace()
        {
            while (!endOfFileReached && (currentChar == ' ' || currentChar == '\t' || currentChar == '\n' || currentChar == '\r'))
            {
                NextCh();
            }
        }

        // Чтение слова (буквы и цифры, начинается с буквы)
        private string ReadWord()
        {
            string word = "";

            // Первый символ уже проверен - это буква
            while (!endOfFileReached && (char.IsLetter(currentChar) || char.IsDigit(currentChar)))
            {
                word += currentChar;
                NextCh();
            }

            return word;
        }

        // Чтение числа
        private string ReadNumber()
        {
            string number = "";

            while (!endOfFileReached && char.IsDigit(currentChar))
            {
                number += currentChar;
                NextCh();
            }

            return number;
        }

        // Проверка числа на диапазон 
        private bool IsNumberInRange(string numberStr, out int value)
        {
            // int.TryParse пытается превратить строку в число
            // Если число слишком большое или маленькое - вернёт false
            bool success = int.TryParse(numberStr, out value);

            if (!success)
            {
                return false;
            }

            return true;
        }

        // Чтение оператора или разделителя
        private Token ReadOperatorOrSeparator()
        {
            int startLine = lineNumber;
            int startColumn = columnNumber;
            char ch = currentChar;

            // Двухсимвольные операторы
            if (ch == ':')
            {
                NextCh();
                if (currentChar == '=')
                {
                    NextCh();
                    return new Token(TokenType.Assign, ":=", startLine, startColumn);
                }
                else
                {
                    return new Token(TokenType.Colon, ":", startLine, startColumn);
                }
            }

            if (ch == '<')
            {
                NextCh();
                if (currentChar == '=')
                {
                    NextCh();
                    return new Token(TokenType.LessOrEqual, "<=", startLine, startColumn);
                }
                else if (currentChar == '>')
                {
                    NextCh();
                    return new Token(TokenType.NotEqual, "<>", startLine, startColumn);
                }
                else
                {
                    return new Token(TokenType.Less, "<", startLine, startColumn);
                }
            }

            if (ch == '>')
            {
                NextCh();
                if (currentChar == '=')
                {
                    NextCh();
                    return new Token(TokenType.GreaterOrEqual, ">=", startLine, startColumn);
                }
                else
                {
                    return new Token(TokenType.Greater, ">", startLine, startColumn);
                }
            }

            if (ch == '.')
            {
                NextCh();
                if (currentChar == '.')
                {
                    NextCh();
                    return new Token(TokenType.DotDot, "..", startLine, startColumn);
                }
                else
                {
                    return new Token(TokenType.Dot, ".", startLine, startColumn);
                }
            }

            // Односимвольные операторы и разделители
            NextCh();

            switch (ch)
            {
                case '+': return new Token(TokenType.Plus, "+", startLine, startColumn);
                case '-': return new Token(TokenType.Minus, "-", startLine, startColumn);
                case '*': return new Token(TokenType.Multiply, "*", startLine, startColumn);
                case '/': return new Token(TokenType.Divide, "/", startLine, startColumn);
                case '=': return new Token(TokenType.Equal, "=", startLine, startColumn);
                case ';': return new Token(TokenType.Semicolon, ";", startLine, startColumn);
                case ',': return new Token(TokenType.Comma, ",", startLine, startColumn);
                case '(': return new Token(TokenType.LeftParen, "(", startLine, startColumn);
                case ')': return new Token(TokenType.RightParen, ")", startLine, startColumn);
                case '[': return new Token(TokenType.LeftBracket, "[", startLine, startColumn);
                case ']': return new Token(TokenType.RightBracket, "]", startLine, startColumn);
                default:
                    // Неизвестный символ
                    return new Token(TokenType.Unknown, ch.ToString(), startLine, startColumn);
            }
        }

        // Возвращает следующий токен
        public Token GetNextToken()
        {
            // Пропускаем пробелы
            SkipWhitespace();

            // Если конец файла - возвращаем специальный токен
            if (endOfFileReached)
            {
                return new Token(TokenType.EndOfFile, "", lineNumber, columnNumber);
            }

            int startLine = lineNumber;
            int startColumn = columnNumber;

            // Если символ - буква (читаем слово)
            if (char.IsLetter(currentChar))
            {
                string word = ReadWord();

                // Проверяем, не ключевое ли это слово
                TokenType? keywordType = Keywords.CheckKeyword(word);

                if (keywordType.HasValue)
                {
                    // Это ключевое слово
                    return new Token(keywordType.Value, word, startLine, startColumn);
                }
                else
                {
                    // Это идентификатор 
                    return new Token(TokenType.Identifier, word, startLine, startColumn);
                }
            }

            // Если символ цифра, читаем число
            if (char.IsDigit(currentChar))
            {
                string numberStr = ReadNumber();

                int numberValue;
                if (!IsNumberInRange(numberStr, out numberValue))
                {
                    // Число выходит за диапазон - но продолжаем, выдаём токен с ошибкой
                    Console.WriteLine($"Ошибка: число '{numberStr}' выходит за допустимый диапазон в строке {startLine}");
                }

                return new Token(TokenType.Number, numberStr, startLine, startColumn);
            }

            // Иначе - оператор или разделитель
            return ReadOperatorOrSeparator();
        }
    }
}