# What this component holds, and under which terms

This folder holds a machine translation of NASA's SPICE Toolkit, N0067,
made with Fortrania, and the files that build it. Two sets of terms apply,
file by file:

- **Translated files.** Every file whose first lines say
  `SPDX-License-Identifier: LicenseRef-NAIF-Rules` is derived from the SPICE
  Toolkit, and is under the rules NAIF publishes for it,
  <https://naif.jpl.nasa.gov/naif/rules.html>. It keeps the notice the
  original routine carried, and it is not a product of the toolkit's
  authors, who do not support it. The translator's other output here, each
  project's summary and the reports beside the translated files, goes with
  them.
- **Everything else**, the project files and any file whose first lines say
  `SPDX-License-Identifier: Apache-2.0`, is this repository's own, under the
  Apache License 2.0 in its root `LICENSE`.

The repository's root licence does not apply to the translated files. A
package built from this folder holds both, and whoever redistributes it
follows both.

## NAIF's disclaimer

The translated files are derived from NAIF's software, and NAIF's
disclaimer applies to them as it does to the original. It is quoted here
from NAIF's rules, <https://naif.jpl.nasa.gov/naif/rules.html>, under
*Disclaimer applicable to all NAIF-provided software*, as it stood in
November 2026; that page is the authority, and what it says now holds
where the two differ.

> THIS SOFTWARE AND ANY RELATED MATERIALS WERE CREATED BY THE CALIFORNIA
> INSTITUTE OF TECHNOLOGY (CALTECH) UNDER A U.S. GOVERNMENT CONTRACT WITH
> THE NATIONAL AERONAUTICS AND SPACE ADMINISTRATION (NASA). THE SOFTWARE
> IS TECHNOLOGY AND SOFTWARE PUBLICLY AVAILABLE UNDER U.S. EXPORT LAWS AND
> IS PROVIDED "AS-IS" TO THE RECIPIENT WITHOUT WARRANTY OF ANY KIND,
> INCLUDING ANY WARRANTIES OF PERFORMANCE OR MERCHANTABILITY OR FITNESS
> FOR A PARTICULAR USE OR PURPOSE (AS SET FORTH IN UNITED STATES
> UCC§2312-§2313) OR FOR ANY PURPOSE WHATSOEVER, FOR THE SOFTWARE AND
> RELATED MATERIALS, HOWEVER USED.
>
> IN NO EVENT SHALL CALTECH, ITS JET PROPULSION LABORATORY, OR NASA BE
> LIABLE FOR ANY DAMAGES AND/OR COSTS, INCLUDING, BUT NOT LIMITED TO,
> INCIDENTAL OR CONSEQUENTIAL DAMAGES OF ANY KIND, INCLUDING ECONOMIC
> DAMAGE OR INJURY TO PROPERTY AND LOST PROFITS, REGARDLESS OF WHETHER
> CALTECH, JPL, OR NASA BE ADVISED, HAVE REASON TO KNOW, OR, IN FACT,
> SHALL KNOW OF THE POSSIBILITY.
>
> RECIPIENT BEARS ALL RISK RELATING TO QUALITY AND PERFORMANCE OF THE
> SOFTWARE AND ANY RELATED MATERIALS, AND AGREES TO INDEMNIFY CALTECH AND
> NASA FOR ALL THIRD-PARTY CLAIMS RESULTING FROM THE ACTIONS OF RECIPIENT
> IN THE USE OF THE SOFTWARE

The disclaimer is NAIF's and covers the translated code. It is not this
repository's, whose own code is under the Apache License 2.0 with that
licence's own disclaimer.
