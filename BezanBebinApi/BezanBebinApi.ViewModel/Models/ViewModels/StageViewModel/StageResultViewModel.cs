using BezanBebinApi.ViewModel.Models.ViewModels.CategoryViewModel;
using BezanBebinApi.ViewModel.Models.ViewModels.CountryViewModel;
using BezanBebinApi.ViewModel.Models.ViewModels.Global;
using System.Collections.Generic;

namespace BezanBebinApi.ViewModel.Models.ViewModels.StageViewModel;
public class StageResultViewModel
{
    public long? Id { get; set; }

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

    public CategoryResultViewModel? Category { get; set; }
    public CountryResultViewModel? Country { get; set; }
}


