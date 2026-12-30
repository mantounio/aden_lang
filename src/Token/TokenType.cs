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

    // EOF
    EOF,
}