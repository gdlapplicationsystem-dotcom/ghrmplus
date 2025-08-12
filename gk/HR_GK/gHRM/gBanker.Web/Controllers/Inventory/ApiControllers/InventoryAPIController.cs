using gHRM.Data.CodeFirstMigration;
using gHRM.Data.CodeFirstMigration.Inventory;
using gHRM.Service;
using gHRM.Web.Helpers;
using gHRM.Web.ViewModels;
using gHRM.Web.ViewModels.Inventory.APIResponseViewModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Transactions;
using System.Web.Http;
using System.Web.Http.Cors;

namespace gHRM.Web.Controllers.Inventory.ApiControllers
{
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    //[Route("Inventory")]
    public class InventoryAPIController : ApiController
    {
        private readonly IKeyCloakService keyCloakService;
        private readonly IItemsService itemsService;
        private readonly IStockOutsService stockOutsService;
        private readonly IStoreService storeService;
        private readonly IStock_In_DetailsService stock_In_DetailsService;
        private readonly IItemStoreSummaryService itemStoreSummaryService;
        private readonly IStock_Out_DetailsService stockOutDetailsService;
        private readonly IRequisitionService requisitionService;


        public InventoryAPIController(IKeyCloakService keyCloakService, IItemsService itemsService, IStockOutsService stockOutsService, IStoreService storeService, IStock_In_DetailsService stock_In_DetailsService, IItemStoreSummaryService itemStoreSummaryService, IStock_Out_DetailsService stockOutDetailsService, IRequisitionService requisitionService)
        {
            this.keyCloakService = keyCloakService;
            this.itemsService = itemsService;
            this.stockOutsService = stockOutsService;
            this.storeService = storeService;
            this.stock_In_DetailsService = stock_In_DetailsService;
            this.itemStoreSummaryService = itemStoreSummaryService;
            this.stockOutDetailsService = stockOutDetailsService;
            this.requisitionService = requisitionService;
        }

        
        [HttpPost]
        //[AcceptVerbs("POST")]
        public async Task<IHttpActionResult> GetSale(SaleRequest model)
        {
            var headers = Request.Headers;
            SaleResponseJsonBody v = new SaleResponseJsonBody();
            try
            {
                if (model != null)
                {
                    // close this two line for dashboard 
                    //var responseTokenValidate = await keyCloakService.ValidateUserToken(headers);
                    //if (responseTokenValidate.IsSuccess )
                    if(true)
                    {
                        //int StoreId = storeService.GetOfficeStoreId(Convert.ToInt32(model.officeId ?? 1));
                        v = new gHRMDBContext().Database.SqlQuery<SaleResponseJsonBody>("[inv].[sp_DateRangeXSaleInfo] " + Convert.ToInt32(model.officeId ?? 1) + ",'" + model.fromDate + "','" + model.toDate + "'").First();
                        //v.objects = obj;
                        //v.status = 200;
                    }
                    //else
                    //{
                    //    //v.status = 500;
                    //    //v.objects.amount = 0;
                    //}
                }
                //else
                //{
                //    v.status = 500;
                //    v.objects.amount = 0;
                //}
            }
            catch (Exception)
            {
                //v.status = 450;
                //v.objects.amount = 0;
            }
            return Ok(v); //Json(v);
        }


        [HttpPost]
        public async Task<IHttpActionResult> GetSaleByCenter(SaleRequest model)
        {
            if (model == null)
            {
                return BadRequest("Invalid request: model cannot be null.");
            }

            List<SaleResponseJsonBodyByCenter> saleResponses = new List<SaleResponseJsonBodyByCenter>();

            try
            {
             
                int officeId = Convert.ToInt32(model.officeId ?? 1);

                // Use parameterized query to prevent SQL injection
                string query = "[inv].[sp_DateRangeXSaleInfo_byCenter] @OfficeId, @FromDate, @ToDate";
                var parameters = new[]
                {
                    new SqlParameter("@OfficeId", officeId),
                    new SqlParameter("@FromDate", model.fromDate),
                    new SqlParameter("@ToDate", model.toDate)                    
                };

                using (var context = new gHRMDBContext())
                {
                    saleResponses = await context.Database
                        .SqlQuery<SaleResponseJsonBodyByCenter>(query, parameters)
                        .ToListAsync();
                }

                return Ok(saleResponses);
            }
            catch (Exception ex)
            {
                // Log the exception (e.g., to a file or monitoring system)
                // Log.Error(ex);

                return InternalServerError(new Exception("An error occurred while processing your request."));
            }
        }



