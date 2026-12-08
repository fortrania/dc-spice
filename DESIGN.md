# Design

Why the repository is shaped the way it is. Type comments say what the code
does; this page holds the decisions a reader could not infer from it.

## Translated code is committed, and it is an intermediate product

The library is produced in three steps:

    FORTRAN 77 sources  --translator-->  C# sources  --compiler-->  NuGet package
    (never in this repository)           (committed)                (what is published)

The middle step is committed. A change to the translator then shows
up in review as a diff in exactly the routines it affects, a build needs
neither the original sources nor a translator run, and anyone can read
what the published assembly was compiled from. It lies in each project's
folder of `libraries/toolkit`, where the build package makes it.

- **A build compiles it and translates nothing**, unless asked:
  `FortraniaTranslate` is `never` for every project of the component,
  from `libraries/Toolkit.props`, so a build on any machine reads no
  source of NAIF's and downloads nothing. Translating again is
  `-p:FortraniaTranslate=ifChanged` or `always`, and is committed on its
  own, with the translator's version in the message.
- **It is the same bytes on every machine.** `.gitattributes` keeps the
  translation's line ends as the translator writes them, so a build that
  is asked to translate finds nothing changed in what it has just
  checked out; and marks it as generated, so the host folds its changes
  away.
- **One line of it is named in `.gitleaksignore`**, a kernel keyword in
  an example of NAIF's own that the secret scan takes for a key.

It is still machine output, and it is not the product: the package
compiled from it is, with the hand-written API over it. How it is treated,
never edited by hand and kept in components of its own, is
[`docs/rules/translated-code.md`](docs/rules/translated-code.md).

## Each project of the toolkit translates its own sources, when a build asks

A project of `libraries/toolkit` is a project file of ours with a settings
file beside it, `*.fortrania.json`, naming the sources it is made of, and
Fortrania's build package, `Dracocephalum.Fortrania.Build`, which translates
them into the project's `Generated/` when a build asks for it, under the
project's assembly name; asked with `ifChanged`, only where something it
was made from changed. A build that asks for nothing compiles what is
committed: *Translated code is committed, and it is an intermediate
product*, above. A project the translation calls into is a `ProjectReference`, and
the translation reads what it needs of it from the summary its assembly
carries, so the test program is translated against the library as it was
built. Fortrania's `DESIGN.md`, *A project translates its FORTRAN as it
builds*, has the mechanism.

- **The project files are ours, and so is anything else not translated.**
  The licence's metadata, the reference to the build package and the
  version are things only this repository knows, so nothing of the
  translator's writes a project file here. Each is made as any other is, by
  the repository's procedure for a new project, and builds with every
  check: [`docs/rules/translated-code.md`](docs/rules/translated-code.md),
  *Building it*. A partial class of ours beside the translation is allowed
  where it has to reach what a translated class keeps to itself; it lies in
  a folder of its own beside `Generated/` and says so in its header, and
  the managed library in `libraries/core` stays the place for everything
  that can be done from outside.
- **A settings file per project, beside it, and not one at the root.** The
  settings file a build translates is the project's own, so a project is
  moved or copied with what it is made of; each names the folder of NAIF's
  sources by the same variable, with the address and hash it is fetched
  from when it is not there.
- **What the translation needs beyond translating is a plugin's**,
  `tools/translation`'s, which each project refers to as Fortrania's
  plugins are referred to, and which changes the files before they are
  written: what it makes is what is compared with the files on disk, so a
  changed rewrite reaches the files it changes at the next build. It is
  referred to across components by project, the recorded workaround, since
  it is built with the repository and never published.
- **The component has a solution**, which the pipeline builds as it
  builds every other: it compiles the translation and needs no source of
  NAIF's. The test runner, which runs for a minute and more, is in none.

## Two licences, split by component

Hand-written work is under the Apache License 2.0: the translation tool, the
managed library, tests and documents. Translated code is not.
It derives from NASA's SPICE Toolkit, which has no open-source licence and
is governed by the rules NAIF publishes for it, so it stays under those
rules.

The split is by component first. A component that holds no translated code
is covered by the root [`LICENSE`](LICENSE) and [`NOTICE`](NOTICE). A
component that holds some has its own `LICENSE.md`, and within it the split
is by a file's first lines: what begins with the header the translator
writes is the toolkit's, and every other file, a project file or a partial
class of ours, is the repository's. The header is never missing, since the
translator writes it on every file, so a reader, or a tool, can always tell
which terms apply. It was by folder alone until the project files became
ours, written by the repository's procedure for a new project and not by the
translator.

