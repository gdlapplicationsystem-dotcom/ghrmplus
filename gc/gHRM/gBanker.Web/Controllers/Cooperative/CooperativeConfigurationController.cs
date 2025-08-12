#region Usings

using AutoMapper;
using gHRM.Core.Utilities;
using gHRM.Data.CodeFirstMigration.Cooperative;
using gHRM.Data.CodeFirstMigration.WelfareFund;
using gHRM.Service.Cooperative;
using gHRM.Service.WelfareFund;
using gHRM.Web.Helpers;
using gHRM.Web.ViewModels.Cooperative;
using gHRM.Web.ViewModels.WelfareFund.StaffWelfareFundSettings;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.Mvc;

#endregion

namespace gHRM.Web.Controllers.WelfareFund
{
    public class CooperativeConfigurationController : BaseController
    {
        #region Private Variables      

        private readonly ICooperativeConfigurationService cooperativeConfigurationService;

        #endregion

        #region Ctor
        public CooperativeConfigurationController(
            ICooperativeConfigurationService cooperativeConfigurationService
            )
        {
            this.cooperativeConfigurationService = cooperativeConfigurationService;
        }

        #endregion


        #region dropdown
        private void MapDropDownList(CooperativeConfigurationViewModel model)
        {
            var yearList = new List<SelectListItem>();
            yearList.Add(new SelectListItem() { Text = "Please Select", Value = "" });
            for (var i = -5; i <= 5; i++)
            {
                yearList.Add(new SelectListItem
                {
                    Text = (DateTime.Today.Year + i).ToString(),
                    Value = (DateTime.Today.Year + i).ToString()
                });
            }
            model.YearList = yearList;

            var monthList = new List<SelectListItem>();
            monthList.Add(new SelectListItem() { Text = "Please Select", Value = "" });
            for (var i = 1; i <= 12; i++)
            {
                monthList.Add(new SelectListItem
                {
                    Text = DateTimeFormatInfo.CurrentInfo.GetMonthName(i),
                    Value = i.ToString()
                });
            }
            model.MonthList = monthList;
        }


        private List<SelectListItem> Months()
        {
            List<SelectListItem> items3 = new List<SelectListItem>();
            items3.Add(new SelectListItem
            {
                Text = "Please Select",
                Value = "0"
            });
            items3.Add(new SelectListItem
            {
                Text = "January",
                Value = "1"
            });
            items3.Add(new SelectListItem
            {
                Text = "February",
                Value = "2"
            });
            items3.Add(new SelectListItem
            {
                Text = "March",
                Value = "3"
            });
            items3.Add(new SelectListItem
            {
                Text = "April",
                Value = "4"
            });
            items3.Add(new SelectListItem
            {
                Text = "May",
                Value = "5"
            });
            items3.Add(new SelectListItem
            {
                Text = "June",
                Value = "6"
            });
            items3.Add(new SelectListItem
            {
                Text = "July",
                Value = "7"
            });
            items3.Add(new SelectListItem
            {
                Text = "August",
                Value = "8"
            });
            items3.Add(new SelectListItem
            {
                Text = "September",
                Value = "9"
            });
            items3.Add(new SelectListItem
            {
                Text = "October",
                Value = "10"
            });
            items3.Add(new SelectListItem
            {
                Text = "November",
                Value = "11"
            });
            items3.Add(new SelectListItem
            {
                Text = "December",
                Value = "12"
            });

            return items3;
        }// End of Month

        private List<SelectListItem> Years()
        {
            List<SelectListItem> items2 = new List<SelectListItem>();
            items2.Add(new SelectListItem
            {
                Text = "Please Select",
                Value = "0"
            });
            for (int year = DateTime.Now.Year; year >= (DateTime.Now.Year) - 5; year--)////////////////////////////////////////////
            {
                items2.Add(new SelectListItem
                {
                    Text = Convert.ToString(year),
                    Value = Convert.ToString(year)
                });
            }

            return items2;
        }// End of Years
        #endregion

        #region Listing

        public ActionResult Index()
        {
            var model = new CooperativeConfigurationViewModel { };
            MapDropDownList(model);
            return View(model);
        }

        #endregion

        #region Ajax Calls
        public JsonResult GetCooperativeConfigurationListing([DataSourceRequest]DataSourceRequest request,
             string searchTerm, string FilterColumn, string FilterValue, int collectionYear, int collectionMonth)
        {
            try
            {
                var listing = cooperativeConfigurationService.GetEmployeeWiseCooperativeConfigurationListing(collectionYear, collectionMonth);
                DataSourceResult result = listing.ToDataSourceResult(request);
                return Json(new { data = result.Data, total = result.Total }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { data = new DataSourceResult().Data, total = 0 }, JsonRequestBehavior.AllowGet);
            }            
        }

        [HttpPost]
        public JsonResult CollectionAmount(CooperativeConfiguration model)
        {
            var response = new GlobalResponse<CooperativeConfiguration>();
            try
            {
                if (model.CollectionAmount==0)
                {
                    return Json(new { Message = "please Enter Any Amount", IsSuccess = false }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    if (model.CooperativeConfigurationId > 0)
                    {
                        model.UpdateUser = SessionHelper.LoggedInEmployeeID;
                        model.UpdateDate = DateTime.UtcNow;

                        //let's update cooperative on CooperativeConfiguration table
                        response = cooperativeConfigurationService.Update(model);

                        return Json(new { Message = response.Message, IsSuccess = response.IsSuccess }, JsonRequestBehavior.AllowGet);
                    }

                    model.IsActive = true;
                    model.CollectionDate = DateTime.UtcNow;
                    model.CreateUser = SessionHelper.LoggedInEmployeeID;
                    model.CreateDate = DateTime.UtcNow;

                    //let's add cooperative into CooperativeConfiguration
                    response = cooperativeConfigurationService.Create(model);
                    return Json(new { Message = response.Message, IsSuccess = response.IsSuccess }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception e)
            {
                return Json(new { Message = "There was an error while configuring cooperative. Please try another!", IsSuccess = false }, JsonRequestBehavior.AllowGet);
            }
        }

        #endregion
    }
}
