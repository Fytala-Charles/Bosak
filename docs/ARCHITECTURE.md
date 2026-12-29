<div align="center">
  <img src="../assets/logos/fytala-logo-color-dark.svg" width="100" alt="Fytala Bosak architecture">
  <br><br><h1>Bosak architecture</h1>
  <p>How expressions, queries and stylesheets reach the same data model</p>
</div>

Start with the language the caller supplies. XPath produces a value, XQuery can also construct nodes, and XSLT drives a transformation. All three use the XQuery and XPath Data Model (XDM).

<a id="architecture-entry"></a>

## Choose an entry point

```mermaid
flowchart LR
    A["Host"]
    B["XPath31Expression"]
    C["XQueryCompiler"]
    D["XsltCompiler"]
    E["XDM values"]
    F["Result destination"]
    A -->|expression| B
    A -->|query| C
    A -->|stylesheet| D
    B -->|evaluate| E
    C -->|execute| E
    D -->|transform| F
    classDef current fill:#F0FFF0,stroke:#518D8F,color:#2F4F4F,stroke-width:2px
    classDef platform fill:#E8F4EE,stroke:#5178A8,color:#2F4F4F
    classDef external fill:#FFFFFF,stroke:#293F5F,color:#2F4F4F
    classDef planned fill:#FDF2CF,stroke:#556B2F,color:#2F4F4F,stroke-dasharray:5 5
    class A,F external
    class B,C,D current
    class E platform
```

<p class="fytala-figure-caption"><strong>Choose an entry point.</strong> The host supplies input, context and output policy. The compiler entry point determines which language rules apply.</p>

The version-neutral `XPathExpression` facade delegates to `XPath31Expression`. Select the language version and static namespaces through compile options. The name of the implementation class alone does not determine the selected profile.

<a id="architecture-layer-stack"></a>

## Project dependencies

```mermaid
flowchart TD
    A["XPath.Api"]
    B["XPath.Standard"]
    C["XPath.Runtime"]
    D["XPath.Compiler"]
    E["XPath.Parser"]
    F["XPath.Providers"]
    G["XPath.Core"]
    A --> B
    A --> C
    B --> C
    C --> D
    C --> F
    D --> E
    E --> G
    F --> G
    classDef current fill:#F0FFF0,stroke:#518D8F,color:#2F4F4F,stroke-width:2px
    classDef platform fill:#E8F4EE,stroke:#5178A8,color:#2F4F4F
    classDef external fill:#FFFFFF,stroke:#293F5F,color:#2F4F4F
    classDef planned fill:#FDF2CF,stroke:#556B2F,color:#2F4F4F,stroke-dasharray:5 5
    class A,B,C,D,E,F current
    class G platform
```

<p class="fytala-figure-caption"><strong>Project dependencies.</strong> Arrows point to referenced projects. This view omits direct shortcuts to shared dependencies. Core defines the values and node contracts.</p>

The API joins the function library and runtime. The runtime can execute a compiled module without depending on the standard library. The database provider builds on the provider layer. A concrete database or schema service does not belong in Core.

<a id="architecture-execution"></a>

## Compile once and evaluate with a context

```mermaid
flowchart TD
    A["Expression"]
    B["Parse and optimize"]
    C["IR module"]
    D["Register VM"]
    E["XDM result"]
    F["EvaluationContext"]
    A --> B
    B --> C
    C --> D
    F -->|focus and variables| D
    D --> E
    classDef current fill:#F0FFF0,stroke:#518D8F,color:#2F4F4F,stroke-width:2px
    classDef platform fill:#E8F4EE,stroke:#5178A8,color:#2F4F4F
    classDef external fill:#FFFFFF,stroke:#293F5F,color:#2F4F4F
    classDef planned fill:#FDF2CF,stroke:#556B2F,color:#2F4F4F,stroke-dasharray:5 5
    class A,F external
    class B,C,D current
    class E platform
```

