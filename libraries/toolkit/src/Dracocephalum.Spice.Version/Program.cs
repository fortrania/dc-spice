// SPDX-License-Identifier: Apache-2.0
using Dracocephalum.Fortrania.Runtime;
using Dracocephalum.Spice.Version;

// The toolkit's program version, started as the FORTRAN was: with the console,
// its command line, and leave to run commands.
using var io = new FortranIO(new FortranIOOptions { DefaultProvider = nameof(DiskFileProvider) }, FortranHeap.Native, [new DiskFileProvider()]);
using var context = new FortranContext(FortranContextOptions.Standalone, FortranHeap.Native, io);
try
{
    context.GetOrCreate<VersionMain>().VERSION();
    return 0;
}
catch (FortranStopException stop)
{
    return stop.ExitCode;
}
