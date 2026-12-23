# Construction Estimating Desktop App Roadmap

## Product position

Build a local-first desktop estimating application for construction bids and budgets. The first
assumption is **U.S. building construction**; this is a product default, not a claim about any
project. Region, procurement method, governing codes, cost basis, taxes, labor rules, and
currency must remain configurable and explicitly recorded by the user.

The proposed stack is a .NET desktop application with Avalonia UI, following the general
offline-first, focused-product usability of Fetchly rather than a web-SaaS design:

- Avalonia UI: https://avaloniaui.net/
- .NET: https://dot.net/
- SQLite or another self-contained embedded store for local data
- Optional later synchronization or organization services

This roadmap describes intended work. A roadmap item is not evidence that a feature exists.
Status terms: **MVP** means required to demonstrate and test the core workflow; **Planned**
means explicitly intended but not part of MVP; **Deferred** means not committed.

## MVP

### 1. Project and estimate shell

- Create, open, duplicate, and archive estimates.
- Store project location, bid date, estimate type, preparer, discipline, and user notes.
- Capture client-specified scope assumptions and separately capture exclusions.
- Support project revisions with immutable snapshots and a visible revision reason.
- Export a human-readable project summary and the underlying estimate detail.
- Save, open, import, and export a portable, versioned JSON project file for sharing through
  a Git repository or file share chosen by the user. Local storage may still use an embedded
  database; the JSON file must carry the information needed to restore the project and its
  permitted revision history.
- Detect changes made to a shared file since it was opened and warn before overwriting. Support
  saving a separate copy; do not imply that a shared file provides real-time collaboration.

**Acceptance criteria**

- An estimate can be saved, closed, reopened, and duplicated without an external database or
  cloud service.
- Two revisions preserve distinct cost totals and source context.
- A new estimate does not silently inherit an old project's location, tax, markup, or cost source.
- A JSON project export opens offline on another installation with its estimates, assumptions,
  source references, and permitted revision history intact. Credentials are never exported.
- Re-exporting unchanged data produces stable, readable output suitable for Git review.
- An external file change triggers a conflict warning rather than a silent overwrite. Shared
  file users must coordinate edits; conflict detection alone cannot guarantee simultaneous-write
  protection on every filesystem.

### 2. Cost item data model

- Represent quantities, units, and unit costs with explicit labor, material, equipment,
  subcontract, and other-cost fields.
- Separate **calculation**, **source evidence**, and **assumption** fields.
- Allow one item to refer to a takeoff quantity, manual quantity, quote, vendor, or internal
  benchmark.
- Preserve source name, source date, effective date, retrieved date, URL or document reference,
  and applicable location or scope.
- Record markups, sales tax, contingency, escalation, bonding, permit allowances, and exclusions
  independently; do not bury them inside labor or material unit prices.
- Preserve revision snapshots rather than overwriting prior data.

**Acceptance criteria**

- Every cost line can show quantity × unit and a trace from each component to its source or an
  explicit estimate assumption.
- Changing a source or vendor quote does not change historical revisions.
- Tax and markups are visible, additive or multiplicative behavior is stated, and totals reconcile.
- A report clearly distinguishes estimate cost, source limitations, exclusions, and contingency.

### 3. Cost structure and coding

- Support project-defined work breakdown codes.
- Distinguish three concepts in both the model and UI:
  1. **Construction classification codes** such as UniFormat or MasterFormat;
  2. **Building and regulatory codes**, such as IBC, NFPA, and state or local amendments;
  3. **Cost accounting/job codes** chosen for a user's estimating or accounting workflow.
- Do not present a cost code as a regulatory requirement or vice versa.
- Add MasterFormat and UniFormat as optional classification modes with user-selected editions.
- Store code edition and source; do not ship a value as "compliant" or "current" merely because
  a catalog was imported.

CSI resources:

- MasterFormat: https://www.csiresources.org/standards/masterformat
- UniFormat: https://www.csiresources.org/standards/uniformat
- CSI standards overview: https://www.csiresources.org/standards

Official building-code and jurisdiction sources must be selected for each project:

