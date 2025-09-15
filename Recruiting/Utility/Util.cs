using System;
using System.Collections.Generic;
using System.IO.Packaging;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace Recruiting.Utility
{
    public static class Util
    {
        public static string HashPassword(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(password);
                byte[] hash = sha.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }

        //// گروه‌بندی سن
        //public static object GetAgeGroupData(IEnumerable<dynamic> data)
        //{
        //    var groups = data
        //        .GroupBy(d =>
        //        {
        //            int age = 0;
        //            var ageProp = d.GetType().GetProperty("Age");
        //            if (ageProp != null)
        //            {
        //                var val = ageProp.GetValue(d, null);
        //                if (val != null)
        //                    age = Convert.ToInt32(val); // Cast درست
        //            }

        //            if (age < 20) return "کمتر از 20 سال";
        //            if (age <= 25) return "20-25";
        //            if (age <= 30) return "26-30";
        //            if (age <= 35) return "31-35";
        //            if (age <= 40) return "36-40";
        //            return "بیش از 40 سال";
        //        })
        //        .Select(g => new { Label = g.Key, Count = g.Count() })
        //        .ToList();

        //    // مرتب‌سازی ترتیب منطقی
        //    var order = new[] { "کمتر از 20 سال", "20-25", "26-30", "31-35", "36-40", "بیش از 40 سال" };
        //    groups = groups.OrderBy(g => Array.IndexOf(order, g.Label)).ToList();

        //    var total = groups.Sum(g => g.Count);

        //    return groups.Select(g => new
        //    {
        //        Label = g.Label,
        //        Count = g.Count,
        //        Percentage = total > 0 ? (double)g.Count / total * 100 : 0
        //    }).ToList();
        //}
        public static object GetAgeGroupData(IEnumerable<dynamic> data)
        {
            var groups = data
                .GroupBy(d =>
                {
                    int age = 0;
                    var ageProp = d.GetType().GetProperty("Age");
                    if (ageProp != null)
                    {
                        var val = ageProp.GetValue(d, null);
                        if (val != null)
                            age = Convert.ToInt32(val);
                    }

                    if (age < 20) return "کمتر از 20 سال";
                    if (age <= 25) return "20-25";
                    if (age <= 30) return "26-30";
                    if (age <= 35) return "31-35";
                    if (age <= 40) return "36-40";
                    if (age <= 45) return "41-45";
                    if (age <= 50) return "46-50";
                    if (age <= 55) return "51-55";
                    return "بیش از 55 سال";
                })
                .Select(g => new { Label = g.Key, Count = g.Count() })
                .ToList();

            // ترتیب منطقی گروه‌ها
            var order = new[]
            {
        "کمتر از 20 سال",
        "20-25",
        "26-30",
        "31-35",
        "36-40",
        "41-45",
        "46-50",
        "51-55",
        "بیش از 55 سال"
    };

            groups = groups.OrderBy(g => Array.IndexOf(order, g.Label)).ToList();

            var total = groups.Sum(g => g.Count);

            return groups.Select(g => new
            {
                Label = g.Label,
                Count = g.Count,
                Percentage = total > 0 ? (double)g.Count / total * 100 : 0
            }).ToList();
        }


        // گروه‌بندی BMI
        public static object GetBmiGroupData(IEnumerable<dynamic> data)
        {
            var groups = data
                .GroupBy(d =>
                {
                    double bmi = 0;
                    var bmiProp = d.GetType().GetProperty("Bmi");
                    if (bmiProp != null)
                    {
                        var val = bmiProp.GetValue(d, null);
                        if (val != null)
                            bmi = Convert.ToDouble(val); // Cast درست
                    }

                    if (bmi < 18.5) return "کم‌وزن";
                    if (bmi < 25) return "نرمال";
                    if (bmi < 30) return "اضافه وزن";
                    if (bmi < 35) return "چاقی درجه 1";
                    if (bmi < 40) return "چاقی درجه 2";
                    return "چاقی مفرط";
                })
                .Select(g => new { Label = g.Key, Count = g.Count() })
                .ToList();

            // ترتیب منطقی BMI
            var order = new[] { "کم‌وزن", "نرمال", "اضافه وزن", "چاقی درجه 1", "چاقی درجه 2", "چاقی مفرط" };
            groups = groups.OrderBy(g => Array.IndexOf(order, g.Label)).ToList();

            var total = groups.Sum(g => g.Count);

            return groups.Select(g => new
            {
                Label = g.Label,
                Count = g.Count,
                Percentage = total > 0 ? (double)g.Count / total * 100 : 0
            }).ToList();
        }

    }
}