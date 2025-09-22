using Recruiting.Models;
using Recruiting.Models.ViewModels;
using Recruiting.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

public class ReportsController : Controller
{
    private RecModel db = new RecModel();

    //public ActionResult Index()
    //{
    //    var applicants = db.Drivers.ToList();

    //    // گروه‌بندی امتیاز
    //    var scoreGroups = new List<ScoreGroupVm>
    //    {
    //        new ScoreGroupVm { Label = "عالی (90+)", Count = applicants.Count(a => a.FinalTotalScore >= 90) },
    //        new ScoreGroupVm { Label = "خوب (75-89)", Count = applicants.Count(a => a.FinalTotalScore >= 75 && a.FinalTotalScore < 90) },
    //        new ScoreGroupVm { Label = "متوسط (50-74)", Count = applicants.Count(a => a.FinalTotalScore >= 50 && a.FinalTotalScore < 75) },
    //        new ScoreGroupVm { Label = "ضعیف (<50)", Count = applicants.Count(a => a.FinalTotalScore < 50) }
    //    };

    //    // گروه‌بندی دلایل رد/تایید
    //    var reasons = applicants
    //        .Select(a => a.DisqualificationReason)
    //        .Where(r => !string.IsNullOrEmpty(r))
    //        .Distinct()
    //        .ToList();

    //    var disqualificationReasons = reasons.Select(r => new DisqualificationReasonVm
    //    {
    //        Reason = r,
    //        DisqualifiedCount = applicants.Count(a => a.IsDisqualified.HasValue && a.IsDisqualified.Value && a.DisqualificationReason == r),
    //        ApprovedCount = applicants.Count(a => a.IsDisqualified.HasValue && !a.IsDisqualified.Value && a.DisqualificationReason == r)
    //    }).ToList();

    //    // مدل کامپوزیت به ویو
    //    var model = new ReportViewModel
    //    {
    //        ScoreGroups = scoreGroups,
    //        DisqualificationReasons = disqualificationReasons
    //    };

    //    return View(model);
    //}
    //public ActionResult Index2()
    //{

    //    // گروه‌بندی بر اساس FinalTotalPointCaption و شمارش تعداد هر دسته
    //    var groups = db.Drivers
    //    .GroupBy(a => a.FinalTotalPointCaption)
    //    .Select(g => new
    //    {
    //        Label = g.Key ?? "نامشخص",
    //        Count = g.Count()
    //    })
    //    .ToList();

    //    var total = groups.Sum(g => g.Count);

    //    // محاسبه درصد هر گروه
    //    var data = groups.Select(g => new
    //    {
    //        Label = g.Label,
    //        Percentage = (double)g.Count / total * 100
    //    }).ToList();

    //    ViewBag.ChartData = data;

    //    return View();
    //}

