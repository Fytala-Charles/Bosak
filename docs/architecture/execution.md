# From XPath text to registers

[← Bosak architecture](../ARCHITECTURE.md)

Trace an expression such as `$price * 2`. The variable name belongs to compilation. The price belongs to the evaluation.

<a id="architecture-syntax"></a>

## Syntax and static context

```mermaid
flowchart LR
    A["Characters"]
    B["XPathLexer"]
    C["XPathParser"]
    D["Syntax tree"]
    E["CompileOptions"]
    A --> B
    B -->|tokens| C
    E -->|namespaces| C
    C --> D
    classDef current fill:#F0FFF0,stroke:#518D8F,color:#2F4F4F,stroke-width:2px
    classDef platform fill:#E8F4EE,stroke:#5178A8,color:#2F4F4F
    classDef external fill:#FFFFFF,stroke:#293F5F,color:#2F4F4F
    classDef planned fill:#FDF2CF,stroke:#556B2F,color:#2F4F4F,stroke-dasharray:5 5
    class A,E external
    class B,C,D current
```

<p class="fytala-figure-caption"><strong>Syntax and static context.</strong> The recursive-descent parser groups operands and operators. Namespace bindings govern how names are understood.</p>

**Implementation** · [XPathLexer.cs](../../src/Bosak.XPath.Parser/Lexer/XPathLexer.cs) · [XPathParser.cs](../../src/Bosak.XPath.Parser/Ast/XPathParser.cs) · [CompileOptions.cs](../../src/Bosak.XPath.Api/CompileOptions.cs)

<a id="architecture-lowering"></a>

## Turn the tree into executable work

```mermaid
flowchart TD
    A["Syntax tree"]
    B["XPathOptimizer"]
    C["IrLowerer"]
    D["Module"]
    E["Compile error"]
    A --> B
    B -->|rewritten tree| C
    C -->|instructions| D
    A -.->|invalid static use| E
    classDef current fill:#F0FFF0,stroke:#518D8F,color:#2F4F4F,stroke-width:2px
    classDef platform fill:#E8F4EE,stroke:#5178A8,color:#2F4F4F
    classDef external fill:#FFFFFF,stroke:#293F5F,color:#2F4F4F
    classDef planned fill:#FDF2CF,stroke:#556B2F,color:#2F4F4F,stroke-dasharray:5 5
    class A,B,C,D current
    class E external
```

<p class="fytala-figure-caption"><strong>Turn the tree into executable work.</strong> Lowering assigns instructions and operands. A static failure prevents publication of the executable.</p>

**Implementation** · [XPathOptimizer.cs](../../src/Bosak.XPath.Compiler/Optimizer/XPathOptimizer.cs) · [IrLowerer.cs](../../src/Bosak.XPath.Compiler/Ir/IrLowerer.cs)

<a id="architecture-dispatch"></a>

## Resolve an operation

```mermaid
flowchart TD
    A["VM instruction"]
    B["Register operands"]
    C["Arithmetic"]
    D["Function dispatch"]
    E["Result register"]
    F["Dynamic error"]
    A --> B
    B -->|numeric| C
    B -->|call| D
    C --> E
    D --> E
    C -.->|invalid operands| F
    D -.->|function error| F
    classDef current fill:#F0FFF0,stroke:#518D8F,color:#2F4F4F,stroke-width:2px
    classDef platform fill:#E8F4EE,stroke:#5178A8,color:#2F4F4F
    classDef external fill:#FFFFFF,stroke:#293F5F,color:#2F4F4F
    classDef planned fill:#FDF2CF,stroke:#556B2F,color:#2F4F4F,stroke-dasharray:5 5
    class A,B,C,D current
    class E platform
    class F external
```

<p class="fytala-figure-caption"><strong>Resolve an operation.</strong> The instruction determines the operation. The dynamic values determine whether it can complete.</p>

For a standard function call, inspect the function library and the evaluation context together. For example, the default collation comes from the context when no explicit collation is supplied.

**Implementation** · [XPath31Expression.cs](../../src/Bosak.XPath.Api/XPath31Expression.cs) · [VmEngine.cs](../../src/Bosak.XPath.Runtime/Vm/VmEngine.cs) · [EvaluationContext.cs](../../src/Bosak.XPath.Runtime/Vm/EvaluationContext.cs) · [FunctionLibrary.cs](../../src/Bosak.XPath.Standard/Functions/FunctionLibrary.cs)
