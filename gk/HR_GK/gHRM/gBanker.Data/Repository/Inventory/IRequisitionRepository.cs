using System.Text;
using gHRM.Data.CodeFirstMigration;
using gHRM.Data.CodeFirstMigration.InfrastructureBase;
using gHRM.Data.DBDetailModels;
using System.Collections.Generic;
using System.Linq;
using gHRM.Data.Utility;
using System;
using System.Threading.Tasks;
using gHRM.Core.Filters.Offices;
using System.Data.Entity;
using gHRM.Data.CodeFirstMigration.Inventory;

namespace gHRM.Data.Repository
{
    public interface IRequisitionRepository : IRepository<Requisition>
    {
        void AddRequisition(Requisition _Requisition);
        void AddRequisitionDetails(int RequisitionId, List<RequisitionDetail> _RDetail);
        bool IsRequisitionNoDuplicate(string RequisitionNo);
        List<dynamic> GetPendingRequisitionList();
        List<dynamic> GetApprovedRequisitionList();
        List<dynamic> GetRequisitionListByEmployee(long EmployeeId, string RequisitionStatus);
        List<string> GetRequisitionStatusList();
        List<dynamic> GetRequisitionDetailList(int RequisitionId);
        List<dynamic> GetApprovedRequisitionDetailList(int RequisitionId, int StoreId);
        void RDApprove(int Id, int ApprQty, bool IsRejected);
        void ReqApproveOrReject(int Id, bool IsRejected, bool AllApprOrReject);
        void ReqIssue(int Id, bool AllIssued);
        void RDIssue(int Id, int IssueQty);
        void StockInfoUpdateOnRequisition(int RequisitionId, long StockOutId, long StockInId);
        List<Stock_Out_Details> GetIssuedReqDetailAsStockOutDetails(int RequisitionId);
        string GetReqNoFromId(int Id);
        List<Stock_In_Details> GetIssuedReqDetailAsStockInDetails(int RequisitionId, long StockOutId, int StoreId);
        int GetStoreIdFromReqId(int Id);
        void PayOfficeFromHASale(int StoreId, List<Stock_Out_Details> HAItemList);
    }
    public class RequisitionRepository : RepositoryBaseCodeFirst<Requisition>, IRequisitionRepository
    {
        private enum RequisitionStatus
        {
            Pending,
            Approved,
            Rejected,
            Issued
        }

        public RequisitionRepository(IDatabaseFactoryCodeFirst databaseFactory)
            : base(databaseFactory)
        {

        }

        public void AddRequisition(Requisition _Requisition)
        {
            _Requisition.RequisitionStatus = RequisitionStatus.Pending.ToString();
            DataContext.Requisitions.Add(_Requisition);
        }

        public void AddRequisitionDetails(int RequisitionId, List<RequisitionDetail> _RDetail)
        {
            foreach (var Item in _RDetail)
            {
                Item.RequisitionId = RequisitionId;
                Item.ApprovedStatus = RequisitionStatus.Pending.ToString();
            }
            DataContext.RequisitionDetails.AddRange(_RDetail);
        }

        public bool IsRequisitionNoDuplicate(string RequisitionNo)
        {
            return DataContext.Requisitions.Where(x => x.RequisitionNo == RequisitionNo).Count() > 0;
        }

        public List<dynamic> GetPendingRequisitionList()
        {
            return GetRequisitionListByStatus(RequisitionStatus.Pending.ToString());
        }

        public List<dynamic> GetApprovedRequisitionList()
        {
            return GetRequisitionListByStatus(RequisitionStatus.Approved.ToString());
        }

        public List<dynamic> GetRequisitionListByEmployee(long EmployeeId, string RequisitionStatus)
        {
            List<dynamic> _List = new List<dynamic>();
            var DataList = DataContext.Requisitions.Where(x => x.IsActive && x.CreateUser == EmployeeId
                && (RequisitionStatus == "All" || x.RequisitionStatus == RequisitionStatus))
                .Select(x => new
                {
                    Id = x.RequisitionId,
                    No = x.RequisitionNo,
                    Date = x.RequisitionDate,
                    Stat = x.RequisitionStatus
                }).OrderByDescending(x => x.Date).ToList();
            foreach (var Item in DataList)
            {
                _List.Add(new {
                    Id = Item.Id,
                    No = Item.No,
                    Date = Item.Date.ToString("dd-MMM-yyyy"),
                    Stat = Item.Stat
                });
            }
            return _List;
        }

