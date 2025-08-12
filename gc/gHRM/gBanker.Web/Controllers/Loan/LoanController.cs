using AutoMapper;
using gHRM.Data.CodeFirstMigration;
using gHRM.Data.CodeFirstMigration.Loan;
using gHRM.Service;
using gHRM.Service.Loan;
using gHRM.Service.Payroll;
using gHRM.Web.ViewModels.Loan;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Transactions;
using System.Web;
using System.Web.Mvc;
using static Utility.Constants;

namespace gHRM.Web.Controllers.Loan
{
    public class LoanController : BaseController
    {
        #region Private Variables
        private readonly IEmployeeService employeeService;
        private readonly ILoanDisbursementService disbursementService;
        private readonly IApplicantInfoService applicantInfoService;
        private readonly IApprovalMasterService approvalMasterService;
        private readonly IApproveDetailService approveDetailService;
        private readonly IPRComponentService prComponentService;
        private readonly ILoanEligibilityService loanEligibilityService;
        #endregion Private Variables
        #region Ctor
        public LoanController
            (IEmployeeService employeeService, ILoanDisbursementService disbursementService, IApplicantInfoService applicantInfoService
            , IApprovalMasterService approvalMasterService, IApproveDetailService approveDetailService, IPRComponentService prComponentService
            , ILoanEligibilityService loanEligibilityService
            )
        {
            this.employeeService = employeeService;
            this.disbursementService = disbursementService;
            this.applicantInfoService = applicantInfoService;
            this.approvalMasterService = approvalMasterService;
            this.approveDetailService = approveDetailService;
            this.prComponentService = prComponentService;
            this.loanEligibilityService = loanEligibilityService;
        }
        #endregion Ctor

