using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace MauiGame.Models.Enums.GlobalEnum;

public enum ServiceEmailTypeEnum
{
    [Description(@"local")]
    [Display(Name = "local")]
    local = 0,
    [Description(@"gmail")]
    [Display(Name = "gmail")]
    gmail,
    [Description(@"yahoo")]
    [Display(Name = "yahoo")]
    yahoo,
}