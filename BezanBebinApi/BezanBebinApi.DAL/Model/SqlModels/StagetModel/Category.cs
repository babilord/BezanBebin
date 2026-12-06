using BezanBebinApi.DAL.Model.BaseModels;
using BezanBebinApi.DAL.Model.SqlModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using BezanBebinApi.DAL.Model.SqlModels.GlobalModel;

namespace BezanBebinApi.DAL.Model.SqlModels.StageModel;

public partial class Category : BaseModelSql<long>
{
    public string Title { get; set; }
    public string Tag { get; set; }
    public int OrderBy { get; set; }
    public string ImageUrl { get; set; }
    public bool Show { get; set; }


    #region Relations

    [ForeignKey("CreatedBy")]
    public AppUser User { get; set; }

    public long? ParentId { get; set; }
    [ForeignKey("ParentId")]
    public Category ParentCategory { get; set; }

    public int? FileId { get; set; }
    [ForeignKey("FileId")]
    public FileExplorer Image { get; set; }

    public virtual ICollection<Category> CategoryChildList { get; set; }
    public virtual ICollection<Stage> ProductList { get; set; }

    #endregion
}