        public List<string> GetRequisitionStatusList()
        {
            return Enum.GetNames(typeof(RequisitionStatus)).ToList();
        }

        public List<dynamic> GetRequisitionDetailList(int RequisitionId)
        {
            List<dynamic> _List = new List<dynamic>();
            var DataList = (from RD in DataContext.RequisitionDetails
                            join I in DataContext.Items on RD.ItemId equals I.Id
                            where RD.RequisitionId == RequisitionId
                            select new
                            {
                                Id = RD.RequisitionDetailId,
                                Name = I.ItemName,
                                RQty = RD.RequestQty,
                                Note = RD.Remarks
                            }).ToList();
            _List.AddRange(DataList);
            return _List;
        }

        public List<dynamic> GetApprovedRequisitionDetailList(int RequisitionId, int StoreId)
        {
            int HA_StoreId = DataContext.Requisitions.Where(x => x.RequisitionId == RequisitionId).Select(x => x.ToStoreId).FirstOrDefault();
            List<dynamic> _List = new List<dynamic>();
            var DataList = (from RD in DataContext.RequisitionDetails
                            join I in DataContext.Items on RD.ItemId equals I.Id
                            join S_HA in DataContext.ItemStoreSummary on new { RD.ItemId, StoreId = HA_StoreId } equals new { ItemId = S_HA.ItemID, StoreId = S_HA.Store_Id } into c_cd_S_HA
                            from S_HA in c_cd_S_HA.DefaultIfEmpty()
                            join S_O in DataContext.ItemStoreSummary on new { RD.ItemId, StoreId } equals new { ItemId = S_O.ItemID, StoreId = S_O.Store_Id } into c_cd_S_O
                            from S_O in c_cd_S_O.DefaultIfEmpty()
                            where RD.RequisitionId == RequisitionId
                                && RD.ApprovedStatus == RequisitionStatus.Approved.ToString()
                            select new
                            {
                                Id = RD.RequisitionDetailId,
                                Name = I.ItemName,
                                RQty = RD.RequestQty,
                                AQty = RD.ApprovedQty,
                                Note = RD.Remarks,
                                HAStoreQty = null == S_HA ? 0 : S_HA.Stock_Quantity,
                                OStoreQty = null == S_O ? 0 : S_O.Stock_Quantity
                            }).ToList();
            _List.AddRange(DataList);
            return _List;
        }

        public void RDApprove(int Id, int ApprQty, bool IsRejected)
        {
            RequisitionDetail _RDetail = DataContext.RequisitionDetails.Find(Id);
            if (IsRejected)
            {
                _RDetail.ApprovedStatus = RequisitionStatus.Rejected.ToString();
            }
            else
            {
                _RDetail.ApprovedQty = ApprQty;
                _RDetail.ApprovedStatus = RequisitionStatus.Approved.ToString();
            }
        }

        public void ReqApproveOrReject(int Id, bool IsRejected, bool AllApprOrReject)
        {
            Requisition _Requisition = DataContext.Requisitions.Find(Id);
            if (IsRejected)
            {
                _Requisition.RequisitionStatus = RequisitionStatus.Rejected.ToString();
                if (AllApprOrReject) RDetailAllApprOrReject(Id, IsRejected);
            }
            else
            {
                _Requisition.RequisitionStatus = RequisitionStatus.Approved.ToString();
                if (AllApprOrReject) RDetailAllApprOrReject(Id, IsRejected);
            }
        }

