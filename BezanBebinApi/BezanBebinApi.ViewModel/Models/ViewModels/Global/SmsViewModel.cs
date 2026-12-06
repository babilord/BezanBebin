using BezanBebinApi.ViewModel.Models.Enums.AuthEnum;
using BezanBebinApi.ViewModel.Models.Enums.GlobalEnum;

namespace BezanBebinApi.ViewModel.Models.ViewModels.Global;
public class SmsViewModel
{
    public ServiceSmsType? ServiceType { get; set; }
    public MessageTypeEnum? SmsType { get; set; }
    public string PhoneNumber { get; set; }
    public string MessageText { get; set; }
    public MessageStatusEnum MessageStatus { get; set; }
    public string Sid { get; set; }
}