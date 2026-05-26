using System;
using System.IO;
using System.Collections.Generic;

namespace Lab10
{
    class Program
    {
        // Spisok dlya sbora oshibok
        private static List<string> _errors = new List<string>();

        static void Main(string[] args)
        {
            Console.WriteLine("Vvedite put k failu s programmoy na Paskale:");
            string path = Console.ReadLine();

            // Vyvodim iskhodnyy kod s numeratsiyey strok
            PrintSourceCode(path);

            Console.WriteLine("\nNachalo raboty kompilyatora...");

            Lexer lexer = null;

            try
            {
                lexer = new Lexer(path);
                Parser parser = new Parser(lexer);

                parser.OnError += AddError;

                bool success = parser.ParseProgram();

                if (success)
                {
                    Console.WriteLine("\nKompilyator uspeshno zavershil rabotu.");
                }
                else
                {
                    Console.WriteLine("\nKompilyator obnaruzhil oshibki:");
                    foreach (string error in _errors)
                    {
                        Console.WriteLine(error);
                    }
                }
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine($"\nOshibka: {ex.Message}");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"\nOshibka vyvoda-vvoda: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nNeozhidannaya oshibka: {ex.Message}");
            }
            finally
            {
                lexer?.Close();
            }

            Console.WriteLine("\nNazhmite lyubuyu klavishu dlya vykhoda...");
            Console.ReadKey();
        }

        // Metod dlya vyvoda iskhodnogo koda s numeratsiyey strok
        static void PrintSourceCode(string path)
        {
            if (!Validator.FileExists(path))
            {
                Console.WriteLine("Fayl ne nayden.");
                return;
            }

            Console.WriteLine("\nVasha programma:");
            Console.WriteLine("==================================================");

            try
            {
                using (StreamReader reader = new StreamReader(path))
                {
                    int lineNumber = 1;
                    string line;

                    while ((line = reader.ReadLine()) != null)
                    {
                        Console.WriteLine($"{lineNumber,4}: {line}");
                        lineNumber++;
                    }
                }
            }
            catch (Exception)
            {
                Console.WriteLine("Oshibka pri chtenii faila dlya vyvoda iskhodnogo koda.");
            }
        }

        // Metod dlya dobavleniya oshibki v spisok
        static void AddError(string error)
        {
            _errors.Add(error);
        }
    }
}