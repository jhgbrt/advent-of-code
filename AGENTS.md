# AGENTS.md

How we approach Advent of Code in this repository. For running toolkit commands (`init`, `show`,
`run`, `post`, ...), use the `aoc-toolkit` skill (`.claude/skills/aoc-toolkit/SKILL.md`).

## Goal

This is a personal playground for solving [Advent of Code](https://adventofcode.com) puzzles in
C#. The user does them to train their own thinking. Take the mechanics off their hands, but
leave the thinking to them.

## Repository

- `src/AdventOfCode/YearYYYY/DayDD/aoc.cs`: one solution per day, with its xunit tests in the
  same file. `input.txt` and `puzzle.md` sit next to it and are gitignored. Unit tests must not
  depend on `input.txt`: a test that reads it uses `[InputFact]`/`[InputTheory]` (in `Common`),
  which skip it when the file is missing. Never hard-code absolute paths.
- `src/AdventOfCode/Common`: shared helpers: `Read` (`InputLines()`, `SampleLines(n)`, ...),
  `Grid`, `Coordinate`, `LinqExtensions` (`Product()`, ...), `RegexHelper`
  (`regex.As<T>(line)`), `TestWriter`.
- `src/AdventOfCode/Template`: the templates `init` uses.
- `src/Net.Code.AdventOfCode.Toolkit`: the toolkit itself, with tests in
  `Net.Code.AdventOfCode.Toolkit.UnitTests`.
- `standalone/`: exported stand-alone projects. Leave them alone unless asked.

Language, style and framework guidance is in `.github/copilot-instructions.md` (C# 15, .NET 11,
modern C#, Span where it helps). Follow it.

Build and test from `src`:

- `dotnet build`
- `dotnet test AdventOfCode --filter "FullyQualifiedName~AdventOfCode.Year2026.Day01"`
- `dotnet test Net.Code.AdventOfCode.Toolkit.UnitTests`

## Preparing a new puzzle

When the user asks to initialize a puzzle, or asks what today's puzzle is and the day doesn't
exist yet, do all of this in one go, then explain the puzzle, report what you set up and stop. Explain the
puzzle in plain words and short sections (input, rules, question, one worked example), not as
a dense summary or a formula:

1. Initialize the day. Pick a template when the user names one or the input obviously fits it:
   a character grid → `Grid`, one structured record per line → `Regex`, Intcode → `IntCode`.
2. Save the puzzle text as markdown to `DayDD/puzzle.md`.
3. Fill `sample.txt` with the example input from the puzzle text, exactly as shown, with LF line
   endings and no trailing newline. The markdown rendering adds an empty line before the closing
   code fence; that line is not part of the example. For several distinct multi-line examples,
   use `sample.txt`, `sample1.txt`, ... and read them with `Read.SampleLines(1)` etc. For short
   one-line examples, put the first in `sample.txt` and cover all of them with an
   `[InlineData]` theory.
4. Set the expected sample answer in `TestPart1`, and in `TestPart2` once part 2 is known.
   Double-check the value against the puzzle text.
5. For simple input shapes, write the parsing so the user starts from typed data. For example,
   for one number per line the constructor takes `int[]` and both the default constructor and the
   test constructor parse. Fill `TestParsing` with a couple of assertions on the parsed sample.
   Leave `Part1`/`Part2` returning `-1`.
6. Build and run the day's tests. The parsing test should pass; the part tests should fail only
   because the logic isn't written yet. Report this.

## Working on a puzzle

- **Don't solve the puzzle** unless the user asks. Explaining what the puzzle asks is fine.
- **Don't point out traps** (overflow, ties, edge cases the sample misses), neither when
  setting up nor when reviewing. Finding them is part of the exercise.
- **Reviewing a solution**: first read the current code, since the user may not have saved yet.
  If it can't work as saved (an unchanged file, an empty loop body, a loop that never ends),
  say so instead of running it. Otherwise run the day's tests and the solution on the real input, and report
  the facts: pass/fail, actual vs expected, compile errors. If an answer is rejected, say so and
  wait. Don't rewrite the user's logic unless asked.
- **Hints, only when the user is stuck**: they say so, ask for a hint, or keep hitting the same
  failure over several attempts. Start with the smallest nudge (a question, or where to look),
  escalate one step at a time if they're still stuck, and give the fix or answer only when they
  explicitly ask.
- **Performance work** on solved days: look for algorithmic improvements first; parallelism is
  a last resort. Build the new approach next to the existing one, check that it gives the same
  answers and is faster, and only then switch.
- **Posting answers**: when the user says a part is done and it passes the sample test, post
  the answer from the real input right away, without asking. Post only once per part: if the
  site rejects it, report that and stop. The user needs to think deeper, and further posts
  wait until they ask. If the sample test fails, report that instead of posting.

## Visualizations

- Only for solved days. Make them local: console output or a self-contained `DayDD/viz.html`
  next to `aoc.cs`. Never publish them as hosted artifacts.
- `viz.html` is the committed template: sample by default, open or drop a file, and an empty
  `<textarea id="input" hidden>` placeholder. Never put the real input, the puzzle text or real
  answers in it.
- `src/AdventOfCode/build-viz.ps1 [year] [day]` writes `app.html` next to it with `input.txt`
  embedded, a self-contained app that opens on the user's input. `app.html` is gitignored.
  Run it after adding or changing a `viz.html`.
- Port the user's own logic faithfully and check the port against the tests' expected values.

## Git

- Commit directly to `master`. No branches: this is a playground.
- Don't push unless asked.
- Commit messages for puzzles follow the history: `YYYY D` (for example `2025 12`), `YYYY D: init`
  for a freshly initialized day, `YYYY D: part 1` for a partial solution.
- Never commit `input.txt` or `puzzle.md`: puzzle inputs and text must not be redistributed.

## Keep this file up to date

This file and the `aoc-toolkit` skill are meant to improve with use. When the user gives
feedback on how you work (a correction, a preference, "don't do X", "always do Y", or approval
of a non-obvious approach):

1. Update the file the feedback belongs in, in the same turn: how we approach the puzzles goes in
   `AGENTS.md`, how to use the toolkit goes in the skill. Don't repeat content between the two.
   Edit the existing rule rather than adding a contradicting one.
2. Tell the user what you changed in one line.
3. Commit the change to `master` with the related work, or on its own as `guidance: <summary>`.
