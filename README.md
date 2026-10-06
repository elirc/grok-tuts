# Grok Tuts

Collection of high-quality, hands-on upskilling laboratories.

## Labs

Status checked 2026-10-06. Each lab's README has the details and a first exercise that fixes what's broken.

| Lab | Focus | Lessons | Drills | Final project | Status |
|-----|-------|---------|--------|---------------|--------|
| [web-dev-upskilling-lab](./web-dev-upskilling-lab) | JavaScript, TypeScript, React | 44 JS + 22 TS + 23 React | 6 JS, 4 TS, 4 React | Movie watchlist script + React ticket dashboard | JS drills: 19 pass, 2 fail to load |
| [python-upskilling-lab](./python-upskilling-lab) | Modern Python | 25 | 4 | Habit & finance tracker | Only `functions-oop` drills green when checked |
| [dotnet-upskilling-lab](./dotnet-upskilling-lab) | C# + .NET | 20 | 3 (2 tested) | Not yet in repo | Test project has a duplicate-type compile error |
| [sql-upskilling-lab](./sql-upskilling-lab) | SQL + PostgreSQL | 20 | 2 | Not yet in repo | 3 tests pass, but none read your starter |

## How to Use These Labs

Each lab follows the same format:
- Numbered lessons with explanations, most with a runnable example
- Practice drills with starter, solution and tests
- A final project (web-dev and Python have code; .NET and SQL describe one)
- "Junior ready" and "mid-level" goals
- System design deep dives in the web-dev lab

Recommended path:
1. Pick your primary language track (or do them in parallel)
2. Do that lab's "make the suite green" exercise first, so the tests mean something
3. Follow the suggested schedule in its README
4. Do the practice drills, then build the project
5. Study `web-dev-upskilling-lab/system-design-deep-dives.md` and `interview-questions.md` for architecture and interview practice

**Quick check that needs no install:** from `web-dev-upskilling-lab/`, run
`node --test practice/js/*/tests.js`. You should see `# pass 19` and `# fail 2`
until you fix the two broken drills described in that lab's README.
