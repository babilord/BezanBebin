using MauiGame.Models.ViewModels.CategoryViewModel;
using MauiGame.Models.ViewModels.CountryViewModel;
using MauiGame.Models.ViewModels.Global;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace MauiGame.Models.ViewModels.StageViewModel;
public class StageResultViewModel
{
    [SQLite.PrimaryKey]
    public long Id { get; set; }

    public string Name { get; set; }
    public string Description { get; set; }
    public string ContentType { get; set; }
    public string ImageBase64 { get; set; }
    public string Answer { get; set; }
    public int OrderBy { get; set; }
    public StageDegreeOfDifficultyEnum Difficulty { get; set; }
    public bool Show { get; set; }
    public long? CategoryId { get; set; }
    public int? CountryId { get; set; }

    [SQLite.Ignore]
    public CategoryResultViewModel? Category { get; set; }
    [SQLite.Ignore]
    public CountryResultViewModel? Country { get; set; }
}


