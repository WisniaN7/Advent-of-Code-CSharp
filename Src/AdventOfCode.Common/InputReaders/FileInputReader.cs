namespace AdventOfCode.Common.InputReaders;

public class FileInputReader : IInputReader {
    private readonly string _inputFileName;
    
    public FileInputReader(string inputFileName) {
        _inputFileName = inputFileName;
    }

    public Task<string[]> GetInput(int year, int day) {
        string path = _inputFileName;
        
        if (!Path.IsPathRooted(path))
            path = Path.Combine(AppContext.BaseDirectory, "Inputs", path); 
        
        if (!Path.Exists(path))
            throw new FileNotFoundException($"Part one input file not found: {path}");
        
        return File.ReadAllLinesAsync(path);
    }
}