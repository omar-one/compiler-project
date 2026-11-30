using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Rynix_Compiler;

public enum Token_Class
{
    // keywords
    Var, Val, Fun, Class, If, Else, While, For, In, Return, True, False, Null,
    New, Print, Input, Break, Continue, Init,

    // type names
    IntType, FloatType, StringType, BoolType, CharType, ArrayType, VoidType,

    // arithmetic operators
    PlusOp, MinusOp, MultiplyOp, DivideOp, ModOp,

    // assignment and comparison operators
    AssignOp, EqualOp, NotEqualOp, LessThanOp, GreaterThanOp, LessEqualOp, GreaterEqualOp,

    // punctuation
    LParenthesis, RParenthesis, LBrace, RBrace, LBracket, RBracket,
    Comma, Colon, Dot, RangeOp,

    // identifiers and constants
    Identifier, IntConstant, FloatConstant, StringConstant, CharConstant
}
namespace Rynix_Compiler
{
    public class Token
    {
        public string lex;
        public Token_Class token_type;
        public int line;
    }

    public class Scanner
    {
        public List<Token> Tokens = new List<Token>();

        Dictionary<string, Token_Class> ReservedWords = new Dictionary<string, Token_Class>();
        Dictionary<string, Token_Class> Operators = new Dictionary<string, Token_Class>();

        int CurrentLine = 1;

        public Scanner()
        {
            // keywords
            ReservedWords.Add("var", Token_Class.Var);
            ReservedWords.Add("val", Token_Class.Val);
            ReservedWords.Add("fun", Token_Class.Fun);
            ReservedWords.Add("class", Token_Class.Class);
            ReservedWords.Add("if", Token_Class.If);
            ReservedWords.Add("else", Token_Class.Else);
            ReservedWords.Add("while", Token_Class.While);
            ReservedWords.Add("for", Token_Class.For);
            ReservedWords.Add("in", Token_Class.In);
            ReservedWords.Add("return", Token_Class.Return);
            ReservedWords.Add("true", Token_Class.True);
            ReservedWords.Add("false", Token_Class.False);
            ReservedWords.Add("null", Token_Class.Null);
            ReservedWords.Add("new", Token_Class.New);
            ReservedWords.Add("print", Token_Class.Print);
            ReservedWords.Add("input", Token_Class.Input);
            ReservedWords.Add("break", Token_Class.Break);
            ReservedWords.Add("continue", Token_Class.Continue);
            ReservedWords.Add("init", Token_Class.Init);

            // type names
            ReservedWords.Add("Int", Token_Class.IntType);
            ReservedWords.Add("Float", Token_Class.FloatType);
            ReservedWords.Add("String", Token_Class.StringType);
            ReservedWords.Add("Bool", Token_Class.BoolType);
            ReservedWords.Add("Char", Token_Class.CharType);
            ReservedWords.Add("Array", Token_Class.ArrayType);
            ReservedWords.Add("Void", Token_Class.VoidType);

            // arithmetic operators
            Operators.Add("+", Token_Class.PlusOp);
            Operators.Add("-", Token_Class.MinusOp);
            Operators.Add("*", Token_Class.MultiplyOp);
            Operators.Add("/", Token_Class.DivideOp);
            Operators.Add("%", Token_Class.ModOp);

            // assignment and comparison
            Operators.Add("=", Token_Class.AssignOp);
            Operators.Add("==", Token_Class.EqualOp);
            Operators.Add("!=", Token_Class.NotEqualOp);
            Operators.Add("<", Token_Class.LessThanOp);
            Operators.Add(">", Token_Class.GreaterThanOp);
            Operators.Add("<=", Token_Class.LessEqualOp);
            Operators.Add(">=", Token_Class.GreaterEqualOp);

            // punctuation
            Operators.Add("(", Token_Class.LParenthesis);
            Operators.Add(")", Token_Class.RParenthesis);
            Operators.Add("{", Token_Class.LBrace);
            Operators.Add("}", Token_Class.RBrace);
            Operators.Add("[", Token_Class.LBracket);
            Operators.Add("]", Token_Class.RBracket);
            Operators.Add(",", Token_Class.Comma);
            Operators.Add(":", Token_Class.Colon);
            Operators.Add(".", Token_Class.Dot);
            Operators.Add("..", Token_Class.RangeOp);
        }

