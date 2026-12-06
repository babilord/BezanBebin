using BezanBebinApi.DAL.Model.SqlModels.GlobalModel;
using BezanBebinApi.DAL.Model.BaseModels;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using BezanBebinApi.ViewModel.Models.ViewModels.Global;
namespace BezanBebinApi.DAL.Model.SqlModels.StageModel;
public partial class GameList : BaseModelSql<long>
{
    public string Name { get; set; }
    public string ContentType { get; set; }
    public string ImageBase64 { get; set; }
    public int Rate { get; set; }

    #region Relations

    [ForeignKey("CreatedBy")]
    public AppUser User { get; set; }

    public List<GameProfile> gameProfilesList { get; set; }

    #endregion
}

