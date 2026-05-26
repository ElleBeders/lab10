namespace Lab10
{
    public class Symbol
    {
        // Приватные поля
        private string _name;
        private SymbolType _kind;
        private string _dataType;
        private int _arrayLow;
        private int _arrayHigh;
        private System.Collections.Generic.List<Symbol> _parameters;

        // Имя переменной/массива/процедуры
        public string Name
        {
            get
            {
                return _name;
            }
            set
            {
                _name = value;
            }
        }

        // Что это: переменная, массив, процедура
        public SymbolType Kind
        {
            get
            {
                return _kind;
            }
            set
            {
                _kind = value;
            }
        }

        // Для переменных и массивов (INTEGER, REAL, CHAR, BOOLEAN)
        public string DataType
        {
            get
            {
                return _dataType;
            }
            set
            {
                _dataType = value;
            }
        }

        // Для массивов - нижняя граница
        public int ArrayLow
        {
            get
            {
                return _arrayLow;
            }
            set
            {
                _arrayLow = value;
            }
        }

        // Для массивов - верхняя граница
        public int ArrayHigh
        {
            get
            {
                return _arrayHigh;
            }
            set
            {
                _arrayHigh = value;
            }
        }

        // Для процедур - список параметров
        public System.Collections.Generic.List<Symbol> Parameters
        {
            get
            {
                return _parameters;
            }
            set
            {
                _parameters = value;
            }
        }

        // Конструктор
        public Symbol(string name, SymbolType kind)
        {
            _name = name;
            _kind = kind;
            _parameters = new System.Collections.Generic.List<Symbol>();
            _arrayLow = 0;
            _arrayHigh = 0;
            _dataType = "";
        }

        public override string ToString()
        {
            if (_kind == SymbolType.Variable)
            {
                return $"Переменная: {_name} : {_dataType}";
            }
            else if (_kind == SymbolType.Array)
            {
                return $"Массив: {_name} : ARRAY [{_arrayLow}..{_arrayHigh}] OF {_dataType}";
            }
            else // Procedure
            {
                string paramsStr = "";
                foreach (Symbol p in _parameters)
                {
                    paramsStr += p.ToString() + "; ";
                }
                return $"Процедура: {_name}({paramsStr})";
            }
        }
    }
}