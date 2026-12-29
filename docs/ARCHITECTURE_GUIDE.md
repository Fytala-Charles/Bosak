# Visual architecture pages

Use the [Fytala documentation guide](DOCUMENTATION_STYLE_GUIDE.md) for branding and renderer conventions.

Start [the overview](ARCHITECTURE.md) with the system boundary and one normal request. Show who calls whom, where data changes representation and who owns resources. Distinguish dependency arrows from runtime flow in captions. Use an overview plus short subsystem pages under `docs/architecture/`. Link the relevant implementation at the point of explanation.

Use one question per figure, a stable `architecture-` anchor directly above the heading, a Mermaid block and a `fytala-figure-caption` paragraph. Include the four kit classes in each flowchart. Use labels as well as color to distinguish roles. Keep failure paths visible and check legibility in narrow previews.

Activity goes in [the development record](DEVELOPMENT_HISTORY.md). Link design choices to their decisions and keep future work in the registry. Run `python tools/check-architecture.py` for structure and links, then render the diagrams to verify syntax, layout and labels. Page length and activity headings are review warnings.
