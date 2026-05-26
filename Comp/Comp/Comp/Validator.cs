using System;
using System.IO;

namespace Lab10
{
    public static class Validator
    {
        public static bool FileExists(string path)
        {
            return File.Exists(path);
        }

        public static bool CanOpenFile(string path)
        {
            try
            {
                using (StreamReader testReader = new StreamReader(path))
                {
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        public static string GetErrorMessage(ErrorCode code)
        {
            switch (code)
            {
                case ErrorCode.FileNotFound:
                    return "Файл не найден";
                case ErrorCode.FileNotOpened:
                    return "Не удалось открыть файл (нет прав или файл занят)";
                case ErrorCode.EndOfFile:
                    return "Достигнут конец файла";
                case ErrorCode.ReadError:
                    return "Ошибка чтения из файла";
                default:
                    return "Неизвестная ошибка";
            }
        }
    }
}