        #region Action Methods
        // GET: Loan
        [HttpGet]
        public ActionResult LoanApplication()
        {
            ApplicantInfoViewModel model = new ApplicantInfoViewModel();
            try
            {
                model.LoanTypeLst = new LoanConfigCommonDropdown().LoanType("");
                model.PurposeLst = new LoanConfigCommonDropdown().TypeXPropose("PFL", 0);
                var emp = employeeService.GetByEmpId((LoggedInEmployeeId ?? 0));
                model.EmployeeCode = emp.EmployeeCode;
                model.EmployeeId = emp.EmployeeId;
                model.EmployeeName = emp.EmployeeName;

                var disburse = disbursementService.GetMany(x => (x.IsDeleted ?? false) == false && x.EmployeeId == model.EmployeeId && x.LoanType == "PFL");
                if (disburse.Any())
                {
                    var d = disburse.OrderByDescending(x => x.LoanId).First();
                    model.PreviousLoanID = d.LoanId;
                    model.PreviousLoanNo = d.LoanNo;
                    model.PreviousLoanAmount = d.DisburseAmount;
                }
                return View(model);
            }
            catch (Exception ex)
            {
                model = new ApplicantInfoViewModel();
                model.LoanTypeLst = new List<SelectListItem>();
                model.PurposeLst = new List<SelectListItem>();
                return View(model);
            }
        }
        [HttpPost]
        public JsonResult PostLoanApplication(ApplicantInfoViewModel model)
        {
            int result = 0;
            string msg = "";
            if (model == null)
                msg = "Data not found";
            else if (model.PurposeId == 0)
                msg = "Loan Purpose is required";
            else if (model.LoanAmount == 0)
                msg = "Loan Amount is required";
            else if (model.InstallmentNo == 0)
                msg = "Installment No is required";
            else if (disbursementService.GetMany(x => x.EmployeeId == model.EmployeeId && (x.IsDeleted ?? false) == false
             && x.IsClose == false && x.LoanType == model.LoanType).Any())
                msg = "Previous loan is open, please close the loan";
            else if (applicantInfoService.GetMany(x => x.EmployeeId == model.EmployeeId && x.LoanType == model.LoanType
            && x.ApplicationStatus == ApplicationStatus_const.Active).Any())
                msg = "Loan Application has been found";
            else
            {
                var dicObj = LoanEligibilityCheck((int)model.EmployeeId, model.LoanType, model.PurposeId);
                if (dicObj.Any())
                {
                    if (dicObj.FirstOrDefault(x => x.Key == "Msg").Value == "")
                    {
                        try
                        {
                            int maxAmt = 0;
                            if (model.LoanType == "PFL")
                            {
                                string m = dicObj.FirstOrDefault(x => x.Key == "MaxAmt").Value;
                                if (string.IsNullOrEmpty(m)) m = "0";
                                maxAmt = Convert.ToInt32(m);
                                if (maxAmt < model.LoanAmount)
                                    msg = "Your amount is not valid, check maximum amount.";
                            }

                            if (msg == "")
                            {
                                var obj = Mapper.Map<ApplicantInfoViewModel, ApplicantInfo>(model);
                                obj.NotificationStatus = NotificationStatus_const.Pending;
                                obj.ApplicationStatus = ApplicationStatus_const.Active;
                                obj.CreateBy = (int)model.EmployeeId;
                                applicantInfoService.Create(obj);
                                result = 1;
                                msg = "Save Successfully";
                            }

                        }
                        catch (Exception ex) { msg = ex.Message; }
                    }
                    else
                        msg = dicObj.FirstOrDefault(x => x.Key == "Msg").Value;
                }
                else
                    msg = "Not Eligible";

            }
            return Json(new { Result = result, Message = msg });
        }
        [HttpGet]
        public ActionResult LoanApproval()
        {
            gHRMDBContext db = new gHRMDBContext();
            if ((from ap in db.ApprovalMasters
                 join ad in db.ApproveDetails on ap.ApprovalMasterId equals ad.ApprovalMasterId
                 where ap.IsActive && ad.IsActive && ap.FormName == NotificationStatus_const.Disburse_Approve && ad.EmployeeId == (LoggedInEmployeeId ?? 0)
                 select new { ap.ApprovalMasterId }).Any())
                return View();
            else
                return Content("You are not valid Approver");
        }
        [HttpPost]
        public ActionResult PostLoanApproval(int id, string status)
        {
            int result = 0;
            string msg = "";
            if (id > 0 && !string.IsNullOrEmpty(status))
            {
                var obj = applicantInfoService.GetById(id);
                if (status == "A")
                {
                    obj.LevelPosition += 1;
                    var master = approvalMasterService.GetMany(x => x.IsActive && x.LoanType == obj.LoanType);
                    if (master.Any())
                        if (obj.LevelPosition == master.First().TotalLevel)
                            obj.NotificationStatus = NotificationStatus_const.Accounts;
                    obj.UpdateBy = (int)(LoggedInEmployeeId ?? 0);
                    obj.UpdateDate = DateTime.Now;

                }
                else if (status == "R")
                {
                    obj.ApplicationStatus = ApplicationStatus_const.Reject;
                    obj.UpdateBy = (int)(LoggedInEmployeeId ?? 0);
                    obj.UpdateDate = DateTime.Now;
                }
                applicantInfoService.Update(obj);
                msg = (status == "R" ? "Reject Completed" : "Successfuly Approved");
                result = 1;
            }
            else
                msg = "Wrong Information";
            return Json(new { Result = result, Message = msg });
        }
        [HttpGet]
        public ActionResult LoanDisbursement()
        {
            gHRMDBContext db = new gHRMDBContext();
            if ((from ap in db.ApprovalMasters
                 join ad in db.ApproveDetails on ap.ApprovalMasterId equals ad.ApprovalMasterId
                 where ap.IsActive && ad.IsActive && ap.FormName == NotificationStatus_const.Accounts && ad.EmployeeId == (LoggedInEmployeeId ?? 0)
                 select new { ap.ApprovalMasterId }).Any())
                return View();
            else return Content("You are not valid user");
        }
        [HttpPost]
        public ActionResult PostLoanDisbursement(int id,string status,string LoanNo)
        {
            int result = 0;
            string msg = "";
            if (id > 0)
            {
                if (!string.IsNullOrEmpty(LoanNo))
                {
                    if (!disbursementService.GetMany(x => x.IsDeleted == false && x.LoanNo == LoanNo).Any())
                    {
                        var obj = applicantInfoService.GetById(id);
                        if (!disbursementService.GetMany(x => x.IsDeleted == false && x.EmployeeId == obj.EmployeeId && x.LoanType == obj.LoanType && !x.IsClose).Any())
                        {

                            gHRMDBContext db = new gHRMDBContext();
                            var interestrateLst = (from pr in db.PRComponents
                                                   join emp in db.Employees on pr.EmployeeTypeId equals emp.EmployeeTypeId
                                                   join lp in db.LoanPurposes on pr.ComponentName equals lp.PurposeName
                                                   where pr.ComponentCategory == "Loan" && emp.EmployeeStatusId == pr.EmployeeStatusId
                                                   && pr.IsActive && emp.EmployeeId == obj.EmployeeId && lp.PurposeId == obj.PurposeId
                                                   select pr.InterestRate);
                            if (interestrateLst.Any())
                            {
                                decimal interestrate = interestrateLst.First();
                                using (TransactionScope ts = new TransactionScope())
                                {
                                    try
                                    {
                                        decimal principal = Math.Round(Convert.ToDecimal(obj.LoanAmount / obj.InstallmentNo));
                                        decimal interest = Math.Round((obj.LoanAmount * interestrate) / 100);
                                        LoanDisbursement model = new LoanDisbursement()
                                        {
                                            CreateBy = (int)(LoggedInEmployeeId ?? 0),
                                            DisburseAmount = obj.LoanAmount,
                                            DisburseDate = DateTime.Now.Date,
                                            EmployeeId = obj.EmployeeId,
                                            ApplicantId = obj.Id,
                                            IntersetRate = interestrate,
                                            LoanNo = LoanNo,
                                            LoanType = obj.LoanType,
                                            MonthlyInstallment = (int)(principal /*+ interest*/),
                                            NoOfInstallment = obj.InstallmentNo,
                                            LastInstallmentDate = DateTime.Now.AddMonths(obj.InstallmentNo),
                                            PurposeId = obj.PurposeId,
                                        };
                                        disbursementService.Create(model);

                                        obj.NotificationStatus = NotificationStatus_const.Disburse_Approve;
                                        obj.ApplicationStatus = ApplicationStatus_const.Disburse;
                                        applicantInfoService.Update(obj);
                                        ts.Complete();
                                        result = 1;
                                        msg = "Disburse has been completed";
                                    }
                                    catch (Exception ex)
                                    {
                                        msg = ex.Message;
                                    }
                                    ts.Dispose();
                                }



                            }
                            else msg = "Component not found";


                        }
                        else msg = (obj.LoanType == "CL" ? "Company Loan" : "PF Loan") + " Found";
                    }
                    else
                        msg = "Loan no. already userd";
                }
                else
                    msg = "Loan no. is required!";
            }
            else
                msg = "Wrong Information";
            return Json(new { Result = result, Message = msg });
        }
        [HttpGet]
        public ActionResult SpecialCollection()
        {
            return View();
        }
        [HttpGet]
        public ActionResult LoanApprovalStatus()
        {
            return View();
        }
        #endregion Action Methods