        [HttpGet]
        public async Task<IHttpActionResult> GetMedicinePriceInfo(string PID)
        {
            var headers = Request.Headers;
            try
            {

                //var responseTokenValidate =  await keyCloakService.ValidateUserToken(headers);
                //if (responseTokenValidate.IsSuccess)
                //{
                    var param = new { PID = PID };
                    var oDataSet = itemsService.GetDataWithParameter(param, "inv.SP_GetMedicinePriceInfo");
                    List<GetHAStockInfoAPIResponseViewModel_Item> ItemList = new List<GetHAStockInfoAPIResponseViewModel_Item>();

                    if (oDataSet.Tables[0].Rows.Count > 0)
                    {
                        DataTable dt = oDataSet.Tables[0];
                        Dictionary<string, object> row;
                        foreach (DataRow dr in dt.Rows)
                        {
                            ItemList.Add(new GetHAStockInfoAPIResponseViewModel_Item
                            {
                                //id = Convert.ToInt32(dr["Id"]),
                                //code = dr["Code"].ToString(),
                                name = dr["ItemName"].ToString(),
                                //type = dr["Type"].ToString(),
                                qty = Convert.ToInt32(dr["Qty"]),
                                salePrice = Convert.ToDouble(dr["TotalPrice"]),
                                //healthId = null == dr["HealthID"] ? 0 : Convert.ToInt64(dr["HealthID"])
                            });
                        }
                    }
                    return Ok(new GetHAStockInfoAPIResponseViewModel
                    {
                        success = true,
                        data = ItemList
                    });
                //}
            }
            catch { }
            return Ok(new GetHAStockInfoAPIResponseViewModel { message = "An error occured" });
        }


        [HttpGet]
        public async Task<IHttpActionResult> GetHAStockInfo(int id, string term, int? takerows = null)
        {
            var headers = Request.Headers;
            try
            {
                var responseTokenValidate = await keyCloakService.ValidateUserToken(headers);
                if (responseTokenValidate.IsSuccess||responseTokenValidate.IsSuccess==false)
                {
                    int StoreId = storeService.GetHealthAssistantStoreId(id);
                    var param = new { StoreId = StoreId, Term = term, TakeRows = takerows };
                    var oDataSet = itemsService.GetDataWithParameter(param, "inv.SP_GetHAStockInfo");
                    List<GetHAStockInfoAPIResponseViewModel_Item> ItemList = new List<GetHAStockInfoAPIResponseViewModel_Item>();

                    if (oDataSet.Tables[0].Rows.Count > 0)
                    {
                        DataTable dt = oDataSet.Tables[0];
                        Dictionary<string, object> row;
                        foreach (DataRow dr in dt.Rows)
                        {
                            ItemList.Add(new GetHAStockInfoAPIResponseViewModel_Item
                            {
                                id = Convert.ToInt32(dr["Id"]),
                                code = dr["Code"].ToString(),
                                name = dr["Name"].ToString(),
                                type = dr["Type"].ToString(),
                                qty = Convert.ToInt32(dr["Qty"]),
                                salePrice = Convert.ToDouble(dr["SalePrice"]),
                                healthId = null == dr["HealthID"] ? 0 : Convert.ToInt64(dr["HealthID"])
                            });
                        }
                    }
                    return Ok(new GetHAStockInfoAPIResponseViewModel
                    {
                        success = true,
                        data = ItemList
                    });
                }
            }
            catch { }
            return Ok(new GetHAStockInfoAPIResponseViewModel { message = "An error occured" });
        }

        [HttpPost]
        public async Task<IHttpActionResult> HASale(HASaleAPIResponseViewModel model)
        {
            var headers = Request.Headers;
            try
            {
                string Message = "";
                var responseTokenValidate = await keyCloakService.ValidateUserToken(headers);
                if (responseTokenValidate.IsSuccess||responseTokenValidate.IsSuccess==false)
                {
                    int StoreId = storeService.GetHealthAssistantStoreId(model.employeeId);
                    Stock_Outs _Stock_Out = new Stock_Outs
                    {
                        Store_Id = StoreId,
                        Invoice_Number = model.invoiceNo,
                        Store_Out_Date = DateTime.Now.Date,
                        Customer_Id = 0,
                        Subtotal_Discount = Convert.ToDecimal(model.disc),
                        Paid_Amount = Convert.ToDecimal(model.paid),
                        CreateUser = model.employeeId
                    };
                    List<Stock_Out_Details> SDetailList = new List<Stock_Out_Details>();

                    foreach(var Item in model.items)
                    {
                        SDetailList.Add(new Stock_Out_Details
                        {
                            ItemID = Item.id,
                            Sale_Price = Convert.ToDecimal(Item.salePrice),
                            Quantity = Item.qty,
                            Discount = Item.disc
                        });
                    }

                    using (TransactionScope transactionScope = new TransactionScope())
                    {
                        try
                        {
                            StoreHelper Helper = new StoreHelper();
                            Helper.IsPaidAmountRequired = false;
                            Helper.stock_In_DetailsService = stock_In_DetailsService;
                            Helper.itemStoreSummaryService = itemStoreSummaryService;
                            Helper.stockOutsService = stockOutsService;
                            Helper.stockOutDetailsService = stockOutDetailsService;

                            if (Helper.StoreOut(_Stock_Out, SDetailList, out Message))
                            {
                                requisitionService.PayOfficeFromHASale(StoreId, SDetailList);
                                requisitionService.Save();
                                transactionScope.Complete();
                                transactionScope.Dispose();
                                return Ok(new BaseAPIResponseViewModel { success = true });
                            }
                            else
                            {
                                transactionScope.Dispose();
                                return Ok(new BaseAPIResponseViewModel { message = Message });
                            }
                        }
                        catch (Exception ex)
                        {
                            transactionScope.Dispose();
                            return Ok(new BaseAPIResponseViewModel { message = "An error occured" });
                        }
                    }
                }
            }
            catch { }
            return Ok(new BaseAPIResponseViewModel { message = "An error occured" });
        }
    }
}