**What a file's first lines say.** A translated file carries
`SPDX-License-Identifier: LicenseRef-NAIF-Rules`, the form for terms that
have no identifier of their own, and then what it was made from and of
which toolkit, that it is no product of NASA, Caltech/JPL or NAIF, and
that questions go to the repository it is kept in. The translation's
plugin writes them on every file, and its tests hold it to that. The
component is declared in `.agentics.yaml`, under `derived-work`, so that
a scrub reads every file of the translation for the tag.

**The terms are the ones NAIF publishes, and nothing is claimed beyond
them.** The translation is distributed under NAIF's published rules,
<https://naif.jpl.nasa.gov/naif/rules.html>, and says of itself that it
is no product of NAIF's and is not supported by NAIF.
NAIF's disclaimer is quoted once, in the component's `LICENSE.md`, from
that page and with the month it was read; each translated file keeps the
one its routine carried.

**The translation is faithful, and the original's text stays as it
was.** The comments of a routine and the messages a program prints are
carried over unchanged, the names and addresses of the toolkit's authors
and the advice to contact NAIF among them: a translated program prints
what the original prints, which is what the comparison with the
reference build holds it to. The README's *Support*, the package's page
and each file's header say that this port is asked about here and not
there.

## Byte order is the format's concern, not ours

Binary kernels record their own byte order and the reference toolkit converts
when it reads one of the other order. That logic is translated with the rest,
and the .NET runtime runs on both orders, so the library relies on the two of
them rather than adding a layer of its own. What hand-written code owes is
narrower: it never assumes an order —
[`docs/rules/portability.md`](docs/rules/portability.md).

## Fortrania is a package, not a part of this repository

The translator and the runtime translated code calls are Fortrania's, which
has a repository of its own and nothing of the toolkit's in it. Here they
are three packages, `Dracocephalum.Fortrania` for the translation's
plugin, `Dracocephalum.Fortrania.Build` for translating as a project
builds and `Dracocephalum.Fortrania.Runtime` for what is translated, of
one version: a translation is written against the runtime of the
translator that made it, so the three are raised together, in
`Directory.Packages.props`. A project's file names each with no version,
so that the one list names it for every project.

A fault in the translation or in the runtime is mended there and arrives
as a newer package; nothing here works around one.

## The SPICE Toolkit's translation is a tool of its own

What the translator is told about the toolkit is in each project's
settings file, under `libraries/toolkit`, and what is done to the
translation as it is made is a plugin, in `tools/translation`. Neither is
in Fortrania: the translator knows FORTRAN, and the plugin knows SPICE.
The settings read the sources from `cache/` at the repository root, which
git ignores and the settings fill from NAIF's server, checked by hash,
when it is not there.

**The toolkit checks line endings itself, and `ZZPLATFM` decides the
check.** The runtime reads a text file whatever its line ending. The
toolkit does not
leave this to the runtime: on loading a text kernel it reads the file's
first bytes by direct access, works out which ending the file has, and
refuses the kernel when that is not the ending of the platform it says it
was built for. It says so from `ZZPLATFM`, a table of facts about the
platform, and the sources translated are the Unix variant, which expects a
line feed alone. On Windows a program ends the lines it writes with a
carriage return and a line feed, as the reference compiler's do there, so
every text kernel the test suite writes for itself was refused, and the
reference compiler's build of the same sources failed in exactly the same
places.

**Each platform's copy of the toolkit was compared with Linux's, routine by
routine.** Of the 1,483 files of the main library and 216 of the support
library, the Intel Mac's copy differs in `ZZPLATFM` alone; Windows' in 23
and 8, the Solaris on SPARC toolkit's in 17 and 2; the test utilities are
the same everywhere. Apart from `ZZPLATFM`, what differs is:

- **Limits**, the length of a file's name and how many files are open at
  once, which Linux's copy already has at the larger value and the runtime
  does not limit.
- **Characters whose code is negative**, which the runtime's never are: a
  correction for them in the routines that convert numbers between byte
  orders, and the base `CHBASE` returns, below.
- **What a compiler gives a program**, how it writes to the screen and
  ends, reads the clock and runs a command, and on SPARC its largest
  integer and largest double written with a digit fewer.
- **`STMP03`'s number of terms**, below.

