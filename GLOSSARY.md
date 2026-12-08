# Glossary

What the words used in this repository's code and documents mean here, one
line each. The words of the translator and its runtime, a program unit, a
context, a library, local buffers and the block mode among them, are
Fortrania's, and its [`GLOSSARY.md`](https://github.com/fortrania/dc-fortrania/blob/main/GLOSSARY.md) has them. Why
something is as it is belongs in [`DESIGN.md`](DESIGN.md), and what is
planned in [`PENDING.md`](PENDING.md).

| Word | Meaning |
|---|---|
| Reference sources | The FORTRAN 77 sources of the SPICE toolkit that are translated. They are never committed. |
| SPICE Toolkit | NASA's library for the geometry of space missions, named for what its kernels hold: spacecraft, planets, instruments, orientation and events. "NASA's SPICE Toolkit" in prose; the legal origin, Caltech under a contract with NASA, only where a licence is stated. |
| NAIF | NASA's Navigation and Ancillary Information Facility, the group at JPL that maintains and publishes the toolkit: the subject wherever its rules, its server or its support are meant. Never "the owner". |
| Main library | The library of the reference sources that everything else of them is built on; its routines are what a user of the toolkit calls. |
| Reference compiler | The FORTRAN compiler whose behaviour the translation follows wherever the language leaves a choice. It settles questions by experiment. |
| Translated layer | The emitted classes as they are, every argument a pointer. Fast, faithful and not meant to be pleasant. |
| Managed layer | The hand-written API over the translated layer, with .NET types, exceptions and safety. |
| Test family | One routine of the toolkit's test program, named `F_` and what it tests, holding the test cases of one routine or a few. The program runs 400 of them. |
