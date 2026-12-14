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

            if (blockNode == null || blockNode.Children.Count < 2)
                return;

            if (createNewScope)
                PushScope(CurrentScope + "#block" + (++blockCounter));

            AnalyzeStatements(blockNode.Children[1]);

            if (createNewScope)
                PopScope();
        }

    private void AnalyzeStatements(Node statementsNode)
    {
            if (statementsNode == null)
                return;

            foreach (Node statement in statementsNode.Children)
                AnalyzeStatement(statement);
        }

    private void AnalyzeStatement(Node stmtNode)
    {
            // TODO: Dispatch based on child node Name:
            // VarDecl, ConstDecl, AssignmentStmt, IfStmt, WhileStmt, ForStmt,
            // ReturnStmt, BreakStmt, ContinueStmt, PrintStmt, ExprStmt.
            if (stmtNode == null)
                return;

            foreach (Node child in stmtNode.Children)
            {
                if (child == null) continue;

                switch (child.Name)
                {
                    case "VarDecl":
                        AnalyzeVarDecl(child);
                        break;
                    case "ConstDecl":
                        AnalyzeConstDecl(child);
                        break;
                    case "AssignmentStmt":
                        AnalyzeAssignmentStmt(child);
                        break;
                    case "IfStmt":
                        AnalyzeIfStmt(child);
                        break;
                    case "WhileStmt":
                        AnalyzeWhileStmt(child);
                        break;
                    case "ForStmt":
                        AnalyzeForStmt(child);
                        break;
                    case "ReturnStmt":
                        AnalyzeReturnStmt(child);
                        break;
                    case "BreakStmt":
                    case "ContinueStmt":
                        AnalyzeBreakOrContinue(child);
                        break;
                    case "PrintStmt":
                        AnalyzePrintStmt(child);
                        break;
                    case "ExprStmt":
                        AnalyzeExprStmt(child);
                        break;
                }
            }
    }

    private void AnalyzeAssignmentStmt(Node assignNode)
    {
            // TODO (Rules 2, 3, 4, 5):
            // Grammar: LValue = Expression
            // - Resolve LValue type & mutability (EvalLValue).
            // - Reject assignment to a 'val' constant.
            // - Evaluate RHS Expression type and check AreTypesCompatible(lhsType, rhsType).
            if (assignNode == null || assignNode.Children.Count < 3)
                return;

            bool isConstTarget;
            string targetType = EvalLValue(assignNode.Children[0], out isConstTarget);
            string valueType = EvalExpression(assignNode.Children[2]);

            if (isConstTarget)
                AddError(GetNodeLine(assignNode.Children[0]), "Cannot assign to a val constant.");

            if (targetType != "Error" && valueType != "Error" &&
                !AreTypesCompatible(targetType, valueType))
            {
                AddError(GetNodeLine(assignNode), "Cannot assign a value of type '" +
                    valueType + "' to a target of type '" + targetType + "'.");
            }
        }

    private void AnalyzeIfStmt(Node ifNode)
    {
            // TODO (Rules 6, 9):
            // Grammar: if Expression Block ElseClause
            // - Evaluate condition Expression; report error if not "Bool".
            // - Analyze then-Block and ElseClause (else Block | else IfStmt).
            if (ifNode == null || ifNode.Children.Count < 4)
                return;

            string conditionType = EvalExpression(ifNode.Children[1]);
            if (conditionType != "Bool" && conditionType != "Error")
                AddError(GetNodeLine(ifNode.Children[1]),
                    "The condition of an if statement must have type Bool, not '" + conditionType + "'.");

            AnalyzeBlock(ifNode.Children[2]);

            Node elseClause = ifNode.Children[3];
            if (elseClause != null)
            {
                foreach (Node child in elseClause.Children)
                {
                    if (child == null) continue;
                    if (child.Name == "Block")
                        AnalyzeBlock(child);
                    else if (child.Name == "IfStmt")
                        AnalyzeIfStmt(child);
                }
            }
        }

    private void AnalyzeWhileStmt(Node whileNode)
    {
            // TODO (Rules 6, 9):
            // Grammar: while Expression Block
            // - Evaluate condition Expression; report error if not "Bool".
            // - Increment loopDepth, analyze Block, decrement loopDepth.
            if (whileNode == null || whileNode.Children.Count < 3)
                return;

            string conditionType = EvalExpression(whileNode.Children[1]);
            if (conditionType != "Bool" && conditionType != "Error")
                AddError(GetNodeLine(whileNode.Children[1]),
                    "The condition of a while statement must have type Bool, not '" + conditionType + "'.");

            loopDepth++;
            try
            {
                AnalyzeBlock(whileNode.Children[2]);
            }
            finally
            {
                loopDepth--;
            }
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
            if (forNode == null || forNode.Children.Count < 5)
                return;

            Node identifier = forNode.Children[1];
            Node iterable = forNode.Children[3];
            Node body = forNode.Children[4];
            string variableType = "Error";

            if (iterable != null && iterable.Children.Count >= 3 &&
                iterable.Children[1] != null && iterable.Children[1].Name == "RangeOp")
            {
                string startType = EvalExpression(iterable.Children[0]);
                string endType = EvalExpression(iterable.Children[2]);

                if (startType != "Int" && startType != "Error")
                    AddError(GetNodeLine(iterable.Children[0]),
                        "The start of a for-range must have type Int, not '" + startType + "'.");
                if (endType != "Int" && endType != "Error")
                    AddError(GetNodeLine(iterable.Children[2]),
                        "The end of a for-range must have type Int, not '" + endType + "'.");

                if (startType == "Int" && endType == "Int")
                    variableType = "Int";
            }
            else if (iterable != null && iterable.Children.Count > 0)
            {
                string collectionType = EvalExpression(iterable.Children[0]);
                if (collectionType != null && collectionType.StartsWith("Array<") &&
                    collectionType.EndsWith(">"))
                {
                    variableType = collectionType.Substring(6, collectionType.Length - 7);
                }
                else if (collectionType != "Error")
                {
                    AddError(GetNodeLine(iterable),
                        "A for-loop iterable must be an Array<T> or an Int range, not '" +
                        collectionType + "'.");
                }
            }

            string loopScope = CurrentScope + "#for" + (++blockCounter);
            PushScope(loopScope);

            string variableName = identifier == null ? null : identifier.Lexeme;
            if (!string.IsNullOrEmpty(variableName))
            {
                if (symbolTable.ExistsInScope(variableName, CurrentScope))
                    AddError(GetNodeLine(identifier), "Duplicate loop variable declaration '" +
                        variableName + "' in this scope.");
                else
                    // Keep the name in scope even after an iterable type error, preventing
                    // a misleading second "undeclared identifier" error inside the loop.
                    symbolTable.Add(new Symbol(variableName, variableType, "Variable", CurrentScope, false));
            }

            loopDepth++;
            try
            {
                AnalyzeBlock(body, createNewScope: false);
            }
            finally
            {
                loopDepth--;
                PopScope();
            }
        }

    private void AnalyzeReturnStmt(Node returnNode)
    {
            // TODO (Rule 7):
            // Grammar: return ReturnExpr
            // - Ensure return is inside a function/method/constructor.
            // - If ReturnExpr has no Expression: currentReturnType must be "Void".
            // - If ReturnExpr has an Expression: evaluate type and check AreTypesCompatible(currentReturnType, exprType).
            if (returnNode == null || returnNode.Children.Count < 2)
                return;

            if (currentReturnType == null)
            {
                AddError(GetNodeLine(returnNode), "A return statement can only appear inside a function, method, or constructor.");
                return;
            }

            Node returnExpr = returnNode.Children[1];
            Node expression = returnExpr != null
                ? returnExpr.Children.FirstOrDefault(child => child != null && child.Name == "Expression")
                : null;

            if (expression == null)
            {
                if (currentReturnType != "Void")
                    AddError(GetNodeLine(returnNode), "This function must return a value of type '" +
                        currentReturnType + "'.");
                return;
            }

            string actualType = EvalExpression(expression);
            if (currentReturnType == "Void")
            {
                AddError(GetNodeLine(returnNode), "A Void function or constructor cannot return a value.");
            }
            else if (actualType != "Error" &&
                     !AreTypesCompatible(currentReturnType, actualType))
            {
                AddError(GetNodeLine(expression), "Return type mismatch: expected '" +
                    currentReturnType + "' but found '" + actualType + "'.");
            }
        }

    private void AnalyzeBreakOrContinue(Node stmtNode)
    {
            // TODO: Report semantic error if loopDepth == 0.
            if (stmtNode == null)
                return;

            if (loopDepth <= 0)
            {
                string statementKind = stmtNode.Name == "BreakStmt" ? "break" : "continue";
                AddError(GetNodeLine(stmtNode), "'" + statementKind +
                    "' can only be used inside a loop.");
            }
        }

    private void AnalyzePrintStmt(Node printNode)
    {
            // TODO (Rule 5):
            // Grammar: print ( Expression )
            // - Evaluate Expression (ensuring all referenced identifiers are declared)
            //   and reject printing a "Void" expression.
            if (printNode == null || printNode.Children.Count < 3)
                return;

            string expressionType = EvalExpression(printNode.Children[2]);
            if (expressionType == "Void")
                AddError(GetNodeLine(printNode), "print() cannot print the result of a Void expression.");


        }

    private void AnalyzeExprStmt(Node exprStmtNode)
    {
            // TODO: Call EvalExpression on the child Expression.
            if (exprStmtNode == null || exprStmtNode.Children.Count == 0)
                return;

            EvalExpression(exprStmtNode.Children[0]);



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
            if (lValueNode == null || lValueNode.Children.Count == 0)
                return "Error";

            Node baseIdentifier = lValueNode.Children[0];
            string name = baseIdentifier == null ? null : baseIdentifier.Lexeme;
            Symbol symbol = string.IsNullOrEmpty(name) ? null : symbolTable.Lookup(name, scopeStack);

            if (symbol == null)
            {
                AddError(GetNodeLine(baseIdentifier), "Undeclared identifier '" + name + "'.");
                return "Error";
            }

            string currentType = symbol.Type;
            isConstTarget = symbol.IsConst;

            int i = 1;
            while (i < lValueNode.Children.Count)
            {
                Node child = lValueNode.Children[i];
                if (child == null) { i++; continue; }

                if (child.Name == "Dot")
                {
                    if (i + 1 >= lValueNode.Children.Count)
                        return "Error";

                    Node memberIdentifier = lValueNode.Children[i + 1];
                    string memberName = memberIdentifier == null ? null : memberIdentifier.Lexeme;

                    if (currentType == null || !symbolTable.ClassExists(currentType))
                    {
                        AddError(GetNodeLine(child), "Type '" + currentType +
                            "' does not have members; cannot access '" + memberName + "'.");
                        return "Error";
                    }

                    Symbol member = symbolTable.LookupMember(currentType, memberName);
                    if (member == null)
                    {
                        AddError(GetNodeLine(memberIdentifier), "Class '" + currentType +
                            "' has no member named '" + memberName + "'.");
                        return "Error";
                    }
                    if (member.Kind != "Field" && member.Kind != "Variable" && member.Kind != "Constant")
                    {
                        AddError(GetNodeLine(memberIdentifier), "'" + memberName +
                            "' is not a field and cannot be used as an assignment target.");
                        return "Error";
                    }

                    currentType = member.Type;
                    isConstTarget = member.IsConst;
                    i += 2;
                }
                else if (child.Name == "LBracket")
                {
                    if (i + 2 >= lValueNode.Children.Count)
                        return "Error";

                    Node indexExpression = lValueNode.Children[i + 1];
                    string indexType = EvalExpression(indexExpression);
                    if (indexType != "Int" && indexType != "Error")
                        AddError(GetNodeLine(indexExpression), "An array index must have type Int, not '" +
                            indexType + "'.");

                    if (currentType == null || !currentType.StartsWith("Array<") ||
                        !currentType.EndsWith(">"))
                    {
                        AddError(GetNodeLine(child), "Indexing requires an Array<T> value, not '" +
                            currentType + "'.");
                        return "Error";
                    }

                    currentType = currentType.Substring(6, currentType.Length - 7);
                    isConstTarget = false; // An array element can be changed even if the array reference is val.
                    i += 3; // [, Expression, ]
                }
                else
                {
                    i++;
                }
            }

            return currentType ?? "Error";
    }

    private string EvalExpression(Node exprNode)
    {
            // TODO: Grammar: Expression -> RelExpr
            if (exprNode == null || exprNode.Children.Count == 0)
                return "Error";
            return EvalRelExpr(exprNode.Children[0]);
        }

    private string EvalRelExpr(Node relNode)
    {
            // TODO (Rules 4, 6):
            // Grammar: AddExpr ( RelOp AddExpr )*
            // - If no RelOp, return AddExpr's type.
            // - For <, >, <=, >=: both sides must be numeric ("Int" or "Float") -> returns "Bool".
            // - For ==, !=: both sides must be type-compatible (or compared with "Null") -> returns "Bool".
            // Grammar:
            // RelExpr -> AddExpr (RelOp AddExpr)*

            if (relNode == null || relNode.Children.Count == 0)
                return "Error";

            // Evaluate the first AddExpr.
            if (relNode.Children.Count == 1)
                return EvalAddExpr(relNode.Children[0]);

            bool hasError = false;

            // Check every relational operator and its two AddExpr operands.
            for (int i = 1; i + 1 < relNode.Children.Count; i += 2)
            {
                Node operatorNode = relNode.Children[i];

                string leftType = EvalAddExpr(relNode.Children[i - 1]);
                string rightType = EvalAddExpr(relNode.Children[i + 1]);

                // Avoid generating additional errors if an operand is already invalid.
                if (leftType == "Error" || rightType == "Error")
                {
                    hasError = true;
                    continue;
                }

                string op = operatorNode == null
                    ? ""
                    : operatorNode.Children.FirstOrDefault()?.Name;

                // <, >, <=, >= require numeric operands.
                bool numericComparison =
                    op == "LessThanOp" ||
                    op == "GreaterThanOp" ||
                    op == "LessEqualOp" ||
                    op == "GreaterEqualOp";

                if (numericComparison)
                {
                    bool leftNumeric =
                        leftType == "Int" || leftType == "Float";

                    bool rightNumeric =
                        rightType == "Int" || rightType == "Float";

                    if (!leftNumeric || !rightNumeric)
                    {
                        AddError(GetNodeLine(operatorNode),
                            "Operator '" + op +
                            "' requires numeric operands, but found '" +
                            leftType + "' and '" + rightType + "'.");

                        hasError = true;
                    }
                }
                // == and != require compatible operand types.
                else if (op == "EqualOp" || op == "NotEqualOp")
                {
                    if (!AreTypesCompatible(leftType, rightType) &&
                        !AreTypesCompatible(rightType, leftType))
                    {
                        AddError(GetNodeLine(operatorNode),
                            "Operator '" + op +
                            "' cannot compare values of type '" +
                            leftType + "' and '" + rightType + "'.");

                        hasError = true;
                    }
                }
            }

            return hasError ? "Error" : "Bool";
    }

    private string EvalAddExpr(Node addNode)
    {
            // TODO (Rule 4):
            // Grammar: MultExpr ( AddOp MultExpr )*
            // - '+' supports numeric (Int/Float) and optionally String concatenation.
            // - '-' supports numeric (Int/Float).
            // - Int op Float widens to "Float".
            if (addNode == null || addNode.Children.Count == 0)
                return "Error";

            string currentType = EvalMultExpr(addNode.Children[0]);
            for (int i = 1; i + 1 < addNode.Children.Count; i += 2)
            {
                Node operatorNode = addNode.Children[i];
                string rightType = EvalMultExpr(addNode.Children[i + 1]);
                if (currentType == "Error" || rightType == "Error")
                {
                    currentType = "Error";
                    continue;
                }

                string op = operatorNode == null ? "" : operatorNode.Children.FirstOrDefault()?.Name;
                if (op == "PlusOp" && currentType == "String" && rightType == "String")
                    currentType = "String";
                else if ((currentType == "Int" || currentType == "Float") &&
                         (rightType == "Int" || rightType == "Float"))
                    currentType = (currentType == "Float" || rightType == "Float") ? "Float" : "Int";
                else
                {
                    AddError(GetNodeLine(operatorNode), "Operator '" + op +
                        "' cannot be applied to types '" + currentType + "' and '" + rightType + "'.");
                    currentType = "Error";
                }
            }

            return currentType;


        }

    private string EvalMultExpr(Node multNode)
    {
            // TODO (Rule 4):
            // Grammar: Factor ( MultOp Factor )*
            // - '*', '/' support numeric (Int/Float).
            // - '%' supports "Int".
            if (multNode == null || multNode.Children.Count == 0)
                return "Error";

            string currentType = EvalFactor(multNode.Children[0]);
            for (int i = 1; i + 1 < multNode.Children.Count; i += 2)
            {
                Node operatorNode = multNode.Children[i];
                string rightType = EvalFactor(multNode.Children[i + 1]);
                if (currentType == "Error" || rightType == "Error")
                {
                    currentType = "Error";
                    continue;
                }

                string op = operatorNode == null ? "" : operatorNode.Children.FirstOrDefault()?.Name;
                if (op == "ModOp")
                {
                    if (currentType == "Int" && rightType == "Int")
                        currentType = "Int";
                    else
                    {
                        AddError(GetNodeLine(operatorNode), "Operator '%' requires Int operands, but found '" +
                            currentType + "' and '" + rightType + "'.");
                        currentType = "Error";
                    }
                }
                else if ((op == "MultiplyOp" || op == "DivideOp") &&
                         (currentType == "Int" || currentType == "Float") &&
                         (rightType == "Int" || rightType == "Float"))
                {
                    currentType = (currentType == "Float" || rightType == "Float") ? "Float" : "Int";
                }
                else
                {
                    AddError(GetNodeLine(operatorNode), "Operator '" + op +
                        "' requires numeric operands, but found '" + currentType +
                        "' and '" + rightType + "'.");
                    currentType = "Error";
                }
            }

            return currentType;


        }

    private string EvalFactor(Node factorNode)
    {
            // TODO (Rules 2, 4, 5, 8):
            // Grammar: Primary | new identifier ( ArgList ) | input ( ) | [ ArgList ]
            // - new ClassName(args): verify class exists, check constructor args, return ClassName.
            // - input(): return "String" (or special input type if supporting numeric input).
            // - [ArgList]: evaluate all elements, verify uniform element type T, return "Array<T>".
            // - Primary: delegate to EvalPrimary.
            if (factorNode == null || factorNode.Children.Count == 0)
                return "Error";

            Node first = factorNode.Children[0];

            if (first != null && first.Name == "New")
            {
                Node classIdentifier = factorNode.Children.Count > 1 ? factorNode.Children[1] : null;
                string className = classIdentifier == null ? null : classIdentifier.Lexeme;
                Node argList = factorNode.Children.Count > 3 ? factorNode.Children[3] : null;

                if (string.IsNullOrEmpty(className) || !symbolTable.ClassExists(className))
                {
                    AddError(GetNodeLine(classIdentifier), "Cannot instantiate undeclared class '" + className + "'.");
                    return "Error";
                }

                Symbol constructor = symbolTable.LookupConstructor(className);
                if (constructor != null)
                    CheckCallArguments("constructor '" + className + "'", constructor.ParamTypes, argList,
                        GetNodeLine(classIdentifier));
                else
                    CheckCallArguments("constructor '" + className + "'", new List<string>(), argList,
                        GetNodeLine(classIdentifier));

                return className;
            }

            if (first != null && first.Name == "Input")
                return "String";

            if (first != null && first.Name == "LBracket")
            {
                Node argList = factorNode.Children.Count > 1 ? factorNode.Children[1] : null;
                List<string> elementTypes = new List<string>();
                if (argList != null)
                {
                    foreach (Node child in argList.Children)
                        if (child != null && child.Name == "Expression")
                            elementTypes.Add(EvalExpression(child));
                }

                if (elementTypes.Count == 0)
                    return "Array<Any>";

                string elementType = elementTypes[0];
                if (elementType == "Error")
                    return "Error";

                for (int i = 1; i < elementTypes.Count; i++)
                {
                    if (elementTypes[i] == "Error")
                        return "Error";
                    if (!AreTypesCompatible(elementType, elementTypes[i]) &&
                        !AreTypesCompatible(elementTypes[i], elementType))
                    {
                        AddError(GetNodeLine(argList), "Array literal elements must have compatible types; found '" +
                            elementType + "' and '" + elementTypes[i] + "'.");
                        return "Error";
                    }
                    if (elementType == "Int" && elementTypes[i] == "Float")
                        elementType = "Float";
                }

                return "Array<" + elementType + ">";
            }

            if (first != null && first.Name == "Primary")
                return EvalPrimary(first);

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
            if (primaryNode == null || primaryNode.Children.Count == 0)
                return "Error";

            Node atomNode = primaryNode.Children[0];
            Node postfixList = primaryNode.Children.Count > 1 ? primaryNode.Children[1] : null;
            List<Node> postfixes = postfixList == null
                ? new List<Node>()
                : postfixList.Children.Where(p => p != null && p.Name == "Postfix").ToList();

            Node atomToken = atomNode == null ? null : atomNode.Children.FirstOrDefault();
            if (atomToken == null)
                return "Error";

            string currentType;
            int postfixIndex = 0;

            // An identifier followed immediately by (...) is a direct function/method call.
            if (atomToken.Name == "Identifier" && postfixes.Count > 0 &&
                postfixes[0].Children.Count > 0 &&
                postfixes[0].Children[0] != null &&
                postfixes[0].Children[0].Name == "LParenthesis")
            {
                string functionName = atomToken.Lexeme;
                Symbol function = symbolTable.Lookup(functionName, scopeStack);

                if (function == null)
                {
                    AddError(GetNodeLine(atomToken), "Call to undeclared function '" + functionName + "'.");
                    return "Error";
                }
                if (function.Kind != "Function" && function.Kind != "Method")
                {
                    AddError(GetNodeLine(atomToken), "'" + functionName + "' is not a function or method.");
                    return "Error";
                }

                Node callArgList = postfixes[0].Children.Count > 1 ? postfixes[0].Children[1] : null;
                CheckCallArguments(functionName, function.ParamTypes, callArgList, GetNodeLine(atomToken));
                currentType = function.Type;
                postfixIndex = 1;
            }
            else
            {
                currentType = EvalAtom(atomNode);
            }

            while (postfixIndex < postfixes.Count)
            {
                Node postfix = postfixes[postfixIndex];
                if (postfix.Children.Count == 0)
                {
                    postfixIndex++;
                    continue;
                }

                Node first = postfix.Children[0];
                if (first == null) { postfixIndex++; continue; }

                if (first.Name == "Dot")
                {
                    Node memberIdentifier = postfix.Children.Count > 1 ? postfix.Children[1] : null;
                    string memberName = memberIdentifier == null ? null : memberIdentifier.Lexeme;

                    if (currentType == "Error") return "Error";
                    if (currentType == null || !symbolTable.ClassExists(currentType))
                    {
                        AddError(GetNodeLine(memberIdentifier), "Cannot access member '" + memberName +
                            "' on non-class type '" + currentType + "'.");
                        return "Error";
                    }

                    Symbol member = symbolTable.LookupMember(currentType, memberName);
                    if (member == null)
                    {
                        AddError(GetNodeLine(memberIdentifier), "Class '" + currentType +
                            "' has no member named '" + memberName + "'.");
                        return "Error";
                    }

                    bool followedByCall = postfixIndex + 1 < postfixes.Count &&
                        postfixes[postfixIndex + 1].Children.Count > 0 &&
                        postfixes[postfixIndex + 1].Children[0] != null &&
                        postfixes[postfixIndex + 1].Children[0].Name == "LParenthesis";

                    if (followedByCall)
                    {
                        if (member.Kind != "Method")
                        {
                            AddError(GetNodeLine(memberIdentifier), "'" + memberName +
                                "' is not a method and cannot be called.");
                            return "Error";
                        }

                        Node callPostfix = postfixes[postfixIndex + 1];
                        Node args = callPostfix.Children.Count > 1 ? callPostfix.Children[1] : null;
                        CheckCallArguments(currentType + "." + memberName, member.ParamTypes, args,
                            GetNodeLine(memberIdentifier));
                        currentType = member.Type;
                        postfixIndex += 2;
                    }
                    else
                    {
                        if (member.Kind != "Field" && member.Kind != "Variable" && member.Kind != "Constant")
                        {
                            AddError(GetNodeLine(memberIdentifier), "'" + memberName +
                                "' is a method and must be called with arguments.");
                            return "Error";
                        }
                        currentType = member.Type;
                        postfixIndex++;
                    }
                }
                else if (first.Name == "LBracket")
                {
                    Node indexExpression = postfix.Children.Count > 1 ? postfix.Children[1] : null;
                    string indexType = EvalExpression(indexExpression);
                    if (indexType != "Int" && indexType != "Error")
                        AddError(GetNodeLine(indexExpression), "An array index must have type Int, not '" +
                            indexType + "'.");

                    if (currentType == null || !currentType.StartsWith("Array<") ||
                        !currentType.EndsWith(">"))
                    {
                        AddError(GetNodeLine(first), "Indexing requires an Array<T> value, not '" +
                            currentType + "'.");
                        return "Error";
                    }
                    currentType = currentType.Substring(6, currentType.Length - 7);
                    postfixIndex++;
                }
                else if (first.Name == "LParenthesis")
                {
                    AddError(GetNodeLine(first), "Only a function or method can be called here.");
                    return "Error";
                }
                else
                {
                    postfixIndex++;
                }
            }

            return currentType ?? "Error";



    }

    private string EvalAtom(Node atomNode)
    {
            // TODO (Rules 2, 4, 9):
            // Grammar: identifier | IntConstant | FloatConstant | StringConstant
            //        | CharConstant | true | false | null | ( Expression )
            if (atomNode == null || atomNode.Children.Count == 0)
                return "Error";

            Node token = atomNode.Children[0];
            if (token == null)
                return "Error";

            switch (token.Name)
            {
                case "IntConstant": return "Int";
                case "FloatConstant": return "Float";
                case "StringConstant": return "String";
                case "CharConstant": return "Char";
                case "True":
                case "False": return "Bool";
                case "Null": return "Null";
                case "Identifier":
                    Symbol symbol = symbolTable.Lookup(token.Lexeme, scopeStack);
                    if (symbol == null)
                    {
                        AddError(GetNodeLine(token), "Undeclared identifier '" + token.Lexeme + "'.");
                        return "Error";
                    }
                    if (symbol.Kind == "Class")
                    {
                        AddError(GetNodeLine(token), "Class name '" + token.Lexeme +
                            "' cannot be used as a value.");
                        return "Error";
                    }
                    if (symbol.Kind == "Function" || symbol.Kind == "Method" ||
                        symbol.Kind == "Constructor")
                    {
                        AddError(GetNodeLine(token), "'" + token.Lexeme +
                            "' must be called with arguments.");
                        return "Error";
                    }
                    return symbol.Type ?? "Error";
                case "LParenthesis":
                    return atomNode.Children.Count > 1
                        ? EvalExpression(atomNode.Children[1])
                        : "Error";
                default:
                    return "Error";
            }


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
        // TODO (Rule 8): Evaluate each Expression in ArgList and verify
        // argument count and pairwise type compatibility against expectedParamTypes.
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
