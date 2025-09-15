using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Recruiting.Models.ViewModels
{
    public class SearchViewModel
    {
        [Required(ErrorMessage ="الزامی")]
        [MaxLength(10,ErrorMessage = "الزامی")]
        [MinLength(10, ErrorMessage = "الزامی")]
        public string NatCode { get; set; }
    }
}