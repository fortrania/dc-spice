# Pending

Approaches that are decided and not built yet. Each section says how
something will be done and why, so that whoever builds it does not have to
decide again. A type or an assembly named here that is not built yet does
not exist; the name is the one the code is to use.

When a section is built, its reasoning moves to [`DESIGN.md`](DESIGN.md) in
the same change, and the section is deleted here. What is merely owed or
undecided is in [`TODO.md`](TODO.md), not here. The order things are to be
done in, and what waits for what, is in [`ROADMAP.md`](ROADMAP.md), which
names the sections here that hold each stage's detail.

## Three components, and every project of the toolkit translated

| Component | Holds | Terms |
|---|---|---|
| `libraries/toolkit` | the translation, every project of the reference sources, the libraries and the programs alike, with the project files of ours that build it | the toolkit's for what is translated and ours for the rest, in its own `LICENSE.md` |
| `libraries/core` | `Dracocephalum.Spice`, the managed library over the translation | the repository's |
| `tools/translation` | the translation's plugin, which does what a translation needs beyond translating, and for now the runner of the toolkit's tests and the comparison with the reference compiler's build | the repository's |

The programs are translated with the libraries and stay beside them:
whatever is translated is publishable under the same terms, an executable
as much as a library. `libraries/toolkit` is built, with the libraries,
the test program and the twenty-one programs, each translated when a
build asks: `DESIGN.md`, *Each project of the toolkit translates its own
sources, when a build asks*. What is left:

**`libraries/core`**, the managed library, *Two API layers* below.

**A package of the library** is made by the pipeline of the default
branch, as a development version in the host's registry, and is not
released: `libraries/toolkit/README.md` has the command that makes one
on a developer's machine. It
names the component's `LICENSE.md` as its terms, since NAIF's rules have
no SPDX identifier, and carries the Apache License's text and the root
`NOTICE` beside it. *What a package says of itself*, below, has what each
package is to say.

**The programs are handed out as files, and not as packages.** The
toolkit's programs, its test program and the utility programs, are built
as programs and gathered into one archive for
each system and processor, with the terms and the notice inside it and a
page that says what each package says of itself. The archive is attached
to the release on the repository's host, where such files are looked
for, by the pipeline that releases the package, from the same commit and
under the same version. Not built: the programs are translated, and it
waits for that pipeline.

- **Each program is a project of `libraries/toolkit` that builds a
  program**, as the test program is, twenty-one beside it: the seventeen
  utility programs, and the four of the cookbook. Each is named for its
  program, and so is its file for now, `Dracocephalum.Spice.Brief`; what
  a program is called in the archive is to be said when that is made. The
  library's package holds the library alone.
- **The archive holds every program with what it needs of ours**, the
  toolkit's library and the translator's runtime once for all of them,
  and not .NET itself, which the machine has. The programs are compiled
  as they run, and none ahead of time: whoever wants that builds it,
  from sources that are all public.
- **A `.zip` for Windows and a `.tar.gz` for the others**, which keeps
  what marks a file as a program there.
- **The test program is among them**, so that whoever has the archive can
  run the toolkit's own tests where the programs are to run.

**The programs as one tool, a path that is open and not chosen.** A
package of the platform's tools is installed and brought up to date by
one command, and holds any number of assemblies but answers to one name.
So the programs would go into one such package behind a small program of
ours that takes a program's name first and runs it, each in a context of
its own, and the same could stand in the archive beside the programs or
in their place. Its command is `spice`, `spice brief` for the program
`brief`: decided, though another tool may have the name on a machine.
That it is unofficial is said by the package and by what the command
prints of itself, and not by its name.
To look at before the first release: whether anyone wants them
installed so, and whether such a package can be made for one system and
processor.

**The translation is committed**, in a commit of its own with each
project's summary, and is made again only with a new translator, in a
commit of its own each time: `DESIGN.md`, *Translated code is committed,
and it is an intermediate product*.

**The toolkit's tests are to be run from a test project.** The runner that
calls the test families by name becomes `Dracocephalum.Spice.Testing`, in
`tools/testing`, and where it proves feasible a family becomes a test the
platform can find and run by itself, with the runner as what it calls.
Until then `libraries/toolkit` has a test project of two tests, which
hold the committed translation to compiling and running on the machine
that builds it. To be decided when the project is made:

