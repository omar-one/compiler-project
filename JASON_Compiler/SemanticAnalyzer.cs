using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rynix_Compiler
{
public class Symbol
{
    public string Name;
    public string Type;
    public string Kind;  // "Class", "Function", "Method", "Constructor", "Field", "Variable", "Constant", "Parameter"
    public string Scope; // "Global", "FuncName", "ClassName.MethodName"

    public bool IsConst;
    public List<string> ParamTypes = new List<string>();

    public Symbol(string name, string type, string kind, string scope, bool isConst = false,
                  List<string> paramTypes = null)
    {
        Name = name;
        Type = type;
        Kind = kind;
        Scope = scope;
        IsConst = isConst;
        if (paramTypes != null)
            ParamTypes = paramTypes;
    }
}

public class SymbolTable
{
    public List<Symbol> Symbols = new List<Symbol>();

    public Symbol LookupInScope(string name, string scope)
    {
        foreach (Symbol s in Symbols)
        {
            if (s.Name == name && s.Scope == scope)
                return s;
        }
        return null;
    }

    public bool ExistsInScope(string name, string scope)
    {
        return LoopupInScope(name, scope) != null;
    }

    public void Add(Symbol symbol)
    {
        Symbols.Add(symbol);
    }

    public Symbol Lookup(string name, IEnumerable<string> scopeStack)
    {
        Symbol res;
        foreach (string scope in scopeStack)
        {
            res = LookupInScope(name, scope);
            if (res != null)
                return res;
        }
        return null;
    }

    public Symbol LookupMember(string className, string memberName)
    {
        return Loopup(memberName, className);
    }

    public Symbol LookupConstructor(string className)
    {
        return LoopupMember("init", className);
    }

    public bool ClassExists(string className)
    {
        return ExistsInScope(className, "Global");
    }
}

public class SemanticAnalyzer
{
    public SymbolTable symbolTable = new SymbolTable();

    private Stack<string> scopeStack = new Stack<string>();
    private int blockCounter = 0;
    private string currentClass = null;
    private string currentReturnType = null;
    private int loopDepth = 0;

    public string CurrentScope => scopeStack.Count > 0? scopeStack.Peek() : "Global";

    public void StartSemanticAnalysis(Node root)
    {
        // TODO: Reset symbolTable and context state, push "Global" scope,
        // run Pass 1 (CollectTopLevelDeclarations) then Pass 2 (AnalyzeTopDecls).
        symbolTable.Symbols.Clear();
        scopeStack.Clear();
        scopeStack.Push("Global");
        blockCounter = 0;
        currentClass = null;
        currentReturnType = null;
        loopDepth = 0;

        if (root == null)
        {
            AddError(0, "You can't run semantic analysis on null");
            return;
        }
        CollectTopLevelDeclarations(root);
        AnalyzeTopDecls(root);
    }

    // ============================================================
    // PASS 1: Collect top-level classes, functions, and class members
    // (Enables forward references between classes, functions, and methods)
    // ============================================================

    private void CollectTopLevelDeclarations(Node topDeclsNode)
    {
        // TODO (Rules 1 & 7):
        // 1. Register all ClassDecl names in Global scope (flag duplicate classes).
        // 2. Register each class's members via CollectClassMembers.
        // 3. Register all top-level FuncDecl signatures via CollectFunctionSignature.
    }

    private void CollectClassMembers(Node classDeclNode, string className)
    {
        // TODO (Rules 1 & 7):
        // Walk ClassMembers -> ClassMember (VarDecl, ConstDecl, FuncDecl, ConstructorDecl)
        // and register fields, methods, and init constructor under scope = className.
    }

    private void CollectFunctionSignature(Node funcDeclNode, string scope, string kind)
    {
        // TODO (Rules 1 & 7):
        // Extract function name, parameter types (ExtractParamTypes), and return type (ExtractDatatype).
        // Validate parameter/return types exist (IsValidType) and check for duplicate declarations.
    }

    // ============================================================
    // PASS 2: Declarations
    // ============================================================

    private void AnalyzeTopDecls(Node topDeclsNode)
    {
        // TODO: Dispatch each TopDecl child to:
        // AnalyzeClassDecl, AnalyzeFuncDecl, AnalyzeVarDecl, or AnalyzeConstDecl.
    }

    private void AnalyzeClassDecl(Node classDeclNode)
    {
        // TODO (Rule 9):
        // Set currentClass, push class scope, analyze each ClassMember
        // (fields initializers, constructors, methods), then pop scope and reset currentClass.
    }

    private void AnalyzeConstructorDecl(Node ctorNode)
    {
        // TODO (Rules 1, 7, 9):
        // Push constructor scope (e.g. "<ClassName>.init"), register parameters (flag duplicates),
        // set currentReturnType = "Void", analyze Block, then pop scope.
    }

    private void AnalyzeFuncDecl(Node funcDeclNode)
    {
        // TODO (Rules 1, 7, 9):
        // Push function/method scope, register parameters (flag duplicates, validate types),
        // set currentReturnType, analyze Block, then pop scope.
    }

    private void AnalyzeVarDecl(Node varDeclNode, bool isClassField = false)
    {
        // TODO (Rules 1, 3, 4, 9):
        // Grammar: var identifier TypeSpec InitClause
        // - Check for duplicate declaration in CurrentScope (unless already collected as a class field).
        // - Extract explicit type (if TypeSpec has Datatype) and/or infer type from InitClause expression.
        // - Validate explicit type exists; if both type and initializer exist, check AreTypesCompatible.
        // - Add Symbol to symbolTable.
    }

    private void AnalyzeConstDecl(Node constDeclNode, bool isClassField = false)
    {
        // TODO (Rules 1, 3, 4, 9):
        // Grammar: val identifier TypeSpec = Expression
        // - Same as AnalyzeVarDecl, but initializer is required and IsConst = true.
    }

    // ============================================================
    // PASS 2: Statements
    // ============================================================

    private void AnalyzeBlock(Node blockNode, bool createNewScope = true)
    {
        // TODO (Rule 9):
        // Optionally push a new block scope, call AnalyzeStatements, then pop scope.
    }

    private void AnalyzeStatements(Node statementsNode)
    {
        // TODO: Loop over Statement children and call AnalyzeStatement.
    }

    private void AnalyzeStatement(Node stmtNode)
    {
        // TODO: Dispatch based on child node Name:
        // VarDecl, ConstDecl, AssignmentStmt, IfStmt, WhileStmt, ForStmt,
        // ReturnStmt, BreakStmt, ContinueStmt, PrintStmt, ExprStmt.
    }

    private void AnalyzeAssignmentStmt(Node assignNode)
    {
        // TODO (Rules 2, 3, 4, 5):
        // Grammar: LValue = Expression
        // - Resolve LValue type & mutability (EvalLValue).
        // - Reject assignment to a 'val' constant.
        // - Evaluate RHS Expression type and check AreTypesCompatible(lhsType, rhsType).
    }

    private void AnalyzeIfStmt(Node ifNode)
    {
        // TODO (Rules 6, 9):
        // Grammar: if Expression Block ElseClause
        // - Evaluate condition Expression; report error if not "Bool".
        // - Analyze then-Block and ElseClause (else Block | else IfStmt).
    }

    private void AnalyzeWhileStmt(Node whileNode)
    {
        // TODO (Rules 6, 9):
        // Grammar: while Expression Block
        // - Evaluate condition Expression; report error if not "Bool".
        // - Increment loopDepth, analyze Block, decrement loopDepth.
    }

    private void AnalyzeForStmt(Node forNode)
    {
        // TODO (Rules 1, 4, 6, 9):
        // Grammar: for identifier in ForIterable Block
        // - Check ForIterable:
        //   * Range (Expression .. Expression): both bounds must be "Int"; loop var type is "Int".
        //   * Collection (Expression): must be "Array<T>"; loop var type is "T".
        // - Push a loop scope, declare loop variable, increment loopDepth, analyze Block,
        //   decrement loopDepth, pop loop scope.
    }

    private void AnalyzeReturnStmt(Node returnNode)
    {
        // TODO (Rule 7):
        // Grammar: return ReturnExpr
        // - Ensure return is inside a function/method/constructor.
        // - If ReturnExpr has no Expression: currentReturnType must be "Void".
        // - If ReturnExpr has an Expression: evaluate type and check AreTypesCompatible(currentReturnType, exprType).
    }

    private void AnalyzeBreakOrContinue(Node stmtNode)
    {
        // TODO: Report semantic error if loopDepth == 0.
    }

    private void AnalyzePrintStmt(Node printNode)
    {
        // TODO (Rule 5):
        // Grammar: print ( Expression )
        // - Evaluate Expression (ensuring all referenced identifiers are declared)
        //   and reject printing a "Void" expression.
    }

    private void AnalyzeExprStmt(Node exprStmtNode)
    {
        // TODO: Call EvalExpression on the child Expression.
    }

    // ============================================================
    // PASS 2: Expressions (Synthesized Type Evaluation)
    // Return resolved type string (e.g., "Int", "Bool", "BankAccount", "Array<Int>", or "Error")
    // ============================================================

    private string EvalLValue(Node lValueNode, out bool isConstTarget)
    {
        // TODO (Rules 2, 3, 4, 9):
        // Grammar: identifier ( . identifier | [ Expression ] )*
        // - Look up base identifier in scopeStack (flag if undeclared; set isConstTarget if val).
        // - For each '.field', resolve member on current class type (and clear isConstTarget unless field is val).
        // - For each '[expr]', verify current type is Array<T> and index expr is "Int", yielding T.
        isConstTarget = false;
        return "Error";
    }

    private string EvalExpression(Node exprNode)
    {
        // TODO: Grammar: Expression -> RelExpr
        return "Error";
    }

    private string EvalRelExpr(Node relNode)
    {
        // TODO (Rules 4, 6):
        // Grammar: AddExpr ( RelOp AddExpr )*
        // - If no RelOp, return AddExpr's type.
        // - For <, >, <=, >=: both sides must be numeric ("Int" or "Float") -> returns "Bool".
        // - For ==, !=: both sides must be type-compatible (or compared with "Null") -> returns "Bool".
        return "Error";
    }

    private string EvalAddExpr(Node addNode)
    {
        // TODO (Rule 4):
        // Grammar: MultExpr ( AddOp MultExpr )*
        // - '+' supports numeric (Int/Float) and optionally String concatenation.
        // - '-' supports numeric (Int/Float).
        // - Int op Float widens to "Float".
        return "Error";
    }

    private string EvalMultExpr(Node multNode)
    {
        // TODO (Rule 4):
        // Grammar: Factor ( MultOp Factor )*
        // - '*', '/' support numeric (Int/Float).
        // - '%' supports "Int".
        return "Error";
    }

    private string EvalFactor(Node factorNode)
    {
        // TODO (Rules 2, 4, 5, 8):
        // Grammar: Primary | new identifier ( ArgList ) | input ( ) | [ ArgList ]
        // - new ClassName(args): verify class exists, check constructor args, return ClassName.
        // - input(): return "String" (or special input type if supporting numeric input).
        // - [ArgList]: evaluate all elements, verify uniform element type T, return "Array<T>".
        // - Primary: delegate to EvalPrimary.
        return "Error";
    }

    private string EvalPrimary(Node primaryNode)
    {
        // TODO (Rules 2, 4, 8, 9):
        // Grammar: Primary -> Atom PostfixList
        // Postfix -> . identifier | ( ArgList ) | [ Expression ]
        // - Handle direct function call: Identifier followed by ( ArgList ).
        // - Handle method call: obj.method( ArgList ).
        // - Handle field access: obj.field.
        // - Handle array indexing: arr[expr].
        return "Error";
    }

    private string EvalAtom(Node atomNode)
    {
        // TODO (Rules 2, 4, 9):
        // Grammar: identifier | IntConstant | FloatConstant | StringConstant
        //        | CharConstant | true | false | null | ( Expression )
        return "Error";
    }

    // ============================================================
    // Helpers
    // ============================================================

    private void PushScope(string scopeName)
    {
        scopeStack.Push(scopeName);
    }

    private void PopScope()
    {
        if (scopeStack.Count > 1)
        {
            scopeStack.Pop();
        }
    }

    private string ExtractDatatype(Node datatypeNode)
    {
        switch (datatypeNode.Name)
        {
        case "ArrayType":
            return "Array<" + ExtractDatatype(dayatypeNode.Children[0]) + ">";
        case "identifier":
            Symbol datatypeSymbol = symbolTable.Lookup(datatypeNode.Lexeme, scopeStack);
            if (datatypeSymbol == null || datatypeSymbol.Kind != "Class")
            {
                AddError(GetNodeLine(datatypeNode), "Undefined type " + datatypeNode.Lexeme);
                return "Error";
            }
            return datatypeSymbol.Name;
        case "Int":
        case "Float":
        case "String":
        case "Bool":
        case "Chat":
        case "Void":
            return datatypeNode.Name;
        }
        return "Error";
    }

    private List<string> ExtractParamTypes(Node paramListNode)
    {
        List<string> paramTypes = new List<string>();
        if (paramListNode.Children.Count == 0)
            return paramTypes;

        Node params = paramListNode.Children[0];
        Node argm = params.Children[0];
        Node paramTail = params.Children[1];

        paramTypes.Push(ExtractDataType(param.Children[2]));
        while (paramTail.Children.Count != 0)
        {
            param = paramTail.Children[1];
            paramTail = paramTail.Children[2];
            paramTypes.Push(ExtractDataType(param.Children[2]));
        }

        return paramTypes;
    }

    private List<string> ExtractArgTypes(Node argListNode)
    {
        List<string> argTypes = new List<string>();
        if (argListNode.Children.Count == 0)
            return argTypes;

        Node args = argListNode.Children[0];
        Node expression = args.Children[0];
        Node argTail = args.Children[1];

        argTypes.Push(ExtractDataType(EvalExpression(expression.Children[2])));
        while (argTail.Children.Count != 0)
        {
            expression = argTail.Children[1];
            argTail = argTail.Children[2];
            argTypes.Push(ExtractDataType(EvalExpression(expression.Children[2])));
        }

        return argTypes;
    }

    private bool IsValidType(string typeName)
    {
        if (Regex.IsMatch(typeName, @"^Array<.*>$"))
        {
            return isValidType(typeName[6.. ^ 1]);
        }
        if (symbolTable.ClassExists(typeName))
        {
            return true;
        }
        return ["Int", "Float", "String", "Bool", "Char", "Void"].Contains(typeName);
    }

    private bool AreTypesCompatible(string targetType, string sourceType)
    {
        if (targetType == sourceType)
            return true;

        if (sourceType == "Int" && targetType == "Float")
            return true;

        if (sourceType == "Null")
        {
            return targetType == "String" || Regex.IsMatch(targetType, @"^Array<.*>$") ||
                   symbolTable.ClassExists(typeName);
        }

        return false;
    }

    private void CheckCallArguments(string calleeName, List<string> expectedParamTypes, Node argListNode, int line)
    {
        List<string> argTypes = ExtractParamTypes(argListNode);
        if (argTypes.Count != expectedParamTypes)
        {
            AddError(line, "Argument count for " + calleeName + " doesn't match the expected parameter count.");
        }

        for (int i = 0; i < expectedParamTypes.Count; i++)
        {
            if (!AreTypesCompatible(expectedParamTypes[i], argTypes[i]))
            {
                AddError(line, "Argument number " + (i + 1) + " for " + calleeName + " with type " + argTypes[i] +
                                   " doesn't match the expected type of " + expectedParamTypes[i] + ".");
            }
        }
    }

    private int GetNodeLine(Node node)
    {
        if (node.Line > 0)
            return node.Line;

        if (node.Children.Count == 0)
            return 0;

        return GetNodeLine(node.Children[0]);
    }

    private void AddError(int line, string message)
    {
        Errors.Error_List.Push("Line " + line + ": " + message);
    }
}
}