None of it is the byte order. A binary kernel records its own; the
toolkit finds the machine's by storing a double over two integers and
reading which comes first (`ZZGETBFF`), the same in every copy, and
converts a file of the other order itself. The only byte order written
into a copy is the one `ZZPLATFM` reports. So what a compiler gives a
program is taken from Linux's copy everywhere, since the runtime gives it
the same on every system, and of the library only `ZZPLATFM` is taken from
each platform's copy.

One difference is not a limit. `STMP03` sums a series, and how many terms
it sums is a constant its own comment says how to choose: the fewest
after which one more changes nothing in double precision. The variant
translated sums 11, where for IEEE doubles 10 are enough and the eleventh
is some 10^-21 of the result; the Windows variant sums 10. The translation
keeps 11, which is what the reference compiler's build of the same
sources does, so that the two can be compared bit for bit. A result that
differs in its last bit from the Windows build's would differ the same way
between the toolkit's own builds.

**`ZZPLATFM` is each platform's own, and what none can know is rewritten.**
The library is translated from Linux's copy and Windows' and the Intel
Mac's of this one routine, as variants Fortrania's library chooses
between when it is made, from the system its context is on; NAIF has no
FORTRAN toolkit for Apple's own processors, so the Intel Mac's copy
serves every Mac, and any other system has Linux's. So the system and the
operating system the routine reports are NAIF's names, from NAIF's
copies. After the translation, the tool replaces three facts in every copy
with a choice made when it runs: the compiler as Fortrania, not as the
compiler a copy names; the byte order from .NET, which no copy can know on
a machine it was not written for, s390x say; and the line ending from the
context's own setting, so that the check agrees with what the program
writes. The rewrite finds each store by the values NAIF's copies hold for
it and refuses when one is not there exactly once, so a new version of the
sources that changes the routine stops the translation instead of being
half rewritten. Supplying the routine by hand was the alternative; it
would be a second copy to keep right, and a hand-written file in the
translated component, whose licence is the toolkit's.

With that, the translated test suite runs all 400 families on Windows.

**`CHBASE` is rewritten to return 256.** It is one constant: the base in
which `ENCHAR` and `DECHAR` keep a number in characters, for the sizes a
cell of characters carries in front of its elements. Its header defines it
as the first number that does not come back from `ICHAR(CHAR(n))`. The
variant translated holds 128, chosen for a compiler that read a character
above 127 as a negative number; the Windows variant holds 256, as most do.
The runtime reads a character as its byte, 0 to 255, on every platform, so
the definition gives 256 everywhere, and the rewrite stores it outright
with no choice made when the routine runs. Such a number is kept in memory
only and never written to a file, so nothing made with one base is read
with the other, and no test family depends on the value. It is the one row
under *The toolkit* in `VARIANCES.md`.

**`F_ZZASC2` and `F_DNEARP` are Windows' own on Windows.** `F_ZZASC2` is
the test of that check: it writes kernels whose lines end in each of the
three ways and expects `FURNSH` to refuse those that do not end the
platform's way. Which those are is fixed in each platform's copy of the
test, and on Windows six of Linux's expectations are the wrong way round,
for the reference compiler's build of the same sources as for the
translation; the Windows package's copy differs from Linux's in exactly
those six. `F_DNEARP`'s Windows copy has one case more, for a point on the
ellipsoid's focal set. Both are variants of the test program for
`windows`, as `ZZPLATFM` is of the library; the Intel Mac's copies of the
families are Linux's. Windows' `F_TANGPT2` is not taken: it differs only
in tolerances widened for its compiler, which a translation that agrees
with the reference build bit for bit does not need. A context told it is
on Windows writes its lines as Windows does, so the expectations agree with
what its program writes; one given a line ending against its system would
have `F_ZZASC2` expect the system's.

Of the other test families, `F_SCLK1` has four cases that each time one
series of calls against another by the clock and ask the first to take
less than half as long again as the second. What is timed is tens of
milliseconds, and the first series is also where the just-in-time
compiler compiles and then recompiles the routines called, so such a case
can fail on a run where every value it checks is right; the reference
compiler's build fails them too on some runs. `TODO.md` has what was
found.

