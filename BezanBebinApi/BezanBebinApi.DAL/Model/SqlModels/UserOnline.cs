using BezanBebinApi.DAL.Model.SqlModels.GlobalModel;
using BezanBebinApi.DAL.Model.BaseModels;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using BezanBebinApi.ViewModel.Models.ViewModels.Global;
namespace BezanBebinApi.DAL.Model.SqlModels.StageModel;
public partial class UserOnline : BaseModelSql<long>
{
    public bool IsOnline { get; set; }
    public string ConnectionId { get; set; }

    #region Relations

    [ForeignKey("CreatedBy")]
    public AppUser User { get; set; }

    #endregion
}

