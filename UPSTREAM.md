# Upstream relationship

ARSPaint is a fork of [Pinta](https://github.com/PintaProject/Pinta), a GTK
image editor descended from Paint.NET 3.0. ARSPaint keeps almost all of
Pinta and adds a workflow layer on top (see `docs/architecture.md`). It does
not claim authorship of Pinta or Paint.NET's original code — see
`license-mit.txt` and `license-pdn.txt`, both preserved unchanged at the repo
root.

## Upstream revision

- Upstream project: `PintaProject/Pinta`
- Remote name: `pinta-upstream` (`https://github.com/PintaProject/Pinta.git`)
- Original fork point: tag `3.1.2` = commit `b3df1e57` ("Add release notes
  for 3.1.2"). That tag sits on Pinta's `release-3.1` branch; its merge-base
  with Pinta `master` is `85bf2ebb`.
- Last synced: Pinta `master` at `774b7a0d` ("Fix typo", 2026-12-16), merged
  in merge commit `dc3f8da2`. This brings in the .NET 10 migration
  (`2aa61494`, "Upgrade to .NET 10") and 546 upstream commits after the
  merge-base.
- Why `master` and not a tag: when the sync happened, Pinta had no release
  newer than `3.1.2`. `3.1.2` still targets .NET 8, which went out of support
  on 2026-11-10, and the .NET 10 migration is only on `master`. Every
  functional fix from the 3.1.1/3.1.2 release branch is also cherry-picked
  on `master`.

## Branch layout

```
master          <- ARSPaint (Pinta-based v2) — rooted in Pinta history
legacy-rust     <- old Rust/egui prototype, frozen (also tag arspaint-v1-rust)
arspaint-v2     <- old name for the v2 line, now the same as an earlier master
pinta-upstream/master (remote only) <- Pinta, merged in periodically
```

ARSPaint's `master` keeps Pinta's full commit history. Upstream syncs are
real merge commits, so `git log --first-parent master` shows only ARSPaint
commits and sync merges.

## ARSPaint-specific modifications (as of the 774b7a0d sync)

New files (Pinta has nothing at these paths):

- `Pinta.Core/Ars/ArsCommandRegistry.cs`: the command registry and
  single-key dispatch.
- `Pinta.Core/Ars/LayerRole.cs`, `LayerRoleStore.cs` and
  `SetLayerRoleHistoryItem.cs`: semantic layer roles
  (Reference/Ink/Color/Shade). They are stored in a side table keyed by
  `UserLayer`, and setting a role can be undone.
- `Pinta.Gui.Widgets/Ars/AbyssDarkTheme.cs` and
  `Pinta.Resources/Resources/style-abyss-dark.css`: the Abyss dark palette.
- `Pinta.Gui.Widgets/Ars/ArsKeyboardLayer.cs`: the I/V tool bindings and the
  Tab canvas-only toggle.
- `Pinta.Gui.Widgets/Ars/LayerRoleActions.cs`: the layer-role actions and
  the "Layer Role" submenu.
- `tests/Pinta.Core.Tests/Ars/*`: tests for the registry and the roles.
- `UPSTREAM.md`, `docs/architecture.md`, `docs/legacy-arspaint.md` and
  `docs/testing.md`.

Edits to Pinta files (each is marked with an `ARS:` comment where it is
code):

| File | Change |
|---|---|
| `Pinta/MainWindow.cs` | app name/window title "ARSPaint"; `AbyssDarkTheme.Initialize()` after `LoadCssStyles()`; ARS key dispatch in `HandleGlobalKeyPress` after Pinta's tool shortcuts; `LayerRoleActions`/`ArsKeyboardLayer` registration after the Preferences menu section |
| `Pinta/Main.cs` | `RootCommand` description "ARSPaint" |
| `Pinta/Actions/Help/AboutDialogAction.cs` | About dialog branding, website/issue URLs, "ARSPaint is based on Pinta." line |
| `Pinta.Core/Managers/WorkspaceManager.cs` | window title suffix "ARSPaint" |
| `Pinta.Core/ImageFormats/OraFormat.cs` | read/write the optional `arspaint-role` layer attribute in `stack.xml` |
| `Pinta.Gui.Widgets/Widgets/Layers/LayersListViewItemWidget.cs` | role badge in `LayersListViewItem.Label`; "Layer Role" section in the layer context menu |
| `Pinta.Resources/ResourceManager.cs` | `LoadAbyssDarkCssProvider()` (uses upstream's `GetBytesFromAssembly`) |
| `Pinta.Resources/Pinta.Resources.csproj` | embed `style-abyss-dark.css` |
| `readme.md` | ARSPaint introduction; extra Windows command-line build/test notes |
| `.gitignore` | ignore files left over from the legacy Rust tree |

Packaging (installers, snap, `xdg/` desktop files, app ID
`com.github.PintaProject.Pinta`) is still upstream's, unchanged.

## How to resync

```bash
git remote add pinta-upstream https://github.com/PintaProject/Pinta.git  # once
git fetch pinta-upstream master --tags
git switch -c dev/upstream-sync master
git merge --no-ff pinta-upstream/master   # or a newer release tag, e.g. 3.2
```

Then:

1. Conflicts in files ARSPaint has never touched (`po/*`, workflows,
   installers, version files): take upstream's version
   (`git checkout --theirs -- <file>`).
2. Conflicts in the files in the table above: keep upstream's structure and
   put the ARS hook back on top of it. Don't take either side wholesale.
   `git diff <last-sync>..master -- <file>` shows exactly what ARSPaint
   added.
3. Run `dotnet build Pinta.sln` and `dotnet test Pinta.sln`. The ARS tests
   are in `tests/Pinta.Core.Tests/Ars`.
4. Do a manual GUI smoke test (see `docs/testing.md`) before merging into
   `master`.

Merge, don't rebase: the branch keeps Pinta's history and shares it with
anyone who builds on it. Rebasing onto each upstream would rewrite public
history. Prefer a tagged Pinta release once one exists that is newer than
the last sync. Otherwise use `master` at a commit where CI passes.

## Likely conflict hotspots

1. **`Pinta/MainWindow.cs`**: upstream keeps reworking menu setup and key
   handling. The ARS hooks are additive calls.
2. **`LayersListViewItemWidget.cs`**: upstream ported it to the gir.core
   subclass-init style during this sync window. The ARS change is the
   `Label` getter and one menu section.
3. **`Pinta.Resources/ResourceManager.cs`**: refactored upstream during this
   window. The ARS change is one additive method.
4. **`Pinta.Core/ImageFormats/OraFormat.cs`**: the `arspaint-role`
   round-trip.
