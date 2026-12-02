---
name: aoc-toolkit
description: How to use the Advent of Code toolkit CLI in this repo (init, show, run, verify, post, sync, report, export, leaderboard). Use when you need to run any toolkit command, for example to initialize a puzzle, fetch or show its text, run a solution on the real input or post an answer.
---

# Advent of Code toolkit

The toolkit (`src/Net.Code.AdventOfCode.Toolkit`) is a Spectre.Console CLI hosted by the
`AdventOfCode` project. Run every command from `src/AdventOfCode`:

```
dotnet run --no-launch-profile -- <command> [YEAR] [DAY] [options]
```

- `--no-launch-profile` keeps the "Using launch settings..." line out of stdout, so output can be
  redirected to a file.
- When redirecting output, build first (`dotnet build` in `src`); otherwise compiler warnings
  from the build can end up in the file.
- `YEAR` and `DAY` default to the current puzzle during December.
- Common options: `--loglevel <Trace|Debug|Information|Warning|Error>`, `--debug`, and `--all`
  (run a many-puzzle command for every puzzle).

## Session cookie

Commands that call adventofcode.com (`init`, `show` for a puzzle not cached yet, `post`, `sync`,
`leaderboard`, `stats`) need `AOC_SESSION`, read from an environment variable or a user secret
of the `AdventOfCode` project. If a command fails with "The AOC_SESSION variable is not set",
ask the user to run this in their own terminal (never ask them to paste the cookie into the chat):

```
dotnet user-secrets set AOC_SESSION <session-cookie> --project src/AdventOfCode
```

## Commands

| Command | What it does |
|---|---|
| `init YYYY D [-t <template>] [-f]` | Creates `src/AdventOfCode/YearYYYY/DayDD/` with `aoc.cs`, `input.txt` (downloaded) and an empty `sample.txt`. Templates are the subfolders of `Template/` (`Grid`, `IntCode`, `Regex`); without `-t` the root template is used. `-f` refreshes the cache. Does nothing if the day already exists. |
| `show YYYY D [--format md]` | Renders the puzzle text; `md` gives markdown. Part 2 appears after part 1 is solved and the puzzle is synced. |
| `run YYYY D [-t <typename>]` | Runs the solution on `input.txt`, prints both parts with timings and compares them with the posted answers. |
| `verify YYYY D` | Compares stored results with posted answers without running code. |
| `post YYYY D [SOLUTION]` | Posts an answer for the next unsolved part. Without `SOLUTION` it uses the stored result from the last `run`. A wrong answer locks the user out on the site for a while: only post when the user explicitly asks. |
| `sync YYYY D` | Refreshes the cached puzzle and posted answers (needed to get part 2 text). |
| `report [--year YYYY] [--status <status>] [--slower-than <s>]` | Lists puzzles with their status and answers. |
| `export YYYY D [-o <dir>] [-c]` | Writes a stand-alone project, or prints it to stdout without `-o`. `-c` includes the `Common` code. |
| `leaderboard [YEAR] [id] [-f] [-a]` | Shows a private leaderboard. |
| `stats` | Shows stats from the leaderboard in `AOC_LEADERBOARD_ID`. |

Examples:

```
dotnet run --no-launch-profile -- init 2026 3 -t Grid
dotnet run --no-launch-profile -- show 2026 3 --format md > Year2026/Day03/puzzle.md
dotnet run --no-launch-profile -- run 2026 3
```
