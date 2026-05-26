using System.Collections.Generic;

namespace Lab10
{
    // Таблица символов - хранит все имена (переменные, массивы, процедуры)
    public class SymbolTable
    {
        private Dictionary<string, Symbol> _symbols;

        public SymbolTable()
        {
            _symbols = new Dictionary<string, Symbol>();
        }

        // Добавить символ
        public bool AddSymbol(Symbol symbol)
        {
            if (_symbols.ContainsKey(symbol.Name))
            {
                // Уже есть такой символ
                return false;
            }
            _symbols[symbol.Name] = symbol;
            return true;
        }

        // Найти символ по имени
        public Symbol FindSymbol(string name)
        {
            if (_symbols.ContainsKey(name))
            {
                return _symbols[name];
            }
            return null; // Не найдено
        }

        // Проверить, объявлен ли символ
        public bool IsDeclared(string name)
        {
            return _symbols.ContainsKey(name);
        }

        // Вывести все символы 
        public void PrintAll()
        {
            foreach (KeyValuePair<string, Symbol> pair in _symbols)
            {
                System.Console.WriteLine(pair.Value.ToString());
            }
        }
    }
}