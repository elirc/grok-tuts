# dotnet-upskilling-lab

Comprehensive upskilling lab for **C# and .NET**.

Covers modern C# (10/11/12), collections, LINQ, OOP, async/await, unit testing with xUnit, and building small .NET applications.

## How to Use

```powershell
# Requirements: .NET 8+ SDK

# Run all practice tests (from solution)
dotnet test

# Or run specific
dotnet test practice/collections-linq/

# Run a lesson example
dotnet run --project csharp/examples
```

## Structure
- `csharp/` — numbered lessons
- `practice/` — starter / solution / tests (xUnit)
- `projects/` — Support Ticket System (console + tests)

## Key Topics
- C# fundamentals & modern syntax
- Collections + powerful LINQ
- Classes, records, interfaces
- Async/await + Task
- Error handling & IDisposable patterns
- Testing with xUnit + Shouldly or FluentAssertions style

## Final Project
Support Ticket System using:
- Domain models (Ticket, User)
- LINQ queries for filtering
- Async repository simulation
- Unit tests

This lab complements the web-dev and Python labs.
