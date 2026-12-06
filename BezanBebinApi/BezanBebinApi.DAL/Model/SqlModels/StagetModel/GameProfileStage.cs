using BezanBebinApi.DAL.Model.SqlModels.GlobalModel;
using BezanBebinApi.DAL.Model.BaseModels;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using BezanBebinApi.ViewModel.Models.ViewModels.Global;
using BezanBebinApi.ViewModel.Models.Enums.StageEnum;
namespace BezanBebinApi.DAL.Model.SqlModels.StageModel;
public partial class GameProfileStage : BaseModelSql<long>
{
    /// <summary>
    /// + Coin
    /// - Coin
    /// </summary>
    public long Coin { get; set; }
    public long NextStage { get; set; }
    public decimal Rate { get; set; }
    public StageStatusEnum Status { get; set; }
    public string UserAnswer { get; set; }

    #region Relations

    public long GameProfileId { get; set; }
    [ForeignKey("GameProfileId")]
    public GameProfile GameProfile { get; set; }

    public long StageId { get; set; }
    [ForeignKey("StageId")]
    public Stage Stage{ get; set; }

    [ForeignKey("CreatedBy")]
    public AppUser User { get; set; }
    #endregion
}

