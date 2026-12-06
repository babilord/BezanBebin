using BezanBebinApi.ViewModel.Models.Enums.AuthEnum;
using BezanBebinApi.ViewModel.Models.Enums.GlobalEnum;

namespace BezanBebinApi.ViewModel.Models.ViewModels.Global;
public class EmailViewModel
{
    public ServiceEmailTypeEnum? ServiceType { get; set; }
    public MessageTypeEnum? MessageType { get; set; }
    public string Email { get; set; }
    public string MessageText { get; set; }
    public string MessageStatus { get; set; }
}