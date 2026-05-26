using System;
using System.Collections.Generic;

namespace Lab10
{
    public class Parser
    {
        private Lexer lexer;
        private Token currentToken;
        private SymbolTable symbolTable;
        private bool hasError;
        private SymbolTable globalSymbolTable;
        private SymbolTable localSymbolTable;

        public Parser(Lexer lexer)
        {
            this.lexer = lexer;
            symbolTable = new SymbolTable();
            hasError = false;
            NextToken(); // читаем первый токен
            globalSymbolTable = new SymbolTable();
            localSymbolTable = globalSymbolTable; // пока локальная = глобальной
        }

        // Переход к следующему токену
        private void NextToken()
        {
            currentToken = lexer.GetNextToken();
        }

        // Проверка, что текущий токен нужного типа
        private void Match(TokenType expected)
        {
            if (currentToken.Type == expected)
            {
                NextToken();
            }
            else
            {
                Error($"Ожидалось {expected}, найдено {currentToken.Type}");
            }
        }

        // Сообщение об ошибке
        private void Error(string message)
        {
            hasError = true;
            Console.WriteLine($"Синтаксическая ошибка в строке {currentToken.Line}: {message}");
        }

        // Программа → PROGRAM Имя ; Блок .
        public void ParseProgram()
        {
            Console.WriteLine("Начало синтаксического анализа...");

            Match(TokenType.KeywordProgram);

            if (currentToken.Type != TokenType.Identifier)
            {
                Error("Ожидается имя программы");
            }
            else
            {
                Console.WriteLine($"Имя программы: {currentToken.Value}");
                NextToken();
            }

            Match(TokenType.Semicolon);
            ParseBlock();
            Match(TokenType.Dot);

            if (!hasError)
            {
                Console.WriteLine("Синтаксический анализ успешно завершён!");
                Console.WriteLine("\nТаблица символов:");
                symbolTable.PrintAll();
            }
            else
            {
                Console.WriteLine("Синтаксический анализ завершён с ошибками.");
            }
        }

        // Блок → Описания BEGIN Операторы END
        private void ParseBlock()
        {
            ParseDeclarations();
            Match(TokenType.KeywordBegin);
            ParseStatements();
            Match(TokenType.KeywordEnd);
        }

        // Описания → { ОписаниеПеременных | ОписаниеМассивов | ОписаниеПроцедур }
        private void ParseDeclarations()
        {
            // Обрабатываем все VAR и PROCEDURE
            while (currentToken.Type == TokenType.KeywordVar || currentToken.Type == TokenType.KeywordProcedure)
            {
                if (currentToken.Type == TokenType.KeywordVar)
                {
                    NextToken(); // пропускаем VAR

                    // Обрабатываем все объявления до следующего VAR или PROCEDURE или BEGIN
                    do
                    {
                        // Список имён
                        List<string> names = new List<string>();
                        names.Add(currentToken.Value);
                        Match(TokenType.Identifier);

                        while (currentToken.Type == TokenType.Comma)
                        {
                            NextToken(); // пропускаем
                            names.Add(currentToken.Value);
                            Match(TokenType.Identifier);
                        }

                        Match(TokenType.Colon);

                        // Определяем тип: стандартный или массив
                        if (currentToken.Type == TokenType.KeywordArray)
                        {
                            ParseArrayDeclaration(names);
                        }
                        else
                        {
                            string dataType = ParseStandardType();
                            Match(TokenType.Semicolon);

                            foreach (string name in names)
                            {
                                Symbol sym = new Symbol(name, SymbolType.Variable);
                                sym.DataType = dataType;
                                if (!symbolTable.AddSymbol(sym))
                                {
                                    Error($"Повторное объявление переменной {name}");
                                }
                                else
                                {
                                    Console.WriteLine($"Объявлена переменная: {name} : {dataType}");
                                }
                            }
                        }

                    } while (currentToken.Type == TokenType.Identifier);
                }
                else if (currentToken.Type == TokenType.KeywordProcedure)
                {
                    ParseProcedureDeclaration();
                }
            }
        }

        // СтандартныйТип → INTEGER | REAL | CHAR | BOOLEAN
        private string ParseStandardType()
        {
            string type = "";

            if (currentToken.Type == TokenType.KeywordInteger)
            {
                type = "INTEGER";
                NextToken();
            }
            else if (currentToken.Type == TokenType.KeywordReal)
            {
                type = "REAL";
                NextToken();
            }
            else if (currentToken.Type == TokenType.KeywordChar)
            {
                type = "CHAR";
                NextToken();
            }
            else if (currentToken.Type == TokenType.KeywordBoolean)
            {
                type = "BOOLEAN";
                NextToken();
            }
            else
            {
                Error("Ожидался стандартный тип (INTEGER, REAL, CHAR, BOOLEAN)");
            }

            return type;
        }

