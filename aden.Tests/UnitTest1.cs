using aden.Tokenizer;
namespace aden.Tests;

public class UnitTest1
{
    [Fact]
    public void TestLexer() // add this to main working dir
    {
        string source = "+-";

        var lexer = new Lexer(source);
        bool value = lexer.next_is('-');

        Assert.True(value);
        // writing tests later
    }
}
