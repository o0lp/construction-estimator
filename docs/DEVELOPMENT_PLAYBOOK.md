# Construction Estimating Development Playbook

## Scope and status

The repository contains an early desktop shell, not a working estimating application. Do not
describe a proposed screen, data model, package, or test as existing unless it is actually present
in the repository.

The initial product assumption is U.S. building construction. Future work must not assume a
jurisdiction, building code edition, wage determination, tax rule, labor agreement, or cost
provider's live status. These remain project settings or user inputs.

## Architecture direction

Use Avalonia for the cross-platform desktop UI and .NET for application and domain services:

- Avalonia UI: https://avaloniaui.net/
- Microsoft .NET: https://dot.net/
- Avalonia MVVM guidance: https://docs.avaloniaui.net/docs/concepts/the-mvvm-pattern/
- EF Core: https://learn.microsoft.com/ef/core/
- SQLite: https://www.sqlite.org/

The exact framework version and libraries must match maintained repository manifests. For MVP,
keep an embedded local database, a domain/calculation layer independent of UI, and provider
adapters isolated behind interfaces. Prefer local-first workflows and explicit import/export.

## Portable project files and collaboration

The MVP should support a versioned JSON project file for import and export, independent of any
local database. Users choose where to store or share it, including a Git repository or shared
folder; no hosted service is required. This is planned, not implemented.

- Include project metadata, estimate items, quantities, units, costs, assumptions, exclusions,
  source references, and permitted revision snapshots so an export can be reopened offline.
- Use stable IDs and deterministic, readable serialization to minimize unrelated Git diffs;
  preserve meaningful item ordering and monetary precision.
- Define a schema version and migration rules. Reject unsupported future versions and malformed
  files with a clear error without overwriting existing project data.
- Compare the file's current content with the version opened before saving; warn on external
  changes and offer a separate copy rather than silently overwriting. Use safe replacement where
  the filesystem supports it. Such checks alone cannot eliminate simultaneous-write races on
  every shared filesystem, so users must coordinate edits and resolve Git or file conflicts.
- Exclude credentials and private account settings. Include licensed data or attachments only
  when the relevant terms permit sharing; make missing or restricted dependencies explicit.
- Test export/import round trips, revisions, decimal precision, deterministic output, unsupported
  versions, malformed files, and externally modified files before delivering the feature.

## Domain terminology

| Term | Meaning |
|---|---|
| Quantity | Measured or entered amount and unit |
| Source | Quote, provider, catalog, labor agreement, statistic, or document |
| Assumption | Project-specific estimate judgment, not a code or regulatory determination |
| Traceability | Evidence connecting a cost component to a source or documented assumption |
| Revision | Immutable estimate snapshot with date, author, and reason |
| Markup | Profit or overhead applied according to a documented rule |
| Contingency | Risk allowance stated separately from source cost |
| Exclusion | Work or cost omitted from scope |

Keep the source and revision independently identifiable from the numeric cost. A user may change
an estimate in one revision without rewriting prior revisions.

## Coding and classification guardrails

Do not merge these concepts:

- **UniFormat/MasterFormat**: CSI construction classifications. Access and redistribution terms
  for any data must be verified.
  - https://www.csiresources.org/standards/uniformat
  - https://www.csiresources.org/standards/masterformat
- **Building/regulatory codes**: adopted editions and amendments from jurisdictions or standards
  organizations. Record the adoption authority and edition.
  - https://codes.iccsafe.org/
- **Cost codes**: project or organization accounting dimensions. They may be MasterFormat-like,
  but their mapping and meaning are local decisions.
- **Jurisdiction**: project location and authorities having jurisdiction; determine applicability
  independently of the project cost structure.

No catalog import or code check is a guarantee of compliance. Build code-review findings as
cited informational flags, not approval states.

## Cost source policy

Store a source record containing provider or supplier, identifier, edition or API version,
retrieval date, effective date, location, currency, validity period, URL or document reference,
and license classification.

### Project/provider decision table

| Source | Use | Required caveat |
|---|---|---|
| Supplier or subcontractor quote | Procurement-specific project costs | Scope, quantity, freight, tax, terms, and expiry |
| 1build | Commercial cost data only as licensed | Verify API, live/updated status, cadence, region, redistribution, and caching |
| RSMeans / Gordian | Commercial cost data only as licensed | Verify edition, periodic or quarterly release status, region, API/export, redistribution, and caching |
| BLS PPI | Historical/ongoing trend and escalation context | Not a live quote or vendor price |
| SAM wage determination | Government-contract labor context | Not applicable unless the project and solicitation require it |

