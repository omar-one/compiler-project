using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Rynix_Compiler
{
    public class Node
    {
        public List<Node> Children = new List<Node>();

        public string Name;
        public string Lexeme;
        public int Line;

        public Node(string N)
        {
            this.Name = N;
        }

        public Node(string N, string L, int line = 0)
        {
            this.Name = N;
            this.Lexeme = L;
            this.Line = line;
        }
    }
    public class Parser
    {
        int InputPointer = 0;
        List<Token> TokenStream;
        public Node root;

        public void StartParsing(List<Token> TokenStream)
        {
            this.InputPointer = 0;
            this.TokenStream = TokenStream;
            root = Program();
        }

        // Program -> TopDecls
        Node Program()
        {
            Node program = new Node("Program");
            program.Children.Add(TopDecls());

            if (Errors.Error_List.Count == 0)
                MessageBox.Show("Success");
            return program;
        }

        // TopDecls -> TopDecl TopDecls | epsilon
        Node TopDecls()
        {
            Node topDecls = new Node("TopDecls");
            while (HasToken())
            {
                if (IsAny(Token_Class.Class, Token_Class.Fun, Token_Class.Var, Token_Class.Val))
                    topDecls.Children.Add(TopDecl());
                else
                {
                    AddError("Unexpected " + TokenStream[InputPointer].token_type.ToString() + " at top level (expected class, fun, var or val)");
                    SkipToTopLevelDeclaration();
                }
            }
            return topDecls;
        }

        void SkipToTopLevelDeclaration()
        {
            int braceDepth = 0;
            while (HasToken())
            {
                if (braceDepth == 0 &&
                    IsAny(Token_Class.Class, Token_Class.Fun, Token_Class.Var, Token_Class.Val))
                    return;

                if (Is(Token_Class.LBrace))
                    braceDepth++;
                else if (Is(Token_Class.RBrace) && braceDepth > 0)
                    braceDepth--;

                InputPointer++;
            }
        }

        // TopDecl -> ClassDecl | FuncDecl | VarDecl | ConstDecl
        Node TopDecl()
        {
            Node topDecl = new Node("TopDecl");
            if (Is(Token_Class.Class)) topDecl.Children.Add(ClassDecl());
            else if (Is(Token_Class.Fun)) topDecl.Children.Add(FuncDecl());
            else if (Is(Token_Class.Var)) topDecl.Children.Add(VarDecl());
            else topDecl.Children.Add(ConstDecl());
            return topDecl;
        }

        // Datatype -> Int | Float | String | Bool | Char | Void | ArrayType | identifier
        Node Datatype()
        {
            Node datatype = new Node("Datatype");
            if (Is(Token_Class.ArrayType))
                datatype.Children.Add(ArrayType());
            else if (IsAny(Token_Class.IntType, Token_Class.FloatType, Token_Class.StringType,
                           Token_Class.BoolType, Token_Class.CharType, Token_Class.VoidType, Token_Class.Identifier))
                datatype.Children.Add(match(TokenStream[InputPointer].token_type));
            else
            {
                // datatype.Children.Add(match(Token_Class.Identifier));
                AddError("Expected Datatype");
                // InputPointer++;
            }

            return datatype;
        }

        // ArrayType -> Array < Datatype >
        Node ArrayType()
        {
            Node arrayType = new Node("ArrayType");
            arrayType.Children.Add(match(Token_Class.ArrayType));
            arrayType.Children.Add(match(Token_Class.LessThanOp));
            arrayType.Children.Add(Datatype());
            arrayType.Children.Add(match(Token_Class.GreaterThanOp));
            return arrayType;
        }

        // ClassDecl -> class identifier { ClassMembers }
        Node ClassDecl()
        {
            Node classDecl = new Node("ClassDecl");
            classDecl.Children.Add(match(Token_Class.Class));
            classDecl.Children.Add(match(Token_Class.Identifier));
            classDecl.Children.Add(match(Token_Class.LBrace));
            classDecl.Children.Add(ClassMembers());
            classDecl.Children.Add(match(Token_Class.RBrace));
            return classDecl;
        }

        // ClassMembers -> ClassMember ClassMembers | epsilon
        Node ClassMembers()
        {
            Node members = new Node("ClassMembers");
            while (HasToken() && !Is(Token_Class.RBrace))
            {
                if (IsAny(Token_Class.Var, Token_Class.Val, Token_Class.Fun, Token_Class.Init))
                    members.Children.Add(ClassMember());
                else
                {
                    AddError("Unexpected " +
                        TokenStream[InputPointer].token_type.ToString() +
                        " inside class body");
                    InputPointer++;
                }
            }
            return members;
        }

        // ClassMember -> VarDecl | ConstDecl | FuncDecl | ConstructorDecl
        Node ClassMember()
        {
            Node member = new Node("ClassMember");
            if (Is(Token_Class.Var)) member.Children.Add(VarDecl());
            else if (Is(Token_Class.Val)) member.Children.Add(ConstDecl());
            else if (Is(Token_Class.Fun)) member.Children.Add(FuncDecl());
            else member.Children.Add(ConstructorDecl());
            return member;
        }

        // ConstructorDecl -> init ( ParamList ) Block
        Node ConstructorDecl()
        {
            Node ctor = new Node("ConstructorDecl");
            ctor.Children.Add(match(Token_Class.Init));
            ctor.Children.Add(match(Token_Class.LParenthesis));
            ctor.Children.Add(ParamList());
            ctor.Children.Add(match(Token_Class.RParenthesis));
            ctor.Children.Add(Block());
            return ctor;
        }


        // VarDecl -> var identifier TypeSpec InitClause
        Node VarDecl()
        {
            Node varDecl = new Node("VarDecl");
            varDecl.Children.Add(match(Token_Class.Var));
            varDecl.Children.Add(match(Token_Class.Identifier));
            varDecl.Children.Add(TypeSpec());
            varDecl.Children.Add(InitClause());
            return varDecl;
        }

        // ConstDecl -> val identifier TypeSpec = Expression
        Node ConstDecl()
        {
            Node constDecl = new Node("ConstDecl");
            constDecl.Children.Add(match(Token_Class.Val));
            constDecl.Children.Add(match(Token_Class.Identifier));
            constDecl.Children.Add(TypeSpec());
            constDecl.Children.Add(match(Token_Class.AssignOp));
            constDecl.Children.Add(Expression());
            return constDecl;
        }

        // TypeSpec -> : Datatype | epsilon
        Node TypeSpec()
        {
            Node typeSpec = new Node("TypeSpec");
            if (Is(Token_Class.Colon))
            {
                typeSpec.Children.Add(match(Token_Class.Colon));
                typeSpec.Children.Add(Datatype());
            }
            return typeSpec;
        }

        // InitClause -> = Expression | epsilon
        Node InitClause()
        {
            Node init = new Node("InitClause");
            if (Is(Token_Class.AssignOp))
            {
                init.Children.Add(match(Token_Class.AssignOp));
                init.Children.Add(Expression());
            }
            return init;
        }

        // FuncDecl -> fun identifier ( ParamList ) : Datatype Block
        Node FuncDecl()
        {
            Node func = new Node("FuncDecl");
            func.Children.Add(match(Token_Class.Fun));
            func.Children.Add(match(Token_Class.Identifier));
            func.Children.Add(match(Token_Class.LParenthesis));
            func.Children.Add(ParamList());
            func.Children.Add(match(Token_Class.RParenthesis));
            func.Children.Add(match(Token_Class.Colon));
            func.Children.Add(Datatype());
            func.Children.Add(Block());
            return func;
        }

        // ParamList -> Params | epsilon
        Node ParamList()
        {
            Node list = new Node("ParamList");
            if (Is(Token_Class.Identifier))
                list.Children.Add(Params());
            return list;
        }

        // Params -> Param ParamTail      ParamTail -> , Param ParamTail | epsilon
        Node Params()
        {
            Node ps = new Node("Params");
            ps.Children.Add(Param());
            while (Is(Token_Class.Comma))
            {
                ps.Children.Add(match(Token_Class.Comma));
                ps.Children.Add(Param());
            }
            return ps;
        }

        // Param -> identifier : Datatype
        Node Param()
        {
            Node p = new Node("Param");
            p.Children.Add(match(Token_Class.Identifier));
            p.Children.Add(match(Token_Class.Colon));
            p.Children.Add(Datatype());
            return p;
        }

        // Block -> { Statements }
        Node Block()
        {
            Node block = new Node("Block");
            block.Children.Add(match(Token_Class.LBrace));
            block.Children.Add(Statements());
            block.Children.Add(match(Token_Class.RBrace));
            return block;
        }

        // Statements -> Statement Statements | epsilon
        Node Statements()
        {
            Node stmts = new Node("Statements");
            while (HasToken() && !Is(Token_Class.RBrace))
                stmts.Children.Add(Statement());
            return stmts;
        }

        // Statement -> VarDecl | ConstDecl | AssignmentStmt | IfStmt | WhileStmt | ForStmt| ReturnStmt | BreakStmt | ContinueStmt | PrintStmt | ExprStmt
        Node Statement()
        {
            Node stmt = new Node("Statement");

            if (Is(Token_Class.Var)) stmt.Children.Add(VarDecl());
            else if (Is(Token_Class.Val)) stmt.Children.Add(ConstDecl());
            else if (Is(Token_Class.If)) stmt.Children.Add(IfStmt());
            else if (Is(Token_Class.While)) stmt.Children.Add(WhileStmt());
            else if (Is(Token_Class.For)) stmt.Children.Add(ForStmt());
            else if (Is(Token_Class.Return)) stmt.Children.Add(ReturnStmt());
            else if (Is(Token_Class.Break)) stmt.Children.Add(BreakStmt());
            else if (Is(Token_Class.Continue)) stmt.Children.Add(ContinueStmt());
            else if (Is(Token_Class.Print)) stmt.Children.Add(PrintStmt());
            else if (Is(Token_Class.Identifier) && LooksLikeAssignment()) stmt.Children.Add(AssignmentStmt());
            else if (StartsExpression()) stmt.Children.Add(ExprStmt());
            else
            {
                AddError("Unexpected " + TokenStream[InputPointer].token_type.ToString() + " at start of statement");
                InputPointer++;
            }
            return stmt;
        }

        // AssignmentStmt -> LValue = Expression
        Node AssignmentStmt()
        {
            Node assign = new Node("AssignmentStmt");
            assign.Children.Add(LValue());
            assign.Children.Add(match(Token_Class.AssignOp));
            assign.Children.Add(Expression());
            return assign;
        }

        // LValue -> identifier LValueTail
        // LValueTail -> . identifier LValueTail | [ Expression ] LValueTail | epsilon
        Node LValue()
        {
            Node lv = new Node("LValue");
            lv.Children.Add(match(Token_Class.Identifier));
            while (IsAny(Token_Class.Dot, Token_Class.LBracket))
            {
                if (Is(Token_Class.Dot))
                {
                    lv.Children.Add(match(Token_Class.Dot));
                    lv.Children.Add(match(Token_Class.Identifier));
                }
                else
                {
                    lv.Children.Add(match(Token_Class.LBracket));
                    lv.Children.Add(Expression());
                    lv.Children.Add(match(Token_Class.RBracket));
                }
            }
            return lv;
        }

        // IfStmt -> if Expression Block ElseClause
        Node IfStmt()
        {
            Node ifStmt = new Node("IfStmt");
            ifStmt.Children.Add(match(Token_Class.If));
            ifStmt.Children.Add(Expression());
            ifStmt.Children.Add(Block());
            ifStmt.Children.Add(ElseClause());
            return ifStmt;
        }

        // ElseClause -> else Block | else IfStmt | epsilon
        Node ElseClause()
        {
            Node els = new Node("ElseClause");
            if (Is(Token_Class.Else))
            {
                els.Children.Add(match(Token_Class.Else));
                if (Is(Token_Class.If))
                    els.Children.Add(IfStmt());
                else
                    els.Children.Add(Block());
            }
            return els;
        }

        // WhileStmt -> while Expression Block
        Node WhileStmt()
        {
            Node w = new Node("WhileStmt");
            w.Children.Add(match(Token_Class.While));
            w.Children.Add(Expression());
            w.Children.Add(Block());
            return w;
        }

        // ForStmt -> for identifier in ForIterable Block
        Node ForStmt()
        {
            Node f = new Node("ForStmt");
            f.Children.Add(match(Token_Class.For));
            f.Children.Add(match(Token_Class.Identifier));
            f.Children.Add(match(Token_Class.In));
            f.Children.Add(ForIterable());
            f.Children.Add(Block());
            return f;
        }

        // ForIterable -> Expression .. Expression | Expression
        Node ForIterable()
        {
            Node it = new Node("ForIterable");
            it.Children.Add(Expression());
            if (Is(Token_Class.RangeOp))
            {
                it.Children.Add(match(Token_Class.RangeOp));
                it.Children.Add(Expression());
            }
            return it;
        }

        // ReturnStmt -> return ReturnExpr      ReturnExpr -> Expression | epsilon 
        Node ReturnStmt()
        {
            Node r = new Node("ReturnStmt");
            r.Children.Add(match(Token_Class.Return));
            Node re = new Node("ReturnExpr");
            if (StartsExpression())
                re.Children.Add(Expression());
            r.Children.Add(re);
            return r;
        }

        // BreakStmt -> break
        Node BreakStmt()
        {
            Node b = new Node("BreakStmt");
            b.Children.Add(match(Token_Class.Break));
            return b;
        }

        // ContinueStmt -> continue
        Node ContinueStmt()
        {
            Node c = new Node("ContinueStmt");
            c.Children.Add(match(Token_Class.Continue));
            return c;
        }

        // PrintStmt -> print ( Expression )
        Node PrintStmt()
        {
            Node p = new Node("PrintStmt");
            p.Children.Add(match(Token_Class.Print));
            p.Children.Add(match(Token_Class.LParenthesis));
            p.Children.Add(Expression());
            p.Children.Add(match(Token_Class.RParenthesis));
            return p;
        }

        // ExprStmt -> Expression
        Node ExprStmt()
        {
            Node e = new Node("ExprStmt");
            e.Children.Add(Expression());
            return e;
        }

        // Expression -> RelExpr
        Node Expression()
        {
            Node expr = new Node("Expression");
            expr.Children.Add(RelExpr());
            return expr;
        }

        // RelExpr -> AddExpr RelTail          RelTail -> RelOp AddExpr RelTail | epsilon
        Node RelExpr()
        {
            Node rel = new Node("RelExpr");
            rel.Children.Add(AddExpr());
            while (IsAny(Token_Class.EqualOp, Token_Class.NotEqualOp, Token_Class.GreaterThanOp,
                         Token_Class.LessThanOp, Token_Class.GreaterEqualOp, Token_Class.LessEqualOp))
            {
                Node op = new Node("RelOp");
                op.Children.Add(match(TokenStream[InputPointer].token_type));
                rel.Children.Add(op);
                rel.Children.Add(AddExpr());
            }
            return rel;
        }

        // AddExpr -> MultExpr AddTail         AddTail -> AddOp MultExpr AddTail | epsilon
        Node AddExpr()
        {
            Node add = new Node("AddExpr");
            add.Children.Add(MultExpr());
            while (IsAny(Token_Class.PlusOp, Token_Class.MinusOp))
            {
                Node op = new Node("AddOp");
                op.Children.Add(match(TokenStream[InputPointer].token_type));
                add.Children.Add(op);
                add.Children.Add(MultExpr());
            }
            return add;
        }

        // MultExpr -> Factor MultTail         MultTail -> MultOp Factor MultTail | epsilon
        Node MultExpr()
        {
            Node mul = new Node("MultExpr");
            mul.Children.Add(Factor());
            while (IsAny(Token_Class.MultiplyOp, Token_Class.DivideOp, Token_Class.ModOp))
            {
                Node op = new Node("MultOp");
                op.Children.Add(match(TokenStream[InputPointer].token_type));
                mul.Children.Add(op);
                mul.Children.Add(Factor());
            }
            return mul;
        }

        // Factor -> Primary | new identifier ( ArgList ) | input ( ) | [ ArgList ]
        Node Factor()
        {
            Node factor = new Node("Factor");
            if (Is(Token_Class.New))
            {
                factor.Children.Add(match(Token_Class.New));
                factor.Children.Add(match(Token_Class.Identifier));
                factor.Children.Add(match(Token_Class.LParenthesis));
                factor.Children.Add(ArgList());
                factor.Children.Add(match(Token_Class.RParenthesis));
            }
            else if (Is(Token_Class.Input))
            {
                factor.Children.Add(match(Token_Class.Input));
                factor.Children.Add(match(Token_Class.LParenthesis));
                factor.Children.Add(match(Token_Class.RParenthesis));
            }
            else if (Is(Token_Class.LBracket))
            {
                factor.Children.Add(match(Token_Class.LBracket));
                factor.Children.Add(ArgList());
                factor.Children.Add(match(Token_Class.RBracket));
            }
            else
                factor.Children.Add(Primary());
            return factor;
        }

        // Primary -> Atom PostfixList
        Node Primary()
        {
            Node primary = new Node("Primary");
            primary.Children.Add(Atom());
            primary.Children.Add(PostfixList());
            return primary;
        }

        // PostfixList -> Postfix PostfixList | epsilon
        // Postfix -> . identifier | ( ArgList ) | [ Expression ] fun1(fun2())
        Node PostfixList()
        {
            Node list = new Node("PostfixList");
            while (IsAny(Token_Class.Dot, Token_Class.LParenthesis, Token_Class.LBracket))
            {
                Node postfix = new Node("Postfix");
                if (Is(Token_Class.Dot))
                {
                    postfix.Children.Add(match(Token_Class.Dot));
                    postfix.Children.Add(match(Token_Class.Identifier));
                }
                else if (Is(Token_Class.LParenthesis))
                {
                    postfix.Children.Add(match(Token_Class.LParenthesis));
                    postfix.Children.Add(ArgList());
                    postfix.Children.Add(match(Token_Class.RParenthesis));
                }
                else
                {
                    postfix.Children.Add(match(Token_Class.LBracket));
                    postfix.Children.Add(Expression());
                    postfix.Children.Add(match(Token_Class.RBracket));
                }
                list.Children.Add(postfix);
            }
            return list;
        }

        // Atom -> identifier | integer_constant | float_constant | string_constant
        //       | char_constant | true | false | null | ( Expression )
        Node Atom()
        {
            Node atom = new Node("Atom");
            if (IsAny(Token_Class.Identifier, Token_Class.IntConstant, Token_Class.FloatConstant,
                      Token_Class.StringConstant, Token_Class.CharConstant,
                      Token_Class.True, Token_Class.False, Token_Class.Null))
            {
                atom.Children.Add(match(TokenStream[InputPointer].token_type));
            }
            else if (Is(Token_Class.LParenthesis))
            {
                atom.Children.Add(match(Token_Class.LParenthesis));
                atom.Children.Add(Expression());
                atom.Children.Add(match(Token_Class.RParenthesis));
            }
            else
            {
                atom.Children.Add(match(Token_Class.Identifier));
                // AddError("Expected Data and " + TokenStream[InputPointer].token_type.ToString() + " found");
                // InputPointer++;

            }
            return atom;
        }

        // ArgList -> Args | epsilon
        // Args -> Expression ArgTail          ArgTail -> , Expression ArgTail | epsilon
        Node ArgList()
        {
            Node args = new Node("ArgList");
            if (StartsExpression())
            {
                args.Children.Add(Expression());
                while (Is(Token_Class.Comma))
                {
                    args.Children.Add(match(Token_Class.Comma));
                    args.Children.Add(Expression());
                }
            }
            return args;
        }
        int CurrentLine()
        {
            if (TokenStream == null || TokenStream.Count == 0) return 0;
            int idx = InputPointer < TokenStream.Count ? InputPointer : TokenStream.Count - 1;
            return TokenStream[idx].line;
        }

        void AddError(string message)
        {
            Errors.Error_List.Add("Parsing Error (Line " + CurrentLine() + "): " + message + "\r\n");
        }


        //  helper functions


        bool HasToken()
        {
            return InputPointer < TokenStream.Count;
        }

        bool Is(Token_Class t)
        {
            return InputPointer < TokenStream.Count && TokenStream[InputPointer].token_type == t;
        }

        bool IsAny(params Token_Class[] set)
        {
            if (InputPointer >= TokenStream.Count) return false;
            return set.Contains(TokenStream[InputPointer].token_type);
        }

        bool StartsExpression()
        {
            return IsAny(Token_Class.Identifier, Token_Class.IntConstant, Token_Class.FloatConstant,
                         Token_Class.StringConstant, Token_Class.CharConstant,
                         Token_Class.True, Token_Class.False, Token_Class.Null,
                         Token_Class.LParenthesis, Token_Class.New, Token_Class.Input,
                         Token_Class.LBracket);
        }
        bool LooksLikeAssignment()
        {
            int i = InputPointer + 1;
            while (i < TokenStream.Count)
            {
                Token_Class t = TokenStream[i].token_type;
                if (t == Token_Class.Dot)   
                {   // idf.p + 55   
                    // id [5]  + 55
                    i += 2; // '.' and the identifier after it
                }
                else if (t == Token_Class.LBracket)
                {
                    int depth = 0;
                    while (i < TokenStream.Count)
                    {
                        if (TokenStream[i].token_type == Token_Class.LBracket) depth++;
                        else if (TokenStream[i].token_type == Token_Class.RBracket)
                        {
                            depth--;
                            if (depth == 0) { i++; break; }
                        }
                        i++;
                    }
                }
                else break;
            }
            return i < TokenStream.Count && TokenStream[i].token_type == Token_Class.AssignOp;
        }
        //////////////////////////////////////////////////////

        public Node match(Token_Class ExpectedToken)
        {
            // 
            if (InputPointer < TokenStream.Count)
            {
                if (ExpectedToken == TokenStream[InputPointer].token_type)
                {
                    Token tok = TokenStream[InputPointer];
                    InputPointer++;
                    Node newNode = new Node(ExpectedToken.ToString(), tok.lex, tok.line);

                    return newNode;

                }

                else
                {
                    AddError("Expected " + ExpectedToken.ToString() + " and " + TokenStream[InputPointer].token_type.ToString() + " found");
                    InputPointer++;
                    return null;
                }
            }
            else
            {
                AddError("Expected " + ExpectedToken.ToString() + " but reached end of input");
                InputPointer++;
                return null;
            }
        }

        public static TreeNode PrintParseTree(Node root)
        {
            TreeNode tree = new TreeNode("Parse Tree");
            TreeNode treeRoot = PrintTree(root);
            if (treeRoot != null)
                tree.Nodes.Add(treeRoot);
            return tree;
        }
        static TreeNode PrintTree(Node root)
        {
            if (root == null || root.Name == null)
                return null;
            TreeNode tree = new TreeNode(root.Name);
            if (root.Children.Count == 0)
                return tree;
            foreach (Node child in root.Children)
            {
                if (child == null)
                    continue;
                tree.Nodes.Add(PrintTree(child));
            }
            return tree;
        }
    }
}