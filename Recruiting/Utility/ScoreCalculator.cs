using Recruiting.Models;
using Recruiting.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Recruiting.Utility
{
    public class ScoreCalculator
    {
        private readonly List<EvaluatedIndexFurmulas> _scoringTable;

        public ScoreCalculator(List<EvaluatedIndexFurmulas> scoringTable)
        {
            _scoringTable = scoringTable;
        }

        public decimal? GetScore(int indexId, ScoringViewModel vm)
        {
            switch (indexId)
            {
                case 1: // سن
                    return CalculateNumericScore(indexId, vm.Age);

                case 2: // تحصیلات
                    return CalculateQualitativeScore(indexId, vm.DegreeId);

                case 3: // انگلیسی
                    return CalculateQualitativeScore(indexId, vm.EnglishMasteryId);

                case 4: // گواهینامه
                    return CalculateQualitativeScore(indexId, vm.DrivingLicenceTypeId);

                case 5: // قد آقایان
                case 6: // قد خانم‌ها
                    return CalculateHeightScore(vm);

                case 7: // BMI
                    return CalculateNumericScore(indexId, vm.BMI);

                case 8: // سابقه کار
                    return CalculateExperienceScore(vm);

                case 9: // آراستگی ظاهری
                    return CalculateQualitativeScore(indexId, vm.AppearanceId);

                case 10: // شیوه برخورد و نوع رفتار
                    return CalculateQualitativeScore(indexId, vm.BehaviorId);

                case 11: // پاسخ به پرسش های طرح شده در مصاحبه حضوری
                    return CalculateQualitativeScore(indexId, vm.AnsweringId);
                

                default:
                    return null;
            }
        }

        private decimal? CalculateNumericScore(int indexId, decimal value)
        {
            var records = _scoringTable
                .Where(r => r.IndexId == indexId && (r.MinVal.HasValue || r.MaxVal.HasValue))
                .ToList();

            foreach (var record in records)
            {
                bool minCondition = !record.MinVal.HasValue || value >= record.MinVal.Value;
                bool maxCondition = !record.MaxVal.HasValue || value < record.MaxVal.Value;

                if (minCondition && maxCondition)
                    return record.Point;
            }
            return 0;
        }
        private decimal? CalculateQualitativeScore(int indexId, int? selectedValue)
        {
            if (selectedValue == null) return 0;

            var record = _scoringTable
                .FirstOrDefault(r =>
                    r.IndexId == indexId &&
                    r.SelectedItem == selectedValue);

            return record?.Point;
        }
        private decimal? CalculateHeightScore(ScoringViewModel vm)
        {
            if (vm.Height <= 0) return 0;

            int heightIndexId = -1;
            switch (vm.GenderId)
            {
                case 1: // آقایان
                    heightIndexId = 5;
                    break;
                case 2: // خانم‌ها
                    heightIndexId = 6;
                    break;
            }

            return heightIndexId != -1
                ? CalculateNumericScore(heightIndexId, vm.Height)
                : null;
        }

        private decimal? CalculateExperienceScore(ScoringViewModel vm)
        {
            if (vm.RelevantWorkExperience==0) return 0;

            return CalculateNumericScore(8, vm.RelevantWorkExperience);
        }
    }
}