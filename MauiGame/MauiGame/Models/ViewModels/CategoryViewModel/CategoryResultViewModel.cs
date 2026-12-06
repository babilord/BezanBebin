using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MauiGame.Models.ViewModels.CategoryViewModel;
public class CategoryResultViewModel
{
    [SQLite.PrimaryKey]
    public long? Id { get; set; }
    [Required]
    public string Title { get; set; }
    public string Tag { get; set; }
    public int OrderBy { get; set; }
    public string ImageUrl { get; set; }
    public bool Show { get; set; }
    public long? ParentId { get; set; }

    [SQLite.Ignore]
	public List<CategoryResultViewModel> CategoryChildList { get; set; }
    [SQLite.Ignore]
    public CategoryWithParentResultViewModel? ParentCategory { get; set; }

}