using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Recruiting.Models.ViewModels
{
    public class CompositeScoringViewModel
    {
        public List<ScoringViewModel> OnlineList { get; set; }
        public List<Drivers> ManualList { get; set; }
    }
}