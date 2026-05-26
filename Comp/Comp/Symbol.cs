namespace Lab10
{
    public class Symbol
    {
        public string Name // Имя переменной/массива/процедуры
        {
            get;
            set;
        }       
        public SymbolType Kind // Что это: переменная, массив, процедура
        {
            get;
            set;
        }   

        // Для переменных и массивов
        public string DataType // INTEGER, REAL, CHAR, BOOLEAN
        {
            get;
            set;
        }    

        // Для массивов (границы)
        public int ArrayLow // Нижняя граница
        {
            get;
            set;
        }      
        public int ArrayHigh // Верхняя граница
        {
            get;
            set;
        }     

        // Для процедур
        public System.Collections.Generic.List<Symbol> Parameters
        {
            get;
            set;
        }

        public Symbol(string name, SymbolType kind)
        {
            Name = name;
            Kind = kind;
            Parameters = new System.Collections.Generic.List<Symbol>();
            ArrayLow = 0;
            ArrayHigh = 0;
            DataType = "";
        }

        public override string ToString()
        {
            if (Kind == SymbolType.Variable)
            {
                return $"Переменная: {Name} : {DataType}";
            }
            else if (Kind == SymbolType.Array)
            {
                return $"Массив: {Name} : ARRAY [{ArrayLow}..{ArrayHigh}] OF {DataType}";
            }
            else // Procedure
            {
                string paramsStr = "";
                foreach (var p in Parameters)
                {
                    paramsStr += p.ToString() + "; ";
                }
                return $"Процедура: {Name}({paramsStr})";
            }
        }
    }
}