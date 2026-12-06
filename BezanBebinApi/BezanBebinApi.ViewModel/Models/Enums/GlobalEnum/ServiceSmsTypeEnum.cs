using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace BezanBebinApi.ViewModel.Models.Enums.GlobalEnum;

public enum ServiceSmsType
{
    [Description(@"TWILIO")]
    [Display(Name = "TWILIO")]
    TWILIO = 1,
    [Description(@"KavehNegar")]
    [Display(Name = "KavehNegar")]
    KavehNegar = 2
}