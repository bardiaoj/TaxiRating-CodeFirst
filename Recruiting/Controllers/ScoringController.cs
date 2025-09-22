using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Recruiting.Models;
using Recruiting.Models.ViewModels;
using Recruiting.Utility;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Mvc;
using System.Web.UI.WebControls;
using static System.Web.Razor.Parser.SyntaxConstants;

namespace Recruiting.Controllers
{
    public class ScoringController : Controller
    {
        private RecModel db = new RecModel();

        public ActionResult ManualEntry()
        {
            return RedirectToAction("Index", new { id = "" });
        }
        // GET: Scoring
        public async Task<ActionResult> Index(string id)
        {
            var model = new ScoringViewModel();

            try
            {
                if (string.IsNullOrWhiteSpace(id))
                {
                    SetViewBags(model);
                    model.GenderId = 1;
                    return View(model);
                }
                else
                {
                    ViewBag.ReadOnlyFields = new List<string>();
                    //ViewBag.ReadOnlyFields = new List<string> { "GenderId" };
                    //ViewBag.ReadOnlyFields = new List<string> { "Age", "DegreeId", "EnglishMasteryId", "DrivingLicenceTypeId",
                    //	"AppearanceId", "BehaviorId", "NatCode", "DegreeId", };
                }
                // ✅ تشخیص esfAdmin و انتخاب URL مناسب
                var currentUser = User.Identity?.Name;
                int branchId = 1; // مقدار پیش‌فرض

                if (string.Equals(currentUser, "admin", StringComparison.OrdinalIgnoreCase))
                {
                    branchId = 1;
                }
                else if (string.Equals(currentUser, "esfadmin", StringComparison.OrdinalIgnoreCase))
                {
                    branchId = 2;
                }
                else if (string.Equals(currentUser, "chabahar", StringComparison.OrdinalIgnoreCase))
                {
                    branchId = 3;
                }

                var apiUrl = $"https://jobs.one-holding.ir/api/jobapplications/{branchId}";

                var client = new HttpClient();
                var request = new HttpRequestMessage(HttpMethod.Get, apiUrl);
                request.Headers.Add("Authorization", "Bearer smeCiaZacpWifo5hkBd2tuspyDZ5oMmZUjVmKwdVGmMZtzMazNLIW3KeNsVpbkwssqEuBkxtPjeXlOTC4xmoJCkPNrhEQoclDLvQuDzH8MqYTkXgNalHBnOffRDD8gle");
                request.Headers.Add("National-Code", id);

                HttpResponseMessage response;
                try
                {
                    response = await client.SendAsync(request);
                    response.EnsureSuccessStatusCode();
                }
                catch (HttpRequestException ex)
                {
                    TempData["ErrorMessage"] = $"خطا در ارتباط با سرور: {ex.Message}";
                    return View(model);
                }

                string jsonContent = await response.Content.ReadAsStringAsync();
                var vm = Utility.Utility.LoadCandidatesFromJsonFile(jsonContent);

                var entity = vm?.FirstOrDefault();
                if (entity != null)
                {
                    model = entity;
                    //PopulateViewBags(model);
                    SetViewBags(model);

                }
                else
                {
                    TempData["ErrorMessage"] = "اطلاعات متقاضی یافت نشد";
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"خطای شدید: {ex}");
                TempData["ErrorMessage"] = "خطای غیرمنتظره در پردازش اطلاعات";
            }

            return View(model);
        }

