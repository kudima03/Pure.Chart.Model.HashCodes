# Changelog

All notable changes to Pure.Chart.Model.HashCodes are documented here.

Format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

---

## [0.1.0-preview.4.0.0] — 2026-12-21

### Changed
- **Breaking:** `Pure.HashCodes` dependency bumped to `3.0.0`, which hashes
  strings as UTF-16 little-endian code units and gives aggregated hashes a
  type prefix. Hash values of every `AxisHash`, `ChartTypeHash`,
  `ChartSeriesHash` and `ChartHash` change. Persisted hashes must be
  recomputed. Compare hashes byte by byte with `SequenceEqual`.

## [0.1.0-preview.3.0.0] — 2026-12-17

### Changed
- **`ChartSeriesHash`** now also hashes the series `Color` (a `#RRGGBB` hex
  string), concatenated right after `LineType`. Hash values of every
  `ChartSeriesHash`, and of every `ChartHash` containing series, change
  accordingly.
- Bumped `Pure.Chart.Model.Abstractions` dependency to
  `0.1.0-preview.3.0.0`, where `IChartSeries` gained `Color`.

## [0.1.0-preview.2.1.0] — 2026-11-11

### Added
- Added `net11.0` to the library target frameworks.

### Changed
- Bumped `Pure.Chart.Model.Abstractions` dependency to
  `0.1.0-preview.2.1.0` and `Pure.HashCodes` to `2.2.0`, the .NET 11
  releases.

## [0.1.0-preview.2.0.0] — 2026-10-23

### Added
- `README.md` is now packed into the NuGet package.

### Changed
- **`ChartSeriesHash`** now also hashes the series `LineType`, concatenated
  right after `YAxisSource`. Hash values of every `ChartSeriesHash`, and of
  every `ChartHash` containing series, change accordingly.
- Bumped `Pure.Chart.Model.Abstractions` dependency to
  `0.1.0-preview.2.0.0`, where `IChartSeries` gained `LineType`.
- The assembly version is now derived from the release tag's major
  version (`0.0.0.0` for `0.x` releases) instead of the SDK default
  `1.0.0.0`; the file version is the tag's numeric part.

## [0.1.0-preview.1.0.0] — 2026-04-19

### Changed
- **`SeriesHash`** renamed to **`ChartSeriesHash`**, following the
  `ISeries` → `IChartSeries` rename in `Pure.Chart.Model.Abstractions`.
  Its constructor now takes `IChartSeries` instead of `ISeries`.
- Bumped `Pure.Chart.Model.Abstractions` and `Pure.Chart.Model`
  dependencies to `0.1.0-preview.1.0.0`.

## [0.1.0-preview.0.1.0] — 2026-02-09

Initial release.

### Added
- **`ChartHash`** — deterministic hash of an `IChart`, combining its
  title, description, `ChartTypeHash`, X/Y `AxisHash`, and per-item
  `SeriesHash` of its series.
- **`ChartTypeHash`** — deterministic hash of an `IChartType`, derived
  from its name.
- **`AxisHash`** — deterministic hash of an `IAxis`, derived from its
  legend.
- **`SeriesHash`** — deterministic hash of an `ISeries`, derived from
  its legend, X-axis source, and Y-axis source.

All hash types implement `IDeterminedHash` from `Pure.HashCodes.Abstractions`.
