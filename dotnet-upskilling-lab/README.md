# dotnet-upskilling-lab

Comprehensive upskilling lab for **C# and .NET**.

Covers modern C# (10/11/12), collections, LINQ, OOP, async/await, unit testing with xUnit, and building small .NET applications.

## How to Use

```powershell
# Requirements: .NET 8+ SDK

# Run the practice tests (Practice.Tests.csproj compiles practice\**\*.cs)
dotnet test
```

There is no `csharp/examples` project and no per-folder test project, so
`dotnet run --project csharp/examples` and `dotnet test practice/collections-linq/`
don't work. Each lesson's `Program.cs` is a standalone top-level-statements file:
copy it into a fresh `dotnet new console` project to run it.

## Structure

Counted on 2026-10-06:

- `csharp/` — 20 lessons (01–20). Lessons 01 and 06–20 have a `Program.cs`;
  02–05 are README only.
- `practice/` — `collections-linq/` (Starter.cs, Solution.cs, Ticket.cs, xUnit
  tests), `async/` (TicketService.cs + tests), `oop/` (Ticket.cs only, no tests).
- `Practice.Tests.csproj` — one xUnit project for all of `practice/`. It
  references xUnit only (no Shouldly or FluentAssertions).
- There is no `projects/` folder yet; the final project below is unbuilt.

**Known build break (found by reading, not by running `dotnet build`).**
`practice/collections-linq/Starter.cs:7` and `Solution.cs:6` both declare
`public static class TicketQueries` in namespace `Practice.CollectionsLinq`, and
the `.csproj` compiles both files, so the C# compiler should stop with CS0101
(duplicate type definition) before any test runs.

*Exercise (Goal + Check):* pick one file to compile at a time, by adding
`<Compile Remove="practice\collections-linq\Starter.cs" />` to an `ItemGroup`
(remove `Solution.cs` instead when you want to test your own work).
**Check:** `dotnet test` builds and runs the `TicketQueriesTests` and
`AsyncTests` facts. Then write down the trade-off between this and giving
`Starter.cs` its own namespace.

## Key Topics
- C# fundamentals & modern syntax
- Collections + powerful LINQ
- Classes, records, interfaces
- Async/await + Task
- Error handling & IDisposable patterns
- Testing with xUnit (lesson 16 also shows Moq and FluentAssertions)
- DI, EF Core, minimal APIs, configuration (lessons 13–15, 20)

## Final Project (not yet in the repo)
Support Ticket System using:
- Domain models (Ticket, User)
- LINQ queries for filtering
- Async repository simulation
- Unit tests

This lab complements the web-dev and Python labs.
