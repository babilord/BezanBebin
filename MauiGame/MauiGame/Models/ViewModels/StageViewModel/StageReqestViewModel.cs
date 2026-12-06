using MauiGame.Models.Validation.GlobalValidation;
using MauiGame.Models.ViewModels.Global;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MauiGame.Models.ViewModels.StageViewModel;
public class StageReqestViewModel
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
    public IFileImageSource? ImageFile { get; set; }
    [NotMapped]
    public bool ImageFileNotCheckApi { get; set; } = false;

}
