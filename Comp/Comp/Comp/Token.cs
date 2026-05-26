namespace Lab10
{
    public class Token
    {
        private TokenType _type;
        private string _value;
        private int _line;
        private int _column;

        // Тип токена (из перечисления TokenType)
        public TokenType Type
        {
            get
            {
                return _type;
            }
        }
        // Значение токена (для чисел - само число, для слов - строка)
        public string Value
        {
            get
            {
                return _value;
            }
        }
        // Позиция в файле (для ошибок)
        public int Line
        {
            get
            {
                return _line;
            }
        }
        public int Column
        {
            get
            {
                return _column;
            }
        }

        public Token(TokenType type, string value, int line, int column)
        {
            _type = type;
            _value = value;
            _line = line;
            _column = column;
        }

        // Метод для вывода
        public override string ToString()
        {
            return $"[{_line}:{_column}] {_type,-20} Значение: '{_value}'";
        }
    }
}