using System;

namespace Lab10
{
    // Перечисление всех возможных типов токенов
    public enum TokenType
    {
        // Служебные
        Unknown,        // Неизвестный токен (ошибка)
        EndOfFile,      // Конец файла

        // Ключевые слова
        KeywordProgram,
        KeywordVar,
        KeywordArray,
        KeywordOf,
        KeywordProcedure,
        KeywordFunction,
        KeywordBegin,
        KeywordEnd,
        KeywordInteger,
        KeywordReal,
        KeywordChar,
        KeywordBoolean,
        KeywordIf,
        KeywordThen,
        KeywordElse,
        KeywordWhile,
        KeywordDo,
        KeywordRepeat,
        KeywordUntil,
        KeywordFor,
        KeywordTo,
        KeywordDownto,
        KeywordAnd,
        KeywordOr,
        KeywordNot,
        KeywordDiv,
        KeywordMod,

        // Общие
        Identifier,     // Имя переменной, массива, процедуры
        Number,         // Целое число

        // Операторы
        Assign,         // :=
        Plus,           // +
        Minus,          // -
        Multiply,       // *
        Divide,         // /
        Equal,          // =
        NotEqual,       // <>
        Less,           // <
        Greater,        // >
        LessOrEqual,    // <=
        GreaterOrEqual, // >=

        // Разделители
        Semicolon,      // ;
        Comma,          // ,
        Dot,            // .
        Colon,          // :
        LeftParen,      // (
        RightParen,     // )
        LeftBracket,    // [
        RightBracket,   // ]
        DotDot,         // ..
    }
}