using System;

namespace aden.Token_Type;

public enum TokenType
{
    // single characters
    LEFT_PAREN, 
    RIGHT_PAREN,
    LEFT_BRACKET,
    RIGHT_BRACKET,
    LEFT_BRACE,
    RIGHT_BRACE,
    DOT,
    COMMA,
    COLON,
    SEMI_COLON,
    PLUS,
    MINUS,
    STAR,
    SUB,
    MODULO,
    DIV,
    EQUAL,
    GREATER,
    LESS,
    BANG,

    // two character tokens
    GREATER_EQUAL,
    LESS_EQUAL,
    EQUAL_EQUAL,
    BANG_EQUAL,

    // Literals
    STRING,
    NUMBER,
    Identifier,
    //KEYWORDS
    VAR,
    CONST,
    WRITE,
    IF,
    ELSE,
    FOR,
    WHILE,
    
    // EOF
    EOF,
}