# sql-upskilling-lab

Master **SQL and PostgreSQL** from beginner to junior/mid level.

Focus on writing correct, efficient, and readable queries. Heavy emphasis on practice with real schemas (support tickets, finance, habits, events).

## Setup

```bash
# SQLite through Python's built-in sqlite3 (portable)
pip install -r requirements.txt

# Run tests
python -m pytest practice/ -q
```

For the Postgres-only lessons (06, 12, 13, 16–18), use your own PostgreSQL
install. The lab has no `postgres/` folder or `docker-compose.yml`.

## Structure

Counted on 2026-10-06:

- `schema.sql` — three tables (`users`, `tickets`, `comments`), loaded by the tests
- `sql/` — 20 lessons; 01 and 07–20 have an `example.sql`, 02–06 are README only
- `practice/basics/` and `practice/window-functions/` — `starter.sql`,
  `solution.sql` and a pytest file each
- There is no `projects/` folder yet

**What the tests actually check.** `python -m pytest practice/ -q` passed
(3 tests) on 2026-10-06, but none of the tests read `starter.sql`.
`practice/basics/test_basics.py` runs SQL pasted into the test itself, and
`practice/window-functions/test_window.py:16` runs `solution.sql`. So a green
run says nothing about your starter queries.

*Exercise (Goal + Check):* make the basics test grade your work.
*Goal:* `test_basics.py` reads the first query from a file you choose.
**Check:** pointed at the untouched `starter.sql` (whose `SELECT` is just a
`-- TODO` comment) the test fails, and pointed at `solution.sql` it passes.

## Topics
- SELECT, WHERE, ORDER, LIMIT
- JOINs (inner, left, full)
- Aggregations + GROUP BY + HAVING
- Subqueries & CTEs
- Window functions (ROW_NUMBER, RANK, LAG, etc.)
- Postgres specifics: JSON, arrays, full-text, indexes
- Transactions, isolation, locking
- Performance basics (EXPLAIN, indexes)

## Final Project (not yet in the repo)
Build reporting queries for a multi-tenant event ticketing system.

## How to Study
1. Read lesson
2. Write the queries yourself in `practice/<topic>/starter.sql`
3. Run them against `schema.sql` in `sqlite3` or Postgres and compare with `solution.sql` (the tests don't read your starter yet; see above)
4. Study `solution.sql`
5. Extend with your own "what if" scenarios

This lab pairs extremely well with the Python and .NET labs.
