namespace WSP;

using System;
using System.IO;
using System.Collections.Generic;

public enum TokenType
{
    SPACE = 0x20,
    TAB = 0x09,
    LF = 0x0A,
    EOF = 0
}

public class Token(TokenType type)
{
    public TokenType Type { get; } = type;
    public override string ToString()
    {
        return Type switch
        {
            TokenType.Space => "S",
            TokenType.Tab => "T",
            TokenType.LineFeed => "L",
            _ => "?"
        };
    }
}


public class Tokenizer
{
    // Tokenize the source code into a list of Tokens
    // Tokenizer.Tokenize(" \t\n") => [Space, Tab, LineFeed]
    // don't instantiate object of Tokenizer

    private const byte SPACE = 0x20;
    private const byte TAB = 0x09;
    private const byte LF = 0x0A;
    private const byte EOF = 0;

    private readonly BinaryReader reader;
    public int Line { get; private set; } = 1;

    public Tokenizer(string filePath)
    {
        var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
        reader = reader;
        Line = 1;
    }
    public Tokenizer(BinaryReader reader)
    {
        reader = reader;
        Line = 1;
    }
    // use this only for testing
    internal Tokenizer(Stream inputStream)
    {
        reader = new BinaryReader(inputStream);
        Line = 1;
    }

    public Token Next() {
        while (reader.BaseStream.Position < reader.BaseStream.Length) {
            byte b = reader.ReadByte();
            switch (b) {
                case SPACE:
                    return new Token(TokenType.Space);
                case TAB:
                    return new Token(TokenType.Tab);
                case LF:
                    Line++;
                    return new Token(TokenType.LineFeed);
                default:
                    // ignore other characters
                    continue;
            }
        }
        return new Token(TokenType.EOF);
    }



    // internal static List<Token> Tokenize(string sourceCode)
    // {
    //     var tokens = new List<Token>();

    //     foreach (char c in sourceCode)
    //     {
    //         byte b = (byte)c;
    //         Token currToken = new();
    //         switch (b)
    //         {
    //             case (b == SPACE):
    //                 currToken.Type = TokenType.Space;
    //                 break;
    //             case (b == TAB):
    //                 currToken.Type = TokenType.Tab;
    //                 break;
    //             case (b == LF):
    //                 currToken.Type = TokenType.LineFeed;
    //                 break;
    //             case (b == EOF):
    //                 currToken.Type = TokenType.EOF;
    //                 break;
    //         }
    //         tokens.Add(currToken);
    //     }
    //     return tokens;
    // }

    // Parse the list of Tokens into a list of WhitespaceCommands: user sees commands not tokens
    // TODO: uncomment when Parser is implemented
    // public List<WhitespaceCommand> Parse(string sourceCode)
    // {
    //     var tokens = Tokenize(sourceCode);
    //     var parser = new Parser();
    //     return parser.Parse(tokens);
    // }

}


