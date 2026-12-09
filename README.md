# dc-spice

[![CI](https://github.com/fortrania/dc-spice/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/fortrania/dc-spice/actions/workflows/ci.yml)

> Initialized with <https://github.com/dracocephalum/dc-agentics>. The
> choices made, and the toolkit commit, are in
> [`.agentics.yaml`](.agentics.yaml); open items are in [`TODO.md`](TODO.md).

An unofficial, pure managed .NET port of NASA's SPICE Toolkit, with no
native binaries: the toolkit's FORTRAN 77 sources are translated to C# by
[Fortrania](https://github.com/fortrania/dc-fortrania), a translator
and runtime library this repository takes as packages, and a managed
library is written over the translation. It is not a product of NASA, of
Caltech/JPL or of NAIF, the Navigation and Ancillary Information Facility
that maintains the toolkit, and NAIF does not support it. The repository is
part of the [Fortrania organization](https://github.com/fortrania), with
the translator and the other libraries translated with it.

**Status: the translation works and is committed, and nothing is
released.**

- **Translated:** the toolkit's main library, its support library, its
  own test program and its utility programs, N0067, by Fortrania's build
  package and a plugin of this repository's. The translation is in `libraries/toolkit`, and a
  build compiles it as it lies.
- **Checked:** the test program agrees, family by family, with the
  reference compiler's build of the same sources, and each utility
  program, run by hand on inputs of ours, prints and writes what that
  build's does.
- **Built by a pipeline:** every change to the default branch is built,
  compared with the reference compiler's build, and packed as a
  development version, `67.0.0-ci.` and the run's number, which is kept
  private in the host's registry.
- **Not yet:** the managed library, and a release. Each version
  published here will begin with the toolkit's number, 67 for N0067;
  [`ROADMAP.md`](ROADMAP.md) has the order and [`PENDING.md`](PENDING.md)
  the rule.

## Support

Questions, faults and requests about this port go to this repository's
[issues](https://github.com/fortrania/dc-spice/issues), and only there.
NASA, Caltech/JPL and NAIF have no part in it and do not support it, so
please do not contact them about it, even where a fault looks like the
toolkit's: what the translation does is this repository's to answer for.
A fault that is the original toolkit's, shown with NAIF's own build of it,
is NAIF's to hear of by its own channels.

**The translation is faithful, and keeps the toolkit's own text.** The
comments and the messages of the original are carried over as they were
written, the names and addresses of its authors and the advice to
contact NAIF among them: a translated program prints what the original
prints. They are kept because they are the original's, and are no advice
of this port's. For this port, the paragraph above holds.

## Building it

[`libraries/toolkit/README.md`](libraries/toolkit/README.md) has the
commands. A build compiles the translation as it is committed, and needs
none of the toolkit's sources. It needs Fortrania's packages, and those
are not yet where a build finds them:

- **Until Fortrania's first release, build its packages yourself.** The
  version this repository names, in `Directory.Packages.props`, is a
  build of Fortrania's default branch, kept on a registry that is not
  public. Fortrania's sources are public, so the packages can be made
  from them; *Building against Fortrania's sources*, below, has the
  steps.
- **The toolkit's sources are needed only to translate again.** A build
  that is asked to translate downloads them from NAIF into `cache/`,
  which git ignores, and checks them against a hash. They are never
  committed here, in whole or in part, and never republished.

### Building against Fortrania's sources

1. **Make the packages**, in a clone of
   [dc-fortrania](https://github.com/fortrania/dc-fortrania), with
   the number that follows `-ci.` in the version named here:

       BuildKind=ci BuildNumber=<number> dotnet pack libraries/core/Dracocephalum.Fortrania.slnx -c Release -o <folder>

   In PowerShell the two are set first, `$env:BuildKind = 'ci'` and
   `$env:BuildNumber = '<number>'`.
2. **Point this repository's restore at that folder**, with two files at
   its root, both of which git ignores. `nuget.local.config` is
   `nuget.config` with the folder added as a source, and the packages
   named as that source's:

       <add key="fortrania" value="<folder>" />

       <packageSource key="fortrania">
         <package pattern="Dracocephalum.Fortrania*" />
       </packageSource>

   `Build.local.props` names it as the configuration to restore with:

       <Project>
         <PropertyGroup>
           <RestoreConfigFile>$(MSBuildThisFileDirectory)nuget.local.config</RestoreConfigFile>
         </PropertyGroup>
       </Project>

3. **Restore each solution with `--force-evaluate`, once.** The lock
   files hold the hash of each package as the registry has it, and a
   package built elsewhere has another, which a restore refuses with
   `NU1403` until the lock files are written again:

       dotnet restore libraries/toolkit/Dracocephalum.Spice.Toolkit.slnx --force-evaluate
       dotnet restore tools/translation/Dracocephalum.Spice.Translation.slnx --force-evaluate

   The lock files it changes are the machine's own, and are not to be
   proposed back.

Tried on a clean copy of both repositories: the solutions then build.

## What is in here

Each category folder holds independent components, one solution each. The
**map of components lives in each category's `README.md`**; this file is the
map of categories.

| Category | What lives there | Map |
|---|---|---|
| `libraries/` | packages published to NuGet | [`libraries/README.md`](libraries/README.md) |
| `tools/` | what builds and tests this repository's products, never published | [`tools/README.md`](tools/README.md) |

## Working here

- One solution per component; **no root solution** — build the component you
  are changing.
- Build configuration is inherited from the root by every component.
- Every component has its own `README.md`: what it is, how to run it, how to
  test it.
- `agentics/` and the toolkit's shims under `.claude/skills/` are managed by
  the toolkit and replaced whole by a sync, a shim of the same name included;
  this repository's own rules live in `docs/rules/`.

## Conventions and rules

`AGENTS.md` is the index. The rules under `agentics/rules/` are the toolkit's
standard for code, tests, dependencies, pull requests, and review — for people
as much as for agents — and a sync replaces that folder whole, so an edit
there is lost. The rules this repository adds are under `docs/rules/`, with
their own index there.

## Licence

Apache License 2.0 — see [`LICENSE`](LICENSE). Copyright 2026 Chris Har.

That covers what was written for this repository. Code translated from the
SPICE Toolkit is not covered by it: [`NOTICE`](NOTICE) states the split, and
[`DESIGN.md`](DESIGN.md), *Two licences, split by component*, explains it.