**The families can be run without the toolkit's main program.** That
program runs all 400 in order, in one instance, in the working folder,
which takes some twenty-five minutes. The runner beside the translation tool finds the
families in the translated program and calls any of them by name, each in
an instance of its own whose files are in memory, so the families share
nothing and run side by side on as many threads as there are processors.
Most of the suite's time on disk was the disk, and of that, opening files:
the families that test the handling of many kernel files write thousands
of them and open each many times. On the machine measured, which scans a
file for viruses when it is opened, the first opening of a file after it
was written took some 28 ms whatever its size, and any other under 1 ms;
of the 517 s below, 390 s were openings, 62 s the reading of four million
records and 7 s the writing of 380,000. Measured one after the other
on the same machine, the ten slowest families took 989 s on disk and 289 s
in memory, and the slowest of all, `F_ZZDSKBSR`, 517 s and 28 s; the
families that only compute took the same either way. A quick set leaves
out the twenty slowest families and `F_SCLK1`. The runner is a way to find
a fault sooner and not the measure of the translation: that stays the
toolkit's own program, on disk, as NAIF runs it.

**Every translated file carries the header NAIF's rules ask for.** The
plugin adds it inside the block the translator marks as generated, and
*Two licences, split by component* has what it says; a file a rewrite
changed says what changed. A file that has the header is left alone, so
running the tool twice changes nothing.

## The translation is checked against the reference compiler's build

Two checks, and neither replaces the other:

- **The reference sources' own tests.** They come with a test program and
  its families of test routines, in FORTRAN like the library. Translated
  with the same translator and run, they test the translated library as
  they test the original. 2,211 program units in two projects build with
  no error and no warning, and run on Windows beside the reference
  compiler's build of the same sources with the same line ending: all 400
  families run in both, and every family and every case that fails is
  the same in both. *The SPICE Toolkit's translation is a tool of its
  own*, above, has the one family that fails by the clock.
- **The same program under both.** Where the tests only say pass or fail,
  this compares the numbers. A program of ours, not the toolkit's, makes
  the test utilities' kernels and calls some 25 of the main library's
  routines over 40 epochs: time conversion, states with each aberration
  correction, frame transformations, rotations and their conversions,
  coordinate conversions, conic elements and propagation, and a
  sub-point. It prints each double to 17 significant digits, which tells
  any two doubles apart. Built by the reference compiler against its
  build of the toolkit, and translated with the toolkit, it gives 8,604
  lines, and the two outputs are the same byte for byte. Built natively
  both without optimization and at `-O2`, which assumes, as FORTRAN 77
  lets a compiler, that no two arguments of a procedure are the same
  storage where one is written, it prints the same bytes as well, once
  the compiler is kept from the two optimizations the next item names. The program
  and the script that builds and compares the three are in
  `tools/translation`, `Dracocephalum.Spice.Parity`.
- **At `-O2` the reference build is told `-ffp-contract=off` and
  `-fno-tree-vectorize`.** FORTRAN lets a compiler compute a product
  and a sum in one rounded step, where the processor it targets has the
  instruction; the translation never does, and computes as the build
  without optimization does. Seen on Linux, where the compiler of the
  pipeline's runner targets such a processor by default,
  `-march=x86-64-v3`: built at plain `-O2` its output differed from its
  own at `-O0`, and from the translation's, in 6,074 of the 8,604
  lines, at about one part in 10^13. With the first option alone 162
  lines still differed, and with both none; with the second alone all
  6,074 did. What the vectorizer does to those 162 was not traced: a
  target without the instruction, `-march=x86-64`, did not remove them,
  and the system's routines that compute a function for several values
  at once are the likely cause and not a shown one. On Windows, whose
  compiler targets the plain processor and whose system has no such
  routines, the two options change nothing. What is left of `-O2` is
  what the comparison is for.
- **Each pipeline runs the comparison, on Linux, and nothing is
  deployed that does not pass it**: `parity.yml`, which `dev.yml` and
  `ci.yml` call. It compares with the kept outputs of the next item, so
  a run needs neither the compiler nor NAIF's sources. The toolkit's
  own test families are not run by a pipeline: they are run on a
  developer's machine after every translation.
- **The utility programs print and write what the reference build's
  do.** Each of the twenty-one, the cookbook's four among them, was
  built by the reference compiler and run beside its translation on the
  same inputs, 61 runs in all: kernels converted both ways, summaries,
  comments added, read and removed, times converted, ephemerides and
  frames compared and merged, an SPK, a CK and a DSK made from text and
  read back, the programs that ask at a prompt answered from a file,
  and what each says when it is given nothing or something wrong. What
  they printed, how they ended and every file they wrote was the same,
  but for the name of the compiler and the time of the run, which the
  programs print and write into the files they make. It was done by
  hand, on Windows, without optimization; the script is not in the
  repository yet, and `TODO.md` has what is left.
