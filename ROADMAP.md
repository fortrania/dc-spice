# Roadmap

Where this repository is going. The stages are in the order they are to
be reached, each named for what it ends with. Each
stage says what it is for, what it needs first, and names where the
detail is. It is the least exact of the root documents on purpose: a
stage far off is a paragraph, and is worked out when it comes near.

| For | Read |
|---|---|
| what a stage's parts are and how each is to be built | [`PENDING.md`](PENDING.md), the sections a stage names |
| what is owed or undecided now | [`TODO.md`](TODO.md) |
| what is built, and why it is shaped as it is | [`DESIGN.md`](DESIGN.md) |

A stage is done when its parts are built and their reasoning is in
`DESIGN.md`; it is then cut down here to a line under *Done*. A stage that
changes is changed here first, and `PENDING.md` follows.

The translator and its runtime, Fortrania, have a roadmap of their own in
their repository. Where a stage here waits for one there, it says so.

## Done

- **The toolkit's two libraries and its test program translate**, each
  in a project of its own when a build asks, each platform's own
  routines from that platform's copy of the sources.
- **The translation agrees with the reference compiler's build:** every
  test family but one whose failing cases compare run times, and some
  8,600 values compared to the last bit with builds at two levels of
  optimization.
- **The translation is committed**, the libraries and the test program,
  and a build compiles it without NAIF's sources. `DESIGN.md`,
  *Translated code is committed, and it is an intermediate product*.
- **The toolkit's programs translate**, the seventeen utility programs
  and the four of its cookbook, each a project of `libraries/toolkit`
  that builds a program, and their translation is committed. A handful
  were run by hand; none is compared with the reference compiler's
  build yet, which `TODO.md` lists.
- **A pipeline builds the default branch and gives it a version**,
  `67.0.0-ci.` and the run's number, in the host's registry; it and the
  pipeline of pull requests compare the translation with the reference
  compiler's build before anything is deployed. `DESIGN.md`, *The
  translation is checked against the reference compiler's build*.
- **It is as fast as that build.** On the test program it takes less
  processor time than the reference compiler's at `-O2`; `DESIGN.md` has
  the two measurements.

## A first package

The first version is `67.0.0`, for the toolkit translated today.

1. **What every package says of itself:** that it is unofficial, which
   terms are whose, and where to ask. The library's package says it.
2. **The toolkit's programs as files of a release**, one archive for each
   system and processor, attached to the release on the repository's
   host.
3. **A released Fortrania to refer to.** The reference committed here is
   to a development version, which is allowed only until Fortrania's
   first release.

It needs: *A first release* of
Fortrania's roadmap.
`PENDING.md`, *The toolkit's version leads every version here*, *What a
package says of itself* and *What a pipeline here may carry*.

## The managed library

`Dracocephalum.Spice`, in `libraries/core`: the toolkit as a .NET caller
wants it, over the translation, which passes addresses and keeps the
toolkit's own names and ways.

- **Whether the second layer is written by hand or made**, looked at
  first: Fortrania may come to write such a layer from a description of
  it. `PENDING.md`, *Two API layers*.
- **Two layers,** the translated one and one over it that converts,
  checks and throws.
- **Errors, logging and messages** at the boundary between the two.
- **One caller at a time, and a pool of contexts** for a host that serves
  many.

It needs: *A first package*, since it is released with the translation
at one version. `PENDING.md`, *Two API layers* and the four sections after it.

## Callers outside .NET

- **A C interface**, for a program in any language that can call one.
- **A COM interface**, on Windows.

It needs: *The managed library*. `PENDING.md`, *A C interface for callers outside .NET*
and *A COM interface, on Windows*.

## Beside the stages

- **A new version of the toolkit.** Its sources are translated in place
  of the last, and every version here starts again from its number.
  `PENDING.md`, *The toolkit's version leads every version here*.
- **The comparison with the reference compiler's build over more of the
  library.** `PENDING.md`, *The translation is checked against the
  reference compiler's build*.
- **The toolkit's tests from a test project**, in `tools/testing`, with
  the comparison beside it, and a failure in a case that compares run
  times reported apart. Put off: the families are run on a developer's
  machine meanwhile, and the pipeline runs the comparison alone.
  `TODO.md` has the entry.
- **Kernels mapped into memory**, if a measurement shows it is worth it.
  `PENDING.md`, *Memory-mapped kernels*.
