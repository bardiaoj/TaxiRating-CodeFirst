using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Recruiting.Models.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "الزامی")]
        public string Username { get; set; }

        [Required(ErrorMessage = "الزامی")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}