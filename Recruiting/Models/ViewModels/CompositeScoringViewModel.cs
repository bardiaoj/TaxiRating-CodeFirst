using DocumentFormat.OpenXml.Bibliography;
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

        // پیجینگ
        public int CurrentPage { get; set; } = 1;
        public int PerPage { get; set; } = 51;
        public int TotalOnlineItems { get; set; } = 0;
        public int TotalManualItems { get; set; } = 0;

        // تعداد کل صفحات محاسبه‌شده
        public int TotalOnlinePages => (int)Math.Ceiling((double)TotalOnlineItems / PerPage);
        public int TotalManualPages => (int)Math.Ceiling((double)TotalManualItems / PerPage);
        public int TotalItems { get; set; } // 👈 از count میاد

    }

}