# Changelog

All notable changes to Pure.Diagram.RelationalModel.HashCodes are documented here.

Format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

---

## [0.1.0-preview.3.0.0] — 2026-12-21

### Changed

- **Breaking:** Updated `Pure.HashCodes` to `3.0.0`, which hashes strings as UTF-16
  code units, so every hash value changes. All three hash types produce different
  bytes than before. Persisted hashes must be recomputed.
- **Breaking:** `DiagramRelationalModelHash`, `DiagramSeriesRelationalModelHash` and
  `DiagramTypeRelationalModelHash` now throw `NotSupportedException` from `Equals`,
  `GetHashCode` and `ToString`. Before, `Equals` with another type or `null` returned
  `false` and `ToString` returned the type name. Compare hashes byte by byte with
  `SequenceEqual`.

## [0.1.0-preview.2.0.0] — 2026-12-17

### Changed

- **Breaking:** `DiagramSeriesRelationalModelHash` now includes the series `Color` (a `#RRGGBB`
  hex string), folded in after `Source`. Hashes produced for the same series differ from
  earlier versions.
- **Breaking:** Every field-by-field `DiagramSeriesRelationalModelHash` constructor takes a
  trailing `color` argument, as a raw `IString` or a pre-computed `IDeterminedHash`. The
  previous four-argument constructors were removed.
- Updated `Pure.Diagram.RelationalModel.Abstractions` to `0.1.0-preview.3.0.0`.

## [0.1.0-preview.1.1.0] — 2026-11-11

### Added

- Support for .NET 11 (`net11.0` target framework).

### Changed

- Updated `Pure.Diagram.RelationalModel.Abstractions` to `0.1.0-preview.2.1.0` and
  `Pure.HashCodes` to `2.2.0`.

## [0.1.0-preview.1.0.0] — 2026-04-19

### Changed

- **Breaking:** `SeriesRelationalModelHash` renamed to `DiagramSeriesRelationalModelHash`,
  with its model constructor now accepting `IDiagramSeriesRelationalModel`.

## [0.1.0-preview.0.2.0] — 2026-04-06

### Added

- Additional constructor overloads on `DiagramRelationalModelHash`,
  `DiagramTypeRelationalModelHash`, and `SeriesRelationalModelHash` accepting any
  combination of raw field values and pre-computed `IDeterminedHash` instances.

### Changed

- The all-hashes constructors on `DiagramRelationalModelHash` and
  `DiagramTypeRelationalModelHash` are now public (previously private).

## [0.1.0-preview.0.1.0] — 2026-03-23

Initial release.

### Added

- `DiagramRelationalModelHash` — deterministic hash for a diagram entity
  (`Id`, `Title`, `Description`, `TypeId`), implementing `IDeterminedHash`.
- `DiagramTypeRelationalModelHash` — deterministic hash for a diagram type
  entity (`Id`, `Name`).
- `SeriesRelationalModelHash` — deterministic hash for a diagram series
  entity (`Id`, `DiagramId`, `Label`, `Source`).
