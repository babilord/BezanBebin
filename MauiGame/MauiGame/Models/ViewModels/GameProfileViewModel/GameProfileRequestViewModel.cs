using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MauiGame.ViewModel.Models.ViewModels.GameProfileViewModel;
public class GameProfileRequestViewModel
{
    public long? Id { get; set; }
    public long Coins { get; set; }
    public long CurrentStage { get; set; }
    public decimal Rate { get; set; }

    #region Relations
    public long GameListId { get; set; }
    #endregion

    public bool IsActive { get; set; }
}
