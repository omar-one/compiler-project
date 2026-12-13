using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rynix_Compiler
{
public class Symbol
{
    // Fields displayed in Form1's Symbol Table grid
    public string Name;
    public string Type; // e.g., "Int", "Float", "Array<Int>", "BankAccount", "Void"
    public string
        Kind; // e.g., "Class", "Function", "Method", "Constructor", "Field", "Variable", "Constant", "Parameter"
    public string Scope; // e.g., "Global", "BankAccount", "BankAccount.deposit", "main"

    // Extra semantic metadata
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

    public bool ExistsInScope(string name, string scope)
    {
        // TODO (Rule 1): Check if a symbol with this name already exists in the exact given scope.
        return false;
    }

    public void Add(Symbol symbol)
    {
        // TODO: Add symbol to Symbols list.
    }

    public Symbol Lookup(string name, IEnumerable<string> scopeStack)
    {
        // TODO (Rules 2 & 9): Search from innermost scope outward (top of scopeStack -> Global).
        return null;
    }

    public Symbol LookupMember(string className, string memberName)
    {
        // TODO (Rules 2 & 9): Look up a field or method declared inside className's scope.
        return null;
    }

    public Symbol LookupConstructor(string className)
    {
        // TODO (Rules 2 & 8): Look up the "init" constructor symbol declared inside className's scope.
        return null;
    }

    public bool ClassExists(string className)
    {
        // TODO (Rules 2 & 7): Check if a class with this name is declared in Global scope.
        return false;
    }
}

public class SemanticAnalyzer
{
    public SymbolTable symbolTable = new SymbolTable();

    // Scope & context tracking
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
        // TODO: Push scopeName onto scopeStack.
    }

    private void PopScope()
    {
        // TODO: Pop top scope from scopeStack (keep "Global").
    }

    private string ExtractDatatype(Node datatypeNode)
    {
        // TODO: Convert a Datatype or ArrayType node into its string representation
        // (e.g. "Int", "Float", "Void", "BankAccount", "Array<Array<Int>>").
        return "Error";
    }

    private List<string> ExtractParamTypes(Node paramListNode)
    {
        // TODO: Extract ordered list of parameter type strings from ParamList -> Params -> Param*.
        return new List<string>();
    }

    private bool IsValidType(string typeName)
    {
        // TODO (Rules 2 & 7): Check built-in types (Int, Float, String, Bool, Char, Void),
        // recursive Array<T>, or declared class names via symbolTable.ClassExists.
        return false;
    }

    private bool AreTypesCompatible(string targetType, string sourceType)
    {
        // TODO (Rule 3): Check exact match, Error suppression, Int -> Float widening (if allowed),
        // and Null compatibility for reference types (classes, String, Array<T>).
        return false;
    }

    private void CheckCallArguments(string calleeName, List<string> expectedParamTypes, Node argListNode, int line)
    {
        // TODO (Rule 8): Evaluate each Expression in ArgList and verify
        // argument count and pairwise type compatibility against expectedParamTypes.
    }

    private int GetNodeLine(Node node)
    {
        // TODO: Return node.Line if > 0, otherwise walk down to first terminal child with Line > 0.
        return 0;
    }

    private void AddError(int line, string message)
    {
        // TODO: Append formatted semantic error to Errors.Error_List.
    }
}
}
