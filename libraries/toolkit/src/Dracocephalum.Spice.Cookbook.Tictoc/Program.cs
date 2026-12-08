// SPDX-License-Identifier: Apache-2.0
using Dracocephalum.Fortrania.Runtime;
using Dracocephalum.Spice.Cookbook.Tictoc;

// The toolkit's program tictoc, started as the FORTRAN was: with the console,
// its command line, and leave to run commands.
using var io = new FortranIO(new FortranIOOptions { DefaultProvider = nameof(DiskFileProvider) }, FortranHeap.Native, [new DiskFileProvider()]);
using var context = new FortranContext(FortranContextOptions.Standalone, FortranHeap.Native, io);
try
{
    context.GetOrCreate<TictocMain>().TICTOC();
    return 0;
}
catch (FortranStopException stop)
{
    return stop.ExitCode;
}
