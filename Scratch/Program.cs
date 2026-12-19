var msg = await GetMessageAsync();
Console.WriteLine(msg);

// A helper "job" can live below the doing lines.
async Task<string> GetMessageAsync()
{
    await Task.Delay(1000);
    return "Hello after 1 second";
}