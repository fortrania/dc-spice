#!/bin/sh
# Compares what the toolkit computes in its translation with what it computes
# built natively by the reference compiler, gfortran, at -O0 and at -O2. This
# repository's program, fortran/parity.pgm, prints some 8,600 values; each
# build's go to cache/parity/<build>/out.txt, which git ignores, and each
# native output is compared with the translation's byte for byte.
#
# Run from the repository root, after building this project in Release. A
# native build is made once, from the sources in cache/N0067, and kept until
# its folder is removed. On Windows the native build takes Windows' copy of
# ZZPLATFM, as the translation does, so that the text kernels it writes are
# read back.
#
# Without gfortran on the path, or without the toolkit's sources, as on a
# pipeline's runner, the translation is compared with the native outputs
# kept beside this script, reference/<system>-<processor>/gfortran-<level>.txt,
# for the system it runs on; a level that has neither a native build nor a
# kept output is skipped and said so, and the script then fails, since
# it compared nothing there. The kept outputs are written by
#
#     sh tools/translation/src/Dracocephalum.Spice.Parity/parity.sh --keep
#
# on a machine that has the compiler, and say in their first lines what made
# them. A kept output is compared without regard to how its lines end, since
# git checks a text file out as each machine asks.
#
# It ends with 0 when every level was compared and is the same, 1 when one
# differs, 2 when something needed is missing or a native build fails, and 3
# when nothing differs and a level was skipped.
set -eu

ROOT=$(pwd)
SOURCES="$ROOT/cache/N0067/PC_Linux_64bit/src"
WINDOWS="$ROOT/cache/N0067/PC_Windows_64bit/src"
OUT="$ROOT/cache/parity"
PROGRAM="$ROOT/tools/translation/src/Dracocephalum.Spice.Parity"
TRANSLATED="$PROGRAM/bin/Release/net10.0/Dracocephalum.Spice.Parity.dll"

keep=0
case "${1:-}" in
    --keep) keep=1 ;;
    "") ;;
    *) echo "parity.sh takes --keep or nothing."; exit 2 ;;
esac

[ -f "$TRANSLATED" ] || { echo "Build the project first: dotnet build $PROGRAM -c Release"; exit 2; }

# The system and processor this runs on, as the kept outputs are filed: what
# the mathematical library gives to the last digit is the system's.
case "$(uname -s)" in
    MINGW* | MSYS* | CYGWIN*) system=windows ;;
    Linux) system=linux ;;
    Darwin) system=macos ;;
    *) system=$(uname -s | tr '[:upper:]' '[:lower:]') ;;
esac
case "$(uname -m)" in
    x86_64 | amd64) processor=x64 ;;
    aarch64 | arm64) processor=arm64 ;;
    *) processor=$(uname -m) ;;
esac
REFERENCE="$PROGRAM/reference/$system-$processor"

