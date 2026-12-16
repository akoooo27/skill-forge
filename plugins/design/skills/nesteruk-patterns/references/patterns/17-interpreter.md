# Interpreter (ch17, pp. 287–303)

**Intent in the book.** Interpret input, especially but not only text: numeric literals, regular expressions and other embedded DSLs, structured data (CSV, XML, JSON), programming languages (p. 287). Closely tied to compiler theory; you can build an interpreter from scratch or with a parser framework (pp. 287–288).

## Use it when

- You must evaluate simple expressions in a small, fixed grammar (Numeric Expression Evaluator, pp. 289–296).
- Parsing is a hotspot and the input format is known and restricted, e.g. market data: a specialized parser beats general BCL parsing (p. 288).
- You translate between languages (a transpiler built on Roslyn) or build static-analysis tooling (pp. 300–302).

## Do not use it, or use something lighter, when

- The BCL already parses the format: `int.Parse()` and friends handle numeric literals; use existing parsers for JSON/XML/CSV (pp. 287–288).
- The grammar is serious: use a lexer/parser framework such as Lex/Yacc or ANTLR (p. 303). For C#, use Roslyn (pp. 300–301). Adding such a package is a new dependency; ask first.
- You can choose the input format: an already-structured format such as XML avoids a difficult parsing step (p. 296).
- ETL work: mapping libraries and integration tools exist (p. 302).
- The book calls the pattern "somewhat uncommon" (p. 302).

## Forms the book shows

| Form | What it is | Pages |
|---|---|---|
| Specialized literal parser | Hand-written integer parsing for a restricted format, for speed | 288–289 |
| Lexer + parser + expression tree | Tokens → tree of `IElement` nodes (`Integer`, `BinaryOperation`) that evaluate themselves | 289–296 |
| Functional (F# discriminated unions) | Expression cases + pattern-matching `eval`/`print`; DUs violate OCP | 296–300 |
| Transpiler | Roslyn syntax tree + semantic model walked by a visitor | 300–302 |

## Pitfalls the book names

- Hand-built parsing is complex; the book writes it by hand only to show that (p. 289).
- Real expression parsers must handle nesting and missing brackets; nesting is "a must" (p. 295). The book's demo parser builds one binary operation per bracket level, so `1+2+3` is not handled (pp. 293–295).
- Overriding a Roslyn walker method replaces default traversal; call the base method to keep visiting children (pp. 301–302).

## Neighbours

- **Visitor**: build the tree with Interpreter, then analyze or transform it with Visitor (p. 259); the F# `eval`/`print` functions are "crude implementations of the Visitor design pattern" (p. 299). See `../neighbours.md` §8.
- **Composite**: the book does not connect them, though the expression tree is a tree of uniform nodes.

## Minimal implementation

Lexer, parser and self-evaluating tree for `+`, `-` and brackets, rewritten from pp. 289–296. Unlike the book's demo, it folds chains left to right so `1+2+3` works. C# 10.

```csharp
public enum TokenKind { Integer, Plus, Minus, LParen, RParen }

public readonly record struct Token(TokenKind Kind, string Text);

public interface IElement
{
    int Value { get; }
}

public sealed record Integer(int Value) : IElement;

public sealed record BinaryOperation(IElement Left, char Op, IElement Right) : IElement
{
    public int Value => Op == '+' ? Left.Value + Right.Value : Left.Value - Right.Value;
}

public static class ExpressionInterpreter
{
    public static List<Token> Lex(string input)
    {
        var tokens = new List<Token>();
        for (int i = 0; i < input.Length; i++)
        {
            char c = input[i];
            if (char.IsWhiteSpace(c)) continue;
            if (c == '+') tokens.Add(new Token(TokenKind.Plus, "+"));
            else if (c == '-') tokens.Add(new Token(TokenKind.Minus, "-"));
            else if (c == '(') tokens.Add(new Token(TokenKind.LParen, "("));
            else if (c == ')') tokens.Add(new Token(TokenKind.RParen, ")"));
            else if (char.IsDigit(c))
            {
                int start = i;
                while (i + 1 < input.Length && char.IsDigit(input[i + 1])) i++;
                tokens.Add(new Token(TokenKind.Integer, input[start..(i + 1)]));
            }
            else throw new FormatException($"Unexpected character '{c}' at {i}");
        }

        return tokens;
    }

    public static IElement Parse(IReadOnlyList<Token> tokens)
    {
        int position = 0;
        IElement result = ParseExpression(tokens, ref position);
        if (position != tokens.Count) throw new FormatException("Unexpected trailing tokens");
        return result;
    }

    private static IElement ParseExpression(IReadOnlyList<Token> tokens, ref int position)
    {
        IElement left = ParseOperand(tokens, ref position);
        while (position < tokens.Count && tokens[position].Kind is TokenKind.Plus or TokenKind.Minus)
        {
            char op = tokens[position++].Kind == TokenKind.Plus ? '+' : '-';
            left = new BinaryOperation(left, op, ParseOperand(tokens, ref position));
        }

        return left;
    }

    private static IElement ParseOperand(IReadOnlyList<Token> tokens, ref int position)
    {
        if (position >= tokens.Count) throw new FormatException("Unexpected end of input");
        Token token = tokens[position++];
        if (token.Kind == TokenKind.Integer) return new Integer(int.Parse(token.Text));
        if (token.Kind != TokenKind.LParen) throw new FormatException($"Unexpected '{token.Text}'");

        IElement inner = ParseExpression(tokens, ref position);
        if (position >= tokens.Count || tokens[position++].Kind != TokenKind.RParen)
        {
            throw new FormatException("Missing closing parenthesis");
        }

        return inner;
    }
}
```
