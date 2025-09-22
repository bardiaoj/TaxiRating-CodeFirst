using ClosedXML.Excel;
using DocumentFormat.OpenXml.EMMA;
using DocumentFormat.OpenXml.Office2010.ExcelAc;
using DocumentFormat.OpenXml.Office2016.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using Newtonsoft.Json;
using Recruiting.Models;
using Recruiting.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Recruiting.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private RecModel db = new RecModel();
        public async Task<ActionResult> Index(string NatCode, int page = 1, int perPage = 51)
        {
            if (!ModelState.IsValid)
                return View();
            var currentUser = User.Identity?.Name?.ToLower();
            int branchId = 1; // مقدار پیش‌فرض

            switch (currentUser)
            {
                case "admin":
                    branchId = 1;
                    break;
                case "esfadmin":
                    branchId = 2;
                    break;
                case "chabahar":
                    branchId = 3;
                    break;
                default:
                    branchId = 1; // اگر هیچکدوم نبود
                    break;
            }
            string apiUrl = $"https://jobs.one-holding.ir/api/jobapplications/{branchId}";
            var requestUrl = $"{apiUrl}?page={page}&per_page={perPage}";

            var client = new HttpClient();
            var request = new HttpRequestMessage(HttpMethod.Get, requestUrl);
            request.Headers.Add("Authorization", "Bearer smeCiaZacpWifo5hkBd2tuspyDZ5oMmZUjVmKwdVGmMZtzMazNLIW3KeNsVpbkwssqEuBkxtPjeXlOTC4xmoJCkPNrhEQoclDLvQuDzH8MqYTkXgNalHBnOffRDD8gle");

            // اضافه کردن هدرها
            if (!string.IsNullOrEmpty(NatCode))
                request.Headers.Add("National-Code", NatCode);

            //request.Headers.Add("page", page.ToString());
            //request.Headers.Add("per_page", perPage.ToString());

            try
            {
                var response = await client.SendAsync(request);
                response.EnsureSuccessStatusCode();
                var json = await response.Content.ReadAsStringAsync();

                var apiResponse = JsonConvert.DeserializeObject<ApiResponse>(json);

                var onlineList = Utility.Utility.LoadCandidatesFromJsonFile(await response.Content.ReadAsStringAsync());

                var manualQuery = db.Drivers.Where(d => d.BranchId == branchId);
                var manualList = manualQuery.OrderBy(d => d.Id).Skip((page - 1) * perPage).Take(perPage).ToList();
                var totalManual = manualQuery.Count();

                var compositeModel = new CompositeScoringViewModel
                {
                    OnlineList = onlineList,
                    ManualList = manualList,
                    CurrentPage = page,
                    PerPage = perPage,
                    TotalOnlineItems = apiResponse.total, // اگر API تعداد کل items رو برگرداند بهتره آن مقدار استفاده شود
                    TotalManualItems = totalManual
                };

                TempData["CompositeModel"] = compositeModel;
                TempData.Keep("CompositeModel");

                return View(compositeModel);
            }
            catch (TaskCanceledException ex) when (!ex.CancellationToken.IsCancellationRequested)
            {
                TempData["Timeout"] = true;
                return RedirectToAction("Index");
            }
            catch
            {
                TempData["ErrorMessage"] = "خطا در فراخوانی سرویس";
                return RedirectToAction("Index");
            }
        }


        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }
        [HttpGet]
        public ActionResult ExportToExcel()
        {
            var model = TempData["CompositeModel"] as CompositeScoringViewModel;
            if (model == null)
                return RedirectToAction("Index", "Home");

            using (var workbook = new ClosedXML.Excel.XLWorkbook())
            {
                var ws1 = workbook.Worksheets.Add("فرم استخدامی وبسایت");

                // تبدیل مدل به دیتاتیبل (با تایتل خودکار از پراپرتی‌ها)
                var dataTable = ToDataTableSimple(model.OnlineList);

                ws1.Cell(1, 1).InsertTable(dataTable);

                ws1.Columns().AdjustToContents();

                var ws2 = workbook.Worksheets.Add("فرم استخدام حضوری");

                // تبدیل مدل به دیتاتیبل (با تایتل خودکار از پراپرتی‌ها)
                var dataTable2 = ToDataTableSimple(model.ManualList);

                ws2.Cell(1, 1).InsertTable(dataTable2);

                ws2.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return File(stream.ToArray(),
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        "گزارش_امتیازدهی.xlsx");
                }
            }
        }

        public static DataTable ToDataTableSimple<T>(List<T> list)
        {
            var dt = new DataTable();
            var props = typeof(T).GetProperties()
                .Where(p => p.PropertyType.IsPrimitive ||
                            p.PropertyType == typeof(string) ||
                            p.PropertyType == typeof(DateTime) ||
                            p.PropertyType == typeof(decimal) ||
                            p.PropertyType == typeof(int?) ||
                            p.PropertyType == typeof(decimal?) ||
                            p.PropertyType == typeof(DateTime?))
                .ToArray();

            foreach (var prop in props)
            {
                dt.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
            }

            foreach (var item in list)
            {
                var row = dt.NewRow();
                foreach (var prop in props)
                {
                    row[prop.Name] = prop.GetValue(item) ?? DBNull.Value;
                }
                dt.Rows.Add(row);
            }

            return dt;
        }

        public ActionResult Search()
        {

            return PartialView();
        }

        public ActionResult SearchResult(string search)
        {

            return PartialView();
        }
    }
}