using BezanBebinApi.ViewModel.Models.Validation.GlobalValidation;
using Microsoft.AspNetCore.Components.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BezanBebinApi.ViewModel.Models.ViewModels.GameListViewModel;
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
