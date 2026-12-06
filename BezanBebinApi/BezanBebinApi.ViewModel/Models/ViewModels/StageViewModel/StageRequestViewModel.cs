using BezanBebinApi.ViewModel.Models.Validation.GlobalValidation;
using BezanBebinApi.ViewModel.Models.ViewModels.Global;
using Microsoft.AspNetCore.Components.Forms;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BezanBebinApi.ViewModel.Models.ViewModels.StageViewModel;
public class StageRequestViewModel
{
    public long? Id { get; set; }

    [DefaultValue("Product 1")]
    [Required]
    public string Name { get; set; }

    [DefaultValue("test des")]
    [Required]
    public string Description { get; set; }
    public string ContentType { get; set; }
    public string ImageBase64 { get; set; }
    [Required]
    public string Answer { get; set; }
    [Required]
    public int OrderBy { get; set; }
    [Required]
    public StageDegreeOfDifficultyEnum Difficulty { get; set; }
    public bool Show { get; set; }

    [DefaultValue(1004)]
    [Required]
    public long? CategoryId { get; set; }

    [DefaultValue(1004)]
    [Required]
    public int? CountryId { get; set; }

    [ImageValidation]
    [NotMapped]
    public IBrowserFile? ImageFile { get; set; }
    [NotMapped]
    public bool ImageFileNotCheckApi { get; set; } = false;

}
