using System;
using System.Collections.Generic;

namespace Lab10
{
    public class Parser
    {
        public event Action<string> OnError;

        private Lexer _lexer;
        private Token _currentToken;
        private SymbolTable _symbolTable;
        private bool _hasError;

        public Parser(Lexer lexer)
        {
            this._lexer = lexer;
            _symbolTable = new SymbolTable();
            _hasError = false;
            NextToken();
        }

        private void NextToken()
        {
            _currentToken = _lexer.GetNextToken();
        }

        private void Match(TokenType expected)
        {
            if (_currentToken.Type == expected)
            {
                NextToken();
            }
            else
            {
                Error($"Ozhidalos {expected}, naydeno {_currentToken.Type}", _currentToken.Line);
            }
        }

        private void Error(string message, int line)
        {
            _hasError = true;
            OnError?.Invoke($"Stroka {line}: {message}");
        }

        public bool ParseProgram()
        {
            Match(TokenType.KeywordProgram);

            if (_currentToken.Type != TokenType.Identifier)
            {
                Error("Ozhidaetsya imya programmy", _currentToken.Line);
            }
            else
            {
                NextToken();
            }

            Match(TokenType.Semicolon);
            ParseBlock();
            Match(TokenType.Dot);

            return !_hasError;
        }

        private void ParseBlock()
        {
            ParseDeclarations();
            Match(TokenType.KeywordBegin);
            ParseStatements();
            Match(TokenType.KeywordEnd);
        }