        // Описание массива: ARRAY [ Границы ] OF СтандартныйТип ;
        private void ParseArrayDeclaration(List<string> names)
        {
            Match(TokenType.KeywordArray);
            Match(TokenType.LeftBracket);

            // Читаем границы: число .. число
            int low = ParseInteger();
            Match(TokenType.DotDot);
            int high = ParseInteger();
            Match(TokenType.RightBracket);
            Match(TokenType.KeywordOf);

            string dataType = ParseStandardType();
            Match(TokenType.Semicolon);

            // Добавляем массивы в таблицу символов
            foreach (string name in names)
            {
                Symbol sym = new Symbol(name, SymbolType.Array);
                sym.DataType = dataType;
                sym.ArrayLow = low;
                sym.ArrayHigh = high;
                if (!symbolTable.AddSymbol(sym))
                {
                    Error($"Повторное объявление массива {name}");
                }
                else
                {
                    Console.WriteLine($"Объявлен массив: {name} : ARRAY [{low}..{high}] OF {dataType}");
                }
            }
        }

        // Целое число из токена
        private int ParseInteger()
        {
            if (currentToken.Type != TokenType.Number)
            {
                Error("Ожидалось целое число");
                return 0;
            }

            int value = int.Parse(currentToken.Value);
            NextToken();
            return value;
        }

        // Описание процедуры: PROCEDURE Имя ( СписокПараметров ) ; Блок ;
        private void ParseProcedureDeclaration()
        {
            Match(TokenType.KeywordProcedure);

            string procName = currentToken.Value;
            Match(TokenType.Identifier);

            // Создаём символ процедуры
            Symbol procSymbol = new Symbol(procName, SymbolType.Procedure);

            // Сохраняем текущую таблицу символов 
            SymbolTable outerTable = symbolTable;

            // Создаём новую таблицу для локальных символов процедуры
            symbolTable = new SymbolTable();

            // Параметры
            Match(TokenType.LeftParen);
            if (currentToken.Type != TokenType.RightParen)
            {
                ParseParameterList(procSymbol);
            }
            Match(TokenType.RightParen);
            Match(TokenType.Semicolon);

            // Добавляем процедуру в глобальную таблицу
            if (!outerTable.AddSymbol(procSymbol))
            {
                Error($"Повторное объявление процедуры {procName}");
            }
            else
            {
                Console.WriteLine($"Объявлена процедура: {procName}");
            }

            // Анализируем тело процедуры (используя локальную таблицу символов)
            ParseBlock();
            Match(TokenType.Semicolon);

            // Восстанавливаем глобальную таблицу
            symbolTable = outerTable;
        }

        // СписокПараметров → Имя : Тип { ; Имя : Тип }
        private void ParseParameterList(Symbol procSymbol)
        {
            do
            {
                string paramName = currentToken.Value;
                Match(TokenType.Identifier);
                Match(TokenType.Colon);
                string paramType = ParseStandardType();

                // Добавляем параметр в таблицу символов
                Symbol param = new Symbol(paramName, SymbolType.Variable);
                param.DataType = paramType;

                if (!symbolTable.AddSymbol(param))
                {
                    Error($"Повторное объявление параметра {paramName}");
                }
                else
                {
                    Console.WriteLine($"  Параметр: {paramName} : {paramType}");
                }

                // Добавляем параметр в список параметров процедуры
                procSymbol.Parameters.Add(param);

                if (currentToken.Type == TokenType.Semicolon)
                {
                    NextToken();
                }
                else
                {
                    break;
                }
            } while (true);
        }

        // Операторы → Оператор { ; Оператор }
        // Операторы → Оператор { ; Оператор }
        private void ParseStatements()
        {
            // Если сразу END — пустой блок операторов
            if (currentToken.Type == TokenType.KeywordEnd)
            {
                return;
            }

            ParseStatement();
            while (currentToken.Type == TokenType.Semicolon)
            {
                NextToken(); // пропускаем ;

                // Если после ; сразу END — выходим
                if (currentToken.Type == TokenType.KeywordEnd)
                {
                    return;
                }

                ParseStatement();
            }
        }

        // Оператор → Присваивание | ВызовПроцедуры | СоставнойОператор
        private void ParseStatement()
        {
            // Если дошли до END — выходим (пустой оператор)
            if (currentToken.Type == TokenType.KeywordEnd)
            {
                return;
            }

            if (currentToken.Type == TokenType.KeywordBegin)
            {
                ParseCompoundStatement();
            }
            else if (currentToken.Type == TokenType.Identifier)
            {
                string identifier = currentToken.Value;
                NextToken();

                // Проверяем, что идёт после идентификатора
                if (currentToken.Type == TokenType.Assign)
                {
                    ParseAssignment(identifier);
                }
                else if (currentToken.Type == TokenType.LeftParen)
                {
                    ParseProcedureCall(identifier);
                }
                else if (currentToken.Type == TokenType.LeftBracket)
                {
                    ParseArrayAssignment(identifier);
                }
                else
                {
                    // Вызов процедуры без параметров
                    ParseProcedureCall(identifier);
                }
            }
            else
            {
                Error("Неожиданный токен в операторе");
                // Восстановление: пропускаем до ';' или 'END'
                while (currentToken.Type != TokenType.Semicolon &&
                       currentToken.Type != TokenType.KeywordEnd &&
                       currentToken.Type != TokenType.EndOfFile)
                {
                    NextToken();
                }
            }
        }