Authoritative sources:

- 1build: https://www.1build.com/
- RSMeans: https://www.rsmeans.com/
- BLS PPI: https://www.bls.gov/ppi/
- BLS data tools: https://data.bls.gov/pdq/
- SAM wage determinations: https://sam.gov/content/wage-determinations

Before implementing a provider:

1. Obtain current written terms and confirm the intended commercial use.
2. Confirm API, export, caching, local retention, and redistribution rights.
3. Record provider and edition metadata in the estimate.
4. Add unit and integration tests using a fixture that does not redistribute licensed data.
5. Add a user-visible stale/offline indicator.

Do not infer live pricing from a provider name or UI. For provider claims, cite provider
documentation or contract terms reviewed for the current integration.

## Calculation rules

- Use decimal types for currency and exact configuration values where practical.
- Centralize line and estimate total calculations in domain code.
- Store or calculate labor, material, equipment, subcontract, and other costs separately.
- Make tax, markup, contingency, escalation, allowance, and exclusion behavior explicit.
- Preserve original precision during calculations and apply user-selected display rounding.
- A report must reconcile:
  - base components;
  - included indirect/markup values;
  - tax;
  - contingency and escalation;
  - exclusions and allowances;
  - final estimate total.
- Never label a total "guaranteed," "compliant," or "accurate" unless a project-specific,
  disclosed method supports that claim.

## Revisions and traceability

Each revision snapshot should include project metadata, scope assumptions, cost items, sources,
rates, markups, tax settings, exclusions, and report configuration. Avoid mutable joins that
could silently alter an older snapshot.

When a source is updated:

1. Preserve the old source record.
2. Create or import a new source record.
3. Explicitly create a revision or map the source change to a cost item.
4. Show old and new totals.
5. Require a reason for any wholesale source replacement.

## Security and privacy

- Store project data locally with appropriate OS user permissions.
- Use OS-secure credential storage for API keys and OAuth tokens.
- Never log, export, test-print, or commit credentials.
- Scrub provider and supplier secrets from debug packages and issue reports.
- Do not send project quantities, prices, client data, or credentials to telemetry.
- Sensitive backups require an explicit encrypted workflow and retention policy.
- Network calls should fail closed for synchronization but degrade clearly to local/offline mode.
- Cached provider data must be timestamped and license-controlled.

## Product and engineering review checklist

### Product precision

- Is U.S. building construction stated as an assumption, not a fact?
- Can the user change location and jurisdiction?
- Are source date, edition, validity, and scope visible?
- Does the UI distinguish source values, assumptions, and calculations?
- Are exclusions and contingencies understandable before totals are accepted?
- Is every status claim backed by code/data in the repository?

### Engineering precision

- Do calculation tests cover rounding, markups, taxes, revisions, and component reconciliation?
- Do provider tests use minimal synthetic fixtures?
- Does offline startup pass without network or credentials?
- Can a user export/review enough detail to audit the estimate?
- Are stale cache and provider restrictions visible?

### Financial precision

- Can the report show the source and date for each material cost component?
- Are labor, material, equipment, and subcontract totals separated?
- Are negotiated quotes distinguished from public or catalog values?
- Is contingency not silently included in markup or unit price?
- Is no accuracy or compliance percentage invented?

## Implementation workflow

1. Confirm scope and assumptions in the product issue or local plan.
2. Update this documentation if the scope is revised.
3. Start with small domain tests and local persistence.
4. Add UI only after model and calculation behavior are covered.
5. Add provider integrations only after current terms are verified.
6. Run the smallest relevant test suite, then the build.
7. Record what was implemented, what is still planned, and how to verify it.

## Pull request or change checklist

- Documentation does not claim unimplemented features exist.
- MVP and Planned sections remain accurate.
- No credentials or sensitive fixtures are included.
- Cost data licensing and cache behavior are addressed.
- Building/regulatory codes and cost codes remain separate.
- Provider prices are labeled live, dated, estimated, trend, or quote-based only when supported.
- A report or test proves totals reconcile.
- Revision snapshots preserve prior estimates.
