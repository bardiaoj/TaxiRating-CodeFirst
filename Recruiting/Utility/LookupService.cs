using Recruiting.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Recruiting.Utility
{
    public class LookupService
    {
        private readonly RecruitingEntities1 _context;

        public LookupService(RecruitingEntities1 context)
        {
            _context = context;
        }

        public Dictionary<string, int> GetDegreeMapping()
        {
            return _context.Degrees
                .ToDictionary(d => d.FaTitle, d => d.Id);
        }

        public Dictionary<string, int> GetEnglishMasteryMapping()
        {
            return _context.EnglishMastery
                .ToDictionary(e => e.FaTitle, e => e.Id);
        }

        public Dictionary<string, int> GetDrivingLicenceMapping()
        {
            return _context.LicenceTypes
                .ToDictionary(d => d.FaTitle, d => d.Id);
        }
    }
}