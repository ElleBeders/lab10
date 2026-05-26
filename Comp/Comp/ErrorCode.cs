namespace Lab10
{
    public enum ErrorCode
    {
        NoError = 0, // Нет ошибки
        FileNotFound = 1, // Файл не найден
        FileNotOpened = 2, // Не удалось открыть файл
        EndOfFile = 3, // Конец файла
        ReadError = 4 // Ошибка чтения
    }
}