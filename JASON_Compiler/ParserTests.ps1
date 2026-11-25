param(
    [string]$Configuration = "Debug"
)

$projectPath = Join-Path $PSScriptRoot "JASON_Compiler.csproj"
$msbuild = Get-Command "MSBuild.exe" -ErrorAction SilentlyContinue
if ($msbuild) {
    $msbuildPath = $msbuild.Source
}
else {
    $candidates = @(
        "C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe",
        "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\MSBuild.exe"
    )
    $msbuildPath = $candidates | Where-Object { Test-Path $_ } | Select-Object -First 1
}

if (-not $msbuildPath) {
    throw "MSBuild.exe was not found."
}

& $msbuildPath $projectPath /t:Build "/p:Configuration=$Configuration" /v:minimal
if ($LASTEXITCODE -ne 0) {
    throw "The project build failed with exit code $LASTEXITCODE."
}

$assemblyPath = Join-Path $PSScriptRoot "bin\$Configuration\JASON_Compiler.exe"
[void][Reflection.Assembly]::LoadFrom($assemblyPath)

$bankAccountProgram = 'class BankAccount { var owner: String var balance: Float init(name: String, amount: Float) { owner = name balance = amount } fun deposit(value: Float): Void { balance = balance + value } fun withdraw(value: Float): Bool { if value <= balance { balance = balance - value return true } return false } } fun main(): Void { print("Enter your name:") var name: String = input() var account = new BankAccount(name, 1000.0) for i in 1..5 { account.deposit(100.0) } var success: Bool = account.withdraw(250.0) if success { print("Transaction completed") } else { print("Not enough balance") } while account.balance < 2000 { account.deposit(50.0) } print(account.balance) }'

$tests = @(
    [PSCustomObject]@{
        Name = "typed declarations and string literals"
        Source = 'var count: Int = 1 val title: String = "Rynix"'
        HasLexicalErrors = $false
        HasParsingErrors = $false
    },
    [PSCustomObject]@{
        Name = "function parameters and arithmetic precedence"
        Source = 'fun sum(a: Int, b: Int): Int { return a + b * 2 }'
        HasLexicalErrors = $false
        HasParsingErrors = $false
    },
    [PSCustomObject]@{
        Name = "class fields constructor and method"
        Source = 'class Box { var value: Int = 0 init(initial: Int) { value = initial } fun get(): Int { return value } }'
        HasLexicalErrors = $false
        HasParsingErrors = $false
    },
    [PSCustomObject]@{
        Name = "BankAccount program"
        Source = $bankAccountProgram
        HasLexicalErrors = $false
        HasParsingErrors = $false
    },
    [PSCustomObject]@{
        Name = "report one error for malformed BankAccount main"
        Source = $bankAccountProgram.Replace("fun main()", "fu<n main()")
        HasLexicalErrors = $false
        HasParsingErrors = $true
        ExpectedParsingErrorCount = 1
    },
    [PSCustomObject]@{
        Name = "nested arrays indexing and range loop"
        Source = 'fun first(items: Array<Array<Int>>): Int { for item in 1..10 { print(items[item][0]) } return items[0][1] }'
        HasLexicalErrors = $false
        HasParsingErrors = $false
    },
    [PSCustomObject]@{
        Name = "if else-if and relational operators"
        Source = 'fun choose(n: Int): Int { if n >= 1 { return n } else if n == 0 { return 1 } else { return 0 } }'
        HasLexicalErrors = $false
        HasParsingErrors = $false
    },
    [PSCustomObject]@{
        Name = "reject logical operators lexically"
        Source = 'fun noLogic(): Bool { return true && false }'
        HasLexicalErrors = $true
        HasParsingErrors = $false
    },
    [PSCustomObject]@{
        Name = "reject incomplete expression"
        Source = 'fun broken(x: Int): Int { return x + }'
        HasLexicalErrors = $false
        HasParsingErrors = $true
    },
    [PSCustomObject]@{
        Name = "reject unsupported top-level statement"
        Source = 'if true { print(1) }'
        HasLexicalErrors = $false
        HasParsingErrors = $true
    }
)

$failures = 0
foreach ($test in $tests) {
    $scanner = New-Object Rynix_Compiler.Scanner
    $parser = New-Object Rynix_Compiler.Parser
    $scanner.StartScanning($test.Source)
    $errors = [Rynix_Compiler.Errors]::Error_List
    $lexicalErrorCount = $errors.Count
    $errors.Add("test sentinel") | Out-Null

    try {
        $null = $parser.StartParsing($scanner.Tokens)
    }
    catch {
        Write-Host "FAIL: $($test.Name) threw $($_.Exception.Message)"
        $failures++
        continue
    }

    $parsingErrorCount = $errors.Count - $lexicalErrorCount - 1
    $hasLexicalErrors = $lexicalErrorCount -gt 0
    $hasParsingErrors = $parsingErrorCount -gt 0
    $errors.Clear()

    $wrongParsingErrorCount = $null -ne $test.PSObject.Properties["ExpectedParsingErrorCount"] -and
        $parsingErrorCount -ne $test.ExpectedParsingErrorCount
    if ($hasLexicalErrors -ne $test.HasLexicalErrors -or
        $hasParsingErrors -ne $test.HasParsingErrors -or
        $wrongParsingErrorCount) {
        Write-Host "FAIL: $($test.Name) (lexical=$lexicalErrorCount, parsing=$parsingErrorCount)"
        $failures++
    }
    else {
        Write-Host "PASS: $($test.Name)"
    }
}

Write-Host "$($tests.Count - $failures)/$($tests.Count) parser tests passed."
if ($failures -gt 0) {
    exit 1
}
