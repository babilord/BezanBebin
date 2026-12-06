using BezanBebinApi.DAL.Model.SqlModels.GlobalModel;
using BezanBebinApi.DAL.Model.BaseModels;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using BezanBebinApi.ViewModel.Models.ViewModels.Global;
namespace BezanBebinApi.DAL.Model.SqlModels.StageModel;
public partial class GameProfile : BaseModelSql<long>
{
    public long Coins { get; set; }
    public long CurrentStage { get; set; }
    public decimal Rate { get; set; }

    #region Relations

    public long GameListId { get; set; }
    [ForeignKey("GameListId")]
    public GameList GameList { get; set; }

    [ForeignKey("CreatedBy")]
    public AppUser User { get; set; }

    public List<GameProfileStage> gameProfileStagesList { get; set; }
    #endregion
}

