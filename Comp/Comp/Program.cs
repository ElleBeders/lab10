using System;
using System.IO;

namespace Lab10
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите путь к файлу с программой на Паскале:");
            string path = Console.ReadLine();
            // C:\Users\Paden\source\repos\Comp\History\Proga.txt
            Lexer lexer = null;

            try
            {
                lexer = new Lexer(path);
                Console.WriteLine("Файл успешно открыт.");

                // Выбор режима работы
                Console.WriteLine("Выберите режим:");
                Console.WriteLine("1 - Только лексический анализ (токены)");
                Console.WriteLine("2 - Синтаксический и семантический анализ");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    RunLexicalAnalysis(lexer);
                }
                else if (choice == "2")
                {
                    RunSyntaxAnalysis(lexer);
                }
                else
                {
                    Console.WriteLine("Неверный выбор");
                }
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Ошибка ввода-вывода: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Неожиданная ошибка: {ex.Message}");
            }
            finally
            {
                lexer?.Close();
            }

            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        static void RunLexicalAnalysis(Lexer lexer)
        {
            Console.WriteLine("==================================================");
            Console.WriteLine("Результат лексического анализа:");
            Console.WriteLine("==================================================");

            Token token;
            do
            {
                token = lexer.GetNextToken();
                Console.WriteLine(token.ToString());
            } while (token.Type != TokenType.EndOfFile);

            Console.WriteLine("==================================================");
        }

        static void RunSyntaxAnalysis(Lexer lexer)
        {
            Console.WriteLine("==================================================");
            Console.WriteLine("Синтаксический и семантический анализ:");
            Console.WriteLine("==================================================");

            Parser parser = new Parser(lexer);
            parser.ParseProgram();

            Console.WriteLine("==================================================");
        }
    }
}