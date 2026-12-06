using BezanBebinApi.ViewModel.Models.Enums.GlobalEnum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BezanBebinApi.ViewModel.Models.ViewModels.Global;

public class ResultViewModel
{
    public ResultStatusEnum Status { get; set; }
    public string Message { get; set; }
    public object MessageList { get; set; }

    public bool IsAuthSuccessful { get; set; }
    public string? Token { get; set; }
}

