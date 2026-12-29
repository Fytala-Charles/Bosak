# Data, providers and lifetime

[← Bosak architecture](../ARCHITECTURE.md)

An XDM value can carry a node reference. Copying that value does not copy the provider’s document or transfer its lifetime.

<a id="architecture-xdm"></a>

## Represent a sequence

```mermaid
flowchart TD
    A["XdmSequence"]
    B["Items"]
    C["Atomic values"]
    D["Nodes"]
    E["Function items"]
    F["Maps and arrays"]
    A -->|zero or more| B
    B --> C
    B --> D
    B --> E
    E --> F
    classDef current fill:#F0FFF0,stroke:#518D8F,color:#2F4F4F,stroke-width:2px
    classDef platform fill:#E8F4EE,stroke:#5178A8,color:#2F4F4F
    classDef external fill:#FFFFFF,stroke:#293F5F,color:#2F4F4F
    classDef planned fill:#FDF2CF,stroke:#556B2F,color:#2F4F4F,stroke-dasharray:5 5
    class A,B platform
    class C,D,E,F current
```

<p class="fytala-figure-caption"><strong>Represent a sequence.</strong> An empty sequence has no items. A map or array is one function item even when it contains many values.</p>

**Implementation** · [XdmSequence.cs](../../src/Bosak.XPath.Core/Xdm/XdmSequence.cs) · [XdmValue.cs](../../src/Bosak.XPath.Core/Xdm/XdmValue.cs)

<a id="architecture-adapters"></a>

## Select the input representation

```mermaid
flowchart LR
    A["XDocument"]
    B["XDocumentNode"]
    C["Node contract"]
    D["XML stream"]
    E["XmlStreamingProvider"]
    F["Materialized burst"]
    A --> B
    B --> C
    D --> E
    E --> F
    F --> C
    classDef current fill:#F0FFF0,stroke:#518D8F,color:#2F4F4F,stroke-width:2px
    classDef platform fill:#E8F4EE,stroke:#5178A8,color:#2F4F4F
    classDef external fill:#FFFFFF,stroke:#293F5F,color:#2F4F4F
    classDef planned fill:#FDF2CF,stroke:#556B2F,color:#2F4F4F,stroke-dasharray:5 5
    class A,D external
    class B,E,F current
    class C platform
```

<p class="fytala-figure-caption"><strong>Select the input representation.</strong> The streaming provider materializes selected bursts. Traversal within a burst does not imply random access to the entire stream.</p>

**Implementation** · [XDocumentNode.cs](../../src/Bosak.XPath.Providers/XDocument/XDocumentNode.cs) · [XmlStreamingProvider.cs](../../src/Bosak.XPath.Providers/Streaming/XmlStreamingProvider.cs)

<a id="architecture-loaders"></a>

## Route a database document URI

```mermaid
flowchart TD
    A["Document URI"]
    B["Dispatch"]
    C["DatabaseDocumentLoader"]
    D["Fallback loader"]
    E["IXdmNode"]
    A --> B
    B -->|basex or exist or marklogic| C
    B -->|other scheme| D
    C --> E
    D --> E
    classDef current fill:#F0FFF0,stroke:#518D8F,color:#2F4F4F,stroke-width:2px
    classDef platform fill:#E8F4EE,stroke:#5178A8,color:#2F4F4F
    classDef external fill:#FFFFFF,stroke:#293F5F,color:#2F4F4F
    classDef planned fill:#FDF2CF,stroke:#556B2F,color:#2F4F4F,stroke-dasharray:5 5
    class A,D external
    class B,C current
    class E platform
```

<p class="fytala-figure-caption"><strong>Route a database document URI.</strong> Dispatch selects the configured document loader by scheme. A failed database load is different from an unrecognized scheme.</p>

**Implementation** · [DatabaseDocumentLoader.cs](../../src/Bosak.XPath.Providers.Database/DatabaseDocumentLoader.cs) · [DatabaseLoaderOptions.cs](../../src/Bosak.XPath.Providers.Database/DatabaseLoaderOptions.cs)

<a id="architecture-leases"></a>

## Guard a typed read

```mermaid
flowchart TD
    A["Bind advisor"]
    B["Admit snapshot"]
    C["Acquire leases"]
    D["Verify origin"]
    E["Read typed value"]
    F["Release leases"]
    G["Refuse result"]
    A --> B
    B --> C
    C --> D
    D -->|owned| E
    D -->|foreign| G
    E --> F
    G --> F
    classDef current fill:#F0FFF0,stroke:#518D8F,color:#2F4F4F,stroke-width:2px
    classDef platform fill:#E8F4EE,stroke:#5178A8,color:#2F4F4F
    classDef external fill:#FFFFFF,stroke:#293F5F,color:#2F4F4F
    classDef planned fill:#FDF2CF,stroke:#556B2F,color:#2F4F4F,stroke-dasharray:5 5
    class A,B,C,D,E,F current
    class G external
```

<p class="fytala-figure-caption"><strong>Guard a typed read.</strong> The operation pairs source evidence with the exact input. Withdrawal prevents publication, and cleanup releases borrowed resources.</p>

A compatible read adds a target authority decision. An ordinary compiled expression cannot turn a foreign value into a compatible one. Treat unsupported profiles separately from invalid XML.

**Implementation** · [SchemaQuerySession.cs](../../src/Bosak.XPath.Api/Schema/SchemaQuerySession.cs) · [CompatibleAdmissionPlan.cs](../../src/Bosak.XPath.Api/Schema/CompatibleAdmissionPlan.cs) · [QuerySourceSession.cs](../../src/Bosak.XPath.Runtime/Vm/QuerySourceSession.cs)
