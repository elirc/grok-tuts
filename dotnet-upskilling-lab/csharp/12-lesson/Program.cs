// 12 - Async
async Task<string> FetchAsync(CancellationToken ct)
{
    await Task.Delay(100, ct);
    return "Data";
}

var cts = new CancellationTokenSource();
_ = FetchAsync(cts.Token);
