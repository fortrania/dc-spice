# TODO

Open items for this repository that are not a ticket yet: steps
initialization could not finish, decisions deferred, manual actions still
owed. Each entry says what would close it, so it can be picked up cold. When
an item becomes real work, open a ticket and remove it from here; when it is
done, remove it. An agent that leaves something unfinished, blocked, or
undecided adds it here rather than mentioning it once in a conversation.

## Decisions pending

- [ ] **The default branch has no server-side protection.** The repository
      is private, and the host refuses the shipped ruleset on a private
      repository under its free plan. The merge settings are applied:
      squash only, branch deleted on merge. Until this is closed, the only
      thing keeping changes off `main` is the rule never to commit there.
      The options: a paid plan, making the repository public, or accepting
      no gate. Close by: one of the first two, then
      `gh api repos/<owner>/<name>/rulesets --input .github/rulesets/protect-main.json`.

- [ ] **The committed reference to Fortrania is a `-ci.` version.** It has
      no release to name yet. Such a version is read from the host's
      registry and not from nuget.org, so the repository builds only where
      that can be read, or where the packages are built from Fortrania's
      sources, as the README's *Building against Fortrania's sources* has
      it. To read the registry a machine needs a token that reads packages, in the
      environment variable `GITHUB_PACKAGES_TOKEN`, and two files at the
      root that git ignores, `nuget.local.config` and `Build.local.props`,
      which `agentics/rules/delivery/github.md` describes. The registry
      keeps only the newest `ci` versions, so the one
      named here is raised before it is removed there. Close by:
      Fortrania's first release, named in `Directory.Packages.props`, with
      the lock files written again and the import of `Build.local.props`
      taken out of `Directory.Build.props` if nothing else needs it.
- [ ] **The pipelines read the host's registry.** What is marked
      `TEMPORARY`: the `packages: read` permission of each job in
      `dev.yml` and `ci.yml` that builds, and, in `build.yml` and again
      in `parity.yml`, the
      step that writes the two ignored files and the token's variable on
      the restore. Each Fortrania package was given this repository under
      its own *Manage Actions access*, and a package Fortrania adds later
      needs the same before a solution here restores it. The build
      package, `Dracocephalum.Fortrania.Build`, has it too: the pipeline
      restores it for the solution of `libraries/toolkit`. Close by: Fortrania's first
      release, with the entry on the `-ci.` reference above; all of it
      then goes.
- [ ] **The toolkit refers to its plugin by project, across components.**
      Each project of `libraries/toolkit` has a `ProjectReference` to
      `tools/translation`'s plugin, marked `TEMPORARY` as
      `agentics/rules/layout/dotnet.md`, *References between components*,
      asks of one. It is a reference for the build alone, the plugin's
      assembly never compiled against or shipped, to a tool that is never
      released, which the rule does not foresee: a package of the plugin
      would be one nothing outside the repository wants. Close by: the
      plugin moved into `libraries/toolkit` as a project that is not
      packed, or the rule allowing a build-time reference to a tool of the
      repository's own.
- [ ] **The toolkit's programs are checked by hand, and nothing checks
      them again.** Each was run beside the reference compiler's build
      of the same program and agreed with it: `DESIGN.md`, *The
      translation is checked against the reference compiler's build*.
      The script that did it is not in the repository, and no pipeline
      runs it. It was thin in places: `inspekt` had no E-kernel to ask
      of, the DSK made had four plates, and `frmdiff` over a C-kernel's
      frame only reached its error. It ran on Windows, against a build
      without optimization. Close by: the script and its inputs kept
      beside the parity check, each program's output kept for each
      system as the parity check's are, with the time of the run taken
      out of what is compared, and a pipeline running it.
- [ ] **The test runner and the parity check live with the translation
      tool, for want of a better place.** `tools/translation/README.md`
      says why each is in no solution. The runner's list of slow families
      was measured once, on a machine that was saving power. Close by:
      `tools/testing` and `Dracocephalum.Spice.Testing`, as `PENDING.md`,
      *Three components, and every project of the toolkit translated*, has
      it, with `Dracocephalum.Spice.Parity` moved there beside it, and
      measuring the list again there. Whether a family can be a test the
      platform finds is to be tried then. It is put off, `ROADMAP.md`,
      *Beside the stages*: until it is done no pipeline runs the test
      families, which are run on a developer's machine after every
      translation, and the pipelines run the parity check alone.
- [ ] **The test families run on a stack of 96 KB and not of 64 KB,
      wherever the local buffers are.** Measured on the quick families
      with `--stack-size`, after the translator came to keep a library's
      character constants in one block; before it, 128 KB was not
      enough. Read as pages touched by a family run a second time, with
      nothing left to compile: half stay within 16 KB with the small
      buffers on the stack and 8 KB with `--local-buffers arena`, a
      tenth go past 32 KB and 24 KB, and the deepest reaches 72 KB and
      44 KB. At 64 KB the run with `--local-buffers arena` fails in the
      framework's own code and not in translated code, so what is left
      is not all the translation's.
      Not measured: the toolkit called by itself, without the test
      program around it, and a translation compiled ahead of time.
      Close by: either of those, when a host with a small stack is to
      be served.
- [ ] **`F_SCLK1` fails in its cases that compare run times, and not
      for anything the translation computes.** Four of its cases convert
      with three clocks in turn and expect that to take under 1.5 times
      what the same conversions take one clock after another. What was
      found:
      - *The reference compiler's build fails them too.* A program of
        that build that runs this family alone failed in 2 of 6 runs on
        the same machine, with 1.77 and 2.36.
      - *What is timed is tens of milliseconds, read to the
        millisecond,* and most of it is the copying of each clock's
        table of partitions, some 80 KB twice a call. Three clocks in
        turn keep three times as much in use as one, which a machine's
        cache shows or hides.
      - *The loop in turn runs first,* so in the translation it also
        pays for code being compiled as it runs. Run alone, the family
        failed every time; run after the two other families of the same
        routines, in one process, it passed in 3 of 6.
      - *Changing clocks itself is one look in a table,* and no change
        of the translator's moved the result: it fails the same with
        Fortrania 0.1.0-ci.72, 0.1.0-ci.74, 0.1.0-ci.76 and
        0.1.0-ci.77.
      Close by: having the runner report a failure in a case that
      compares run times apart from one in a case that compares values,
      and not count it against the run, when the runner moves to
      `tools/testing`.
