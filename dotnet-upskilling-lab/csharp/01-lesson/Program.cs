// 01 - C# Basics
var ticket = new Ticket(42, "Login broken", Priority.High);

Console.WriteLine(ticket);

record Ticket(int Id, string Title, Priority Priority);

enum Priority { Low, Medium, High }
