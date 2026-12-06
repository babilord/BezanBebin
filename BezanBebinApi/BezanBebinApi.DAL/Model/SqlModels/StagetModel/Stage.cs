using BezanBebinApi.DAL.Model.SqlModels.GlobalModel;
using BezanBebinApi.DAL.Model.BaseModels;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using BezanBebinApi.ViewModel.Models.ViewModels.Global;
namespace BezanBebinApi.DAL.Model.SqlModels.StageModel;
public partial class Stage : BaseModelSql<long>
{
    public string Name { get; set; }
    public string Description { get; set; }
    public string ContentType { get; set; }
    public string ImageBase64 { get; set; }
    public string Answer { get; set; }
    public int OrderBy { get; set; }
    public StageDegreeOfDifficultyEnum Difficulty { get; set; }
    public bool Show { get; set; }

    #region Relations

    public long CategoryId { get; set; }
    [ForeignKey("CategoryId")]
    public Category Category { get; set; }

    [ForeignKey("CreatedBy")]
    public AppUser User { get; set; }

    public List<FileExplorer> FileExplorerList { get; set; }

    public int? CountryId { get; set; }
    [ForeignKey("CountryId")]
    public Country? Country { get; set; }

    public List<GameProfileStage> GameProfileStageList { get; set; }


    #endregion
}

