using MauiGame.Models.ViewModels.GameListViewModel;
using MauiGame.Models.ViewModels.UserViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MauiGame.ViewModel.Models.ViewModels.GameProfileViewModel;
public class GameProfileResultViewModel
{
    [SQLite.PrimaryKey]
    public long Id { get; set; }
    public long Coins { get; set; }
    public long CurrentStage { get; set; }
    public decimal Rate { get; set; }

    #region Relations
    [SQLite.Ignore]
    public GameListResultViewModel? GameListResult { get; set; }
    [SQLite.Ignore]
    public UserResultViewModel User { get; set; }
    #endregion

}