        [HttpPost]
        public ActionResult Index(ScoringViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (db.Drivers.Any(t => t.NationalCode == model.NatCode))
                {
                    SetViewBags(model);
                    ModelState.AddModelError("NatCode", "ثبت کاربر تکراری امکانپذیر نمی باشد");
                    ViewBag.Duplicate = "true";
                    return View(model);
                }
                // ذخیره عکس اگر انتخاب شده بود
                if (model.PhotoFile != null && model.PhotoFile.ContentLength > 0)
                {
                    string fileName = $"{Guid.NewGuid()}{Path.GetExtension(model.PhotoFile.FileName)}";
                    string path = Server.MapPath("~/Uploads/Photos/");
                    if (!Directory.Exists(path))
                        Directory.CreateDirectory(path);

                    string fullPath = Path.Combine(path, fileName);
                    model.PhotoFile.SaveAs(fullPath);

                    // ذخیره مسیر نسبی در مدل برای ذخیره در DB
                    model.PhotoPath = $"/Uploads/Photos/{fileName}";
                }
                ScoreCalculator s = new ScoreCalculator(db.EvaluatedIndexFurmulas.Where(t => t.EvaluatedIndexes.IsCountForScoring == true).ToList());
                model.AgePoint = (int)s.GetScore(1, model);
                model.EducationPoint = (int)s.GetScore(2, model);
                model.EnglishPoint = (int)s.GetScore(3, model);
                model.LicencePoint = (int)s.GetScore(4, model);
                if (model.GenderId == 1)
                {
                    model.HeightPoint = (int)s.GetScore(5, model); // برای آقایان
                }
                else
                {
                    model.HeightPoint = (int)s.GetScore(6, model); // برای بانوان
                }
                decimal heightMeters = model.Height > 0 ? model.Height / 100m : 1.7m;
                model.BMI = model.Weight > 0 ?
                Math.Round(model.Weight / (heightMeters * heightMeters), 1) : 0;

                model.BmiPoint = (int)s.GetScore(7, model);
                model.WorkExpPoint = (int)s.GetScore(8, model);
                model.AppereancePoint = (int)s.GetScore(9, model);
                model.BehaviorPoint = (int)s.GetScore(10, model);
                model.AnsweringPoint = (int)s.GetScore(11, model);
                model.TotalScore = model.AgePoint + model.EducationPoint + model.EnglishPoint + model.LicencePoint + model.HeightPoint + Convert.ToInt32(model.BmiPoint) +
                  model.WorkExpPoint + model.AppereancePoint + model.BehaviorPoint + model.AnsweringPoint;
                ;
                return RedirectToAction("FinalResult", new { id = SaveToDatabase(model), websiteId = model.CustId });

            }

            else
            {
                SetViewBags(model);

                return View(model);


            }
        }

        private void SetViewBags(ScoringViewModel model = null)
        {
            var allItems = db.EvaluatedIndexItems.AsNoTracking().ToList();

            ViewBag.DegreeId = new SelectList(allItems.Where(t => t.IndexId == 2), "SelectedVal", "FaTitle", model?.DegreeId);
            ViewBag.GenderId = new SelectList(allItems.Where(t => t.IndexId == 13), "SelectedVal", "FaTitle", model?.GenderId);
            ViewBag.EnglishMasteryId = new SelectList(allItems.Where(t => t.IndexId == 3), "SelectedVal", "FaTitle", model?.EnglishMasteryId);
            ViewBag.DrivingLicenceTypeId = new SelectList(allItems.Where(t => t.IndexId == 4), "SelectedVal", "FaTitle", model?.DrivingLicenceTypeId);
            ViewBag.AppearanceId = new SelectList(allItems.Where(t => t.IndexId == 9), "SelectedVal", "FaTitle", model?.AppearanceId);
            ViewBag.BehaviorId = new SelectList(allItems.Where(t => t.IndexId == 10), "SelectedVal", "FaTitle", model?.BehaviorId);
            ViewBag.AnsweringId = new SelectList(allItems.Where(t => t.IndexId == 11), "SelectedVal", "FaTitle", model?.AnsweringId);
            ViewBag.MaritalId = new SelectList(allItems.Where(t => t.IndexId == 15), "SelectedVal", "FaTitle", model?.MaritalId);
            ViewBag.MilitaryStatusId = new SelectList(allItems.Where(t => t.IndexId == 14), "SelectedVal", "FaTitle", model?.MilitaryStatusId);
        }

