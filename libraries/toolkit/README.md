# toolkit

NASA's SPICE Toolkit, N0067, translated from its FORTRAN 77 sources to C# by
Fortrania, and committed as it was translated.

| | |
|---|---|
| Category | `libraries/` |
| Kind | library, the toolkit's test program, and its utility programs |
| Solution | `Dracocephalum.Spice.Toolkit.slnx` |
| Projects | `src/Dracocephalum.Spice.Toolkit`, `src/Dracocephalum.Spice.TSpice`, a project for each program in `src/`, `test/Dracocephalum.Spice.Toolkit.Tests` |

## What it does

`Dracocephalum.Spice.Toolkit` is the toolkit's main library, `spicelib`,
with its support routines; `Dracocephalum.Spice.TSpice` is the toolkit's
own test program, with its test utilities, calling into the library. The
toolkit's programs each have a project named for them, and call into the
library too:

| Projects | Programs |
|---|---|
| `Brief`, `CKBrief`, `DskBrief` | summaries of SPK and PCK, CK and DSK files |
| `Commnt`, `Spacit`, `ToBin`, `ToXfr` | comments, and kernels between their binary and transfer forms |
| `MkSpk`, `MkDsk`, `MsopCK`, `SpkMerge`, `DskExp` | kernels made, merged and exported |
| `Chronos`, `FrmDiff`, `SpkDiff`, `Inspekt`, `Version` | times converted, frames and trajectories compared, events kernels queried, the toolkit's version |
| `Cookbook.Simple`, `Cookbook.States`, `Cookbook.Subpt`, `Cookbook.Tictoc` | the cookbook's example programs |

Each
project's settings file beside its project file, `*.fortrania.json`, names
the sources it is made of, and Fortrania's build package,
`Dracocephalum.Fortrania.Build`, translates them into `Generated/` in the
project's folder when a build asks it to. What it wrote is committed, and
a build that asks for nothing compiles that. The translation's plugin, in `tools/translation`,
takes part in each run: it puts the header NAIF's rules ask for into every
file, mends the few routines that hold facts of the platform their sources
were written for, and writes reports of how the translation lays out its
memory beside the translated files.

## Run it

From the repository root:

    dotnet build libraries/toolkit/Dracocephalum.Spice.Toolkit.slnx --nologo -v:q

builds every project, the library first, from the translation as it is
committed: it reads no source of NAIF's and downloads nothing.

To translate again, with a newer translator or a changed plugin:

    dotnet build libraries/toolkit/Dracocephalum.Spice.Toolkit.slnx --nologo -v:q -p:FortraniaTranslate=always

or one project of it, which translates that project and what it refers
to. A build that translates downloads NAIF's test
packages of N0067 for Linux, Windows and the Intel Mac, each into a folder
named as NAIF names it under `cache/N0067/` at the repository root, which
git ignores, and checks each against its hash in the settings. To use
copies already on the machine, link `cache/N0067` before the first build to
a folder that holds the three, `PC_Linux_64bit`, `PC_Windows_64bit` and
`MacIntel_OSX_64bit`, each an expanded `tspice.tar`. On Windows a junction
needs no administrator:

    mklink /J cache\N0067 <folder of the three expanded packages>

It translates and compiles some 2,200 program units, a few minutes.
`-p:FortraniaTranslate=ifChanged` translates only where something a
project was made from changed, and `-p:FortraniaFetch=never` reaches no
server. What it changes is committed on its own:
[`docs/rules/translated-code.md`](../../docs/rules/translated-code.md).

The library packs, as a build that is published nowhere:

    dotnet pack libraries/toolkit/src/Dracocephalum.Spice.Toolkit -c Release -o <a folder outside the repository>

which gives `Dracocephalum.Spice.Toolkit.67.0.0-dev.nupkg`, with its own
page from `PACKAGE.md`, the component's `LICENSE.md`, the Apache License's
text and the root `NOTICE`. A package is never committed.

The toolkit's tests run from `tools/translation`'s test runner, which
builds the test program, or from the program itself:

    dotnet libraries/toolkit/src/Dracocephalum.Spice.TSpice/bin/Debug/net10.0/Dracocephalum.Spice.TSpice.dll

A program runs the same way, with the arguments NAIF's own takes:

    dotnet libraries/toolkit/src/Dracocephalum.Spice.Brief/bin/Debug/net10.0/Dracocephalum.Spice.Brief.dll -h

On Windows a text kernel is to have that system's line ends, as NAIF's
build there asks too.

## Configuration

Fortrania's packages are read as `Directory.Packages.props` names them,
from the host's registry while they are `-ci.` versions;
[`TODO.md`](../../TODO.md) has what a machine needs for it.

## Notes

- **The translation is committed, and never edited by hand.**
  `Generated/` and each project's summary are the translator's and the
  plugin's. The sources are never committed:
  [`docs/rules/translated-code.md`](../../docs/rules/translated-code.md).
- **The test project holds two tests**, that the translation compiles
  and runs where it is built. What the toolkit computes is checked by its
  own test program, run by `tools/translation`'s test runner; `PENDING.md`,
  *Three components, and every project of the toolkit translated*, has
  what is to become of the two.
- **The programs compile, and are not yet checked** against the
  reference compiler's build: [`TODO.md`](../../TODO.md). Two have units
  from Windows' copy of the sources on that system, `Inspekt` for the
  editor it starts and `MkDsk` for the number of vertices it allows.
- **Two sets of terms**, file by file: [`LICENSE.md`](LICENSE.md).
- **The plugin is referenced by project across components**, a workaround
  [`TODO.md`](../../TODO.md) lists.
