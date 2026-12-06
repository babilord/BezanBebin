using System.ComponentModel.DataAnnotations;

namespace BezanBebinApi.ViewModel.Models.ViewModels.UserViewModel;
public class UserRequestViewModel
{
    [Required]
    public string Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string ImageUrl { get; set; }
}