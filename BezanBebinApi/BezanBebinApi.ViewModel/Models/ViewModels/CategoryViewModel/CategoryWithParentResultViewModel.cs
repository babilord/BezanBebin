using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BezanBebinApi.ViewModel.Models.ViewModels.CategoryViewModel;
public class CategoryWithParentResultViewModel
{
    public long? Id { get; set; }
    public string Title { get; set; }
    public string Tag { get; set; }
    public int OrderBy { get; set; }
    public string ImageUrl { get; set; }
    public bool Show { get; set; }
    public long? ParentId { get; set; }
    public long? CategoryId { get; set; }
    public CategoryWithParentResultViewModel? ParentCategory { get; set; }

}