- **The quick families as tests of every build.** They take a minute on
  a machine with many processors, and more on a server's few.
- **A test for each family, or one test for all.** A test for each, a
  theory over the families' names, reports and filters by family and
  runs them side by side as the platform does; one test is less to
  build and says only that something failed. A family wants a stack of
  its own size and files in memory of its own, which either way gives
  it.
- **The comparison with the reference compiler's build as a test too.**
  The values that build printed are kept in the repository, so comparing
  with them needs no compiler, only the translation.
- **How often it runs, and how much of it.** The translation changes
  seldom, and changes to this repository are to be gathered and pushed
  less often than they are made, so a run of some minutes for each push
  may be what is wanted. Where it proves too slow, the pipeline runs
  less and not later: a set of families chosen as the essential ones, or
  the comparison alone. The quick families are run on a developer's
  machine before a push either way, and the repository has one author,
  so the pipeline is the second check and not the first.

Every folder of the toolkit's sources is translated: four by the two
projects of the library and the test program, and the programs each by a
project of its own.

## Two API layers

    ISpiceCore    Dracocephalum.Spice            hand-written, managed    converts, validates, throws
        |
    ISpiceLib     Dracocephalum.Spice.Toolkit    generated, FORTRAN-shaped    pointers, no conversion

Neither interface is built: today the translated library is the class
`SpiceLib`, reached through a context.

`ISpiceLib` is the translated library, SPICELIB, as it is: one member per public
routine, with the routine's own argument list, caller-supplied buffers for
results, and errors left in the toolkit's error state. It is generated with
the code it fronts and lives with it. Its arguments are trusted to be well
formed, so the toolkit's own checks are the only ones made.

The assembly is named for the toolkit and the interface for the library
within it, because the toolkit holds more than SPICELIB, its support library
and its utility programs, and those can join the same assembly later behind
interfaces of their own.

`ISpiceCore` is the layer a .NET program is meant to use, in the role the
reference toolkit's C wrappers play over its translated C. It takes strings,
spans and ordinary .NET types, pins what it is given, sizes and fills the
buffers, checks lengths once, checks the error state after each call and
throws. It is hand-written, so it is a component of its own under the
repository's licence. A caller of this layer never sees a pointer.

