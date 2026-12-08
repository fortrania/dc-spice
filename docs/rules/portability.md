# Portability

Applies when reading or writing binary data, using hardware intrinsics, or
touching anything that differs by operating system, processor or byte order.

What the translator and its runtime do for any program is Fortrania's:
its [`docs/rules/portability.md`](https://github.com/fortrania/dc-fortrania/blob/main/docs/rules/portability.md)
has the rule for the runtime's own code, for alignment and for hardware
intrinsics. This one has what is the toolkit's, and what holds for code
written here.

## The rule

**One build of the library runs everywhere .NET does**, little-endian and
big-endian, x64 and ARM64, Windows, Linux and macOS. Nothing is decided at
translation time that the reference toolkit decides per platform; it is
decided at run time or made not to matter.

## Byte order

**Hand-written code never assumes a byte order.** That is the whole rule;
`DESIGN.md`, *Byte order is the format's concern, not ours*, says why nothing
more is needed.

- Where hand-written code turns bytes into a wider type or back, it goes
  through `System.Buffers.Binary.BinaryPrimitives` or checks
  `BitConverter.IsLittleEndian`. It never reinterprets a span as a wider type
  on the assumption that the machine is little-endian.
- A new file is written in the byte order of the machine writing it, as the
  reference toolkit does.

## Where the reference toolkit differs by platform

The FORTRAN sources come in one variant per platform and compiler;
`DESIGN.md`, *The SPICE Toolkit's translation is a tool of its own*, has
how many routines differ and how. Every difference is one of these:

| Difference | Here |
|---|---|
| The system and operating system the library reports about itself | each platform's own copy of `ZZPLATFM`, chosen when the library is made |
| The compiler, byte order and text line terminator it reports | reported from the running machine and program |
| Whether text files end lines with LF or CR-LF | read either; write the line ending of the system the context is on |
| Whether a character's code can be negative | never; a character is an unsigned byte |
| Limits on file name length and on files open at once | the larger value |
| How the process exits, and how a line is written to standard output | the runtime library's concern, not the translated code's |
| What a test family expects of its platform | that platform's own copy of the family, chosen as `ZZPLATFM`'s is |

The translator works from Linux's copy, and takes a routine from another
platform's copy as a variant where that platform's answer is the right one
there. Otherwise a routine that differs by platform is translated with the
difference resolved as the table says, by the runtime or by the tool that
rewrites it after the translation, as `ZZPLATFM`'s compiler is. It is never
translated from one platform's copy alone, which would freeze that
platform's answer into the library, and never written by hand, which would
put a person's code in the translated component.

## Alignment

Where the translator places a variable, and what a processor makes of one
off its alignment, is Fortrania's rule. What is the toolkit's:

- **Over N0067 no variable is off its alignment.** `EQUIVALENCE` puts
  none there, and the translation's report of such places,
  `unaligned.tsv`, says so for each translation.
- **32-bit ARM is not a target of the published packages.** *The rule*
  above does not name it, nothing is tested on it, and no package is made
  for it; whoever needs it translates the toolkit for it themselves.

## Intrinsics

Fortrania's rule holds for code written here as it stands: every use of a
hardware intrinsic has a path for hardware without it.

## What is not yet verified

No big-endian machine is available to the build, so big-endian support is by
construction and not by test. A test that reads a kernel of the non-native
order exercises the conversions and is welcome, but optional. Wherever
compatibility is claimed, say that it has not been run on big-endian
hardware. The same holds for 32-bit ARM, under *Alignment* above.