        public void ReqIssue(int Id, bool AllIssued)
        {
            Requisition _Requisition = DataContext.Requisitions.Find(Id);
            _Requisition.RequisitionStatus = RequisitionStatus.Issued.ToString();
            _Requisition.Issued = true;
            if (AllIssued)
            {
                var RDList = DataContext.RequisitionDetails.Where(x => x.RequisitionId == Id && x.ApprovedStatus == RequisitionStatus.Approved.ToString()).ToList();
                foreach (var Item in RDList)
                {
                    Item.IssuedQty = Item.ApprovedQty;
                    Item.ApprovedStatus = RequisitionStatus.Issued.ToString();
                }
            }
        }

        public void RDIssue(int Id, int IssueQty)
        {
            RequisitionDetail _RDetail = DataContext.RequisitionDetails.Find(Id);
            _RDetail.IssuedQty = IssueQty;
            _RDetail.ApprovedStatus = RequisitionStatus.Issued.ToString();
        }

        public void StockInfoUpdateOnRequisition(int RequisitionId, long StockOutId, long StockInId)
        {
            var RDList = DataContext.RequisitionDetails.Where(x => x.RequisitionId == RequisitionId && x.ApprovedStatus == RequisitionStatus.Issued.ToString()).ToList();
            foreach (var Item in RDList)
            {
                Item.StockOutDetailId = DataContext.Stock_Out_Details.Where(x => x.Stock_Out_Id == StockOutId && x.ItemID == Item.ItemId)
                    .Select(x => x.Id).FirstOrDefault();
                Item.StockInDetailId = DataContext.Stock_In_Details.Where(x => x.Stock_In_Id == StockInId && x.ItemID == Item.ItemId)
                    .Select(x => x.Id).FirstOrDefault();
            }
        }

        public List<Stock_Out_Details> GetIssuedReqDetailAsStockOutDetails(int RequisitionId)
        {
            List<Stock_Out_Details> _List = new List<Stock_Out_Details>();
            var ItemList = DataContext.RequisitionDetails.Where(x => x.RequisitionId == RequisitionId && x.ApprovedStatus == RequisitionStatus.Issued.ToString())
                .Select(x => new { Id = x.ItemId, Qty = x.IssuedQty }).ToList();
            foreach (var Item in ItemList)
            {
                decimal? Sale_Price = (from SI in DataContext.Stock_Ins
                    join SID in DataContext.Stock_In_Details on SI.Id equals SID.Stock_In_Id
                    where SI.IsActive && SID.ItemID == Item.Id && SID.Current_Quantity > 0
                    orderby SI.Receive_Date
                    select SID.Sale_Price).FirstOrDefault();

                _List.Add(new Stock_Out_Details
                {
                    ItemID = Item.Id,
                    Sale_Price = null == Sale_Price ? 0 : Sale_Price.Value,
                    Quantity = Item.Qty,
                    Discount = 0
                });
            }
            return _List;
        }

        public List<Stock_In_Details> GetIssuedReqDetailAsStockInDetails(int RequisitionId, long StockOutId, int StoreId)
        {
            List<Stock_In_Details> _List = new List<Stock_In_Details>();
            var ItemList = DataContext.RequisitionDetails.Where(x => x.RequisitionId == RequisitionId && x.ApprovedStatus == RequisitionStatus.Issued.ToString())
                .Select(x => new { Id = x.ItemId, Qty = x.IssuedQty }).ToList();
            foreach (var Item in ItemList)
            {
                decimal Sale_Price = DataContext.Stock_Out_Details.Where(x => x.Stock_Out_Id == StockOutId && x.ItemID == Item.Id).Select(x => x.Sale_Price).FirstOrDefault();
                _List.Add(new Stock_In_Details
                {
                    ItemID = Item.Id,
                    Store_Id = StoreId,
                    Stock_Quantity = Item.Qty,
                    Regular_Price = Sale_Price,
                    Sale_Price = Sale_Price
                });
            }
            return _List;
        }

        public string GetReqNoFromId(int Id)
        {
            return DataContext.Requisitions.Where(x => x.RequisitionId == Id).Select(x => x.RequisitionNo).FirstOrDefault();
        }

