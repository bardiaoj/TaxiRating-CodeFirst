using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Recruiting.Models.ViewModels
{


    public class ScoringViewModel
    {
        [Display(Name = "شناسه")]
        public int CustId { get; set; }

        [Required(ErrorMessage = "الزامی")]
        [MaxLength(100)]
        [Display(Name = "نام")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "الزامی")]
        [MaxLength(100)]
        [Display(Name = "نام خانوادگی")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "الزامی")]
        [MaxLength(100)]
        [Display(Name = "نام پدر")]
        public string FathersName { get; set; }

        [Required(ErrorMessage = "کد ملی الزامی است")]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "کد ملی باید دقیقاً 10 رقم باشد")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "کد ملی باید فقط شامل اعداد باشد")]
        [Display(Name = "کد ملی")]
        public string NatCode { get; set; }

        [Required(ErrorMessage = "الزامی")]
        [MaxLength(50, ErrorMessage = "حداکثر تعداد کاراکتر 50")]
        [Display(Name = "رشته تحصیلی")]
        public string FieldOfStudy { get; set; }

        [Required(ErrorMessage = "الزامی")]
        [MaxLength(200, ErrorMessage = "حداکثر تعداد کاراکتر 200")]
        [Display(Name = "آدرس")]
        public string Addr { get; set; }

        [Required(ErrorMessage = "الزامی")]
        [Display(Name = "شماره همراه")]
        public string MobileNo { get; set; }

        //[Required(ErrorMessage = "الزامی")]
        [Display(Name = "شماره تلفن")]
        public string PhoneNo { get; set; }

        [Required(ErrorMessage = "الزامی")]
        [Display(Name = "وضعیت تأهل")]
        public int MaritalId { get; set; }

        [Required(ErrorMessage = "الزامی")]
        [Display(Name = "جنسیت")]
        public int GenderId { get; set; }

        [Required(ErrorMessage = "الزامی")]
        [Display(Name = "سن")]
        public int Age { get; set; }

        [Required(ErrorMessage = "الزامی")]
        [Display(Name = "میزان تحصیلات")]
        public int DegreeId { get; set; }

        [Required(ErrorMessage = "الزامی")]
        [Display(Name = "سطح آشنایی با زبان انگلیسی")]
        public int EnglishMasteryId { get; set; }

        [Required(ErrorMessage = "الزامی")]
        [Display(Name = "نوع گواهینامه رانندگی")]
        public int DrivingLicenceTypeId { get; set; }

        [Required(ErrorMessage = "الزامی")]
        [Range(1, 220, ErrorMessage = "داده نامعتبر")]
        [Display(Name = "قد (سانتی‌متر)")]
        public int Height { get; set; }

        [Required(ErrorMessage = "الزامی")]
        [Range(1, 300, ErrorMessage = "داده نامعتبر")]
        [Display(Name = "وزن (کیلوگرم)")]
        public decimal Weight { get; set; }

        [Display(Name = "شاخص توده بدنی (BMI)")]
        public decimal BMI { get; set; }
        [Required(ErrorMessage = "الزامی")]
        [Range(0, 100, ErrorMessage = "بازه غیرمجاز")]
        [Display(Name = "سابقه کار مرتبط (سال)")]
        public int RelevantWorkExperience { get; set; }

        [Required(ErrorMessage = "الزامی")]
        [Display(Name = "آراستگی ظاهری")]
        public int AppearanceId { get; set; }

        [Required(ErrorMessage = "الزامی")]
        [Display(Name = "شیوه برخورد و نوع رفتار")]
        public int BehaviorId { get; set; }

        [Required(ErrorMessage = "الزامی")]
        [Display(Name = "پاسخ به پرسش های طرح شده در مصاحبه حضوری")]
        public int AnsweringId { get; set; }

        [Display(Name = "امتیاز کل")]
        public int TotalScore { get; set; }

        [Display(Name = "وضعیت نظام وظیفه")]
        public int MilitaryStatusId { get; set; }

        [Display(Name = "آخرین شرکت محل کار")]
        public string Last_job_company { get; set; }

        [Display(Name = "آخرین سمت شغلی")]
        public string Last_job_position { get; set; }

        [Display(Name = "مدت اشتغال (ماه)")]
        public string Last_job_duration_months { get; set; }

        [Display(Name = "علت ترک کار")]
        public string Last_job_exit_reason { get; set; }

        [Display(Name = "جنسیت (متن)")]
        public string gender_text { get; set; }

        [Display(Name = "وضعیت تأهل (متن)")]
        public string marital_status_text { get; set; }

        [Display(Name = "پیش‌ شماره تلفن")]
        public string phone_country_code { get; set; }

        [Display(Name = "شماره تلفن ثابت")]
        public string phone_number { get; set; }

        [Display(Name = "وضعیت نظام وظیفه (متن)")]
        public string military_status_text { get; set; }

        [Display(Name = "کد پستی")]
        public string PostalCode { get; set; }
        [Display(Name = "پذیرش شبکاری")]
        public bool NightShift { get; set; }

        [Display(Name = "سال فارغ‌التحصیلی")]
        public string graduation_year { get; set; }

        [Display(Name = "نوع گواهینامه رانندگی (متن)")]
        public string driver_license_type_title { get; set; }

        [Display(Name = "تاریخ صدور گواهینامه")]
        public string driver_license_issue_date { get; set; }

        [Display(Name = "تاریخ انقضای گواهینامه")]
        public string validity_date_of_driving_license { get; set; }

        [Display(Name = "عدم پذیرش")]
        public bool IsDisqualified { get; set; }

        [Display(Name = "دلیل عدم پذیرش")]
        public string DisqualificationReason { get; set; }
        [Display(Name = "دلیل پذیرش")]
        public string QualificationReason { get; set; }
        public string EmploymentFormCreateDate { get; set; }
        public string BirthDate { get; set; }


        public int AgePoint { get; set; }
        public int EducationPoint { get; set; }
        public int EnglishPoint { get; set; }
        public int LicencePoint { get; set; }
        public int HeightPoint { get; set; }
        public decimal BmiPoint { get; set; }
        public int WorkExpPoint { get; set; }
        public int AppereancePoint { get; set; }
        public int BehaviorPoint { get; set; }
        public int AnsweringPoint { get; set; }
        public string EducationPointCaption { get; set; }
        public string BmiPointCaption { get; set; }        
        public string EnglishPointCaption { get; set; }
        public string LicencePointCaption { get; set; }
        public string AppereancePointCaption { get; set; }
        public string BehaviorPointCaption { get; set; }
        public string AnsweringPointCaption { get; set; }
        public string GenderCaption { get; set; }
        public string MaritalCaption { get; set; }
        public string MilitaryStatusCaption { get; set; }
        public int FinalTotalScore { get; set; }
        public string FinalTotalPointCaption { get; set; }
        public string English_proficiency_title { get; set; }

        public HttpPostedFileBase PhotoFile { get; set; }

        public string PhotoPath { get; set; } // مسیر ذخیره‌شده فایل در سرور
        
        public List<Drivers> DriverLst { get; set; }
    }


    public class ApiResponse
    {
        public string Status { get; set; }
        public string User { get; set; }
        public int Count { get; set; }
        public int total { get; set; }

        public List<CandidateData> Data { get; set; }
    }

    public class CandidateData
    {
        public string Id { get; set; }
        public string Ad_id { get; set; }
        public string First_name { get; set; }
        public string Last_name { get; set; }
        public string Mobile { get; set; }
        public string National_code { get; set; }
        public string Phone_number { get; set; }
        public string Birth_date { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string Education_field { get; set; }
        public string Education_level_title { get; set; }
        public string English_proficiency_title { get; set; }

        public string Last_job_company { get; set; }
        public string Last_job_position { get; set; }
        public string Last_job_duration_months { get; set; }
        public string Last_job_exit_reason { get; set; }
        public string gender_text { get; set; }
        public string gender { get; set; }
        public string marital_status_text { get; set; }
        public string phone_country_code { get; set; }
        public string phone_number { get; set; }
        public string military_status_text { get; set; }
        public string postalcode { get; set; }
        public string graduation_year { get; set; }
        public string driver_license_type_title { get; set; }
        public string driver_license_issue_date { get; set; }
        public string validity_date_of_driving_license { get; set; }
        public string created_at { get; set; }
        public string education_level_id { get; set; }
        public string english_proficiency_id { get; set; }


        




    }


}