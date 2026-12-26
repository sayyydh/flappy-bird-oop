using System.IO;
using System.Text.Json;

namespace FlappyBirdOOP.Services;

public sealed class HighScoreService
{
  private readonly string _filePath;
  
  public HighScoreService(string fileName = "highscore.json")
  {
    var baseDir = AppContext.BaseDirectory;
    _filePath = Path.Combine(baseDir, fileName);
  }

  public int LoadHighScore()
  {
    try
    {
      if (!File.Exists(_filePath))
      {
        return 0;
      }
      var json =File.ReadAllText(_filePath);
      var data = JsonSerializer.Deserialize<HighScoreData>(json);
      return Math.Max(0, data?.HighScore  ?? 0);
    }
    catch
    {
      return 0;
    }
  }
  public void SaveIfHigher(int score)
  {
    var current = LoadHighScore();
    if (score <= current)
    {return;
    }
    try
    {
      var data = new HighScoreData { HighScore = score };
      var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
      File.WriteAllText(_filePath, json);
    }
    catch
    {}
  }
  private sealed class HighScoreData
  {
    public int HighScore { get; set;}
  }
}
