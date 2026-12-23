# AGENTS.md

This repository contains documentation for a future local-first construction estimating desktop
application. It does not establish that implementation features exist.

## Work rules

- Keep the default scope U.S. building construction, but preserve project-specific region,
  jurisdiction, adopted code editions, tax, procurement, and currency choices.
- Do not edit README, source code, project files, or git metadata unless an explicit future task
  directly requests it.
- Do not claim that an implementation, provider integration, or compliance check exists unless
  the repository can verify it.
- Keep future implementation in the domain's `MVP`, `Planned`, and `Deferred` terminology:
  roadmap items are requirements, not completed features.
- Make estimates traceable to source records or explicit assumptions. Preserve immutable revision
  snapshots.
- Separate labor, material, equipment, subcontract, markup, tax, contingency, allowance,
  exclusion, and other cost components.
- Separate UniFormat/MasterFormat classifications, building/regulatory codes and jurisdiction,
  and project or organization cost codes.
- Never describe a code check or estimate as compliant or guaranteed. Never invent an accuracy
  percentage or bid status.

## Cost-source rules

- Commercial estimating data requires current license and API/export/caching terms.
- 1build and RSMeans/Gordian are not assumed to be live; verify source date and provider terms.
- Supplier quotes and negotiated accounts take precedence for their exact scope only; record
  validity, freight, tax, quantity, and location.
- BLS PPI is trend/statistical context, not a live quote.
- SAM wage determinations apply only when a project and solicitation require them; verify the
  exact determination and date.
- Store provider edition, retrieval date, effective date, URL/document reference, and restrictions.

## Security and precision

- Core estimating must be designed for offline use.
- Store API keys and OAuth tokens only in OS-secure storage.
- Never commit or log credentials, sensitive project exports, provider secrets, or telemetry
  containing quantities/prices.
- Use decimal currency calculations and reconcile report totals.
- UI, provider, and data changes must include focused tests and acceptance criteria.

## Authoritative references

- .NET: https://dot.net/
- Avalonia: https://avaloniaui.net/
- CSI MasterFormat: https://www.csiresources.org/standards/masterformat
- CSI UniFormat: https://www.csiresources.org/standards/uniformat
- ICC codes: https://codes.iccsafe.org/
- 1build: https://www.1build.com/
- RSMeans: https://www.rsmeans.com/
- BLS PPI: https://www.bls.gov/ppi/
- SAM wages: https://sam.gov/content/wage-determinations