<p class="fytala-figure-caption"><strong>Compile once and evaluate with a context.</strong> Compilation fixes static choices. Each evaluation supplies the context item and dynamic variables. IR is the intermediate representation.</p>

<a id="architecture-xquery-layer"></a>

## XQuery modules

```mermaid
flowchart TD
    A["Main module"]
    B["XQuery parser"]
    C["Static context"]
    D["XQuery executable"]
    E["XDM sequence"]
    F["Library modules"]
    A --> B
    B --> C
    F -.->|imports| C
    C --> D
    D --> E
    classDef current fill:#F0FFF0,stroke:#518D8F,color:#2F4F4F,stroke-width:2px
    classDef platform fill:#E8F4EE,stroke:#5178A8,color:#2F4F4F
    classDef external fill:#FFFFFF,stroke:#293F5F,color:#2F4F4F
    classDef planned fill:#FDF2CF,stroke:#556B2F,color:#2F4F4F,stroke-dasharray:5 5
    class A,F external
    class B,C,D current
    class E platform
```

<p class="fytala-figure-caption"><strong>XQuery modules.</strong> The query host resolves the prolog, declarations and module imports before executing the query body.</p>

<a id="architecture-xslt-layer"></a>

## XSLT transformation

```mermaid
flowchart TD
    A["Stylesheet"]
    B["XsltCompiler"]
    C["TransformEngine"]
    D["Result tree"]
    E["Serialized output"]
    F["Source tree"]
    G["XPath evaluation"]
    A --> B
    B --> C
    F --> C
    C --> D
    D --> E
    C -->|select and test| G
    classDef current fill:#F0FFF0,stroke:#518D8F,color:#2F4F4F,stroke-width:2px
    classDef platform fill:#E8F4EE,stroke:#5178A8,color:#2F4F4F
    classDef external fill:#FFFFFF,stroke:#293F5F,color:#2F4F4F
    classDef planned fill:#FDF2CF,stroke:#556B2F,color:#2F4F4F,stroke-dasharray:5 5
    class A,E,F external
    class B,C,D,G current
```

<p class="fytala-figure-caption"><strong>XSLT transformation.</strong> Template execution owns construction. XPath supplies selections and tests inside instructions. Serialization is a separate concern.</p>

<a id="architecture-hosts"></a>

## Where provider responsibilities end

```mermaid
flowchart TD
    A["XML source"]
    B["Node adapter"]
    C["IXdmNode"]
    D["Axis navigation"]
    E["Schema advisor"]
    F["Typed operations"]
    A --> B
    B --> C
    C --> D
    E -.->|issued evidence| F
    C -->|node identity| F
    classDef current fill:#F0FFF0,stroke:#518D8F,color:#2F4F4F,stroke-width:2px
    classDef platform fill:#E8F4EE,stroke:#5178A8,color:#2F4F4F
    classDef external fill:#FFFFFF,stroke:#293F5F,color:#2F4F4F
    classDef planned fill:#FDF2CF,stroke:#556B2F,color:#2F4F4F,stroke-dasharray:5 5
    class A,E external
    class B,D,F current
    class C platform
```

<p class="fytala-figure-caption"><strong>Where provider responsibilities end.</strong> Navigation needs a node contract. Typed operations additionally require applicable evidence and an admitted lifetime.</p>

A trusted host can attach supplied state. That action performs no schema validation. The bounded schema query API and ordinary XPath evaluation have different admission rules. See the [current implementation status](IMPLEMENTATION_STATUS.md) for coverage.

## Explore the design

- [From XPath text to registers](architecture/execution.md)
- [Data, providers and lifetime](architecture/data.md)
- [Language hosts and output boundaries](architecture/language-hosts.md)
- [Integration guide](INTEGRATION.md) · [Feature registry](FEATURE_REQUESTS.md)
- [Development record](DEVELOPMENT_HISTORY.md) · [Archived architecture and activity log](ARCHITECTURE_HISTORY.md)

---

(c) Fytala
