using AutoMapper;
using gHRM.Data.CodeFirstMigration.Inventory;
using gHRM.Service;
using gHRM.Web.ViewModels.Inventory;
using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace gHRM.Web.Controllers.Inventory
{
    public class CustomerController : BaseController
    {
        public readonly ICustomerService customerService;
        public CustomerController(ICustomerService customerService)
        {
            this.customerService = customerService;
        }
        #region Event
        // GET: Customer
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public ActionResult Add()
        {
            CustomerViewModel model = new CustomerViewModel();
            GetPatent(model);
            return View(model);
        }
        [HttpPost]
        public ActionResult Add(CustomerViewModel model)
        {

            try
            {
                if (!ModelState.IsValid)
                    return GetErrorMessageResult();
                else
                {
                    var mappedData = Mapper.Map<CustomerViewModel, Customer>(model);
                    if (string.IsNullOrEmpty(mappedData.Contact_Number))
                        return GetErrorMessageResult(message: "Contact Number is required");
                    else if (customerService.GetMany(x => x.Contact_Number == mappedData.Contact_Number).Any())
                        return GetErrorMessageResult(message: "Duplicate Contact Number");
                    else
                    {
                        mappedData.CreateUser = (int)LoggedInEmployeeId;
                        mappedData.CreateDate = DateTime.Now;
                        customerService.Create(mappedData);
                        return GetSuccessMessageResult();
                    }
                }
            }
            catch (Exception ex)
            {
               return GetErrorMessageResult(ex);
            }
        }

        [HttpGet]
        public ActionResult Edit(long id)
        {
            CustomerViewModel model = new CustomerViewModel();
            try
            {
                var cusObj = customerService.GetMany(x => x.Id == id).FirstOrDefault();
                model = Mapper.Map<Customer, CustomerViewModel>(cusObj);
                GetPatent(model);
            }
            catch (Exception)
            {

            }
            return View(model);
        }
        #endregion Event

        #region    Common Methods
        public JsonResult LoadCustomer([DataSourceRequest] DataSourceRequest request)
        {
            try
            {
                var lst = customerService.GetAll().ToList();
                DataSourceResult result = lst.ToDataSourceResult(request);
                return Json(new { data = result.Data, total = result.Total }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Result = "ERROR", Message = ex.Message });
            }
        }
        private void GetPatent(CustomerViewModel model)
        {
            var lst = new List<SelectListItem>();
            lst.Add(new SelectListItem { Text = "Please Select", Value = "0" });
            model.PatentList = lst;
        }
        #endregion Common Methods
        #region Ajax Call
        public JsonResult CustomerSearch(string prefix)
        {
            List<Customer> obj = new List<Customer>();
            try
            {
                obj = customerService.GetMany(x => x.Contact_Number.StartsWith(prefix)).ToList();
            }
            catch (Exception)
            {
                obj = new List<Customer>();
            }
            return Json(  obj , JsonRequestBehavior.AllowGet);
        }
        public JsonResult CustomerSearch2(string prefix)
        {
            List<Customer> obj = new List<Customer>();
            try
            {
                obj = customerService.GetMany(x => x.Contact_Number.StartsWith(prefix)).ToList();
            }
            catch (Exception)
            {
                obj = new List<Customer>();
            }
            return Json(new { data = obj }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult NonPatientCustomerSearch(string Term, string SearchOption)
        {
            try
            {
                if (!string.IsNullOrEmpty(Term))
                {
                    Term = Term.ToLower();
                    var obj = customerService.GetMany(x => (x.PID == null || x.PID != null) && (
                        (SearchOption == "mobile" && x.Contact_Number.ToLower().Contains(Term))
                        || (SearchOption == "name" && x.Name.ToLower().Contains(Term))
                    )).Select(x => new {
                        x.Id,
                        CNo = SearchOption == "mobile" ? x.Contact_Number : x.Name + (x.PID == null ? "" : " (" + x.PID + ")")
                    }).ToList();
                    return Json(new { data = obj }, JsonRequestBehavior.AllowGet);
                }
            }
            catch { }
            return Json(new { data = new string[] { } }, JsonRequestBehavior.AllowGet);
        }


        public JsonResult GetCustomerInfoById(long Id)
        {
            try
            {
                Dictionary<string, object> Data = customerService.GetCustomerInfoById(Id);
                return Json(new {
                    success = true,
                    data = new {
                        Name = Data["Name"],
                        MobileNo = Data["MobileNo"],
                        Address = Data["Address"]
                    }
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex) {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }
        #endregion Ajax Call
    }
}