        // ASCII-only helpers (char.IsLetter / char.IsDigit also accept Arabic letters and digits)
        static bool IsLetterChar(char c)
        {
            return (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z');
        }

        static bool IsDigitChar(char c)
        {
            return c >= '0' && c <= '9';
        }

        public void StartScanning(string SourceCode)
        {
            Tokens.Clear();
            Errors.Error_List.Clear();
            CurrentLine = 1;

            int n = SourceCode.Length;

            for (int i = 0; i < n; i++)
            {
                int j = i;
                char CurrentChar = SourceCode[i];
                string CurrentLexeme = CurrentChar.ToString();

                // whitespace (count lines for error messages)
                if (CurrentChar == '\n')
                {
                    CurrentLine++;
                    continue;
                }
                if (char.IsWhiteSpace(CurrentChar))
                {
                    continue;
                }

                // single-line comment: // until the end of the line
                if (CurrentChar == '/' && i + 1 < n && SourceCode[i + 1] == '/')
                {
                    j = i + 2;
                    while (j < n && SourceCode[j] != '\n')
                    {
                        j++;
                    }
                    i = j - 1;   // the '\n' is handled by the next iteration (line counter)
                }
                // multi-line comment: /* ... */
                else if (CurrentChar == '/' && i + 1 < n && SourceCode[i + 1] == '*')
                {
                    int startLine = CurrentLine;
                    bool closed = false;
                    j = i + 2;
                    while (j < n)
                    {
                        if (SourceCode[j] == '*' && j + 1 < n && SourceCode[j + 1] == '/')
                        {
                            closed = true;
                            j += 2;
                            break;
                        }
                        if (SourceCode[j] == '\n')
                        {
                            CurrentLine++;
                        }
                        j++;
                    }

                    if (!closed)
                    {
                        Errors.Error_List.Add("Line " + startLine + " - Lexical Error: unterminated multi-line comment");
                    }
                    i = j - 1;
                }
                // identifier or keyword: letter or '_' followed by letters, digits or '_'
                else if (IsLetterChar(CurrentChar) || CurrentChar == '_')
                {
                    j = i + 1;
                    while (j < n && (IsLetterChar(SourceCode[j]) || IsDigitChar(SourceCode[j]) || SourceCode[j] == '_'))
                    {
                        CurrentLexeme += SourceCode[j];
                        j++;
                    }
                    FindTokenClass(CurrentLexeme);
                    i = j - 1;
                }
                // negative number: Int (-25) or Float (-15.75)
                else if (CurrentChar == '-' && i + 1 < n && IsDigitChar(SourceCode[i + 1]) &&
                         IsNegativeNumberPosition())
                {
                    j = i + 1;
                    while (j < n)
                    {
                        char c = SourceCode[j];
                        if (IsLetterChar(c) || IsDigitChar(c) || c == '_')
                        {
                            // letters are consumed too, so "-1user" is reported as one bad lexeme
                            CurrentLexeme += c;
                            j++;
                        }
                        // a '.' belongs to the number only if a digit follows it
                        else if (c == '.' && j + 1 < n && IsDigitChar(SourceCode[j + 1]))
                        {
                            CurrentLexeme += c;
                            j++;
                        }
                        else break;
                    }
                    FindTokenClass(CurrentLexeme);
                    i = j - 1;
                }
                // number: Int (25) or Float (15.75)
                else if (IsDigitChar(CurrentChar))
                {
                    j = i + 1;
                    while (j < n)
                    {
                        char c = SourceCode[j];
                        if (IsLetterChar(c) || IsDigitChar(c) || c == '_')
                        {
                            // letters are consumed too, so "1user" is reported as one bad lexeme
                            CurrentLexeme += c;
                            j++;
                        }
                        // a '.' belongs to the number only if a digit follows it
                        // (so "1..10" is Int, RangeOp, Int)
                        else if (c == '.' && j + 1 < n && IsDigitChar(SourceCode[j + 1]))
                        {
                            CurrentLexeme += c;
                            j++;
                        }
                        else break;
                    }
                    FindTokenClass(CurrentLexeme);
                    i = j - 1;
                }
                // string: "..."
                else if (CurrentChar == '"')
                {
                    bool closed = false;
                    j = i + 1;
                    while (j < n)
                    {
                        char d = SourceCode[j];
                        if (d == '\\' && j + 1 < n && SourceCode[j + 1] != '\n')
                        {
                            j += 2;          // escaped character such as \" or \n
                            continue;
                        }
                        if (d == '"')
                        {
                            closed = true;
                            break;
                        }
                        if (d == '\n')
                        {
                            break;           // a string cannot continue on the next line
                        }
                        j++;
                    }

                    if (closed)
                    {
                        AddToken(SourceCode.Substring(i, j - i + 1), Token_Class.StringConstant);
                        i = j;
                    }
                    else
                    {
                        Errors.Error_List.Add("Line " + CurrentLine + " - Lexical Error: unterminated string");
                        i = j - 1;
                    }
                }
                // character: 'A'
                else if (CurrentChar == '\'')
                {
                    bool closed = false;
                    j = i + 1;
                    while (j < n)
                    {
                        char d = SourceCode[j];
                        if (d == '\\' && j + 1 < n && SourceCode[j + 1] != '\n')
                        {
                            j += 2;
                            continue;
                        }
                        if (d == '\'')
                        {
                            closed = true;
                            break;
                        }
                        if (d == '\n')
                        {
                            break;
                        }
                        j++;
                    }

                    if (closed)
                    {
                        string lexeme = SourceCode.Substring(i, j - i + 1);
                        string inner = lexeme.Substring(1, lexeme.Length - 2);

                        if (isCharContent(inner))
                        {
                            AddToken(lexeme, Token_Class.CharConstant);
                        }
                        else
                        {
                            Errors.Error_List.Add("Line " + CurrentLine + " - Lexical Error: invalid character constant " + lexeme + " (a Char must contain exactly one character)");
                        }
                        i = j;
                    }
                    else
                    {
                        Errors.Error_List.Add("Line " + CurrentLine + " - Lexical Error: unterminated character constant");
                        i = j - 1;
                    }
                }
                // operator or unknown symbol
                else
                {
                    // try the two-character operators first (==, !=, <=, >=, ..)
                    if (i + 1 < n && Operators.ContainsKey(SourceCode.Substring(i, 2)))
                    {
                        FindTokenClass(SourceCode.Substring(i, 2));
                        i++;
                    }
                    else
                    {
                        FindTokenClass(CurrentLexeme);
                    }
                }
            }

            Rynix_Compiler.TokenStream = Tokens;
        }

        void AddToken(string Lex, Token_Class TC)
        {
            Token Tok = new Token();
            Tok.lex = Lex;
            Tok.token_type = TC;
            Tok.line = CurrentLine;
            Tokens.Add(Tok);
        }

        void FindTokenClass(string Lex)
        {
            // Is it a reserved word?
            if (ReservedWords.ContainsKey(Lex))
            {
                AddToken(Lex, ReservedWords[Lex]);
            }
            // Is it an identifier?
            else if (isIdentifier(Lex))
            {
                AddToken(Lex, Token_Class.Identifier);
            }
            // Is it an Int constant?
            else if (isIntConstant(Lex))
            {
                AddToken(Lex, Token_Class.IntConstant);
            }
            // Is it a Float constant?
            else if (isFloatConstant(Lex))
            {
                AddToken(Lex, Token_Class.FloatConstant);
            }
            // Is it an operator or punctuation?
            else if (Operators.ContainsKey(Lex))
            {
                AddToken(Lex, Operators[Lex]);
            }
            // Is it undefined?
            else
            {
                string prefix = "Line " + CurrentLine + " - Lexical Error: ";

                if ((IsDigitChar(Lex[0]) || (Lex[0] == '-' && Lex.Length > 1 && IsDigitChar(Lex[1]))) &&
                    Lex.Any(c => IsLetterChar(c) || c == '_'))
                {
                    // starts with a digit and contains letters, like 1user
                    Errors.Error_List.Add(prefix + "invalid identifier '" + Lex + "' (an identifier cannot start with a digit)");
                }
                else if (IsDigitChar(Lex[0]) ||
                         (Lex[0] == '-' && Lex.Length > 1 && IsDigitChar(Lex[1])))
                {
                    // like 2.3.3.4
                    Errors.Error_List.Add(prefix + "malformed number '" + Lex + "'");
                }
                else
                {
                    // anything else, like @ # $ or a single '!'
                    Errors.Error_List.Add(prefix + "unrecognized symbol '" + Lex + "'");
                }
            }
        }

        bool isIdentifier(string lex)
        {
            // letter or underscore, followed by letters, digits or underscores
            return Regex.IsMatch(lex, @"^[A-Za-z_][A-Za-z0-9_]*$");
        }

        bool IsNegativeNumberPosition()
        {
            if (Tokens.Count == 0)
                return true;

            Token previousToken = Tokens[Tokens.Count - 1];
            if (previousToken.line != CurrentLine)
                return true;

            Token_Class previous = previousToken.token_type;

            // A minus sign after a value is subtraction, not the start of a negative constant.
            return previous != Token_Class.Identifier &&
                   previous != Token_Class.IntConstant &&
                   previous != Token_Class.FloatConstant &&
                   previous != Token_Class.StringConstant &&
                   previous != Token_Class.CharConstant &&
                   previous != Token_Class.True &&
                   previous != Token_Class.False &&
                   previous != Token_Class.Null &&
                   previous != Token_Class.RParenthesis &&
                   previous != Token_Class.RBracket &&
                   previous != Token_Class.RBrace;
        }

        bool isIntConstant(string lex)
        {   
            // whole number, e.g. 20 or -20
            return Regex.IsMatch(lex, @"^-?[0-9]+$");
        }

        bool isFloatConstant(string lex)
        {
            // number with a fractional part, e.g. 15.75 or -15.75
            return Regex.IsMatch(lex, @"^-?[0-9]+\.[0-9]+$");
        }

        bool isCharContent(string inner)
        {
            // one plain character ('A') or one escape sequence ('\n')
            if (inner.Length == 1 && inner != "\\") return true;
            if (inner.Length == 2 && inner[0] == '\\') return true;
            return false;
        }
    }
}