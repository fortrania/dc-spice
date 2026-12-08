# Dracocephalum.Spice.Toolkit

A machine translation to C# of NASA's SPICE Toolkit, N0067: its main
library and its support library, translated from the FORTRAN 77 sources
with [Fortrania](https://github.com/fortrania/dc-fortrania).

**It is unofficial: not a product of NASA, of Caltech/JPL or of NAIF, who
neither made nor support it.** Their own work is at
<https://naif.jpl.nasa.gov/naif/toolkit.html>.

## What it is

Every routine of the two libraries, under its own name, with its
arguments as the FORTRAN has them: each an address, and a character
argument an address and a length. It is checked against the toolkit's own
test program, and against a build of the same sources by a FORTRAN
compiler, whose results it gives to the last bit for the routines
compared.

    var options = new FortranIOOptions { DefaultProvider = nameof(DiskFileProvider) };
    using var io = new FortranIO(options, FortranHeap.Native, [new DiskFileProvider()]);
    using var context = new FortranContext(new FortranContextOptions(), FortranHeap.Native, io);
    var spice = context.GetOrCreate<Dracocephalum.Spice.Toolkit.SpiceLib>();

A context holds everything one running copy of the toolkit keeps, the
kernels it has loaded among it; two contexts share nothing. The first
part of the version is the toolkit's: 67 for N0067. A change of the
second part breaks a caller, where elsewhere only a change of the first
does.

## What it does not do yet

It is the translation and not an interface made for .NET: calling it
means working with addresses, in code that allows unsafe code, and an
error is the toolkit's own error state and no exception. The toolkit's
utility programs are not part of it.

## Terms

Two sets apply, and `LICENSE.md` in this package says which covers what:

- **The translated code** is derived from the SPICE Toolkit and is under
  the rules NAIF publishes for it,
  <https://naif.jpl.nasa.gov/naif/rules.html>.
- **Everything else** is under Apache-2.0.

## Where to ask

Questions, faults and requests go to <https://github.com/fortrania/dc-spice/issues>,
and only there. Please do not contact NASA, Caltech/JPL or NAIF about it,
even where a fault looks like the toolkit's: what the translation does is
this project's to answer for.

The translation is faithful and keeps the toolkit's own text: a comment
or a message that names one of its authors, or says to contact NAIF, is
the original's, and is no advice of this project's.