        private void ParseDeclarations()
        {
            while (_currentToken.Type == TokenType.KeywordVar || _currentToken.Type == TokenType.KeywordProcedure)
            {
                if (_currentToken.Type == TokenType.KeywordVar)
                {
                    NextToken();

                    do
                    {
                        List<string> names = new List<string>();
                        names.Add(_currentToken.Value);
                        Match(TokenType.Identifier);

                        while (_currentToken.Type == TokenType.Comma)
                        {
                            NextToken();
                            names.Add(_currentToken.Value);
                            Match(TokenType.Identifier);
                        }

                        Match(TokenType.Colon);

                        if (_currentToken.Type == TokenType.KeywordArray)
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
                                if (!_symbolTable.AddSymbol(sym))
                                {
                                    Error($"Povtornoe ob\"yavlenie peremennoy {name}", _currentToken.Line);
                                }
                            }
                        }

                    } while (_currentToken.Type == TokenType.Identifier);
                }
                else if (_currentToken.Type == TokenType.KeywordProcedure)
                {
                    ParseProcedureDeclaration();
                }
            }
        }

        private string ParseStandardType()
        {
            string type = "";

            if (_currentToken.Type == TokenType.KeywordInteger)
            {
                type = "INTEGER";
                NextToken();
            }
            else if (_currentToken.Type == TokenType.KeywordReal)
            {
                type = "REAL";
                NextToken();
            }
            else if (_currentToken.Type == TokenType.KeywordChar)
            {
                type = "CHAR";
                NextToken();
            }
            else if (_currentToken.Type == TokenType.KeywordBoolean)
            {
                type = "BOOLEAN";
                NextToken();
            }
            else
            {
                Error("Ozhidalsya standartnyy tip (INTEGER, REAL, CHAR, BOOLEAN)", _currentToken.Line);
            }

            return type;
        }

        private void ParseArrayDeclaration(List<string> names)
        {
            Match(TokenType.KeywordArray);
            Match(TokenType.LeftBracket);

            int low = ParseInteger();
            Match(TokenType.DotDot);
            int high = ParseInteger();
            Match(TokenType.RightBracket);
            Match(TokenType.KeywordOf);

            string dataType = ParseStandardType();
            Match(TokenType.Semicolon);

            foreach (string name in names)
            {
                Symbol sym = new Symbol(name, SymbolType.Array);
                sym.DataType = dataType;
                sym.ArrayLow = low;
                sym.ArrayHigh = high;
                if (!_symbolTable.AddSymbol(sym))
                {
                    Error($"Povtornoe ob\"yavlenie massiva {name}", _currentToken.Line);
                }
            }
        }

        private int ParseInteger()
        {
            if (_currentToken.Type != TokenType.Number)
            {
                Error("Ozhidalos tsloe chislo", _currentToken.Line);
                return 0;
            }

            int value = int.Parse(_currentToken.Value);
            NextToken();
            return value;
        }

        private void ParseProcedureDeclaration()
        {
            Match(TokenType.KeywordProcedure);

            string procName = _currentToken.Value;
            Match(TokenType.Identifier);

            Symbol procSymbol = new Symbol(procName, SymbolType.Procedure);

            SymbolTable outerTable = _symbolTable;
            _symbolTable = new SymbolTable();

            Match(TokenType.LeftParen);
            if (_currentToken.Type != TokenType.RightParen)
            {
                ParseParameterList(procSymbol);
            }
            Match(TokenType.RightParen);
            Match(TokenType.Semicolon);

            if (!outerTable.AddSymbol(procSymbol))
            {
                Error($"Povtornoe ob\"yavlenie protsedury {procName}", _currentToken.Line);
            }

            ParseBlock();
            Match(TokenType.Semicolon);

            _symbolTable = outerTable;
        }

        private void ParseParameterList(Symbol procSymbol)
        {
            do
            {
                string paramName = _currentToken.Value;
                Match(TokenType.Identifier);
                Match(TokenType.Colon);
                string paramType = ParseStandardType();

                Symbol param = new Symbol(paramName, SymbolType.Variable);
                param.DataType = paramType;

                if (!_symbolTable.AddSymbol(param))
                {
                    Error($"Povtornoe ob\"yavlenie parametra {paramName}", _currentToken.Line);
                }

                procSymbol.Parameters.Add(param);

                if (_currentToken.Type == TokenType.Semicolon)
                {
                    NextToken();
                }
                else
                {
                    break;
                }
            } while (true);
        }

        private void ParseStatements()
        {
            if (_currentToken.Type == TokenType.KeywordEnd)
            {
                return;
            }

            ParseStatement();
            while (_currentToken.Type == TokenType.Semicolon)
            {
                NextToken();

                if (_currentToken.Type == TokenType.KeywordEnd)
                {
                    return;
                }

                ParseStatement();
            }
        }

        private void ParseStatement()
        {
            if (_currentToken.Type == TokenType.KeywordEnd)
            {
                return;
            }

            if (_currentToken.Type == TokenType.KeywordBegin)
            {
                ParseCompoundStatement();
            }
            else if (_currentToken.Type == TokenType.Identifier)
            {
                string identifier = _currentToken.Value;
                NextToken();

                if (_currentToken.Type == TokenType.Assign)
                {
                    ParseAssignment(identifier);
                }
                else if (_currentToken.Type == TokenType.LeftParen)
                {
                    ParseProcedureCall(identifier);
                }
                else if (_currentToken.Type == TokenType.LeftBracket)
                {
                    ParseArrayAssignment(identifier);
                }
                else
                {
                    ParseProcedureCall(identifier);
                }
            }
            else
            {
                Error($"Neozhidannyy token {_currentToken.Type}", _currentToken.Line);
                while (_currentToken.Type != TokenType.Semicolon &&
                       _currentToken.Type != TokenType.KeywordEnd &&
                       _currentToken.Type != TokenType.EndOfFile)
                {
                    NextToken();
                }
            }
        }

        private void ParseArrayAssignment(string arrayName)
        {
            Symbol arraySymbol = _symbolTable.FindSymbol(arrayName);
            if (arraySymbol == null)
            {
                Error($"Neob\"yavlennyy massiv: {arrayName}", _currentToken.Line);
            }
            else if (arraySymbol.Kind != SymbolType.Array)
            {
                Error($"{arrayName} ne yavlyaetsya massivom", _currentToken.Line);
            }

            Match(TokenType.LeftBracket);
            ParseExpression();
            Match(TokenType.RightBracket);
            Match(TokenType.Assign);
            ParseExpression();
        }

        private void ParseAssignment(string varName)
        {
            Symbol varSymbol = _symbolTable.FindSymbol(varName);
            if (varSymbol == null)
            {
                Error($"Neob\"yavlennaya peremennaya: {varName}", _currentToken.Line);
            }
            else if (varSymbol.Kind != SymbolType.Variable)
            {
                Error($"{varName} ne yavlyaetsya peremennoy", _currentToken.Line);
            }

            Match(TokenType.Assign);
            ParseExpression();
        }

        private void ParseProcedureCall(string procName)
        {
            Symbol procSymbol = _symbolTable.FindSymbol(procName);
            if (procSymbol == null)
            {
                Error($"Neob\"yavlennaya protsedura: {procName}", _currentToken.Line);
            }
            else if (procSymbol.Kind != SymbolType.Procedure)
            {
                Error($"{procName} ne yavlyaetsya protseduroy", _currentToken.Line);
            }

            if (_currentToken.Type == TokenType.LeftParen)
            {
                NextToken();
                ParseExpressionList();
                Match(TokenType.RightParen);
            }
        }

        private void ParseExpressionList()
        {
            ParseExpression();
            while (_currentToken.Type == TokenType.Comma)
            {
                NextToken();
                ParseExpression();
            }
        }

        private void ParseCompoundStatement()
        {
            Match(TokenType.KeywordBegin);
            ParseStatements();
            Match(TokenType.KeywordEnd);
        }

        private void ParseExpression()
        {
            ParseSimpleExpression();
            if (IsRelationOperator(_currentToken.Type))
            {
                NextToken();
                ParseSimpleExpression();
            }
        }

        private void ParseSimpleExpression()
        {
            if (_currentToken.Type == TokenType.Plus || _currentToken.Type == TokenType.Minus)
            {
                NextToken();
            }

            ParseTerm();
            while (_currentToken.Type == TokenType.Plus || _currentToken.Type == TokenType.Minus)
            {
                NextToken();
                ParseTerm();
            }
        }

        private void ParseTerm()
        {
            ParseFactor();
            while (_currentToken.Type == TokenType.Multiply ||
                   _currentToken.Type == TokenType.Divide ||
                   _currentToken.Type == TokenType.KeywordDiv ||
                   _currentToken.Type == TokenType.KeywordMod)
            {
                NextToken();
                ParseFactor();
            }
        }

        private void ParseFactor()
        {
            if (_currentToken.Type == TokenType.Identifier)
            {
                string name = _currentToken.Value;
                NextToken();

                if (_currentToken.Type == TokenType.LeftBracket)
                {
                    NextToken();
                    ParseExpression();
                    Match(TokenType.RightBracket);
                }
            }
            else if (_currentToken.Type == TokenType.Number)
            {
                NextToken();
            }
            else if (_currentToken.Type == TokenType.LeftParen)
            {
                NextToken();
                ParseExpression();
                Match(TokenType.RightParen);
            }
            else
            {
                Error("Ozhidalos vyrazhenie", _currentToken.Line);
            }
        }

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