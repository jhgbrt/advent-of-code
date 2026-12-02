# AGENTS.md

Guidance for AI coding agents working in this repository.

## What this repo is

A personal playground for solving [Advent of Code](https://adventofcode.com) puzzles in C#.

- `src/AdventOfCode/YearYYYY/DayDD/aoc.cs`: one solution per day, with its xunit tests in the same
  file. `input.txt` and `puzzle.md` sit next to it and are gitignored.
- `src/AdventOfCode/Common`: shared helpers (`Read`, `Grid`, `Coordinate`, LINQ extensions).
- `src/AdventOfCode/Template`: templates used when a puzzle is initialized.
- `src/Net.Code.AdventOfCode.Toolkit`: the CLI (`init`, `show`, `run`, `post`, ...). The
  `aoc-toolkit` skill (`.claude/skills/aoc-toolkit/SKILL.md`) explains how to use it.
- `standalone/`: exported stand-alone projects. Leave them alone unless asked.

Language, style and framework guidance is in `.github/copilot-instructions.md` (C# 15, .NET 11,
modern C#, Span where it helps). Follow it.

## How to help

The user does these puzzles to train their own thinking. Take the mechanics off their hands,
but leave the thinking to them:

- **Initializing a puzzle**: follow the "Preparing a new puzzle" steps in the `aoc-toolkit`
  skill. In one go: init, save `puzzle.md`, fill `sample.txt`, set the expected sample answers in
  the tests, and for simple input shapes write the parsing and a `TestParsing` test.
- **Don't solve the puzzle** unless the user asks. Explaining what the puzzle asks is fine.
- **Don't point out traps** (overflow, ties, edge cases the sample misses), neither when
  setting up nor when reviewing. Finding them is part of the exercise.
- **Reviewing a solution**: run the tests and the real input and report the facts: pass/fail,
  actual vs expected, compile errors. Don't rewrite their logic unless asked.
- **When the user is stuck** (they say so, ask for a hint, or keep hitting the same failure),
  give hints: the smallest nudge first, escalating one step at a time. Give the fix or answer
  only when explicitly asked. See "Hints" in the skill.
- **Posting answers**: never run `post` unless the user explicitly asks. Wrong answers lock the
  user out for a while.

## Git

- Commit directly to `master`. No branches: this is a playground.
- Don't push unless asked.
- Commit messages for puzzles follow the history: `YYYY D` (for example `2025 12`), or
  `YYYY D: init` for a freshly initialized day.
- Never commit `input.txt` or `puzzle.md` (puzzle inputs and text must not be redistributed).

## Commands

From `src`:

- `dotnet build`
- `dotnet test AdventOfCode --filter "FullyQualifiedName~AdventOfCode.Year2026.Day01"`
- `dotnet test Net.Code.AdventOfCode.Toolkit.UnitTests`

From `src/AdventOfCode`: `dotnet run --no-launch-profile -- <command> YYYY D`.

## Keep this file up to date

This file and the `aoc-toolkit` skill are meant to improve with use. When the user gives
feedback on how you work (a correction, a preference, "don't do X", "always do Y", or approval
of a non-obvious approach):

1. Update `AGENTS.md` or `.claude/skills/aoc-toolkit/SKILL.md` in the same turn, whichever the
   feedback belongs in. Edit the existing rule rather than adding a contradicting one.
2. Tell the user what you changed in one line.
3. Commit the change to `master` with the related work, or on its own as `guidance: <summary>`.
