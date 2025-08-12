using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace gHRM.Web.ViewModels
{
    public class PerformanceEvaluationViewModel
    {
        public IEnumerable<SelectListItem> HOList { get; set; }

        public IEnumerable<SelectListItem> ZoneList { get; set; }

        public IEnumerable<SelectListItem> AreaList { get; set; }

        public IEnumerable<SelectListItem> UnitList { get; set; }

        public IEnumerable<SelectListItem> BranchList { get; set; }

        public IEnumerable<SelectListItem> OfficeList { get; set; }

        public IEnumerable<SelectListItem> OfficeTypeList { get; set; }
    }
}