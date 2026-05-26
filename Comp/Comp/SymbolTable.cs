using System.Collections.Generic;

namespace Lab10
{
    // Таблица символов - хранит все имена (переменные, массивы, процедуры)
    public class SymbolTable
    {
        private Dictionary<string, Symbol> symbols;

        public SymbolTable()
        {
            symbols = new Dictionary<string, Symbol>();
        }

        // Добавить символ
        public bool AddSymbol(Symbol symbol)
        {
            if (symbols.ContainsKey(symbol.Name))
            {
                // Уже есть такой символ
                return false;
            }
            symbols[symbol.Name] = symbol;
            return true;
        }

        // Найти символ по имени
        public Symbol FindSymbol(string name)
        {
            if (symbols.ContainsKey(name))
            {
                return symbols[name];
            }
            return null; // Не найдено
        }

        // Проверить, объявлен ли символ
        public bool IsDeclared(string name)
        {
            return symbols.ContainsKey(name);
        }

        // Вывести все символы 
        public void PrintAll()
        {
            foreach (var pair in symbols)
            {
                System.Console.WriteLine(pair.Value.ToString());
            }
        }
    }
}