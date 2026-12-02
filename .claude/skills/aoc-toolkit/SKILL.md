---
name: aoc-toolkit
description: Drive the Advent of Code toolkit in this repo (init, show, run, test, verify, post, sync, report, export) and prepare a new puzzle so the user only has to write the logic. Use when the user asks to initialize, set up, start, run, test, check, submit or post an Advent of Code puzzle, or to show or explain a puzzle.
---

# Advent of Code toolkit

The toolkit (`src/Net.Code.AdventOfCode.Toolkit`) is a Spectre.Console CLI hosted by the
`AdventOfCode` project. Run every command from `src/AdventOfCode`:

```
dotnet run --no-launch-profile -- <command> [YEAR] [DAY] [options]
```

`--no-launch-profile` keeps the "Using launch settings..." line out of stdout, so output can be
redirected to a file. Build once first (`dotnet build` in `src`) when you redirect output,
otherwise compiler warnings can end up in the file.

## Prerequisite

Commands that talk to adventofcode.com (`init`, `show` for a puzzle not yet cached, `post`,
`sync`, `leaderboard`, `stats`) need `AOC_SESSION`. It is stored as a user secret of the
`AdventOfCode` project. If a command fails with "The AOC_SESSION variable is not set", ask the
user to run this in their own terminal (never ask them to paste the cookie into the chat):

```
dotnet user-secrets set AOC_SESSION <session-cookie> --project src/AdventOfCode
```

## Commands

| Command | What it does |
|---|---|
| `init YYYY D [-t Grid\|IntCode\|Regex] [-f]` | Creates `YearYYYY/DayDD/` with `aoc.cs`, `input.txt` (downloaded) and an empty `sample.txt` from `Template/` (or `Template/<name>/`). |
| `show YYYY D [--format md]` | Renders the puzzle text. `md` gives markdown. |
| `run YYYY D` | Runs the solution on `input.txt` and compares with posted answers. |
| `verify YYYY D` | Checks stored results against posted answers without running code. |
| `post YYYY D [SOLUTION]` | Posts an answer for the next unsolved part. **Only when the user explicitly asks.** A wrong answer triggers a lock-out timer on the site. |
| `sync YYYY D` | Refreshes the cached puzzle (and part 2 text after part 1 is solved). |
| `report [--year YYYY] [--status ...]` | Lists puzzles and their status. |
| `export YYYY D -o <dir>` | Writes a stand-alone project (this repo keeps these under `standalone/`). |

Tests: from `src`, `dotnet test AdventOfCode --filter "FullyQualifiedName~AdventOfCode.YearYYYY.DayDD"`.

## Preparing a new puzzle

When the user asks to initialize a puzzle, do all of the following in one go, then report what
you set up and stop. Do not write the solution logic unless asked.

1. `dotnet run --no-launch-profile -- init YYYY D` (add `-t <template>` if the user named one or
   the puzzle obviously fits: a character grid → `Grid`, one structured record per line → `Regex`,
   Intcode → `IntCode`).
2. Save the puzzle text: `dotnet run --no-launch-profile -- show YYYY D --format md > YearYYYY/DayDD/puzzle.md`
   (`puzzle.md` and `input.txt` are gitignored; never commit them).
3. Fill `sample.txt` with the example input from the puzzle text, exactly as shown, with LF line
   endings and no trailing newline (the convention in existing sample files). The markdown
   rendering adds an empty line before the closing fence; that line is not part of the example.
   If the puzzle has several distinct examples, use `sample.txt`, `sample1.txt`, ... and
   `Read.SampleLines(1)` etc.
4. Set the expected sample answer in `TestPart1` (and `TestPart2` once part 2 is known).
   Double-check the value against the puzzle text; recompute it by hand when the text gives the
   intermediate data.
5. For simple input shapes, adjust the parsing so the user starts from typed data:
   - one number per line → constructor takes `int[]` (or `long[]` when values can be large);
     parse in both the default constructor and the test constructor;
   - delimited numbers or records → a `record` / `record struct` plus a parse, or the `Regex`
     template;
   - grids → the `Grid` template.
   Fill `TestParsing` with a couple of assertions on the parsed sample (count, first item).
   Leave `Part1`/`Part2` returning `-1` (or the user's code untouched).
6. Build and run the day's tests. The parsing test should pass; the part tests should fail only
   because the logic isn't written yet. Report this.

Don't point out traps (answers that need `long`, tie-breaking, sample vs real input differences).
Spotting them is part of the exercise. See "Hints" below.

## Checking the user's solution

- Run the day's tests and `run YYYY D`. Report pass/fail with the actual vs expected values,
  and compile errors.
- Don't volunteer traps or edge cases the sample doesn't exercise. If the answer on the real
  input is rejected, say so and wait; hints come only as described below.
- Don't rewrite the user's logic unless they ask.

## Hints

The user is training their own problem solving. Give hints only when they are stuck: they say
so, ask for a hint, or keep circling the same failure (repeated wrong answers or the same
failing test over several attempts). Then:

- Start with the smallest nudge (a question, or where to look: "what happens to the product
  when the IDs get large?"), not the fix.
- Escalate one step at a time only if they are still stuck after the nudge.
- Give the answer or the fix only when they explicitly ask for it.

## Gotchas

- `TupleUtils.Select` (in `Common/`) is an extension on tuples. When a `Select` call doesn't
  compile with a `TupleUtils.Select` inference error, the source is usually not the type you
  think (for example, parsing input that is already `int[]`).
- Helpers live in `src/AdventOfCode/Common`: `Read`, `Grid`, `Coordinate`, `LinqExtensions`
  (`Product()`, ...), `RegexHelper` (`regex.As<T>(line)`), `TestWriter`.
- Since 2025, AoC has 12 days per year.
