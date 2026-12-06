using BezanBebinApi.ViewModel.Models.Validation.GlobalValidation;
using Microsoft.AspNetCore.Components.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BezanBebinApi.ViewModel.Models.ViewModels.GameListViewModel;
public class GameListRequestViewModel
{
    public long? Id { get; set; }
    [Required]
    public string Name { get; set; }
    public string ContentType { get; set; }
    public string ImageBase64 { get; set; }

    [ImageValidation]
    [NotMapped]
    public IBrowserFile? ImageFile { get; set; }

    [NotMapped]
    public bool ImageFileNotCheckApi { get; set; } = false;

    public int Rate { get; set; }

    public bool IsActive { get; set; }
}
