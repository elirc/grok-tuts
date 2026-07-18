// 11 - Pattern Matching
object value = "hello";

string result = value switch
{
    int i => $"Number {i}",
    string s when s.Length > 3 => "Long string",
    string s => $"Short: {s}",
    _ => "Unknown"
};
Console.WriteLine(result);
