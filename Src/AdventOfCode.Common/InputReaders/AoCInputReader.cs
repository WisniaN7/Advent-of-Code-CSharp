namespace AdventOfCode.Common.InputReaders;

public class AoCInputReader : IInputReader {
    private readonly IHttpClientFactory _httpClientFactory;

    public AoCInputReader(IHttpClientFactory httpClientFactory) {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<string[]> GetInput(int year, int day) {
        string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string path = Path.Combine(appDataPath, "AdventOfCode", year.ToString(), $"Day{day:D2}.input");

        if (File.Exists(path))
            return await File.ReadAllLinesAsync(path);

        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        using HttpClient client = _httpClientFactory.CreateClient("AdventOfCode");
        using HttpResponseMessage response = await client.GetAsync($"/{year}/day/{day}/input");
        response.EnsureSuccessStatusCode();

        string input = await response.Content.ReadAsStringAsync();
        await File.WriteAllTextAsync(path, input);
        return await File.ReadAllLinesAsync(path);
    }
}