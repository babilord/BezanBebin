using BezanBebinApi.ViewModel.Models.ViewModels.CategoryViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BezanBebinApi.ViewModel.Models.ViewModels.GameListViewModel;
public class GameListResultViewModel
{
    public long? Id { get; set; }
    public string Name { get; set; }
    public string ContentType { get; set; }
    public string ImageBase64 { get; set; }
    public int Rate { get; set; }
    public string CreatedBy { get; set; }
    public bool IsActive { get; set; }

}