- ICC code products: https://codes.iccsafe.org/
- US federal eCFR: https://www.ecfr.gov/
- State and local jurisdictions publish amendments and adoption status separately; the app must
  store the exact adopted edition and local authority.

### 4. Practical cost data sources

The app should use source tiers instead of presenting all cost data as equally authoritative:

1. **Project-specific supplier quotes and negotiated subcontractor accounts** — strongest for
   procurement at a known location and date.
2. **One-off supplier/catalog/API prices** — only when the app has verified terms and the exact
   date, region, product, quantity, freight, and validity period.
3. **Commercial estimating databases** — provider data with license, edition, region, and
   retrieval context.
4. **Public statistical series** — useful for trend and escalation analysis, not as live quotes.

Commercial providers:

- 1build: https://www.1build.com/
- RSMeans / Gordian: https://www.rsmeans.com/

Verify each provider's current API, subscription, redistribution, export, caching, and on-device
retention terms before integration. Classify data cadence explicitly as live or near-live API,
on-demand quote, periodic edition/release (including a confirmed quarterly release if applicable),
or negotiated supplier price. Do not assume 1build or RSMeans offers live pricing or a particular
release cadence; either may be region-, release-, or term-dependent. For a quote feature, expose
the provider name, edition or retrieval date, validity window, cadence, and all provider
restrictions.

Supplier/quote integration must support manual entry by MVP. API access is planned only when
credentials, permissions, and provider terms are confirmed. Supplier and subcontractor quotes
must be stored as copies or references without silently modifying prior revisions.

Public wage and price context:

- BLS Producer Price Index: https://www.bls.gov/ppi/
- BLS PPI data: https://data.bls.gov/pdq/
- SAM Wage Determinations: https://sam.gov/content/wage-determinations

PPI series are not live construction quotes and must not be presented as bid values. SAM wage
determinations apply only to covered government contracts and the exact solicitation or
contract area; verify the applicable determination and date. Do not invent wage compliance.

### 5. Offline and credential guardrails

- Core project creation, editing, revision, reporting, and local search work offline.
- Cached provider data is usable only within license terms and only with visible source metadata.
- API keys and account tokens use OS-secure storage, not source files, settings files, logs, or
  exports.
- No credentials are ever committed to the repository.
- Failed network calls produce an explicit offline or stale-data warning.
- Telemetry is opt-in and excludes project costs, quantities, quotes, client names, and credentials
  unless the user approves a clearly described specific export.

## Planned work

- PDF and spreadsheet import for takeoffs and vendor quotes.
- Drawing measurement and takeoff tools.
- Named assemblies and reusable item libraries.
- Labor, equipment, and productivity configuration.
- Tax and trade-specific markups with jurisdiction overrides.
- Bid-day alternate, allowance, and option analysis.
- Subcontractor and supplier comparison workflows.
- Export to estimating, accounting, and document formats.
- Optional encrypted cloud backup or team synchronization.
- Provider plugins behind a source/credential abstraction.
- Formal report templates and digital signatures.
- PPI-based escalation trend views, never presented as quotes.
- Project or organization data retention policies.

## Deferred

- AI-generated scope or quantity claims.
- Autonomous bid submission.
- Automated code compliance certification.
- Remote live bidding or procurement.
- Claims that the app produces a guaranteed or "compliant" estimate.

## Financial and reporting precision

- Use decimal arithmetic for currency and configurable rounding.
- Reconcile subtotals by component and preserve the calculation basis.
- Show labor, material, equipment, subcontract, markup, tax, contingency, escalation, allowance,
  and exclusion totals separately.
- Report cost basis date and all source revisions.
- Never claim an accuracy percentage or expected range unless supported by project-specific
  evidence and a disclosed method.
- Do not claim regulatory or code compliance. The app can flag that a check or source may apply;
  a qualified professional or governing authority determines applicability.

## Delivery order

1. Model and local persistence
2. Project, revision, and source-traceability workflow
3. Manual quantities and cost components
4. Markups, tax, contingency, exclusions, and reconciliation
5. Readable reports and exports
6. Optional provider integrations behind confirmed licenses
7. Takeoff, quotation, real-time collaboration, and cloud features