    [Authorize]
    public ActionResult Index(int? branchId,int? genderId)
    {
        // لیست ثابت شعبه‌ها
        var branches = new List<SelectListItem>
    {
        new SelectListItem { Value = "", Text = "کلیه شعب" },
        new SelectListItem { Value = "1", Text = "کرج" },
        new SelectListItem { Value = "2", Text = "اصفهان" }
    };

        ViewBag.Branches = branches;



//        ViewBag.Branches = new List<SelectListItem>
//{
//    new SelectListItem { Value = "", Text = "کلیه شعب", Selected = branchId == 0 },
//    new SelectListItem { Value = "1", Text = "کرج", Selected = branchId == 1 },
//    new SelectListItem { Value = "2", Text = "اصفهان", Selected = branchId == 2 },
//    new SelectListItem { Value = "3", Text = "چابهار", Selected = branchId == 3 }
//};
        ViewBag.SelectedBranchId = branchId;

        var applicants = db.Drivers.ToList(); // دریافت داده‌ها از دیتابیس

        if (branchId.HasValue)
        {
            applicants = applicants.Where(a => a.BranchId == branchId.Value).ToList();
        }
        if (genderId.HasValue)
        {
            applicants = applicants.Where(a => a.GenderId == genderId.Value).ToList();
        }
        // لیست جنسیت
        var genders = new List<SelectListItem>
    {
        new SelectListItem { Value = "", Text = "کلیه افراد" },
        new SelectListItem { Value = "1", Text = "آقا" },
        new SelectListItem { Value = "2", Text = "خانم" }
    };
        ViewBag.Genders = genders;
        // تابع کمکی برای گرفتن درصد گروه‌بندی یک فیلد
        Func<IEnumerable<dynamic>, string, object> GetGroupData = (data, fieldName) =>
        {
            var groups = data
                .GroupBy(d => d.GetType().GetProperty(fieldName).GetValue(d, null) ?? "نامشخص")
                .Select(g => new
                {
                    Label = g.Key,
                    Count = g.Count()
                })
                .ToList();

            var total = groups.Sum(g => g.Count);

            return groups.Select(g => new
            {
                Label = g.Label,
                Count = g.Count,
                Percentage = total > 0 ? (double)g.Count / total * 100 : 0
            }).ToList();
        };


        // داده‌های عمومی
        var chartData = new Dictionary<string, object>
    {
        { "سن", Util.GetAgeGroupData(applicants)},
        { "جنسیت", GetGroupData(applicants, "GenderCaption") },
        { "وضعیت تاهل", GetGroupData(applicants, "MaritalCaption") },
        { "وضعیت خدمت", GetGroupData(applicants.Where(t=>t.GenderId==1), "MilitaryStatusCaption") },
        { "میزان تحصیلات", GetGroupData(applicants, "EducationPointCaption") },
        { "سطح آشنایی با زبان انگلیسی", GetGroupData(applicants, "EnglishPointCaption") },
        { "گواهینامه", GetGroupData(applicants, "LicencePointCaption") },
        { "شاخص تناسب اندام", Util.GetBmiGroupData(applicants) },
        { "سابقه کاری مرتبط", GetGroupData(applicants, "WorkExpPointCaption") },
        { "آراستگی ظاهری", GetGroupData(applicants, "AppereancePointCaption") },
        { "شیوه برخورد و نوع رفتار", GetGroupData(applicants, "BehaviorPointCaption") },
        { "پاسخ به پرسش های طرح شده در مصاحبه حضوری", GetGroupData(applicants, "AnsweringPointCaption") },
        { "امتیاز کسب شده از ارزیابی در مصاحبه", GetGroupData(applicants, "FinalTotalPointCaption") },

    };

        // داده‌های HeightPointCaption جدا برای مردان و زنان
        var males = applicants.Where(a => a.GenderId == 1).ToList();
        var females = applicants.Where(a => a.GenderId == 2).ToList();

        chartData.Add("قد (آقایان)", GetGroupData(males, "HeightPointCaption"));
        chartData.Add("قد (بانوان)", GetGroupData(females, "HeightPointCaption"));

        ViewBag.ChartData = chartData;
        var disqualificationGroups = applicants
            .GroupBy(a => a.IsDisqualified)
            .Select(g => new
            {
                Label = g.Key == true ? "رد شده" :
                        g.Key == false ? "تأیید اولیه" :
                        "عدم تصمیم‌گیری",
                Count = g.Count(),
                Color = g.Key == true ? "#dc3545" :
                        g.Key == false ? "#28a745" :
                        "#6c757d"
            }).ToList();
        var totalDisq = disqualificationGroups.Sum(g => g.Count);
        var disqualificationData = disqualificationGroups.Select(g => new
        {
            Label = g.Label,
            Count = g.Count,
            Percentage = totalDisq > 0 ? (double)g.Count / totalDisq * 100 : 0,
            Color = g.Color
        }).ToList();


        ViewBag.DisqualificationData = disqualificationData;

        return View();
    }
    [Authorize]
    public ActionResult BarCharts(int? branchId, int? genderId)
    {
        // لیست ثابت شعبه‌ها
        var branches = new List<SelectListItem>
    {
        new SelectListItem { Value = "", Text = "کلیه شعب" },
        new SelectListItem { Value = "1", Text = "کرج" },
        new SelectListItem { Value = "2", Text = "اصفهان" }
    };

        ViewBag.Branches = branches;
        ViewBag.SelectedBranchId = branchId;

        var applicants = db.Drivers.ToList(); // دریافت داده‌ها از دیتابیس

        if (branchId.HasValue)
        {
            applicants = applicants.Where(a => a.BranchId == branchId.Value).ToList();
        }
        if (genderId.HasValue)
            applicants = applicants.Where(a => a.GenderId == genderId.Value).ToList();
        // تابع کمکی برای گرفتن درصد گروه‌بندی یک فیلد
        // ساخت دیکشنری FaTitle -> Id در حافظه
        var indexDict = db.EvaluatedIndexItems
                          .GroupBy(x => x.FaTitle)
                          .ToDictionary(g => g.Key, g => g.Min(x => x.Id));

        // تابع گروه‌بندی و مرتب‌سازی
        Func<IEnumerable<dynamic>, string, object> GetGroupData = (data, fieldName) =>
        {
            var groups = data
                .GroupBy(d => d.GetType().GetProperty(fieldName).GetValue(d, null) ?? "نامشخص")
                .Select(g => new
                {
                    Label = g.Key,
                    Count = g.Count()
                })
                .ToList();

            // مرتب‌سازی گروه‌ها بر اساس Id از دیکشنری
            groups = groups
                .OrderBy(g => indexDict.ContainsKey(g.Label) ? indexDict[g.Label] : int.MaxValue)
                .ToList();

            var total = groups.Sum(g => g.Count);

            return groups.Select(g => new
            {
                Label = g.Label,
                Count = g.Count,
                Percentage = total > 0 ? (double)g.Count / total * 100 : 0
            }).ToList();
        };





        //// گروه‌بندی سفارشی برای سن
        //Func<IEnumerable<dynamic>, object> GetAgeGroupData = (data) =>
        //{
        //    var groups = data
        //        .GroupBy(d =>
        //        {
        //            int age = d.Age.HasValue ? d.Age.Value : 0; // Cast صحیح
        //            if (age < 20) return "زیر 20";
        //            if (age <= 25) return "20-25";
        //            if (age <= 30) return "26-30";
        //            if (age <= 35) return "31-35";
        //            if (age <= 40) return "36-40";
        //            return "بالای 40";
        //        })
        //        .Select(g => new { Label = g.Key, Count = g.Count() })
        //        .ToList();

        //    var total = groups.Sum(g => g.Count);

        //    return groups.Select(g => new
        //    {
        //        Label = g.Label,
        //        Count = g.Count,
        //        Percentage = (double)g.Count / total * 100
        //    }).ToList();
        //};

        //// گروه‌بندی سفارشی برای BMI
        //Func<IEnumerable<dynamic>, object> GetBmiGroupData = (data) =>
        //{
        //    var groups = data
        //        .GroupBy(d =>
        //        {
        //            double bmi = d.Bmi.HasValue ? (double)d.Bmi.Value : 0; // Cast به double
        //            if (bmi < 18.5) return "کم‌وزن";
        //            if (bmi < 25) return "نرمال";
        //            if (bmi < 30) return "اضافه وزن";
        //            if (bmi < 35) return "چاقی درجه 1";
        //            if (bmi < 40) return "چاقی درجه 2";
        //            return "چاقی مفرط";
        //        })
        //        .Select(g => new { Label = g.Key, Count = g.Count() })
        //        .ToList();

        //    var total = groups.Sum(g => g.Count);

        //    return groups.Select(g => new
        //    {
        //        Label = g.Label,
        //        Count = g.Count,
        //        Percentage = (double)g.Count / total * 100
        //    }).ToList();
        //};


        // داده‌های عمومی
        var chartData = new Dictionary<string, object>
    {
        { "سن", Util.GetAgeGroupData(applicants)},
        { "جنسیت", GetGroupData(applicants, "GenderCaption") },
        { "وضعیت تاهل", GetGroupData(applicants, "MaritalCaption") },
        { "وضعیت خدمت", GetGroupData(applicants.Where(t=>t.GenderId==1), "MilitaryStatusCaption") },
        { "میزان تحصیلات", GetGroupData(applicants, "EducationPointCaption") },
        { "سطح آشنایی با زبان انگلیسی", GetGroupData(applicants, "EnglishPointCaption") },
        { "گواهینامه", GetGroupData(applicants, "LicencePointCaption") },
        { "شاخص تناسب اندام", Util.GetBmiGroupData(applicants) },
        { "سابقه کاری مرتبط", GetGroupData(applicants, "WorkExpPointCaption") },
        { "آراستگی ظاهری", GetGroupData(applicants, "AppereancePointCaption") },
        { "شیوه برخورد و نوع رفتار", GetGroupData(applicants, "BehaviorPointCaption") },
        { "پاسخ به پرسش های طرح شده در مصاحبه حضوری", GetGroupData(applicants, "AnsweringPointCaption") },
        { "امتیاز کسب شده از ارزیابی در مصاحبه", GetGroupData(applicants, "FinalTotalPointCaption") },

    };

        // داده‌های HeightPointCaption جدا برای مردان و زنان
        var males = applicants.Where(a => a.GenderId == 1).ToList();
        var females = applicants.Where(a => a.GenderId == 2).ToList();

        chartData.Add("قد (آقایان)", GetGroupData(males, "HeightPointCaption"));
        chartData.Add("قد (بانوان)", GetGroupData(females, "HeightPointCaption"));

        ViewBag.ChartData = chartData;
        var disqualificationGroups = applicants
            .GroupBy(a => a.IsDisqualified)
            .Select(g => new
            {
                Label = g.Key == true ? "رد شده" :
                        g.Key == false ? "تأیید اولیه" :
                        "عدم تصمیم‌گیری",
                Count = g.Count(),
                Color = g.Key == true ? "#dc3545" :
                        g.Key == false ? "#28a745" :
                        "#6c757d"
            }).ToList();
        var totalDisq = disqualificationGroups.Sum(g => g.Count);
        var disqualificationData = disqualificationGroups.Select(g => new
        {
            Label = g.Label,
            Count = g.Count,
            Percentage = totalDisq > 0 ? (double)g.Count / totalDisq * 100 : 0,
            Color = g.Color
        }).ToList();


        ViewBag.DisqualificationData = disqualificationData;

        return View();
    }
}


