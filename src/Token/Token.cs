using System;
using aden.Token_Type;

namespace aden.TokenObject;

public class Token(TokenType tokenType,string lexeme,object value,int line)
{
    public readonly TokenType _tokenType = tokenType;
    public readonly string _lexeme = lexeme;
    public readonly object _value = value;
    public int line = line;

    public override string ToString()
    {
        return $"type : {_tokenType} \t\t lexeme : {_lexeme} \t\t value : {_value} \t\t line : {line}";
    }
}