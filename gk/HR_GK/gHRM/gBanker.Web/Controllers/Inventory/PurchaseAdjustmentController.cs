using gHRM.Data.CodeFirstMigration.Inventory;
using gHRM.Service;
using gHRM.Web.Helpers;
using gHRM.Web.ViewModels;
using gHRM.Web.ViewModels.Inventory;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Transactions;
using System.Web;
using System.Web.Mvc;

namespace gHRM.Web.Controllers.Inventory
{
    public class PurchaseAdjustmentController : BaseController
    {
        public readonly IStock_InsService _Stock_InsService;
        public readonly IPurchaseAdjustmentService _PurchaseAdjustmentService;
        private readonly IAspNetRoleService _AspNetRoleService;

        public PurchaseAdjustmentController(IStock_InsService _Stock_InsService, IPurchaseAdjustmentService _PurchaseAdjustmentService, IAspNetRoleService _AspNetRoleService)
        {
            this._Stock_InsService = _Stock_InsService;
            this._PurchaseAdjustmentService = _PurchaseAdjustmentService;
            this._AspNetRoleService = _AspNetRoleService;
        }

        [HttpGet]
        public ActionResult Index(long Id = 0)
        {
            ViewBag.Id = Id;
            if (_AspNetRoleService.GetNameById(SessionHelper.LoggedInRoleId.ToString()) != "Super Admin")
            {
                ViewBag.ErrMessage = "You are not authorized to do Purchase Adjustment";
                return View("~/Views/Shared/ShowError.cshtml");
            }
            Dictionary<string, object> StockInInfo = _Stock_InsService.GetStockInInfo(Id);
            foreach (KeyValuePair<string, object> InfoItem in StockInInfo) ViewData[InfoItem.Key] = InfoItem.Value;
            List<dynamic> SIDetailList = _Stock_InsService.GetStockInDetail(Id);
            ViewBag.SIDetailList = JsonConvert.SerializeObject(SIDetailList);
            return View();
        }

        [HttpPost]
        public JsonResult Save(long Id, List<PurchaseAdjustmentViewModel> AdjDetail)
        {
            using (TransactionScope transactionScope = new TransactionScope())
            {
                try
                {
                    string Message = "";
                    PurchaseAdjustment PAdjustment = new PurchaseAdjustment {
                        StockInId = Id,
                        PAdjustmentNo = _PurchaseAdjustmentService.AutoGeneratePurchaseAdjustmentNo(LoggedInOfficeID ?? 0),
                        CreateUser = LoggedInEmployeeId ?? 0
                    };
                    List<PurchaseAdjustmentDetail> PADetailList = new List<PurchaseAdjustmentDetail>();

                    foreach (var AdjItem in AdjDetail)
                    {
                        PADetailList.Add(new PurchaseAdjustmentDetail {
                            ItemId = AdjItem.ItemId,
                            Quantity = AdjItem.AdjQty,
                            IsAdjTypePlus = "+" == AdjItem.AdjType
                        });
                    }
                    if (!_PurchaseAdjustmentService.SaveAdjustment(PAdjustment, PADetailList, out Message))
                    {
                        return Json(new BaseAPIResponseViewModel { message = Message });
                    }
                    transactionScope.Complete();
                    transactionScope.Dispose();
                    return Json(new BaseAPIResponseViewModel { success = true, message = PAdjustment.PAdjustmentNo });
                }
                catch (Exception ex)
                {
                    transactionScope.Dispose();
                    return Json(new BaseAPIResponseViewModel { message = ex.Message });
                }
            }
        }
    }
}