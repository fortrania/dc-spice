# translation

What the SPICE Toolkit's translation needs beyond translating, as a plugin of
Fortrania's, the runner of the toolkit's test families, and the comparison
of the translation with the reference compiler's build.

| | |
|---|---|
| Category | `tools/` |
| Kind | tool |
| Solution | `Dracocephalum.Spice.Translation.slnx` |
| Projects | `src/Dracocephalum.Spice.Translation`, `test/Dracocephalum.Spice.Translation.Tests`, and `src/Dracocephalum.Spice.TestRunner` and `src/Dracocephalum.Spice.Parity`, which are in no solution |

## What it does

`Dracocephalum.Spice.Translation` is a plugin of Fortrania's,
`SpicePlugin`, which each project of `libraries/toolkit` refers to and
Fortrania calls while it translates the project. Before the files are
written it puts the header NAIF's rules ask for into every one, makes each
platform's copy of `ZZPLATFM` report the compiler as Fortrania and the byte
order and line ending of the machine and program it runs in, and makes
`CHBASE` return the base the runtime's characters give. A file not as a
rewrite expects stops the translation with an error at that file, before
anything is written. The header names the
toolkit by the version its sources give in `TKVRSN`, and once the files
are written the plugin keeps the same number as the first part of the
repository's version, in `libraries/Toolkit.props`.

## Run it

    dotnet build Dracocephalum.Spice.Translation.slnx --nologo -v:q
    dotnet test  Dracocephalum.Spice.Translation.slnx

The plugin runs when a project of the toolkit builds:
[`libraries/toolkit/README.md`](../../libraries/toolkit/README.md) has how.
What the plugin writes is what Fortrania compares with the files on disk, so
a change to a rewrite reaches the files it changes at the next build, with
nothing forced.

Once the files are written it also writes three reports beside them, in
each project's `Generated/`, and prints the deepest procedures of the
project and the count of the other two into the build's output:

- `stack-use.tsv`: for every procedure, what its own method takes from the
  stack, what its deepest chain of calls takes, and the chain;
- `unaligned.tsv`: every variable `EQUIVALENCE` places off its type's
  alignment, which is a question on 32-bit ARM;
- `widened.tsv`: every call that passes a 4-byte number where the procedure
  takes an 8-byte one, which may then be read at an address that is no
  multiple of 8.

## Run the test families

`Dracocephalum.Spice.TestRunner` runs the families of the toolkit's test
program without its main program. It refers to the test program's project
in `libraries/toolkit`, and is in no solution, since it runs for a minute
and more and is no test the platform finds. From
the repository root:

    dotnet run -c Release --project tools/translation/src/Dracocephalum.Spice.TestRunner -- --quick

With no arguments it runs all 400 families, each in an instance of its own
with its files in memory, as many at once as there are processors, and
prints what each failed family wrote. It leaves nothing on disk.

| Argument | What it does |
|---|---|
| a family's name, any number | runs only those |
| `--quick` | leaves out the families in `slow-families.txt` |
| `--disk` | keeps files on disk in the working folder and runs one family after another, as the test program does; run it in an empty folder |
| `--local-buffers <balanced\|stack\|arena>` | where procedures keep their local buffers: `balanced` when left out, the large ones in the context's arena and the rest on the stack; `stack` and `arena` put all of them in the one place |
| `--stack-size <kb>` | the stack each family's thread is given, in kilobytes; 16 MB when left out |
| `--jobs <n>` | how many families run at once |
| `--times <file>` | writes each family's result and time, tab-separated |
| `--verbose` | prints each family as it ends |
| `--list` | lists the families and runs none |

The exit code is 0 when every family passed, 1 when one failed, and 2 for
a command line it cannot read or a family it does not know. The
toolkit's own program, built from `Dracocephalum.Spice.TSpice` and run on
disk, stays the full check.

## Compare with the reference compiler's build

`Dracocephalum.Spice.Parity` is a program of this repository's,
`fortran/parity.pgm`, which calls some 25 of the toolkit's routines over
40 epochs and prints 8,604 values to 17 significant digits. Its project
translates it as it builds, against the test program's project for the
test utilities that make its kernels; like the runner, it is in no
solution. Its script runs the translation, builds the program natively with
gfortran without optimization and at `-O2`, and compares the outputs byte
for byte. At `-O2` the compiler is told `-ffp-contract=off` and
`-fno-tree-vectorize`, without which its output depends on the processor
and the system it targets: `DESIGN.md`, *The translation is checked
against the reference compiler's build*. From the repository root:

    dotnet build tools/translation/src/Dracocephalum.Spice.Parity -c Release --nologo -v:q
    sh tools/translation/src/Dracocephalum.Spice.Parity/parity.sh

Everything it makes is under `cache/parity/`, which git ignores: the
translation's output, made again on every run, and each native build with
its output, made once, about three minutes each, and kept until its folder
is removed. The native build takes the toolkit's sources from
`cache/N0067`, as the translation does, and on Windows Windows' copy of
`ZZPLATFM`, so that the text kernels it writes are read back.

A machine without gfortran, or without the toolkit's sources, compares
with the native outputs that are kept,
`reference/<system>-<processor>/gfortran-<level>.txt` beside the script:
`reference/windows-x64/gfortran-O2.txt` for one. Each begins with lines
that say what made it, the toolkit, the compiler and its target, the
options and the system, and is written by the script and never by hand:

    sh tools/translation/src/Dracocephalum.Spice.Parity/parity.sh --keep

- **One folder for each system and processor**, since what the
  mathematical library gives to the last digit is the system's.
  Windows', Linux's and FreeBSD's are kept. A system that has none kept
  is skipped and said so, and the script fails for it, until someone
  runs `--keep` there.
- **The pipeline makes Linux's.** The workflow `parity.yml`, started by
  hand, downloads NAIF's sources on a runner, builds them with the
  reference compiler and leaves the two outputs as an artifact, which a
  pull request commits. Called by the other pipelines it compares only,
  with what is kept, and needs neither the compiler nor the sources.
- **Kept again when what they came from changes:** a new toolkit, a
  change to `fortran/parity.pgm`, or a compiler whose output differs. A
  machine that has the compiler says when its own build no longer prints
  what is kept.
- **Compared line by line**, without regard to how a line ends, since git
  checks a text file out as each machine asks; `.gitattributes` keeps
  them with one line ending in the repository.

The exit code is 0 when every output compared is the same, 1 when one
differs, 2 when something needed is missing or a native build fails, and
3 when none differs and a level of optimization had nothing to be
compared with.

## Configuration

The plugin is written against Fortrania's translator package,
`Dracocephalum.Fortrania`, in the version `Directory.Packages.props` names,
which is the one the toolkit's build package runs. While that is a `-ci.`
version it comes from the host's registry and not from nuget.org, through
two files at the repository root that git ignores; without them a restore
fails with `NU1101`. [`TODO.md`](../../TODO.md) has what a machine needs for
it.

## Notes

- The plugin sets `EnableDynamicLoading`, so that Roslyn, which the rewrites
  read the translated code with, is copied beside it, where Fortrania's
  loader finds it.
- What the plugin changes says so in each file's header, and is the only
  change a translated file ever has: [`docs/rules/translated-code.md`](../../docs/rules/translated-code.md).
