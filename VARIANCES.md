# Variances

Where the translated toolkit knowingly behaves otherwise than the reference
toolkit does. Everywhere else the aim is the same behaviour, and a
difference not listed here is a fault.

The list is the whole of them, and a change that makes another adds its row
in the same change. Where the translation behaves otherwise than the
reference compiler's build, for what the language leaves to a compiler, is
Fortrania's to list, and it does, in a document of the same name.

## The toolkit

| Where | The reference toolkit | Here | Why |
|---|---|---|---|
| `CHBASE`, the base in which `ENCHAR` and `DECHAR` keep a number in characters | returns 128 in the variant translated, and 256 in most others, the Windows one among them | returns 256 on every platform | its header defines it by what `ICHAR(CHAR(n))` gives back, and the runtime reads a character as 0 to 255 everywhere; `DESIGN.md` has the rest |
