using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace BezanBebinApi.ViewModel.Models.Enums.AuthEnum;

public enum MessageTypeEnum
{
    [Description(@"OTP")]
    [Display(Name = "OTP")]
    OTP = 500,
}