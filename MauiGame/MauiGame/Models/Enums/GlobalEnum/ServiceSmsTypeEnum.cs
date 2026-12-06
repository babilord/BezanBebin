using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace MauiGame.Models.Enums.GlobalEnum;

public enum ServiceSmsType
{
    [Description(@"TWILIO")]
    [Display(Name = "TWILIO")]
    TWILIO = 1,
}