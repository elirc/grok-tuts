# python-upskilling-lab

A structured, hands-on curriculum to take you from beginner to junior/mid-level in **Python**.

This is the Python companion to the web-dev-upskilling-lab. Same philosophy: real-world examples, lessons with runnable code, line-by-line explanations, common mistakes, experiments, mini challenges, automated practice drills with starter/solution/tests, and capstone projects.

## Who This Is For
- Beginners who know basic programming and want to become productive in Python.
- Developers coming from other languages (JS, Java, C#) wanting deep Python mastery.
- Junior developers who want to strengthen fundamentals + modern Python (3.10+).
- People preparing for backend, data, automation, or scripting roles.

## Recommended Study Order
1. Go through lessons in order.
2. Run every example.
3. Do the "Try changing this" and mini challenges.
4. Complete the matching practice drills until all tests pass.
5. Build the final project at the end of major sections.
6. Revisit weak areas after building projects.

## Repository Structure
```
python-upskilling-lab/
├── README.md
├── requirements.txt
├── pytest.ini
├── python/                  # 25 lessons; example.py in 01-04 and 13-25
│   ├── 01-lesson/
│   └── ...
├── practice/
│   └── python/
│       ├── basics/            (also README.md + expected-output.md)
│       ├── data-structures/
│       ├── functions-oop/
│       └── async/
│       (each has: starter.py, solution.py, test_*.py)
├── projects/
│   └── habit-finance-tracker/   # tracker.py + tests/test_tracker.py
```

Counted on 2026-10-06. There are no `web/` or `testing/` drill folders yet.

## How to Run

```bash
# Setup
cd python-upskilling-lab
python -m venv .venv
.venv\Scripts\activate     # Windows
# or source .venv/bin/activate on Mac/Linux

pip install -r requirements.txt

# Run all practice tests
pytest

# Run specific practice area
pytest practice/python/data-structures/

# Run a lesson example
python python/01-lesson/example.py
```

## Lessons Overview (25 lessons)

Titles from each lesson's README:

- **Core:** 01 Variables, Types, and Values · 02 Strings and Text Processing · 03 Lists, Tuples, and Sequences · 04 Dictionaries, Sets & Collections · 05 Functions, Scope, *args, **kwargs · 06 Comprehensions
- **Structure and errors:** 07 OOP: Classes, Inheritance, Dataclasses · 08 Error Handling & Context Managers · 09 Decorators · 13 Context Managers and the `with` Statement · 14 Typing and Type Hints · 15 Advanced OOP: ABCs, Composition, and Protocols
- **I/O, async and testing:** 10 Asyncio Deep Dive · 11 File I/O, pathlib, JSON, CSV · 12 Testing with pytest · 16 Concurrency: Threading, Multiprocessing, and Asyncio
- **Applications:** 17 Packaging, CLI Tools, and Entry Points · 18 Logging, Configuration, and Observability · 19 Working with Databases · 20 Web APIs with FastAPI · 21 Data Processing and ETL Patterns · 22 Security Basics
- **Quality:** 23 Testing Best Practices · 24 Performance Profiling and Optimization · 25 Design Patterns in Python

## Practice System
Each practice folder has:
- `starter.py` — implement here
- `solution.py` — reference (study after attempting)
- `test_*.py` — pytest tests. They import `solution`, not `starter`, so to grade
  your own work, change that import while you work on a drill.

**Status on 2026-10-06** (Python 3.13, pytest 9, running one folder at a time):

| Folder | Result | Why |
|---|---|---|
| `functions-oop` | 2 passed | — |
| `basics` | 4 passed, 2 failed | `test_normalize_amount` gets `0.0` instead of `1234.99`; `test_expanded_python_basics` hits `NameError: is_strong_password` |
| `data-structures` | collection error | `IndentationError` at `test_data_structures.py:13` |
| `async` | 1 failed here | needs `pytest-asyncio` from `requirements.txt` (not installed on the checking machine) |
| `projects/habit-finance-tracker` | collection error | the test imports `projects.habit_finance_tracker`, but the folder name has hyphens |

Running plain `pytest` across all of `practice/` fails earlier still: every
folder's module is called `solution`, so pytest imports the first one it finds
(`async/solution.py`) for the others too.

*Exercise (Goal + Check):* get the drills green one folder at a time.
**Check:** `python -m pytest practice/python/<folder> -q` passes for each folder
after you fix the indentation, the two `basics` failures, and the shared
`solution` module name (hint: the `importlib` pattern at
`practice/python/data-structures/test_data_structures.py:5-7` already loads its
file by path).

## Final Project: Habit & Finance Tracker
What `projects/habit-finance-tracker/tracker.py` has today: `Habit` and
`Transaction` models, a `Tracker` that saves to `data.json` next to the script,
`add_habit`, `log_transaction`, a `report()`, and an `argparse` CLI. Two tests
in `tests/test_tracker.py` (which can't be collected yet; see the table above).

To build on it: filtering, an async "API sync" simulation, and tests for every
`Tracker` method.

## Suggested 6-Week Plan

**Weeks 1-2**: Lessons 01-09 + practice/python/basics + data-structures + functions-oop

**Week 3**: Lessons 10-16 (async, files, pytest, context managers, typing, protocols, concurrency) + practice/python/async

**Week 4**: Lessons 17-25 (CLIs, logging, databases, FastAPI, ETL, security, testing, profiling, patterns)

**Week 5-6**: Build the final project in `projects/habit-finance-tracker`

## What "Junior Ready" Means Here
You can:
- Write clean, idiomatic Python
- Use comprehensions, generators, decorators effectively
- Build and test classes + small CLIs
- Handle files, JSON, errors robustly
- Write pytest tests with fixtures
- Understand basic async

## What Starts to Mean Mid-Level
- Design clean domain models
- Write maintainable async code
- Use advanced collections, typing, protocols
- Refactor for performance/readability
- Build small web services or data pipelines

## Examples Used
Realistic domains: habit tracking, personal finance, workout logs, recipe catalogs, support ticket systems, travel planning.

No toy "hello world" or generic todo lists.

---

Start with `python/01-lesson/`. Build real skill through deliberate practice.
