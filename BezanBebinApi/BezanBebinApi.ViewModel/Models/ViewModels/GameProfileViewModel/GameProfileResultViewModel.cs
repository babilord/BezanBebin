using BezanBebinApi.ViewModel.Models.ViewModels.CategoryViewModel;
using BezanBebinApi.ViewModel.Models.ViewModels.CountryViewModel;
using BezanBebinApi.ViewModel.Models.ViewModels.UserViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BezanBebinApi.ViewModel.Models.ViewModels.GameListViewModel;
public class GameProfileResultViewModel
{
    public long? Id { get; set; }
    public long Coins { get; set; }
    public long CurrentStage { get; set; }
    public decimal Rate { get; set; }

    #region Relations
    public GameListResultViewModel? GameListResult { get; set; }
    public UserResultViewModel User { get; set; }
    #endregion
    public bool IsActive { get; set; }

}