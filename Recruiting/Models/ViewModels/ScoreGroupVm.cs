using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Recruiting.Models.ViewModels
{
    public class ScoreGroupVm
    {
        public string Label { get; set; }
        public int Count { get; set; }
    }

    public class DisqualificationReasonVm
    {
        public string Reason { get; set; }
        public int DisqualifiedCount { get; set; }
        public int ApprovedCount { get; set; }
    }
    public class ReportViewModel
    {
        public List<ScoreGroupVm> ScoreGroups { get; set; }
        public List<DisqualificationReasonVm> DisqualificationReasons { get; set; }
    }

}