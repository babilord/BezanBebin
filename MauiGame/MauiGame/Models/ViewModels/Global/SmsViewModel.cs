using MauiGame.Models.Enums.AuthEnum;
using MauiGame.Models.Enums.GlobalEnum;

namespace MauiGame.Models.ViewModels.Global;
public class SmsViewModel
{
    public ServiceSmsType? ServiceType { get; set; }
    public MessageTypeEnum? SmsType { get; set; }
    public string PhoneNumber { get; set; }
    public string MessageText { get; set; }
    //public MessageResource.StatusEnum MessageStatus { get; set; }
    public string Sid { get; set; }
}