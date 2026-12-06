using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BezanBebinApi.ViewModel.Models.ViewModels.AuthViewModel
{
    public class TokenViewModel
    {
        public string accessToken { get; set; }
        public DateTime expiration { get; set; }
    }
}