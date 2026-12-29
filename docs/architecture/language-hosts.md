# Language hosts and output boundaries

[← Bosak architecture](../ARCHITECTURE.md)

Use the host that owns the outer language. Sharing XDM values does not make stylesheet instructions and query declarations interchangeable.

<a id="architecture-modules"></a>

## Resolve query declarations

```mermaid
flowchart TD
    A["Main text"]
    B["XQueryParser"]
    C["Declarations"]
    D["XQueryCompiler"]
    E["Executable"]
    F["Module loader"]
    A --> B
    B --> C
    C --> D
    F -.->|library module| D
    D --> E
    classDef current fill:#F0FFF0,stroke:#518D8F,color:#2F4F4F,stroke-width:2px
    classDef platform fill:#E8F4EE,stroke:#5178A8,color:#2F4F4F
    classDef external fill:#FFFFFF,stroke:#293F5F,color:#2F4F4F
    classDef planned fill:#FDF2CF,stroke:#556B2F,color:#2F4F4F,stroke-dasharray:5 5
    class A,F external
    class B,C,D,E current
```

<p class="fytala-figure-caption"><strong>Resolve query declarations.</strong> The compiler combines the body with its static context. Library module resolution is an explicit host concern.</p>

**Implementation** · [XQueryParser.cs](../../src/Bosak.XQuery/Parser/XQueryParser.cs) · [XQueryCompiler.cs](../../src/Bosak.XQuery/Api/XQueryCompiler.cs) · [XQueryModuleLoader.cs](../../src/Bosak.XQuery/Api/XQueryModuleLoader.cs)

<a id="architecture-templates"></a>

## Dispatch stylesheet instructions

```mermaid
flowchart TD
    A["Source node"]
    B["Template matching"]
    C["Selected rule"]
    D["Sequence constructor"]
    E["Result nodes"]
    F["XPath predicates"]
    A --> B
    B --> C
    C --> D
    D --> E
    B --> F
    D --> F
    classDef current fill:#F0FFF0,stroke:#518D8F,color:#2F4F4F,stroke-width:2px
    classDef platform fill:#E8F4EE,stroke:#5178A8,color:#2F4F4F
    classDef external fill:#FFFFFF,stroke:#293F5F,color:#2F4F4F
    classDef planned fill:#FDF2CF,stroke:#556B2F,color:#2F4F4F,stroke-dasharray:5 5
    class A external
    class B,C,D,E,F current
```

<p class="fytala-figure-caption"><strong>Dispatch stylesheet instructions.</strong> Patterns select a rule. The rule’s instructions evaluate expressions and construct results.</p>

**Implementation** · [XsltCompiler.cs](../../src/Bosak.Xslt/Api/XsltCompiler.cs) · [TransformEngine.cs](../../src/Bosak.Xslt/Runtime/TransformEngine.cs)

<a id="architecture-serialization"></a>

## Separate construction and serialization

```mermaid
flowchart TD
    A["Constructed tree"]
    B["ResultTreeSerializer"]
    C["Destination"]
    D["BoundedSerializationWriter"]
    E["Limit failure"]
    A --> B
    B -->|normal output| C
    B -.->|bounded output| D
    D -->|within budget| C
    D -->|limit exceeded| E
    classDef current fill:#F0FFF0,stroke:#518D8F,color:#2F4F4F,stroke-width:2px
    classDef platform fill:#E8F4EE,stroke:#5178A8,color:#2F4F4F
    classDef external fill:#FFFFFF,stroke:#293F5F,color:#2F4F4F
    classDef planned fill:#FDF2CF,stroke:#556B2F,color:#2F4F4F,stroke-dasharray:5 5
    class A,B,D current
    class C,E external
```

<p class="fytala-figure-caption"><strong>Separate construction and serialization.</strong> A serialization limit can reject an otherwise constructed result. The host chooses how to handle incomplete output.</p>

**Implementation** · [ResultTreeSerializer.cs](../../src/Bosak.Xslt/Runtime/ResultTreeSerializer.cs) · [BoundedSerializationWriter.cs](../../src/Bosak.Xslt/Runtime/BoundedSerializationWriter.cs)
