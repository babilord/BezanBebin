using BezanBebinApi.DAL.Model.BaseModels;
using BezanBebinApi.ViewModel.Models.Enums.AuthEnum;
using BezanBebinApi.ViewModel.Models.Enums.GlobalEnum;


namespace BezanBebinApi.DAL.Model.SqlModels.GlobalModel;

public partial class EmailLog : BaseModelSql<int>
{
    public string FromEmail { get; set; }
    public string Email { get; set; }
    public string EmailName { get; set; }
    public string Subject { get; set; }
    public string VerificationCode { get; set; }
    public string Message { get; set; }
    public string MessageStatus { get; set; }
    public string Sid { get; set; }
    public MessageTypeEnum MessageType { get; set; }
    public ServiceEmailTypeEnum ServiceType { get; set; }
}