        #region    Method
        [HttpPost]
        public JsonResult PreviousLoan(string loantype)
        {
            LoanDisbursement obj = new LoanDisbursement();
            var disburse = disbursementService.GetMany(x => x.IsDeleted == false && x.EmployeeId == (LoggedInEmployeeId ?? 0) && x.LoanType == loantype);
            if (disburse.Any())
                obj = disburse.OrderByDescending(x => x.LoanId).First();
            return Json(obj, JsonRequestBehavior.AllowGet);
        }
        //[HttpGet]

        private Dictionary<string, string> LoanEligibilityCheck(int empid, string loanType, int? purposeid)
        {
            Dictionary<string, string> disObj = new Dictionary<string, string>();
            var objLst = loanEligibilityService.GetMany(x => x.IsActive && x.LoanType == loanType);
            if (objLst.Any())
            {
                var emp = employeeService.GetByEmpId((LoggedInEmployeeId ?? 0));
                var year = (DateTime.Today - (emp.ConfirmationDate ?? DateTime.Today)).TotalDays / 365.2425;
                if (loanType == "PFL")
                {
                    var PFAmt = new gHRMDBContext().ContributionRegisters.Where(x => !(x.IsDeleted ?? false) && x.EmployeeId == emp.EmployeeId && x.TransactionDate <= DateTime.Today)
                        .GroupBy(r => 1)
                        .Select(g => new
                        {
                            SelfContribution = g.Sum(x => x.SelfContribution ?? 0),
                            OrgContribution = g.Sum(x => x.OrgContribution ?? 0)
                        });
                    if (PFAmt.Any())
                    {
                        if (objLst.Where(x => x.PurposeId == purposeid.Value && x.MinmumJobAge <= year && x.MaximumJobAge >= year).Any())
                        {
                            disObj.Add("Msg", "");
                            var obj = objLst.Where(x => x.PurposeId == purposeid.Value && x.MinmumJobAge <= year && x.MaximumJobAge >= year).First();
                            disObj.Add("Percentage", obj.PercentAmount.ToString());
                            var totalAmt = (obj.PFContribution == "Self" ? PFAmt.First().SelfContribution : (PFAmt.First().OrgContribution + PFAmt.First().SelfContribution));
                            if (totalAmt > 0)
                                totalAmt = Math.Round((totalAmt * obj.PercentAmount) / 100);
                            disObj.Add("MaxAmt", totalAmt.ToString());
                        }
                        else if (objLst.Where(x => x.PurposeId == 0 && x.MinmumJobAge <= year && x.MaximumJobAge >= year).Any())
                        {
                            disObj.Add("Msg", "");
                            var obj = objLst.Where(x => x.PurposeId == 0 && x.MinmumJobAge <= year && x.MaximumJobAge >= year).First();
                            disObj.Add("Percentage", obj.PercentAmount.ToString());
                            var totalAmt = (obj.PFContribution == "Self" ? PFAmt.First().SelfContribution : (PFAmt.First().OrgContribution + PFAmt.First().SelfContribution));
                            if (totalAmt > 0)
                                totalAmt = Math.Round((totalAmt * obj.PercentAmount) / 100);
                            disObj.Add("MaxAmt", totalAmt.ToString());
                        }
                        else
                            disObj.Add("Msg", "Not Eligible");
                    }
                    else
                        disObj.Add("Msg", "Not Eligible");
                }

                else if (loanType == "CL")
                {
                    if (objLst.Where(x => x.PurposeId == purposeid.Value && x.MinmumJobAge <= year && x.MaximumJobAge >= year).Any())
                    {
                        disObj.Add("Msg", "");
                        disObj.Add("Percentage", "100");
                    }
                    else if (objLst.Where(x => x.PurposeId == 0 && x.MinmumJobAge <= year && x.MaximumJobAge >= year).Any())
                    {
                        disObj.Add("Msg", "");
                        disObj.Add("Percentage", "100");
                    }
                    else
                        disObj.Add("Msg", "Not Eligible");
                }
            }
            return disObj;
        }
        [HttpGet]
        public JsonResult LoanEligibilityCheckInfo(int empid, string loanType, int? purposeid)
        {
            Dictionary<string, string> disObj = new Dictionary<string, string>();
            disObj = LoanEligibilityCheck(empid, loanType, purposeid);
            return Json(disObj.ToList(), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public JsonResult ApplicationDelete(int id)
        {
            var obj = applicantInfoService.GetById(id);
            obj.ApplicationStatus = ApplicationStatus_const.Delete;
            applicantInfoService.Update(obj);
            return Json(obj);
        }

        #endregion Method

        #region    Grid
        public JsonResult GetAllApplication()
        {
            gHRMDBContext db = new gHRMDBContext();
            var lst = (from ap in db.ApplicantInfos
                       join lp in db.LoanPurposes on ap.PurposeId equals lp.PurposeId
                       join ld in db.LoanDisbursements on ap.Id equals ld.ApplicantId into gj
                       from x in gj.DefaultIfEmpty()
                       where ap.EmployeeId == (LoggedInEmployeeId ?? 0) && ap.ApplicationStatus != "Delete"
                       select new ApplicantGridViewModel
                       {
                           Id = ap.Id,
                           LoanType = ap.LoanType,
                           Purpose = lp.PurposeName,
                           LoanAmount = ap.LoanAmount,
                           InstallmentNo = ap.InstallmentNo,
                           NotificationStatus = ap.NotificationStatus,
                           ApplicationStatus = ap.ApplicationStatus,
                           DisburseDate = x.DisburseDate,
                           DisburseAmount = x.DisburseAmount,
                           NoOfInstallment = x.NoOfInstallment,
                           LastInstallmentDate = x.LastInstallmentDate,
                           IsClose = x.IsClose
                       });
            return Json(new { Result = "OK", Records = lst, TotalRecordCount = lst.Count() }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAllLoanApplication()
        {
            var lst = new gHRMDBContext().Database.SqlQuery<ApprovalOrDisbursGridViewModel>("[loan].[sp_ApprovalOrDisbursGrid] " + (LoggedInEmployeeId ?? 0) + "").ToList();
            return Json(new { Result = "OK", Records = lst, TotalRecordCount = lst.Count() }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetAllLoanApplicationStatus(string status)
        {
            status = (status == "Pending" ? ApplicationStatus_const.Active
                : status == "Disburse" ? ApplicationStatus_const.Disburse
                : status == "Reject" ? ApplicationStatus_const.Reject
                : "");

            var lst = new gHRMDBContext().Database.SqlQuery<loanStatusViewModel>("[loan].[sp_loanStatus] '" + status + "'").ToList();
            return Json(new { Result = "OK", Records = lst, TotalRecordCount = lst.Count() }, JsonRequestBehavior.AllowGet);
        }
        #endregion Grid
    }
}