# The translation's output, made again on every run.
mkdir -p "$OUT/translated"
( cd "$OUT/translated" && rm -f ./* && dotnet "$TRANSLATED" > out.txt )

fail() {
    echo "$1"
    exit 2
}

# What the compiler is told at a level of optimization, beyond -m64 and
# -std=legacy. At -O2 it is kept from two things FORTRAN allows it and that
# change the last digits by the machine it targets: computing a product and
# a sum in one rounded step, where the processor has the instruction, and
# vectorizing. Seen on Linux, where both together moved seven values in
# ten; the translation does neither. What is left of -O2 is what the
# comparison is for: that no two arguments are taken to be the same
# storage. DESIGN.md, The translation is checked against the reference
# compiler's build, has what was measured.
options_at() {
    case "$1" in
        O2) echo "-O2 -ffp-contract=off -fno-tree-vectorize" ;;
        *) echo "-$1" ;;
    esac
}

# Builds the toolkit's libraries and the program natively at one level of
# optimization, and runs the program, where that is not done already: 0 when
# there is an output, 1 when there is none and no gfortran or no sources to
# make one from. A
# step that fails stops the script, and leaves no output to be taken for one.
build_native() {
    level=$1
    folder="$OUT/native-$level"
    level_options="$(options_at "$level")"
    [ -f "$folder/out.txt" ] && [ "$(cat "$folder/options.txt" 2> /dev/null)" = "$level_options" ] && return 0
    command -v gfortran > /dev/null 2>&1 || return 1
    [ -d "$SOURCES/spicelib" ] || return 1

    echo "Building natively at -$level, once."
    options="-m64 -c -std=legacy -w $level_options"
    rm -rf "$folder"
    mkdir -p "$folder"
    for lib in spicelib support testutil; do
        mkdir -p "$folder/$lib"
        ( cd "$folder/$lib" && ls "$SOURCES/$lib"/*.f | grep -v '/zzplatfm\.f$' | xargs -P 8 -n 20 gfortran $options -I"$SOURCES/$lib" ) \
            || fail "gfortran failed on $lib at -$level."
    done

    case "$system" in
        windows) platform="$WINDOWS/spicelib/zzplatfm.for" ;;
        *) platform="$SOURCES/spicelib/zzplatfm.f" ;;
    esac
    ( cd "$folder/spicelib" && gfortran $options -x f77 -I"$SOURCES/spicelib" "$platform" -o zzplatfm.o ) \
        || fail "gfortran failed on ZZPLATFM at -$level."

    # From inside each folder, so that the command line holds names and not
    # paths: there are some 1,500 of them.
    for lib in spicelib support testutil; do
        ( cd "$folder/$lib" && rm -f "../$lib.a" && ar crs "../$lib.a" ./*.o ) || fail "ar failed on $lib at -$level."
    done

    gfortran -m64 -std=legacy -w $level_options -x f77 -c "$PROGRAM/fortran/parity.pgm" -o "$folder/parity.o" \
        && gfortran -m64 -static -o "$folder/parity" "$folder/parity.o" "$folder/testutil.a" "$folder/support.a" "$folder/spicelib.a" \
        || fail "The program did not build at -$level."
    ( cd "$folder" && ./parity > out.partial && mv out.partial out.txt ) || fail "The program failed at -$level."

    # What made it, for the first lines of an output that is kept.
    printf '%s, %s' "$(gfortran -dumpfullversion)" "$(gfortran -dumpmachine)" > "$folder/compiler.txt"
    printf '%s' "$level_options" > "$folder/options.txt"
}

# An output as its lines alone: without the lines that say what made a kept
# one, and without regard to how a line ends.
lines_of() {
    grep -v '^#' "$1" | tr -d '\r'
}

# Whether a kept output and an output of this run hold the same lines.
same_lines() {
    lines_of "$1" > "$OUT/kept.lines"
    lines_of "$2" > "$OUT/made.lines"
    cmp -s "$OUT/kept.lines" "$OUT/made.lines"
}

# Prints how many lines of two outputs differ, and the first of them.
show_differences() {
    diff "$1" "$2" > "$OUT/differences.txt" || true
    echo "$(grep -c '^<' "$OUT/differences.txt") lines differ"
    head -n 24 "$OUT/differences.txt"
}

# Writes a native output of this machine beside the script, to be kept.
keep_output() {
    level=$1
    folder="$OUT/native-$level"
    [ -f "$folder/compiler.txt" ] || fail "The native build at -$level was made before this script recorded its compiler: remove $folder and run again."
    toolkit=$(sed -n 's:.*<ToolkitVersion>\([0-9]*\)</ToolkitVersion>.*:\1:p' "$ROOT/libraries/Toolkit.props")
    mkdir -p "$REFERENCE"
    {
        echo "# What fortran/parity.pgm prints when the reference compiler builds it with the toolkit, kept so that"
        echo "# a machine without that compiler can compare the translation with it. Written by parity.sh --keep,"
        echo "# and not by hand; a line that begins with # is no part of the output."
        echo "#"
        printf '# Toolkit:  N%04d\n' "$toolkit"
        echo "# Compiler: GNU Fortran $(cat "$folder/compiler.txt")"
        echo "# Options:  -m64 -std=legacy $(cat "$folder/options.txt")"
        echo "# System:   $system-$processor"
        tr -d '\r' < "$folder/out.txt"
    } > "$REFERENCE/gfortran-$level.txt"
    echo "-$level: kept as reference/$system-$processor/gfortran-$level.txt"
}

status=0
skipped=0
for level in O0 O2; do
    kept="$REFERENCE/gfortran-$level.txt"
    if build_native "$level"; then
        if cmp -s "$OUT/native-$level/out.txt" "$OUT/translated/out.txt"; then
            echo "-$level: the same, $(wc -l < "$OUT/translated/out.txt" | tr -d ' ') values"
        else
            echo "-$level: DIFFERENT; the first lines that differ, the native build's and then the translation's:"
            show_differences "$OUT/native-$level/out.txt" "$OUT/translated/out.txt"
            status=1
        fi

        if [ "$keep" = 1 ]; then
            keep_output "$level"
        elif [ -f "$kept" ] && ! same_lines "$kept" "$OUT/native-$level/out.txt"; then
            echo "-$level: the output kept in reference/$system-$processor is not what this machine's build prints; --keep writes it again."
        fi
    elif [ "$keep" = 1 ]; then
        fail "--keep needs gfortran on the path and the toolkit's sources in cache/N0067, which a build of libraries/toolkit with -p:FortraniaTranslate=always downloads; or a native build already made."
    elif [ -f "$kept" ]; then
        if same_lines "$kept" "$OUT/translated/out.txt"; then
            echo "-$level: the same as the kept output, $(wc -l < "$OUT/translated/out.txt" | tr -d ' ') values"
        else
            echo "-$level: DIFFERENT from the kept output; the first lines that differ, the kept output's and then the translation's:"
            show_differences "$OUT/kept.lines" "$OUT/made.lines"
            status=1
        fi
    else
        echo "-$level: skipped, nothing to build natively with and no output kept for $system-$processor"
        skipped=1
    fi
done

[ "$status" = 0 ] && [ "$skipped" = 1 ] && exit 3
exit $status
