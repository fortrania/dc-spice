// SPDX-License-Identifier: Apache-2.0
using Dracocephalum.Fortrania.Runtime;
using Dracocephalum.Spice.Parity;

// The program that prints what the toolkit computes, started as the FORTRAN
// was: with the console for what it prints, in the current folder for the
// kernels it makes.
using var io = new FortranIO(new FortranIOOptions { DefaultProvider = nameof(DiskFileProvider) }, FortranHeap.Native, [new DiskFileProvider()]);
using var context = new FortranContext(FortranContextOptions.Standalone, FortranHeap.Native, io);
try
{
    context.GetOrCreate<ParityMain>().PARITY();
    return 0;
}
catch (FortranStopException stop)
{
    return stop.ExitCode;
}
