using gHRM.Data.CodeFirstMigration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace gHRM.Web.Controllers.Inventory
{
    public class TempDeleteLaterController : BaseController
    {
        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken()]
        public ActionResult Create(string ManuRemoveCode, string ManuExpandCode)
        {
            bool IsSuccess = false;
            string Message = "";
            try
            {
                using (var DB = new gHRMDBContext())
                {
                    object[] Params = new object[] { ManuRemoveCode, ManuExpandCode };
                    string SQL = "" +
@"DECLARE
@ManuRemoveCode VARCHAR(100) = {0},
@ManuExpandCode VARCHAR(100) = {1}

DECLARE
@ManuRemoveId INT,
@ManuExpandId INT

SELECT @ManuRemoveId = Id FROM inv.ItemManufacturers WHERE Code = @ManuRemoveCode
SELECT @ManuExpandId = Id FROM inv.ItemManufacturers WHERE Code = @ManuExpandCode

IF (@ManuRemoveId IS NULL OR @ManuExpandId IS NULL) RETURN

UPDATE inv.Items SET ManufacturerId = @ManuExpandId WHERE ManufacturerId = @ManuRemoveId

DELETE inv.ItemManufacturers WHERE Id = @ManuRemoveId";
                    DB.Database.ExecuteSqlCommand(SQL, Params);
                    IsSuccess = true;
                }
            }
            catch (Exception ex)
            {
                Message = ex.Message;
                ViewData["ManuRemoveCode"] = ManuRemoveCode;
                ViewData["ManuExpandCode"] = ManuExpandCode;
            }
            ViewBag.IsSuccess = IsSuccess;
            ViewBag.Message = ViewBag.IsSuccess ? "Data updated successfully !" : Message;
            return View();
        }
    }
}