        public int GetStoreIdFromReqId(int Id)
        {
            return DataContext.Requisitions.Where(x => x.RequisitionId == Id).Select(x => x.ToStoreId).FirstOrDefault();
        }

        public void PayOfficeFromHASale(int StoreId, List<Stock_Out_Details> HAItemList)
        {
            foreach (var HAItem in HAItemList)
            {
                int Quantity = HAItem.Quantity;
                var SOPendingList = (from R in DataContext.Requisitions
                                     join RD in DataContext.RequisitionDetails on R.RequisitionId equals RD.RequisitionId
                                     join SOD in DataContext.Stock_Out_Details on RD.StockOutDetailId equals SOD.Id
                                     where RD.ItemId == HAItem.ItemID && R.ToStoreId == StoreId
                                     && (RD.PaidQty == null || RD.PaidQty < RD.IssuedQty)
                                     && R.IsActive && R.Issued && RD.ApprovedStatus == "Issued"
                                     select new
                                     {
                                         SOId = SOD.Stock_Out_Id,
                                         ReqDId = RD.RequisitionDetailId,
                                         Qty = RD.IssuedQty - (null == RD.PaidQty ? 0 : RD.PaidQty.Value)
                                     }).ToList();

                foreach (var SOPending in SOPendingList)
                {
                    if (0 == Quantity) break;
                    RequisitionDetail RDetail = DataContext.RequisitionDetails.Where(x => x.RequisitionDetailId == SOPending.ReqDId).FirstOrDefault();
                    Stock_Outs _Stock_Out = DataContext.Stock_Outs.Where(x => x.Id == SOPending.SOId).FirstOrDefault();
                    if (null == RDetail.PaidQty) RDetail.PaidQty = 0;

                    if (Quantity > SOPending.Qty)
                    {
                        Quantity -= SOPending.Qty;
                        RDetail.PaidQty += SOPending.Qty;
                        _Stock_Out.Paid_Amount += SOPending.Qty * HAItem.Sale_Price;
                    }
                    else
                    {
                        RDetail.PaidQty += Quantity;
                        _Stock_Out.Paid_Amount += Quantity * HAItem.Sale_Price;
                        Quantity = 0;
                    }
                    _Stock_Out.Return_Amount = _Stock_Out.Paid_Amount - _Stock_Out.Payable_Amount;
                    _Stock_Out.Return_Amount = _Stock_Out.Return_Amount < 0 ? 0 : _Stock_Out.Return_Amount;
                    _Stock_Out.Dues_Amount = _Stock_Out.Payable_Amount - _Stock_Out.Paid_Amount;
                    _Stock_Out.Dues_Amount = _Stock_Out.Dues_Amount < 0 ? 0 : _Stock_Out.Dues_Amount;
                }
            }
        }

        private void RDetailAllApprOrReject(int Id, bool IsRejected)
        {
            var RDList = DataContext.RequisitionDetails.Where(x => x.RequisitionId == Id).ToList();
            foreach (var Item in RDList)
            {
                if (!IsRejected) Item.ApprovedQty = Item.RequestQty;
                Item.ApprovedStatus = IsRejected ? RequisitionStatus.Rejected.ToString() : RequisitionStatus.Approved.ToString();
            }
        }

        private List<dynamic> GetRequisitionListByStatus(string RequisitionStatus)
        {
            List<dynamic> _List = new List<dynamic>();
            var DataList = (from R in DataContext.Requisitions
                            join E in DataContext.Employees on R.CreateUser equals E.EmployeeId
                            where R.RequisitionStatus == RequisitionStatus && R.IsActive
                            select new
                            {
                                Id = R.RequisitionId,
                                No = R.RequisitionNo,
                                Date = R.RequisitionDate,
                                EName = E.EmployeeName
                            }).ToList();
            foreach (var Item in DataList)
            {
                _List.Add(new
                {
                    Id = Item.Id,
                    No = Item.No,
                    Date = Item.Date.ToString("dd-MMM-yyyy"),
                    EName = Item.EName
                });
            }
            return _List;
        }
    }
}

