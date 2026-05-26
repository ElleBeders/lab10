using System;
using System.Collections.Generic;

namespace Lab10
{
    public static class Keywords
    {
        // Словарь: ключевое слово (строка) -> тип токена
        private static Dictionary<string, TokenType> _keywordMap;

        // Статический конструктор
        static Keywords()
        {
            _keywordMap = new Dictionary<string, TokenType>();

            // Таблица ключевых слов Паскаля
            _keywordMap.Add("program", TokenType.KeywordProgram);
            _keywordMap.Add("var", TokenType.KeywordVar);
            _keywordMap.Add("array", TokenType.KeywordArray);
            _keywordMap.Add("of", TokenType.KeywordOf);
            _keywordMap.Add("procedure", TokenType.KeywordProcedure);
            _keywordMap.Add("function", TokenType.KeywordFunction);
            _keywordMap.Add("begin", TokenType.KeywordBegin);
            _keywordMap.Add("end", TokenType.KeywordEnd);
            _keywordMap.Add("integer", TokenType.KeywordInteger);
            _keywordMap.Add("real", TokenType.KeywordReal);
            _keywordMap.Add("char", TokenType.KeywordChar);
            _keywordMap.Add("boolean", TokenType.KeywordBoolean);
            _keywordMap.Add("if", TokenType.KeywordIf);
            _keywordMap.Add("then", TokenType.KeywordThen);
            _keywordMap.Add("else", TokenType.KeywordElse);
            _keywordMap.Add("while", TokenType.KeywordWhile);
            _keywordMap.Add("do", TokenType.KeywordDo);
            _keywordMap.Add("repeat", TokenType.KeywordRepeat);
            _keywordMap.Add("until", TokenType.KeywordUntil);
            _keywordMap.Add("for", TokenType.KeywordFor);
            _keywordMap.Add("to", TokenType.KeywordTo);
            _keywordMap.Add("downto", TokenType.KeywordDownto);
            _keywordMap.Add("and", TokenType.KeywordAnd);
            _keywordMap.Add("or", TokenType.KeywordOr);
            _keywordMap.Add("not", TokenType.KeywordNot);
            _keywordMap.Add("div", TokenType.KeywordDiv);
            _keywordMap.Add("mod", TokenType.KeywordMod);
        }

        // Метод проверки: является ли слово ключевым?
        // Если да - возвращает тип токена, если нет - возвращает null
        public static TokenType? CheckKeyword(string word)
        {
            // Приводим слово к нижнему регистру
            string lowerWord = word.ToLower();

            if (_keywordMap.ContainsKey(lowerWord))
            {
                return _keywordMap[lowerWord];
            }

            return null;
        }
    }
}