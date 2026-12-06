using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BezanBebinApi.ViewModel.Models.ViewModels.CategoryViewModel;
public class CategoryRequestViewModel
{
    public long? Id { get; set; }
    [Required]
    public string Title { get; set; }
    public string? Tag { get; set; }
    public int OrderBy { get; set; }
    //public IFormFile? ImageFile { get; set; }
    public bool Show { get; set; }
    public long? ParentId { get; set; }
}
