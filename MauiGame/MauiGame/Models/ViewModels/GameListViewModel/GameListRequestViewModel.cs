using MauiGame.Models.Validation.GlobalValidation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MauiGame.Models.ViewModels.GameListViewModel;
public class GameListRequestViewModel
{
    public long? Id { get; set; }
    [Required]
    public string Name { get; set; }
    public string ContentType { get; set; }
    public string ImageBase64 { get; set; }
    public int Rate { get; set; }
}
