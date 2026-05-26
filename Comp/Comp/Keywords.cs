using System;
using System.Collections.Generic;

namespace Lab10
{
    public static class Keywords
    {
        // Словарь: ключевое слово (строка) -> тип токена
        private static Dictionary<string, TokenType> keywordMap;

        static Keywords()
        {
            keywordMap = new Dictionary<string, TokenType>();

            // Таблица ключевых слов Паскаля
            keywordMap.Add("program", TokenType.KeywordProgram);
            keywordMap.Add("var", TokenType.KeywordVar);
            keywordMap.Add("array", TokenType.KeywordArray);
            keywordMap.Add("of", TokenType.KeywordOf);
            keywordMap.Add("procedure", TokenType.KeywordProcedure);
            keywordMap.Add("function", TokenType.KeywordFunction);
            keywordMap.Add("begin", TokenType.KeywordBegin);
            keywordMap.Add("end", TokenType.KeywordEnd);
            keywordMap.Add("integer", TokenType.KeywordInteger);
            keywordMap.Add("real", TokenType.KeywordReal);
            keywordMap.Add("char", TokenType.KeywordChar);
            keywordMap.Add("boolean", TokenType.KeywordBoolean);
            keywordMap.Add("if", TokenType.KeywordIf);
            keywordMap.Add("then", TokenType.KeywordThen);
            keywordMap.Add("else", TokenType.KeywordElse);
            keywordMap.Add("while", TokenType.KeywordWhile);
            keywordMap.Add("do", TokenType.KeywordDo);
            keywordMap.Add("repeat", TokenType.KeywordRepeat);
            keywordMap.Add("until", TokenType.KeywordUntil);
            keywordMap.Add("for", TokenType.KeywordFor);
            keywordMap.Add("to", TokenType.KeywordTo);
            keywordMap.Add("downto", TokenType.KeywordDownto);
            keywordMap.Add("and", TokenType.KeywordAnd);
            keywordMap.Add("or", TokenType.KeywordOr);
            keywordMap.Add("not", TokenType.KeywordNot);
            keywordMap.Add("div", TokenType.KeywordDiv);
            keywordMap.Add("mod", TokenType.KeywordMod);
        }

        // Метод проверки: является ли слово ключевым?
        // Если да - возвращает тип токена, если нет - возвращает null
        public static TokenType? CheckKeyword(string word)
        {
            // Приводим слово к нижнему регистру
            string lowerWord = word.ToLower();

            if (keywordMap.ContainsKey(lowerWord))
            {
                return keywordMap[lowerWord];
            }

            return null; 
        }
    }
}