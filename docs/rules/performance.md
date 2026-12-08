# Performance

Applies when writing or reviewing code of this repository that runs while
a result is computed or a kernel is read, and when a claim is made of how
fast the translated toolkit is.

Almost none of that code is written here. What runs on a computation path
today is the translation and the runtime it calls, and both are
Fortrania's:

| Code | Whose rule |
|---|---|
| What the translator emits, and the runtime | Fortrania's [`docs/rules/performance.md`](https://github.com/fortrania/dc-fortrania/blob/main/docs/rules/performance.md). A translation that is slow is mended there and arrives as a newer package; nothing here works around it |
| The translation's plugin, the test runner and the parity check, in `tools/translation` | none of this one: they run as a project builds or as a check, and follow the C# coding rules unchanged |
| The managed library, `Dracocephalum.Spice`, once it is written | this one, below |

## The rule

**Performance is the first design constraint.** After correctness against
the reference toolkit, which is a precondition and not a trade-off,
throughput decides.

The measure is the reference compiler's build of the toolkit doing the
same work, at the level it is commonly built at. A managed port that is
markedly slower has not met its purpose.

## What is measured here

**The whole toolkit against the reference compiler's build** is this
repository's to measure, since it needs the toolkit's sources and their
translation: the toolkit's own test program, run on disk, with the
processor time of each. `DESIGN.md`, *How fast it is beside the native
build, measured twice*, has the figures and how they were taken, and a
new translator's package is measured the same way before the figures
are changed. `agentics/rules/coding/measuring-speed.md` has how a
comparison is made so that it can be believed.

A single routine that is slow is not measured here. It is brought to
Fortrania as a sample of FORTRAN that shows it, and measured there, in
its benchmarks.

## The managed library

Not written yet, and this part is read again before it is: whether the
layer is written by hand or made by Fortrania from a description is open,
`PENDING.md`, *Two API layers*, and what is made by Fortrania is measured
there.

For what is written by hand, on a path a caller takes per evaluation:

- **Fortrania's rule holds as it stands**: what it permits, what it rules
  out, and where the C# coding rules give way.
- **No interface dispatch on that path.** The interface is for
  substitution; code that calls per evaluation holds the sealed class.
- **An error stays the toolkit's own error state** until the boundary a
  caller sees, and is an exception only there.
- **A claim is measured**, with a benchmark in a benchmark project of the
  component's own, and the figures go in the change's description.
