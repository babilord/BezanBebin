using BezanBebinApi.ViewModel.Models.Enums.StageEnum;
using BezanBebinApi.ViewModel.Models.Validation.GlobalValidation;
using Microsoft.AspNetCore.Components.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BezanBebinApi.ViewModel.Models.ViewModels.GameListViewModel;
public class GameProfileAnswerRequestViewModel
{
    [Required]
    public long StageId { get; set; }
    [Required]
    public string Answer { get; set; }
}
