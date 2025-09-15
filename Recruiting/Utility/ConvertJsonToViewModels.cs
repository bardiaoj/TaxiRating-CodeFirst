using Newtonsoft.Json;
using Recruiting.Models;
using Recruiting.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace Recruiting.Utility
{
    public static class Utility
    {
        public static List<ScoringViewModel> LoadCandidatesFromJsonFile(string jsonContent)
        {
            var viewModels = new List<ScoringViewModel>();

            if (string.IsNullOrWhiteSpace(jsonContent))
            {
                return viewModels;
            }

            try
            {
                ApiResponse response = SafeDeserialize<ApiResponse>(jsonContent);

                if (response?.Data == null)
                {
                    return viewModels;
                }

                foreach (var candidate in response.Data)
                {
                    try
                    {
                        var vm = CreateViewModelFromCandidate(candidate);
                        if (vm != null)
                        {
                            viewModels.Add(vm);
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error processing candidate: {ex}");
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"JSON deserialization error: {ex}");
            }

            return viewModels;
        }

        private static ScoringViewModel CreateViewModelFromCandidate(CandidateData candidate)
        {
            if (candidate == null) return null;

            try
            {
                var vm = new ScoringViewModel
                {
                    CustId = SafeParseInt(candidate.Id, 0),
                    FirstName = candidate.First_name ?? string.Empty,
                    LastName = candidate.Last_name ?? string.Empty,
                    NatCode = candidate.National_code ?? string.Empty,
                    FieldOfStudy = candidate.Education_field ?? string.Empty,
                    Addr = candidate.Address ?? string.Empty,
                    MobileNo = candidate.Mobile ?? string.Empty,
                    PhoneNo = candidate.Phone_number ?? string.Empty,
                    Last_job_duration_months = SafeParseInt(candidate.Last_job_duration_months, 0).ToString(),
                    Last_job_company = candidate.Last_job_company ?? string.Empty,
                    Last_job_exit_reason = candidate.Last_job_exit_reason ?? string.Empty,
                    graduation_year = SafeParseInt(candidate.graduation_year, 0).ToString(),
                    driver_license_issue_date = candidate.driver_license_issue_date ?? string.Empty,
                    EmploymentFormCreateDate = candidate.created_at ?? string.Empty,
                    BirthDate = candidate.Birth_date ?? string.Empty,
                    PostalCode=candidate.postalcode ?? string.Empty,
                    // Safe mapping
                    //DegreeId = MapValue(LookupMappers.DegreeMapping, candidate.Education_level_title),
                    DegreeId =Convert.ToInt32(candidate.education_level_id),
                    EnglishMasteryId = Convert.ToInt32(candidate.english_proficiency_id),
                    DrivingLicenceTypeId = MapValue(LookupMappers.DrivingLicenceMapping, candidate.driver_license_type_title),
                    GenderId = MapValue(LookupMappers.GendersMapping, candidate.gender_text),
                    MaritalId = MapValue(LookupMappers.MaritalStatusMapping, candidate.marital_status_text),
                    MilitaryStatusId = MapValue(LookupMappers.MilitaryStatusMapping, candidate.military_status_text),
                    English_proficiency_title= candidate.English_proficiency_title

                };





                // Calculate BMI safely
                decimal heightMeters = vm.Height > 0 ? vm.Height / 100m : 1.7m;
                vm.BMI = vm.Weight > 0 ?
                    Math.Round(vm.Weight / (heightMeters * heightMeters), 1) : 0;

                // Calculate age safely
                vm.Age = CalculateAgeFromPersianDate(vm.BirthDate);

                return vm;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error creating view model: {ex}");
                return null;
            }
        }

        private static int SafeParseInt(string value, int defaultValue)
        {
            if (int.TryParse(value, out int result))
            {
                return result;
            }
            return defaultValue;
        }
        private static T SafeDeserialize<T>(string json) where T : new()
        {
            try
            {
                var result = JsonConvert.DeserializeObject<T>(json);
                return result != null ? result : new T();
            }
            catch
            {
                return new T();
            }
        }

        public static async Task<string> GetLatestDataOnline(string NatCode)
        {
            try
            {
                var client = new HttpClient();
                var request = new HttpRequestMessage(HttpMethod.Get, "https://jobs.one-holding.ir/api/jobapplications/1");
                request.Headers.Add("Authorization", "Bearer smeCiaZacpWifo5hkBd2tuspyDZ5oMmZUjVmKwdVGmMZtzMazNLIW3KeNsVpbkwssqEuBkxtPjeXlOTC4xmoJCkPNrhEQoclDLvQuDzH8MqYTkXgNalHBnOffRDD8gle");
                request.Headers.Add("National-Code", NatCode);

                var response = await client.SendAsync(request);
                response.EnsureSuccessStatusCode();

                return await response.Content.ReadAsStringAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"خطا در دریافت داده آنلاین: {ex}");
                return string.Empty;
            }
        }

        public static int CalculatePersianAge(string persianBirthDate)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(persianBirthDate)) return 0;

                var parts = persianBirthDate.Split('-');
                if (parts.Length != 3) return 0;

                int birthYear = SafeParseInt(parts[0], 0);
                int birthMonth = SafeParseInt(parts[1], 0);
                int birthDay = SafeParseInt(parts[2], 0);

                if (birthYear == 0 || birthMonth == 0 || birthDay == 0) return 0;

                PersianCalendar pc = new PersianCalendar();
                DateTime today = DateTime.Now;
                int currentYear = pc.GetYear(today);
                int currentMonth = pc.GetMonth(today);
                int currentDay = pc.GetDayOfMonth(today);

                int age = currentYear - birthYear;

                if (currentMonth < birthMonth ||
                   (currentMonth == birthMonth && currentDay < birthDay))
                {
                    age--;
                }

                int monthDiff = currentMonth - birthMonth;
                int dayDiff = currentDay - birthDay;

                if (dayDiff < 0)
                {
                    monthDiff--;
                    dayDiff += 30;
                }

                if (monthDiff < 0)
                {
                    monthDiff += 12;
                }

                double totalMonths = monthDiff + (dayDiff / 30.0);

                return totalMonths >= 6 ? age + 1 : age;
            }
            catch
            {
                return 0;
            }
        }

        public static List<ScoringViewModel> LoadCandidatesFromJsonFileOffline(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    return new List<ScoringViewModel>();
                }

                string jsonContent = File.ReadAllText(filePath);
                return LoadCandidatesFromJsonFile(jsonContent);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"خطا در خواندن فایل: {ex}");
                return new List<ScoringViewModel>();
            }
        }

        public static int CalculateAgeFromPersianDate(string persianDate)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(persianDate)) return 0;

                var parts = persianDate.Split('-');
                if (parts.Length < 3) return 0;

                int year = SafeParseInt(parts[0], 0);
                int month = SafeParseInt(parts[1], 1);
                int day = SafeParseInt(parts[2], 1);

                if (year == 0) return 0;

                var pc = new PersianCalendar();
                var birthDate = pc.ToDateTime(year, month, day, 0, 0, 0, 0);
                var today = DateTime.Today;

                int age = today.Year - birthDate.Year;
                if (birthDate > today.AddYears(-age)) age--;
                return age;
            }
            catch
            {
                return 0;
            }
        }

        private static int MapValue(Dictionary<string, int> mappingDict, string value)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(value) || mappingDict == null)
                    return 0;

                string normalizedValue = value.Trim();

                if (mappingDict.TryGetValue(normalizedValue, out int id))
                {
                    return id;
                }

                // Fallback logic
                var closeMatch = mappingDict.Keys.FirstOrDefault(k =>
                    k.Contains(normalizedValue) || normalizedValue.Contains(k));

                if (closeMatch != null)
                {
                    return mappingDict[closeMatch];
                }

                return 0;
            }
            catch
            {
                return 0;
            }
        }

        public static class LookupMappers
        {
            public static Dictionary<string, int> DegreeMapping = new Dictionary<string, int>
            {
                {"زیردیپلم", 1},
                {"دیپلم", 2},
                {"کاردانی", 3},
                {"کارشناسی", 4},
                {"کارشناسی ارشد", 5},
                {"دکتری", 6}
            };

            public static Dictionary<string, int> EnglishMasteryMapping = new Dictionary<string, int>
            {
                {"بدون دانش", 1},
                {"پایه", 2},
                {"متوسط", 3},
                {"خوب", 4},
                {"عالی", 5}
            };

            public static Dictionary<string, int> DrivingLicenceMapping = new Dictionary<string, int>
            {
                {"پایه یک", 1},
                {"پایه دو", 2},
                {"پایه سه", 3}
            };

            public static Dictionary<string, int> GendersMapping = new Dictionary<string, int>
            {
                {"آقا", 1},
                {"خانم", 2},
            };

            public static Dictionary<string, int> MaritalStatusMapping = new Dictionary<string, int>
            {
                {"مجرد", 1},
                {"متأهل", 2},
            };

            public static Dictionary<string, int> MilitaryStatusMapping = new Dictionary<string, int>
            {
                {"معاف", 1},
                {"پایان خدمت", 2},
            };
        }
    }
}