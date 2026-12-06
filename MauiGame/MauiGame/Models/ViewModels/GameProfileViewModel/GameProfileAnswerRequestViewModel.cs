using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MauiGame.ViewModel.Models.ViewModels.GameProfileViewModel;
public class GameProfileAnswerRequestViewModel
{
    [Required]
    public long StageId { get; set; }
    [Required]
    public string Answer { get; set; }
}