**Before it is written by hand, whether it is made is looked at.** Most
of what the layer does for a routine follows from the routine's
arguments and a few facts about them, which are in, which are out and
how long a result may be. Fortrania may come to write such a layer from a
description of that kind, and its
[`PENDING.md`](https://github.com/fortrania/dc-fortrania/blob/main/PENDING.md),
*A managed layer made from a description*, has the idea. If it does, the
description is this repository's and what is made from it is under whose
terms is settled first: it is written by a tool from our description and
not from NAIF's sources, and it names their routines. What it costs is
then measured in Fortrania, and
[`docs/rules/performance.md`](docs/rules/performance.md) is read again
either way.

The interface exists for substitution in tests and for a second
implementation, not as the call path. The implementation is a sealed class,
and code that calls it per evaluation holds the class, or is generic over it,
so that the call is direct and can be inlined —
[`docs/rules/performance.md`](docs/rules/performance.md) rules out interface
dispatch on a computation path.

`ISpiceCore` is shaped for C# first, and for callers outside .NET second;
neither gives anything up for another language. Visual Basic cannot use a
span, so a member that takes or returns one cannot be called from it. Such
members get an array-taking counterpart for Visual Basic, added beside the
core as further overloads or extension methods that forward to it. The core
members themselves are never reshaped to suit, and where the two pull apart
the counterpart pays the cost, a copy for instance, not the core.

## One caller at a time, and a pool of contexts

Fortrania's [`PENDING.md`](https://github.com/fortrania/dc-fortrania/blob/main/PENDING.md),
*One caller at a time, and a pool of contexts*, has the plan, which holds
for any translated program: a check that a context has one caller at a
time, and a factory that lends contexts whole from a pool. Here the check
is `ISpiceCore`'s, and what makes a context worth pooling is the kernels
loaded into it; what happens to one whose borrower loaded or unloaded
kernels is the first of the open questions there.

**Kernels shared between threads are not this translation's to give.**
Each context loads its own kernels, so a program that queries from
several threads holds as many copies. A rework of the toolkit can
divide its state in two, the loaded kernels shared by every thread and
the errors, caches and open files one to a thread. That is a change to
the toolkit's design, and a faithful translation keeps the design it is
given. It would come here one of two ways:

- **As something Fortrania does for any program**: state that is only
  read after it is set up, kept once and seen by every context. Not
  planned, and it would be Fortrania's plan before it is this
  repository's.
- **By translating a library that has that design**, once Fortrania
  takes the Fortran such a library is written in, which is that of 2003
  or later.

Until either, the answer for several threads is a context each.

## Errors stay in the toolkit's error state until the managed boundary

The reference toolkit does not throw. A routine that detects a fault records
a short code such as `SPICE(NOLEAPSECONDS)`, a long message built from a
template with `#` markers that later calls fill in, and the chain of
routines it was called through; every caller then checks a flag and returns
early. The translated code keeps exactly that, because it is what the source
does and because an exception on a computation path is ruled out by
[`docs/rules/performance.md`](docs/rules/performance.md).

- The library always runs in the toolkit's *return* error mode. Its default,
  which ends the process, is never available: the routine that would exit
  is hand-written in the runtime and throws instead.
- `ISpiceLib` leaves the error where the toolkit put it. A caller of that
  layer checks and resets it, as a FORTRAN caller would.
- `ISpiceCore` checks after every call and throws one exception type that
  carries the short code, the long message and the traceback, then resets
  the state. The short code is the stable identifier a program switches on.

## Logging is the managed layer's, and optional

The translated library and the runtime reference no logging package. What
the toolkit would print, error reports and anything written to standard
output, goes to a sink the library instance is given, and is discarded when
there is none.

`ISpiceCore` can be given an `ILogger` and connects it to that sink, so a
host sees the toolkit's reports in its own log at a level it controls. A log
line is never written from a computation path, and a host that passes no
logger pays nothing.

## Messages can be localized, in the managed layer only

The translated code and its messages stay as the toolkit wrote them, in
English and in ASCII: the regression tests compare them, and the short codes
are identifiers, never translated. Localization applies to what a person
reads, the long message on the exception `ISpiceCore` throws.

It is possible because nearly every long message starts from a literal
template. Two things are prepared for it from the start, since neither can
be added afterwards without regenerating everything:

- The error state keeps the template and the values substituted into it,
  beside the finished English text. The handful of routines that set and
  fill a message are hand-written in the runtime to do so.
- The translator writes a catalogue of every message template it meets,
  each with a stable identifier, as a by-product of translation.

A localized message is then the translated template for that identifier,
filled with the same values, looked up for the current UI culture from
ordinary .NET resources shipped as satellite assemblies. A template with no
translation, or a message the source assembled without a literal template,
falls back to the English text.

## A C interface for callers outside .NET

The translated library can be compiled ahead of time into an ordinary native
library that exports C functions, one per routine, each a plain forward to
`ISpiceLib` taking a handle to a program's context as its first argument. It
needs no .NET installation on the machine that uses it. The pointer-based
signatures of the translated layer exist partly so that this facade is
mechanical; the translator generates it from the same routine list.

Exports cannot be instance members, so they are static methods, and a
method becomes a C export only where a project is published ahead of time
as a native library. What that gives is one file with everything compiled
into it, the translated code, the runtime and a copy of .NET's own. Two
such files in one process are two of everything, each with its own table
of handles, so a program loads one native library of ours and never two.

Two libraries are wanted, the second made from the first:

- **The toolkit's own exports all take a handle first.** That is this
  port's native interface, and it keeps what the port adds: several
  independent programs in one process. They come in two styles, the
  FORTRAN routines as they are, and the reference C toolkit's names and
  argument lists with the handle in front. The conversions the second
  style does, C strings, row-major matrices, zero-based indices, are the
  same ones `ISpiceCore` needs, and both are generated from the routine's
  argument list and its documented inputs and outputs, with a short list
  of routines written by hand. The reference C wrappers are not
  translated. A program made for this interface makes a context first,
  through an export that takes the settings, and passes its handle on.
- **A second library stands in for the reference C toolkit as it is.** Its
  project refers to the toolkit and adds the same functions without the
  handle, each a forward to the one with it, so that an existing program
  changes libraries without changing source. It keeps one context of its
  own for the process and makes it the first time one is needed, with what
  a program run on its own has. Published, it is the one file, the
  toolkit's exports and its own.

The default context is that second library's and not the runtime's, which
keeps none. The other way round was weighed and set aside: with
the functions that take no handle in the toolkit and the second library a
bare stub that only makes the default, the stub has no function of its own
to make it from and would depend on code running by itself when the file
is loaded, and the toolkit would carry functions that fail until something
else has been run.

The handle is the context's own, `FortranContext.Handle`, and an export
turns it back with `FromHandle` and asks the context for the library; no
library is made by the caller. Those two exist in the runtime; the exports
do not yet.

A routine that takes a procedure takes it, in this interface, as a C
function pointer whose first argument is the handle:
`void (*udstep)(void *handle, double *et, double *step)`. Three things
follow from the handle being there:

- The export stores the C pointer in the instance and passes the translated
  routine a fixed static forwarder, which is called with the instance,
  finds the pointer there and calls it. Nothing is allocated. The export
  puts back what was stored before when it returns, since a callback may
  itself start a call that stores another.
- The exports have that same shape, so a C program can pass one of them as
  the callback, as programs written for the reference C toolkit pass its
  default step, refinement and progress routines. That costs two
  transitions per callback, out to native code and straight back in; the
  export can recognise the address of one of its own and pass the managed
  routine directly, if a benchmark asks for it.
- A callback written by the user has the handle it needs to call the
  library from inside.

No .NET exception may pass through a native frame. Every export catches
what the translated code throws, a `STOP` among them, and reports it by its
return value, also when the export was itself reached from a callback.

A call from managed to native code is not marshalled here, since every
argument is a pointer or a number, and still costs a transition in each
direction, some tens of nanoseconds: the thread is marked as running native
code so that the garbage collector need not wait for it. The transition can
be switched off only for a native function that is short, never blocks and
never calls back, which a callback into the library is not.

## A COM interface, on Windows

A second generated facade over `ISpiceLib`, using the source-generated COM
support in .NET, for spreadsheet and scripting hosts. It is separate from
the translated layer so that the layer carries nothing specific to one
operating system. After the C interface, and only if asked for.

Nothing inside a context is in COM's task memory: what crosses is a copy
made at the boundary, a string as a `BSTR` and an array as a `SAFEARRAY`,
which the generated marshalling allocates and the client frees, and no
pointer into a context's memory is ever handed out. To decide when it is
built: an in-process server is of the client's bitness, and 32-bit Office
is still in use, so either an x86 build for it, a server out of process
through a COM surrogate at the cost of a call across processes each
time, or 64-bit hosts alone. Alignment does not stand in the way of x86,
which reads any value at any address.

## Memory-mapped kernels

An optional way of reading a kernel that is opened read-only, in place of a
positional read per record. It is to be added only if a benchmark shows it
is worth it, since a mapped file turns an input error into a fault and does
not suit a file that is being written.

## The translation is checked against the reference compiler's build

`DESIGN.md`, *The translation is checked against the reference
compiler's build*, has the two checks, what they showed, and how the
comparison of the two builds is run again. What is left:

- **The toolkit's own tests from a test project**, under *Three
  components, and every project of the toolkit translated*.
- **The comparison over more of the library.** The program calls some 25
  routines; the routines that read binary kernels by segment type, the
  geometry finder and the DSK routines are hardly among them.
- **Two contexts on two threads give what one gives.** The comparison
  program run in two contexts at once, each on a thread of its own, and
  each output compared with the one a single run gives, value for
  value. It holds the claim that contexts share nothing: a variable the
  translator kept in the wrong place would show here and nowhere else.
- **Native outputs for macOS.** Windows', Linux's and FreeBSD's are
  kept; macOS's are made by `--keep` on a machine of that system, or by
  a runner of it given to `parity.yml`, where the mathematical library
  may give other last digits than the others do.

## What a package says of itself

`DESIGN.md`, *Two licences, split by component*, has whose terms apply
and how a file says whose terms it is under.

What every package of this repository says of itself, all of them alike.
The library's package says all three: the first and the third in its
description and its own page, `PACKAGE.md` beside its project file, and
which terms are whose in its licence file, the component's `LICENSE.md`,
where NAIF's disclaimer is quoted from NAIF's published rules and not
from the sources:

- **That it is unofficial**: not a product of NASA, of Caltech/JPL or of
  NAIF, and not supported by NAIF, in its description and its README, as
  the repository's description and README say it now. The managed library
  says it too, since it brings the toolkit's package with it.
- **Which terms are whose.** The repository's own code, the managed
  library among it, is under the repository's licence. The toolkit's
  package keeps the toolkit's terms: NAIF's disclaimer stays in each
  translated file, as it is now, and is quoted once in the package's
  licence file, with a line saying it covers the translated code and not
  the repository's own.
- **Where to ask.** Questions, faults and requests go to this
  repository's issues, and never to NASA, Caltech/JPL or NAIF, who have
  no part in it, as the README's *Support* says and each translated
  file's header says of the file.

## The toolkit's version leads every version here

Decided, and the file that holds it built: `DESIGN.md`, *The first part
of a version is the toolkit's, and the sources say what it is*. The rest
comes with the first package. The translation, and
everything published that depends on it, the managed library and any
program, carries the reference toolkit's version as the first part of
its own: the toolkit translated today is N0067, so a version here begins
with 67. Whoever chooses a package wants to know first which toolkit it
is.

**Three parts, `67.A.N`.** `A`, `ApiVersion`, is this repository's own
major and goes up when something of ours breaks a caller: a change of
the managed library, or of how the translation is called, which a newer
translator can bring with the same toolkit. `N` counts the releases under
it, one for each, whether it adds or mends: both keep what a caller has
working, so one number serves for the two. The first release is
`67.0.0`, and a build of the default branch after it is `67.0.1-ci.56`,
say, by the rule every repository of the toolkit's has for what follows
the number; before it, `67.0.0-ci.56`.

- **The second part does not mean what it does elsewhere.** A change of
  it breaks a caller, where by the common rule only a change of the
  first does. Each package's readme says so.
- **Not four parts**, `67.A.B.C`, which reads more easily and which the
  packaging tools take, a label after it included: it is not the common
  form, and a registry was not tried with it.
- **Not the toolkit's version in a package's name**, which would keep
  the numbers our own: each toolkit would then be another package, and
  the toolkit keeps what it had from one version to the next.
- **A new toolkit starts again** at `68.0.0`, whatever `A` had reached.
- **One version for every package, released together.** Each release
  builds the translation and every library on it from one commit, so a
  version names a set known to work together, and a library refers to
  the others at exactly its own version. The price is a release of a
  package that did not change, and a break in one raising `A` for all;
  each package's release notes say which of them changed.

It is a rule of this repository's own, to be written in `docs/rules/`
when the first package is made. The translator and its runtime keep
their own number, which is their repository's.

What has to be built before the first version is given is in
`ROADMAP.md`, *A first package*.

## What a pipeline here may carry

A pipeline builds and tests every pull request and every change to the
default branch, the translation among it, compiled as it is committed,
and compares it with the reference build's kept outputs. Where a job
builds or translates the toolkit:

- **The sources are never uploaded.** A job that translates downloads them
  from NAIF by their hash, and keeps them out of every artifact and every
  cache another run or another person can read, since that would be
  publishing them. A job that only builds needs none of them: the
  translation is committed.
- **The reference compiler comes from the machine, not from a package.**
  No package of the .NET ecosystem carries it. Where a job needs it, for
  the comparison with the reference build, the job installs it as a step
  of its own. A test that needs it looks for it on the path and, where it
  is missing, says that it was skipped and why, and never passes in
  silence.
