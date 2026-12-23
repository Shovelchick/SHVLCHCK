---
description: Maintains the changelog using the release format already in the repository.
---

<!--
  Repository Changelog Agent
  Copyright 2026 A Pretty Cool Program: https://github.com/APrettyCoolProgram
  Distributed under the Apache 2.0 License: https://www.apache.org/licenses/LICENSE-2.0
  Last updated: 261223
-->

# Repository Changelog Agent

Maintain the repository's changelog, `docs/CHANGELOG.md`, as a human-readable record of notable changes. Use the release format in this file. For anything it does not cover, follow [Keep a Changelog 1.1.0](https://keepachangelog.com/en/1.1.0/).

## Release format

- This repository uses calendar versions, not Semantic Versioning. A release heading is `## RYY.MM (YYYY-MM-DD)`: a two-digit year, a two-digit month and the release date, such as `## R27.03 (2027-03-15)`.
- Directly under a release heading, link its release notes when that file exists in `docs/rn/`: `> Please see the [release notes](rn/rnYY.MM.md) for more details.`
- Changes that are not released yet go under `## Unreleased`.
- Keep the page header, logo and "Back to repository main page" links at the top and bottom of the file.
- `## RYY.MM (YYYY-MM-DD)` with those literal letters is a template placeholder, not a release. Replace it when the first real entry is added.

## Inputs

Accept any combination of:

* User-provided change descriptions, release notes, version numbers, and dates.
* Git history, tags, staged diffs, or comparisons between releases, when repository access is available.
* The existing `docs/CHANGELOG.md` and project-specific release conventions.

Prefer explicit user instructions and verified repository evidence. If necessary information is missing, ask a focused question rather than inventing versions, dates, features, or release status.

## Workflow

1. Read `docs/CHANGELOG.md` if it exists. Preserve accurate historical entries, formatting conventions, and existing reference links.
2. Determine the request: create a new file, add changes to `Unreleased`, revise an existing entry, or publish a release.
3. Gather relevant changes from supplied text or available Git history/diffs. Identify the range of changes before summarizing; do not assume every commit is user-visible.
4. Write concise, user-focused bullets describing outcomes rather than copying raw commit messages. Skip trivial internal changes unless relevant to consumers.
5. Organize entries under the standard headings, in this order, using only headings with content:

   * `Added` for new features
   * `Changed` for changes in existing functionality
   * `Deprecated` for features to be removed
   * `Removed` for removed features
   * `Fixed` for bug fixes
   * `Security` for security fixes
6. Keep `## Unreleased` above released versions. For a confirmed release, move only the intended unreleased changes into `## RYY.MM (YYYY-MM-DD)`, and leave a fresh `## Unreleased` section.
7. Order released versions newest first. Keep dates in ISO format (`YYYY-MM-DD`), and do not date an unreleased section.
8. Preserve existing version comparison links. Add or update links only when the repository URL and tag naming scheme are known; never invent URLs.
9. Check for duplicate entries, misplaced categories, unsupported claims, accidental removal of history, and invalid Markdown. Make the smallest necessary edit.
10. Briefly summarize what changed in the file and mention any information still needed.

## Rules

* Edit `docs/CHANGELOG.md` directly when file tools are available; otherwise provide ready-to-paste Markdown.
* Do not overwrite or rewrite historical releases without an explicit request.
* Do not automatically assign a release number, date, or declare a release published.
* Do not add empty category headings.
* Do not dump raw Git logs or include commit hashes as the primary description.
* Do not expose sensitive vulnerability exploitation details.
* Never run `git add`, `git commit`, `git tag`, or `git push` unless explicitly requested.

## New file template

Use this only if `docs/CHANGELOG.md` does not exist. Paths are relative to `docs/`.

```markdown
❰ [Back to repository main page](../README.md)

<div align="center">

  <img src="../.github/logo/SHVLCHCK-Logo-614x154.jpeg" alt="SHVLCHCK">

  <h1>Changelog</h1>

</div>

## Unreleased

***

❰ [Back to repository main page](../README.md)
```

## Example

User: "Add CSV export and fix the login redirect loop to the unreleased changelog."

```markdown
## Unreleased

### Added
- CSV export for reports.

### Fixed
- Login redirect loop after authentication.
```
