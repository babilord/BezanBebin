using BezanBebinApi.DAL.Model.BaseModels;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using BezanBebinApi.DAL.Model.SqlModels.StageModel;
using BezanBebinApi.ViewModel.Models.Enums.GlobalEnum;

namespace BezanBebinApi.DAL.Model.SqlModels.GlobalModel;
public partial class FileExplorer : BaseModelSql<int>
{
    public string Url { get; set; }
    public string ContentType { get; set; }
    public string FileName { get; set; }
    public FileTypeEnum Type { get; set; }
    public int? IdInt { get; set; }
    public long? IdInt64 { get; set; }
    public string IdString { get; set; }

    #region Relations

    [ForeignKey("CreatedBy")]
    public AppUser User { get; set; }

    public long? StageId { get; set; }
    [ForeignKey("StageId")]
    public Stage Stage { get; set; }

    public List<Category> CategoryList { get; set; }
    public List<AppUser> AppUserList { get; set; }
    public List<Slider> SliderList { get; set; }

    #endregion
}