- **The native outputs are kept, so that the comparison needs no
  compiler.** They are numbers the toolkit computes and not its code, and
  NAIF's rules say nothing of them. Each is a file beside the program,
  filed by system and processor and named for the compiler and its level
  of optimization, and begins with what made it; the script compares the
  translation with them where there is no reference compiler, and where
  there is one says when its build no longer prints what is kept.

That includes what the mathematical library computes, a sine or a
logarithm, which was expected to differ in the last digit. On Windows,
.NET's `Math` and this build of the reference compiler call the same C
runtime library, so they agree; on another platform both call that
platform's library, and the two builds there are to agree with each
other, not with the builds on Windows. Seen: on Linux the two builds
agree with each other, and 491 of the 8,604 lines differ from Windows'
in their last digits. A difference found later is to be
traced to such a call or treated as a fault.

It is the system's and not the processor's, as far as was tried, from
both sides:

- **One system on two processors prints the same.** The translation
  run on Windows on a processor of another maker and generation printed
  what is kept for Windows, byte for byte.
- **Two systems on one processor print differently.** On FreeBSD, on
  the processor Windows' outputs were made on, the two builds and the
  translation agree with each other, and 508 lines differ from
  Windows' and 763 from Linux's, in their last digits. .NET there was
  a build of the community's, since none is published for that system.

The comparison's job names the processor it ran on, so that a
difference found one day can be laid beside a change of the machine.

**How fast it is beside the native build, measured twice.** The
toolkit's test program, all 400 families in turn with their files on disk,
built by the reference compiler at `-O2` and translated, one after the
other on one Windows machine of eight cores with its virus scanner on, in
November 2026: first with Fortrania 0.1.0-ci.72, and again with
0.1.0-ci.77, after the translator and its runtime had been worked on for
speed.

| Build | Elapsed | In its own code | In the system |
|---|--:|--:|--:|
| the reference compiler's, `-O2`, the first time | 38.3 min | 804 s | 1,001 s |
| the translation with 0.1.0-ci.72 | 26.0 min | 860 s | 236 s |
| the reference compiler's, `-O2`, the second time | 39.3 min | 824 s | 1,034 s |
| the translation with 0.1.0-ci.77 | 23.9 min | 725 s | 237 s |

In its own code the translation took some 7% longer than the native
build the first time and takes 12% less the second, the just-in-time
compiler's and the collector's work counted with it; against itself it
takes 16% less, on a day the native build read 2% slower. What changed
between the two is in Fortrania's `DESIGN.md`: a method keeps its scalar
arguments and what its unit keeps between calls in locals, short
character values are assigned and compared without the framework, and a
search of an array is done several elements at a time. The native build
spends more time in the system than computing: its runtime library asks
the system for each small read and write, where .NET's file streams keep
a buffer. These are figures for one machine on two days and are not kept
up; an optimization is measured against the translation before it, in
memory, and not against this.

## The first part of a version is the toolkit's, and the sources say what it is

Everything built on the toolkit carries the reference toolkit's version as
the first part of its own: the toolkit translated today is N0067, so a
version here begins with 67. `PENDING.md`, *The toolkit's version leads
every version here*, has the rule for the other two parts and why; what is
built of it is where the number is kept.

`libraries/Toolkit.props`, the build properties every library built on the
toolkit shares, holds the three parts. `libraries/Version.props` imports
it, and the root `Packaging.props` takes the nearest `Version.props`
above a project for its number, so every project under `libraries/`
carries the toolkit's and the tools the root's own. What follows the
number is the kind of build's to say, by the toolkit's rule for every
repository: `67.0.0-dev` on a developer's machine, `67.0.0-ci.1` from the
pipeline of the default branch, which deploys the library's package to
the host's registry, and `67.0.0` for a release, which packing refuses while the
runtime it refers to is not a released one. The translation's plugin
writes the first, from the version the sources give in `TKVRSN`, and
writes nothing else: the file cannot then say one toolkit while the
translation is of another. The header of every translated file names the
toolkit from the same place.

A build that changes the number fails, since it read the file before
translating and would carry the old one; the next build translates again
and goes through. The error says too that the other two parts start again
at 0, which is done by hand.
