# construction-estimator

A desktop shell for a future preconstruction estimating application. The name is a placeholder.
The interface takes inspiration from the Graphite theme and workspace layout of
[Fetchly App](https://github.com/o0lp/fetchly-app).

This is a **skeleton**, not an estimating tool yet: projects, calculations, takeoff, pricing and
saving are not implemented. Do not use it to prepare bids.

## Run

Install the .NET 10 SDK and the normal desktop dependencies for your platform, then run:

```sh
dotnet restore src/ConstructionEstimator.Desktop/ConstructionEstimator.Desktop.csproj
dotnet run --project src/ConstructionEstimator.Desktop/ConstructionEstimator.Desktop.csproj
```

The Avalonia desktop app targets Windows, macOS and Linux. Platform packaging, installers and
updates have not been implemented.

See [the roadmap](docs/ROADMAP.md) and
[development playbook](docs/DEVELOPMENT_PLAYBOOK.md) for the planned product,
data sources and engineering guardrails.