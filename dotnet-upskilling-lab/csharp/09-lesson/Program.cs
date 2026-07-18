// 09 - Delegates
Func<int, int, int> add = (a, b) => a + b;
Action<string> log = msg => Console.WriteLine(msg);

log($"Result: {add(3, 4)}");