        private void ParseArrayAssignment(string arrayName)
        {
            Symbol arraySymbol = symbolTable.FindSymbol(arrayName);
            if (arraySymbol == null)
            {
                Error($"Необъявленный массив: {arrayName}");
            }
            else if (arraySymbol.Kind != SymbolType.Array)
            {
                Error($"{arrayName} не является массивом");
            }
            else
            {
                Console.Write($"Присваивание элементу массива: {arrayName}[");
            }

            Match(TokenType.LeftBracket);
            ParseExpression();
            Match(TokenType.RightBracket);
            Console.Write("] := ");

            Match(TokenType.Assign);
            ParseExpression();
            Console.WriteLine();
        }

        // Присваивание → Переменная := Выражение
        private void ParseAssignment(string varName)
        {
            Symbol varSymbol = symbolTable.FindSymbol(varName);
            if (varSymbol == null)
            {
                Error($"Необъявленная переменная: {varName}");
            }
            else if (varSymbol.Kind != SymbolType.Variable)
            {
                Error($"{varName} не является переменной");
            }
            else
            {
                Console.Write($"Присваивание: {varName} := ");
            }

            Match(TokenType.Assign);
            ParseExpression();
            Console.WriteLine();
        }

        // Вызов процедуры → Имя ( СписокВыражений )
        private void ParseProcedureCall(string procName)
        {
            Symbol procSymbol = symbolTable.FindSymbol(procName);
            if (procSymbol == null)
            {
                Error($"Необъявленная процедура: {procName}");
            }
            else if (procSymbol.Kind != SymbolType.Procedure)
            {
                Error($"{procName} не является процедурой");
            }
            else
            {
                Console.Write($"Вызов процедуры: {procName}(");
            }

            if (currentToken.Type == TokenType.LeftParen)
            {
                NextToken();
                ParseExpressionList();
                Match(TokenType.RightParen);
                Console.Write(")");
            }
            Console.WriteLine();
        }

        // СписокВыражений → Выражение { , Выражение }
        private void ParseExpressionList()
        {
            ParseExpression();
            while (currentToken.Type == TokenType.Comma)
            {
                NextToken();
                ParseExpression();
            }
        }

        // Составной оператор → BEGIN Операторы END
        private void ParseCompoundStatement()
        {
            Console.WriteLine("Начало составного оператора");
            Match(TokenType.KeywordBegin);
            ParseStatements();
            Match(TokenType.KeywordEnd);
            Console.WriteLine("Конец составного оператора");
        }

        // Выражение → ПростоеВыражение [ Отношение ПростоеВыражение ]
        private void ParseExpression()
        {
            ParseSimpleExpression();
            if (IsRelationOperator(currentToken.Type))
            {
                Console.Write($" {currentToken.Value} ");
                NextToken();
                ParseSimpleExpression();
            }
        }

        // ПростоеВыражение → [ + | - ] Слагаемое { ( + | - ) Слагаемое }
        private void ParseSimpleExpression()
        {
            if (currentToken.Type == TokenType.Plus || currentToken.Type == TokenType.Minus)
            {
                Console.Write($"{currentToken.Value}");
                NextToken();
            }

            ParseTerm();
            while (currentToken.Type == TokenType.Plus || currentToken.Type == TokenType.Minus)
            {
                Console.Write($" {currentToken.Value} ");
                NextToken();
                ParseTerm();
            }
        }

        // Слагаемое → Множитель { ( * | / | DIV | MOD ) Множитель }
        private void ParseTerm()
        {
            ParseFactor();
            while (currentToken.Type == TokenType.Multiply ||
                   currentToken.Type == TokenType.Divide ||
                   currentToken.Type == TokenType.KeywordDiv ||
                   currentToken.Type == TokenType.KeywordMod)
            {
                Console.Write($" {currentToken.Value} ");
                NextToken();
                ParseFactor();
            }
        }

        // Множитель → Переменная | Число | ( Выражение )
        private void ParseFactor()
        {
            if (currentToken.Type == TokenType.Identifier)
            {
                string name = currentToken.Value;
                NextToken();

                if (currentToken.Type == TokenType.LeftBracket)
                {
                    Console.Write($"{name}[");
                    NextToken();
                    ParseExpression();
                    Match(TokenType.RightBracket);
                    Console.Write("]");
                }
                else
                {
                    Console.Write($"{name}");
                }
            }
            else if (currentToken.Type == TokenType.Number)
            {
                Console.Write($"{currentToken.Value}");
                NextToken();
            }
            else if (currentToken.Type == TokenType.LeftParen)
            {
                Console.Write("(");
                NextToken();
                ParseExpression();
                Match(TokenType.RightParen);
                Console.Write(")");
            }
            else
            {
                Error("Ожидалось выражение");
            }
        }

        // Проверка, является ли токен оператором отношения
        private bool IsRelationOperator(TokenType type)
        {
            return type == TokenType.Equal ||
                   type == TokenType.NotEqual ||
                   type == TokenType.Less ||
                   type == TokenType.Greater ||
                   type == TokenType.LessOrEqual ||
                   type == TokenType.GreaterOrEqual;
        }
    }
}