namespace WikiRomeTW.Domain.Models;

public record Faction(string Id, string Name, FactionCulture Culture, int StartCapital, FactionDifficulty Difficulty);