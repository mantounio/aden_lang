using System;
using aden.Token.Type;

namespace aden.Token;

public class Token(TokenType tokenType,string lexeme,object value,int line)
{
    public readonly TokenType _tokenType = tokenType;
    public readonly string _lexeme = lexeme;
    public readonly object _value = value;
    public int line = line;

    public override string ToString()
    {
        return $"PRINTING SOME VALUES";
    }
}