        public ActionResult FinalResult(int? id, int? websiteId)
        {
            Drivers driver = null;

            if (id.HasValue)
                driver = db.Drivers.Find(id.Value);

            if (driver == null && websiteId.HasValue)
                driver = db.Drivers.FirstOrDefault(d => d.WebsiteId == websiteId.Value);

            //ViewBag.AllEvaluatedIndexItems = db.EvaluatedIndexItems.Include("EvaluatedIndexes").ToList();
            ViewBag.AllEvaluatedIndexFurmulas = db.EvaluatedIndexFurmulas.ToList();
            ViewBag.AllEvaluatedIndexItems = db.EvaluatedIndexItems.Include("EvaluatedIndexes").ToList();
            int totalCount = db.Drivers.Count();
            int betterOrEqual = db.Drivers.Count(d => d.FinalTotalScore <= driver.FinalTotalScore);
            int percent = (int)Math.Round((double)betterOrEqual * 100 / totalCount);

            ViewBag.ComparisonPercent = percent;
            return View(driver);


        }
        private void PopulateViewBags(ScoringViewModel model)
        {
            try
            {
                ViewBag.DegreeId = SafeSelectList(2, model?.DegreeId);
                ViewBag.GenderId = SafeSelectList(13, model?.GenderId);
                ViewBag.EnglishMasteryId = SafeSelectList(3, model?.EnglishMasteryId);
                ViewBag.DrivingLicenceTypeId = SafeSelectList(4, model?.DrivingLicenceTypeId);
                ViewBag.AppearanceId = SafeSelectList(9, model?.AppearanceId);
                ViewBag.BehaviorId = SafeSelectList(10, model?.BehaviorId);
                ViewBag.AnsweringId = SafeSelectList(11, model?.AnsweringId);
                ViewBag.MaritalId = SafeSelectList(15, model?.MaritalId);
                ViewBag.MilitaryStatusId = SafeSelectList(14, model?.MilitaryStatusId);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"خطا در ایجاد لیست‌ها: {ex}");
            }
        }

        private SelectList SafeSelectList(int indexId, int? selectedValue)
        {
            try
            {
                var items = db.EvaluatedIndexItems
                    .AsNoTracking()
                    .Where(t => t.IndexId == indexId)
                    .ToList();

                return new SelectList(items, "SelectedVal", "FaTitle", selectedValue);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"خطا در ایجاد لیست برای IndexId={indexId}: {ex}");
                return new SelectList(Enumerable.Empty<SelectListItem>());
            }
        }
        public int SaveToDatabase(ScoringViewModel viewModel)
        {
            try
            {
                using (var context = new RecModel())
                {
                    var scoreCalculator = new ScoreCalculator(
                        context.EvaluatedIndexFurmulas
                        .Where(t => t.EvaluatedIndexes.IsCountForScoring == true)
                        .ToList()
                    );

                    // محاسبه BMI اگر لازم بود
                    decimal heightMeters = viewModel.Height > 0 ? viewModel.Height / 100m : 1.7m;
                    viewModel.BmiPoint = viewModel.Weight > 0
                        ? Math.Round(viewModel.Weight / (heightMeters * heightMeters), 1)
                        : 0;

                    // محاسبه امتیازها
                    viewModel.AgePoint = (int)(scoreCalculator.GetScore(1, viewModel) ?? 0);
                    viewModel.EducationPoint = (int)(scoreCalculator.GetScore(2, viewModel) ?? 0);
                    viewModel.EnglishPoint = (int)(scoreCalculator.GetScore(3, viewModel) ?? 0);
                    viewModel.LicencePoint = (int)(scoreCalculator.GetScore(4, viewModel) ?? 0);
                    viewModel.HeightPoint = (int)(scoreCalculator.GetScore(viewModel.GenderId == 1 ? 5 : 6, viewModel) ?? 0);
                    viewModel.BmiPoint = (int)(scoreCalculator.GetScore(7, viewModel) ?? 0);
                    viewModel.WorkExpPoint = (int)(scoreCalculator.GetScore(8, viewModel) ?? 0);
                    viewModel.AppereancePoint = (int)(scoreCalculator.GetScore(9, viewModel) ?? 0);
                    viewModel.BehaviorPoint = (int)(scoreCalculator.GetScore(10, viewModel) ?? 0);
                    viewModel.AnsweringPoint = (int)(scoreCalculator.GetScore(11, viewModel) ?? 0);

                    viewModel.TotalScore = viewModel.AgePoint + viewModel.EducationPoint + viewModel.EnglishPoint +
                                           viewModel.LicencePoint + viewModel.HeightPoint + Convert.ToInt32(viewModel.BmiPoint) +
                                           viewModel.WorkExpPoint + viewModel.AppereancePoint +
                                           viewModel.BehaviorPoint + viewModel.AnsweringPoint;

                    var driver = new Drivers
                    {
                        WebsiteId = viewModel.CustId,
                        FirstName = viewModel.FirstName,
                        LastName = viewModel.LastName,
                        GenderId = viewModel.GenderId,
                        FatherName = viewModel.FathersName,
                        MaritalId = viewModel.MaritalId,
                        MobileNo = viewModel.MobileNo,
                        NationalCode = viewModel.NatCode,
                        TelNo = viewModel.PhoneNo,
                        BirthDate = ParsePersianDate(viewModel.BirthDate),
                        MilitaryStatusId = viewModel.MilitaryStatusId,
                        PostalCode = viewModel.PostalCode,
                        Address = viewModel.Addr,
                        DegreeId = viewModel.DegreeId,
                        FieldOfStudy = viewModel.FieldOfStudy,
                        YearId = ParseInt(viewModel.graduation_year),
                        LicenceTypeId = viewModel.DrivingLicenceTypeId,
                        DriverLicenceIssueDate = ParsePersianDate(viewModel.driver_license_issue_date),
                        DriverLicenceExpirationDate = ParsePersianDate(viewModel.validity_date_of_driving_license),
                        EnglishMasteryId = viewModel.EnglishMasteryId,
                        LastCompanyName = viewModel.Last_job_company,
                        Position = viewModel.Last_job_position,
                        LeavingWorkReason = viewModel.Last_job_exit_reason,
                        GraduationYear = viewModel.graduation_year,
                        LastCompanyDurationMonth = ParseInt(viewModel.Last_job_duration_months),
                        Weight = viewModel.Weight,
                        Height = viewModel.Height,
                        EmploymentFormCreateDate = ParsePersianDate(viewModel.EmploymentFormCreateDate),
                        RelevantWorkExperience = viewModel.RelevantWorkExperience,
                        PhoneNo = viewModel.PhoneNo,
                        Age = viewModel.Age,
                        CreatedDate = DateTime.Now,
                        BranchId = User.Identity?.Name?.ToLower() == "esfadmin" ? 2
          : User.Identity?.Name?.ToLower() == "chabahar" ? 3
          : 1,                        // ذخیره امتیازها
                        AgePoint = viewModel.AgePoint,
                        EducationPoint = viewModel.EducationPoint,
                        EnglishPoint = viewModel.EnglishPoint,
                        LicencePoint = viewModel.LicencePoint,
                        HeightPoint = viewModel.HeightPoint,
                        BmiPoint = Convert.ToInt32(viewModel.BmiPoint),
                        WorkExpPoint = viewModel.WorkExpPoint,
                        AppereancePoint = viewModel.AppereancePoint,
                        BehaviorPoint = viewModel.BehaviorPoint,
                        AnsweringPoint = viewModel.AnsweringPoint,
                        Bmi = viewModel.BMI,
                        // ذخیره کپشن‌ها
                        EducationPointCaption = GetCaption(context, 2, viewModel.DegreeId),
                        EnglishPointCaption = GetCaption(context, 3, viewModel.EnglishMasteryId),
                        LicencePointCaption = GetCaption(context, 4, viewModel.DrivingLicenceTypeId),
                        AppereancePointCaption = GetCaption(context, 9, viewModel.AppearanceId),
                        BehaviorPointCaption = GetCaption(context, 10, viewModel.BehaviorId),
                        AnsweringPointCaption = GetCaption(context, 11, viewModel.AnsweringId),
                        GenderCaption = GetCaption(context, 13, viewModel.GenderId),
                        MaritalCaption = GetCaption(context, 15, viewModel.MaritalId),
                        MilitaryStatusCaption = GetCaption(context, 14, viewModel.MilitaryStatusId),

                        HeightPointCaption = GetCaptionByPoint(context, viewModel.GenderId == 1 ? 5 : 6, viewModel.HeightPoint),
                        BmiPointCaption = GetCaptionByPoint(context, 7, Convert.ToInt32(viewModel.BmiPoint)),
                        WorkExpPointCaption = GetCaptionByPoint(context, 8, viewModel.WorkExpPoint),
                        TotalPoint = viewModel.TotalScore,
                        TotalPointCaption = GetAutoCaption(context, 12, viewModel.TotalScore),
                        AgePointCaption = GetCaptionByPoint(context, 1, viewModel.AgePoint),
                        PhotoPath = viewModel.PhotoPath,
                        NightShift = viewModel.NightShift

                    };

                    // تعیین نمره نهایی بر اساس شرایط خاص
                    if (driver.TotalPoint < 12 || driver.AppereancePoint == 0 || driver.BehaviorPoint == 0)
                    {
                        driver.FinalTotalScore = 0;
                        driver.FinalTotalPointCaption = GetAutoCaption(context, 12, 0);
                    }
                    else
                    {
                        driver.FinalTotalScore = driver.TotalPoint;
                        driver.FinalTotalPointCaption = driver.TotalPointCaption;
                    }
                    driver.CreatedBy = User.Identity.Name;
                    context.Drivers.Add(driver);
                    context.SaveChanges();

                    return driver.Id;

                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"خطا در ذخیره سازی: {ex}");
                return 0;
            }
        }

        private string GetCaptionByPoint(RecModel context, int indexId, int point)
        {

            var formula = context.EvaluatedIndexFurmulas
                .FirstOrDefault(f =>
                    f.IndexId == indexId &&
                    (f.Point == point)
                );

            if (formula == null)
                return null;

            var item = context.EvaluatedIndexItems
                .FirstOrDefault(e => e.IndexId == indexId && e.SelectedVal == formula.SelectedItem);


            return item?.FaTitle;
        }
        private string GetAutoCaption(RecModel context, int indexId, int? value)
        {
            if (!value.HasValue) return null;

            var formula = context.EvaluatedIndexFurmulas
                .FirstOrDefault(f =>
                    f.IndexId == indexId && f.MinVal <= value && f.MaxVal > value
                );

            if (formula == null)
                return null;

            // از SelectedItem استفاده می‌کنیم برای یافتن FaTitle از جدول IndexItems
            var rangeItem = context.EvaluatedIndexItems
                .FirstOrDefault(e => e.IndexId == indexId && e.SelectedVal == formula.SelectedItem.Value);

            return rangeItem?.FaTitle;
        }

        private string GetCaption(RecModel context, int indexId, int? selectedVal)
        {
            if (!selectedVal.HasValue) return null;

            var item = context.EvaluatedIndexItems
                .FirstOrDefault(e => e.IndexId == indexId && e.SelectedVal == selectedVal.Value);

            return item?.FaTitle;
        }

        private DateTime? ParsePersianDate(string persianDate)
        {
            if (string.IsNullOrWhiteSpace(persianDate)) return null;

            try
            {
                var parts = persianDate.Split('-');
                if (parts.Length != 3) return null;

                int year = int.Parse(parts[0]);
                int month = int.Parse(parts[1]);
                int day = int.Parse(parts[2]);

                var pc = new System.Globalization.PersianCalendar();
                return pc.ToDateTime(year, month, day, 0, 0, 0, 0);
            }
            catch
            {
                return null;
            }
        }

        private int? ParseInt(string value)
        {
            if (int.TryParse(value, out int result))
                return result;
            return null;
        }

        private class RecaptchaResponse
        {
            public bool Success { get; set; }
            [JsonProperty("error-codes")]
            public ICollection<string> ErrorCodes { get; set; }
            public RecaptchaResponse()
            {
                ErrorCodes = new HashSet<string>();
            }
        }
        [HttpPost]
        public ActionResult SetApprovalStatus(int? id, int? WebsiteId, string action, string comment)
        {
            Drivers driver;

            if (WebsiteId.HasValue && WebsiteId.Value != 0)
                driver = db.Drivers.FirstOrDefault(d => d.WebsiteId == WebsiteId.Value);
            else
                driver = db.Drivers.FirstOrDefault(d => d.Id == id);

            if (driver == null)
                return HttpNotFound();

            if (action == "approve")
            {
                driver.IsDisqualified = false;
                driver.QualificationReason = comment;
            }
            else if (action == "disqualify")
            {
                driver.IsDisqualified = true;
                driver.DisqualificationReason = comment;
                driver.FinalTotalPointCaption = "پذیرش نشده";
            }

            db.SaveChanges();
            TempData["Message"] = "وضعیت ثبت شد.";
            return RedirectToAction("FinalResult", new { id = driver.Id, websiteId = driver.WebsiteId });

        }



    }
}