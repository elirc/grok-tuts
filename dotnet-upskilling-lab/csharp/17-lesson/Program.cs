// 17 - Span example
ReadOnlySpan<char> span = "Hello World".AsSpan();
Console.WriteLine(span[0..5].ToString());
