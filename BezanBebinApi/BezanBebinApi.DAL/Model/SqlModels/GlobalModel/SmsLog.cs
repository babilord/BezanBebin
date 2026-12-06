using BezanBebinApi.DAL.Model.BaseModels;
using BezanBebinApi.ViewModel.Models.Enums.AuthEnum;
using BezanBebinApi.ViewModel.Models.Enums.GlobalEnum;


namespace BezanBebinApi.DAL.Model.SqlModels.GlobalModel;

public partial class SmsLog : BaseModelSql<int>
{
    public string PhoneNumber { get; set; }
    public string VerificationCode { get; set; }
    public string Message { get; set; }
    public string MessageStatus { get; set; }
    public string Sid { get; set; }
    public MessageTypeEnum MessageType { get; set; }
    public ServiceSmsType ServiceSmsType { get; set; }
}