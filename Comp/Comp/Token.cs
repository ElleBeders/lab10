using System;

namespace Lab10
{
    public class Token
    {
        // Тип токена (из перечисления TokenType)
        public TokenType Type 
        { 
            get; 
            set; 
        }

        // Значение токена (для чисел - само число, для слов - строка)
        public string Value
        {
            get;
            set;
        }

        // Позиция в файле (для ошибок)
        public int Line
        {
            get;
            set;
        }
        public int Column
        {
            get;
            set;
        }

        // Конструктор нового токена
        public Token(TokenType type, string value, int line, int column)
        {
            Type = type;
            Value = value;
            Line = line;
            Column = column;
        }

        // Метод для вывода токена на экран
        public override string ToString()
        {
            return $"[{Line}:{Column}] {Type,-20} Значение: '{Value}'";
        }
    }
}