using System;
using System.IO;

namespace Lab10
{
    public class Lexer
    {
        private StreamReader _reader;
        private char _currentChar;
        private int _lineNumber;
        private int _columnNumber;
        private bool _endOfFileReached;

        public char CurrentChar
        {
            get 
            { 
                return _currentChar; 
            }
        }

        public int LineNumber
        {
            get 
            { 
                return _lineNumber; 
            }
        }

        public int ColumnNumber
        {
            get 
            { 
                return _columnNumber; 
            }
        }

        public bool EndOfFile
        {
            get 
            { 
                return _endOfFileReached; 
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
                _reader = new StreamReader(filePath);
            }
            catch (Exception)
            {
                throw new IOException(Validator.GetErrorMessage(ErrorCode.FileNotOpened));
            }

            _lineNumber = 1;
            _columnNumber = 0;
            _endOfFileReached = false;
            NextCh();
        }

        // Чтение следующего символа
        public void NextCh()
        {
            if (_endOfFileReached)
            {
                _currentChar = '\0';
                return;
            }

            try
            {
                int intChar = _reader.Read();

                if (intChar == -1)
                {
                    _endOfFileReached = true;
                    _currentChar = '\0';
                    _reader.Close();
                    return;
                }

                _currentChar = (char)intChar;

                if (_currentChar == '\n')
                {
                    _lineNumber++;
                    _columnNumber = 0;
                }
                else
                {
                    _columnNumber++;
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
            if (_reader != null)
            {
                _reader.Close();
                _reader = null;
            }
        }

        // Пропуск пробелов, табуляций и переводов строк
        private void SkipWhitespace()
        {
            while (!_endOfFileReached && (_currentChar == ' ' || _currentChar == '\t' || _currentChar == '\n' || _currentChar == '\r'))
            {
                NextCh();
            }
        }

        // Чтение слова (буквы и цифры, начинается с буквы)
        private string ReadWord()
        {
            string word = "";

            // Первый символ уже проверен - это буква
            while (!_endOfFileReached && (char.IsLetter(_currentChar) || char.IsDigit(_currentChar)))
            {
                word += _currentChar;
                NextCh();
            }

            return word;
        }

        // Чтение числа
        private string ReadNumber()
        {
            string number = "";

            while (!_endOfFileReached && char.IsDigit(_currentChar))
            {
                number += _currentChar;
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
            int startLine = _lineNumber;
            int startColumn = _columnNumber;
            char ch = _currentChar;

            // Двухсимвольные операторы
            if (ch == ':')
            {
                NextCh();
                if (_currentChar == '=')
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
                if (_currentChar == '=')
                {
                    NextCh();
                    return new Token(TokenType.LessOrEqual, "<=", startLine, startColumn);
                }
                else if (_currentChar == '>')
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
                if (_currentChar == '=')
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
                if (_currentChar == '.')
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
            if (_endOfFileReached)
            {
                return new Token(TokenType.EndOfFile, "", _lineNumber, _columnNumber);
            }

            int startLine = _lineNumber;
            int startColumn = _columnNumber;

            // Если символ - буква (читаем слово)
            if (char.IsLetter(_currentChar))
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
            if (char.IsDigit(_currentChar))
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