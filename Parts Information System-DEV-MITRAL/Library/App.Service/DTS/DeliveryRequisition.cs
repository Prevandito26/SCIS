using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using App.Data;
using App.Data.Caching;
using App.Data.Domain;
using App.Data.Domain.DTS;
using App.Data.Domain.POST;
using App.Domain;

namespace App.Service.DTS
{
    /// <summary>
    ///     Services Proses Shipment inbound.
    /// </summary>
    public class DeliveryRequisition
    {
        public const string cacheName = "App.DTS.DeliveryRequisition";

        public static readonly ICacheManager _cacheManager = new MemoryCacheManager();

        /// <summary>
        ///     Create Update Delete  Data Delivery Requisition
        /// </summary>
        /// <param name="item"></param>
        /// <param name="dml"></param>
        /// <returns></returns>
        public static int crud(Data.Domain.DeliveryRequisition item, string dml)
        {
            if (dml == "I")
            {
                item.ID = 0;
                item.CreateBy = SiteConfiguration.UserName;
                item.CreateDate = DateTime.Now;
            }

            item.UpdateBy = SiteConfiguration.UserName;
            item.UpdateDate = DateTime.Now;

            _cacheManager.Remove(cacheName);
            try
            {
                using (var db = new RepositoryFactory(new DTSContext()))
                {
                    if (dml == "I")
                    {
                        var dataRes = db.CreateRepository<Data.Domain.DeliveryRequisition>().Add(item);
                        return Convert.ToInt32(item.ID);
                    }

                    return db.CreateRepository<Data.Domain.DeliveryRequisition>().CRUD(dml, item);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static int crud(string dml, Data.Domain.DeliveryRequisition item,
            List<Data.Domain.DeliveryRequisitionUnit> units)
        {
            if (dml == "I")
            {
                item.ID = 0;
                item.CreateBy = SiteConfiguration.UserName;
                item.CreateDate = DateTime.Now;
            }

            item.UpdateBy = SiteConfiguration.UserName;
            item.UpdateDate = DateTime.Now;
            item.PickUpStatusId = 2;

            if (item.Status != null && item.Status.ToLower() == "submit" && item.Status.ToLower() == "revised")
                item.ActivityTracking = "DR CREATION";

            _cacheManager.Remove(cacheName);
            try
            {
                using (var db = new RepositoryFactory(new DTSContext()))
                {
                    using (var dbTran = db.DbContext.Database.BeginTransaction())
                    {
                        try
                        {
                            db.DbContext.Database.CommandTimeout = 600;

                            var branchManagerId = GetBranchManagerId(item.BranchManager);

                            var dataRes = 0;
                            if (dml == "I")
                            {
                                item.BranchManager_ID = branchManagerId;

                                dataRes = db.CreateRepository<Data.Domain.DeliveryRequisition>().Add(item);
                            }
                            else
                            {
                                item.BranchManager_ID = branchManagerId;

                                dataRes = db.CreateRepository<Data.Domain.DeliveryRequisition>().CRUD(dml, item);
                                if (dataRes > 0)
                                    if (units != null && units.Count() > 0)
                                    {
                                        var noOfRowDeleted = db.DbContext.Database
                                            .ExecuteSqlCommand("DELETE from DeliveryRequisitionUnit where HeaderId=" +
                                                               item.ID);

                                        Console.WriteLine(noOfRowDeleted);
                                    }
                            }

                            if (dataRes > 0)
                                // units = units.Where(a => a != null).ToList();

                                if (units != null && units.Count() > 0)
                                    foreach (var unit in units)
                                        if (unit != null)
                                        {

                                            var parameterList = new List<SqlParameter>();

                                            if (unit.SerialNumber == null) {
                                                parameterList.Add(new SqlParameter("@SerialNumber", DBNull.Value));
                                            }
                                            else {
                                                parameterList.Add(new SqlParameter("@SerialNumber", unit.SerialNumber));
                                            }
                                            parameterList.Add(new SqlParameter("@IsCreated", 1));

                                            var parameters = parameterList.ToArray();
                                            var actualCost = db.DbContext.Database.SqlQuery<decimal>
                                                                    (@"exec [dbo].[sp_GetActualCost] @SerialNumber, @IsCreated", parameters)
                                                                .FirstOrDefault();

                                            unit.HeaderID = item.ID;
                                            unit.RefNo = (unit.RefNo ?? "").Trim();
                                            unit.Checked = true;
                                            unit.CreateBy = SiteConfiguration.UserName;
                                            unit.CreateDate = DateTime.Now;
                                            unit.UpdateBy = SiteConfiguration.UserName;
                                            unit.UpdateDate = DateTime.Now;
                                            unit.Province = unit.Province?.Replace("-", "");
                                            unit.Kabupaten = unit.Kabupaten?.Replace("-", "");
                                            unit.Kecamatan = unit.Kecamatan?.Replace("-", "");
                                            unit.ActualCost = actualCost;
                                            unit.BaseActualCost = actualCost;

                                            var keyType = item == null ? "SO" : item.RefNoType;

                                            if (keyType == "SO" && !unit.RefNo.StartsWith("70") && !unit.RefNo.StartsWith("75")) {
                                                var standardCost = GetStandardCost(unit.RefNo, unit.RefItemId);

                                                unit.StandardCost = standardCost == null ? 0 : standardCost;
                                                unit.VarianceCost = unit.StandardCost - unit.ActualCost;

                                                if (unit.StandardCost == 0 || unit.VarianceCost == 0) {
                                                    unit.PercentageVariance = 0;
                                                }
                                                else {
                                                    unit.PercentageVariance = (unit.VarianceCost / unit.StandardCost) * 100;
                                                }
                                            }

                                            db.CreateRepository<Data.Domain.DeliveryRequisitionUnit>().Add(unit);
                                        }

                            //commit transaction  
                            dbTran.Commit();
                            return Convert.ToInt32(item.ID);
                        }
                        catch (Exception ex)
                        {
                            //Rollback transaction if exception occurs  
                            dbTran.Rollback();
                            throw ex;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static decimal GetStandardCost(string refNo, long refItemId) {
            using (var db = new RepositoryFactory(new DTSContext())) {
                db.DbContext.Database.CommandTimeout = 600;

                var parameterList = new List<SqlParameter>();
                if (refNo == null) {
                    parameterList.Add(new SqlParameter("@RefNo", DBNull.Value));
                }
                else {
                    parameterList.Add(new SqlParameter("@RefNo", refNo));
                }

                if (refItemId == null) {
                    parameterList.Add(new SqlParameter("@ItemId", DBNull.Value));
                }
                else {
                    parameterList.Add(new SqlParameter("@ItemId", refItemId));
                }

                var parameters2 = parameterList.ToArray();

                var standardCost = db.DbContext.Database.SqlQuery<decimal>
                                        (@"exec [dbo].[sp_GetStandardCost] @RefNo, @ItemId", parameters2)
                                    .FirstOrDefault();

                return standardCost;
            }
        }

        private static int GetBranchManagerId(string name) {
            using (var db = new RepositoryFactory(new DTSContext())) {
                db.DbContext.Database.CommandTimeout = 600;

                var parameterList = new List<SqlParameter>();

                if (name == null) {
                    parameterList.Add(new SqlParameter("@manager", DBNull.Value));
                }
                else {
                    parameterList.Add(new SqlParameter("@manager", name));
                }

                var parameters = parameterList.ToArray();
                var branchManagerId = db.DbContext.Database.SqlQuery<int>
                        (@"exec [dbo].[sp_GetBranchManagerId] @manager", parameters)
                    .FirstOrDefault();

                return branchManagerId;
            }
        }

        public static int crudreroute(string dml, Data.Domain.DeliveryRequisition item,
            List<Data.Domain.DeliveryRequisitionUnit> units, Data.Domain.DeliveryRequisition_Reroute item_Reroute)
        {
            _cacheManager.Remove(cacheName);
            try
            {
                using (var db = new RepositoryFactory(new DTSContext()))
                {
                    using (var dbTran = db.DbContext.Database.BeginTransaction())
                    {
                        try
                        {
                            var dataRes = 0;
                            dataRes = db.CreateRepository<Data.Domain.DeliveryRequisition>().CRUD(dml, item);
                            //commit transaction  
                            dbTran.Commit();
                            return Convert.ToInt32(item.ID);
                        }
                        catch (Exception ex)
                        {
                            //Rollback transaction if exception occurs  
                            dbTran.Rollback();
                            throw ex;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static string GetTerritoryName(string parameterId, string parametername)
        {
            var TerritoryValue = "";

            try
            {
                using (var db = new RepositoryFactory(new DTSContext()))
                {
                    db.DbContext.Database.CommandTimeout = 600;

                    var parameterList = new List<SqlParameter>();
                    parameterList.Add(new SqlParameter("@parameterId", parameterId));
                    parameterList.Add(new SqlParameter("@parametername", parametername));

                    var parameters = parameterList.ToArray();
                    TerritoryValue = db.DbContext.Database.SqlQuery<string>
                            (@"exec [dbo].[SP_GetTerritory] @parameterId, @parametername", parameters)
                        .FirstOrDefault();
                    return TerritoryValue;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static List<DeliveryRequisitionCVA> GetCVA(long id) {
            try {
                using (var db = new RepositoryFactory(new DTSContext())) {
                    db.DbContext.Database.CommandTimeout = 600;

                    var parameterList = new List<SqlParameter>();
                    parameterList.Add(new SqlParameter("@ID", id));

                    var parameters = parameterList.ToArray();
                    var data = db.DbContext.Database.SqlQuery<DeliveryRequisitionCVA>
                            (@"exec [dbo].[SP_GetCVA] @ID", parameters)
                        .ToList();
                    return data;
                }
            }
            catch (Exception ex) {
                throw ex;
            }
        }

        public static List<ReviseLog> GetFieldToBeRevised(long id) {
            var db = new DTSContext();

            var data = db.ReviseLog.Where(x => x.HeaderId == id && x.Status == "Under Revision").ToList();

            return data;
        }

        public static bool InsertCVALog(long id) {
            using (var db = new DTSContext()) {
                var keycustom = $"DR-{id}";
                var data = db.CVALog.Where(x => x.KeyCustom == keycustom).ToList();

                if(data.Count() > 0) {
                    return false;
                }

                var cva = GetCVA(id);

                if (cva.Count() > 0) {
                    var drnum = cva.FirstOrDefault().DR_Number;
                    var sonum = cva.FirstOrDefault().SO_Number;
                    var cust = cva.FirstOrDefault().CustomerName;
                    var salesName = cva.FirstOrDefault().SalesName;
                    var cvalist = new List<string>();
                    var zatwtb = "";

                    foreach (var item in cva) {
                        if (zatwtb != item.ZATWTB) {
                            zatwtb = item.ZATWTB;
                        }

                        if (item.CVA != null && item.CVA != "") {
                            string pattern = @"(?=\b\d{1,2}\.\s)";
                            string[] splitText = Regex.Split(item.CVA, pattern);

                            foreach (string part in splitText) {
                                if (!string.IsNullOrWhiteSpace(part)) {
                                    string cleanedPart = part.TrimEnd('.');
                                    if (!string.IsNullOrWhiteSpace(cleanedPart)) {
                                        var cvalog = new CVALog(); 
                                        cvalog.KeyCustom = drnum;
                                        cvalog.IO_OBJ = sonum;
                                        cvalog.CustName = cust;
                                        cvalog.Sales1Name = salesName;
                                        cvalog.IO_NIT = item.IO_NIT.ToString();
                                        cvalog.ZATWTB = zatwtb;
                                        cvalog.CVA = cleanedPart;
                                        cvalog.CreatedBy = "SYSTEM";
                                        cvalog.CreatedOn = DateTime.Now; 
                                        cvalog.UpdatedBy = "SYSTEM"; 
                                        cvalog.UpdatedOn = DateTime.Now; 
                                        
                                        db.CVALog.Add(cvalog);
                                        db.SaveChanges();
                                    }
                                    else {
                                        var cvalog = new CVALog();
                                        cvalog.KeyCustom = drnum;
                                        cvalog.IO_OBJ = sonum;
                                        cvalog.CustName = cust;
                                        cvalog.Sales1Name = salesName;
                                        cvalog.IO_NIT = item.IO_NIT.ToString();
                                        cvalog.ZATWTB = zatwtb;
                                        cvalog.CVA = "";
                                        cvalog.CreatedBy = "SYSTEM";
                                        cvalog.CreatedOn = DateTime.Now;
                                        cvalog.UpdatedBy = "SYSTEM";
                                        cvalog.UpdatedOn = DateTime.Now;

                                        db.CVALog.Add(cvalog);
                                        db.SaveChanges();
                                    }
                                }
                            }
                        }
                        
                    }

                    return true;
                }

                return false;
            }
        }

        public static int delete(Data.Domain.DeliveryRequisition item)
        {
            _cacheManager.Remove(cacheName);
            try
            {
                using (var db = new RepositoryFactory(new DTSContext()))
                {
                    using (var dbTran = db.DbContext.Database.BeginTransaction())
                    {
                        try
                        {
                            var dataRes = db.CreateRepository<Data.Domain.DeliveryRequisition>().CRUD("D", item);
                            if (dataRes > 0)
                            {
                                var noOfRowDeleted = db.DbContext.Database
                                    .ExecuteSqlCommand("DELETE from DeliveryRequisitionUnit where HeaderId=" + item.ID);
                            }

                            //commit transaction  
                            dbTran.Commit();
                            return Convert.ToInt32(item.ID);
                        }
                        catch (Exception ex)
                        {
                            //Rollback transaction if exception occurs  
                            dbTran.Rollback();
                            throw ex;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        ///     Get List from Shipment inbound data
        /// </summary>
        /// </summary>
        /// <returns></returns>
        public static List<Data.Domain.DeliveryRequisition> GetList(MasterSearchForm crit)
        {
            var key = string.Format(cacheName);

            using (var db = new DTSContext())
            {
                var tb = db.DeliveryRequisition;
                return tb.ToList();
            }
        }

        public static List<DRChart> GetChartList(string userID, bool isSPChain)
        {
            var todaysYear = DateTime.Now.Year;

            try
            {
                using (var db = new DTSContext())
                {
                    db.Database.CommandTimeout = 600;
                    if (isSPChain)
                    {
                        var data = (from p in db.DeliveryRequisition
                                    where p.CreateDate.Value.Year >= todaysYear
                                    select new DRChart
                                    {
                                        month = p.CreateDate.Value.Month,
                                        status = p.Status
                                    }
                            ).ToList();


                        return data;
                    }
                    else
                    {
                        var data = (from p in db.DeliveryRequisition
                                    where p.ReqID == userID && p.CreateDate.Value.Year >= todaysYear
                                    select new DRChart
                                    {
                                        month = p.CreateDate.Value.Month,
                                        status = p.Status
                                    }
                            ).ToList();


                        return data;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        ///     Get List from Shipment inbound data
        /// </summary>
        /// <returns></returns>
        public static List<Data.Domain.DeliveryRequisition> GetListFilter(DeliveryRequisitionFilter filter,
            bool forReport = false)
        {
            var key = string.Format(cacheName);

            using (var db = new RepositoryFactory(new DTSContext()))
            {
                var search = "";
                var status = "";


                if (filter.searchName != null) search = Regex.Replace(filter.searchName, @"[^0-9a-zA-Z]+", "");
                if (filter.status != null) status = Regex.Replace(filter.status, @"[^0-9a-zA-Z]+", "");

                db.DbContext.Database.CommandTimeout = 900;
                var parameterList = new List<SqlParameter>();
                var UserId = SiteConfiguration.UserName;
                var RoleName = GetRoleName(UserId);
                if (RoleName == "DTSApproval" || RoleName == "DTSSpu" || RoleName == "DTSViewer")
                    parameterList.Add(new SqlParameter("@createdby", ""));
                else
                    parameterList.Add(
                        new SqlParameter("@createdby", filter.requestor ? SiteConfiguration.UserName : ""));
                parameterList.Add(new SqlParameter("@requestor", filter.requestor ? true : false));

                parameterList.Add(new SqlParameter("@searchName", search == null ? "" : search));

                parameterList.Add(new SqlParameter("@forReport", forReport));
                parameterList.Add(new SqlParameter("@status", status == null ? "" : status));
                parameterList.Add(new SqlParameter("@today", filter.today == null ? "" : filter.today));
                parameterList.Add(new SqlParameter("@typesearch", filter.typesearch == null ? "" : filter.typesearch));

                var filterColumns = string.Empty;
                if (filter.filterColumns != null && filter.filterColumns.Count > 0)
                    foreach (var col in filter.filterColumns)
                        if (col.value != null && col.value != "")
                        {
                            if (col.field == "ExpectedTimeLoading")
                                filterColumns += string.Format(" AND {0} LIKE '%{1}%'",
                                    "CONVERT(VARCHAR(25), ExpectedTimeLoading, 126)", col.value);
                            else
                                filterColumns += string.Format(" AND {0} LIKE '%{1}%'", col.field, col.value);
                        }

                parameterList.Add(new SqlParameter("@filters", filterColumns));

                var parameters = parameterList.ToArray();


                var data = db.DbContext.Database.SqlQuery<Data.Domain.DeliveryRequisition>
                (@"exec [dbo].[SP_GetDataDeliveryRequesition] @searchName, @requestor, @createdby, @filters, @forReport, @status,@today,@typesearch",
                    parameters).ToList();

                return data;
            }
        }


        public static List<ReportDeliveryRequisition> GetReportListFilter(ReportDeliveryRequisitionFilter filter)
        {
            var key = string.Format(cacheName);

            using (var db = new RepositoryFactory(new DTSContext()))
            {
                var myDateSt = DateTime.Now;
                var myDateEd = myDateSt.AddYears(-2);
                var DtNowSt = myDateSt.ToString("yyyy-MM-dd");
                var DtNowEd = myDateEd.ToString("yyyy-MM-dd");

                db.DbContext.Database.CommandTimeout = 600;
                var parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@SerialNumber",
                    filter.SerialNumber == null ? "" : filter.SerialNumber.ToUpper()));
                parameterList.Add(new SqlParameter("@Activity",
                    filter.Activity == null ? "" : filter.Activity.ToUpper()));
                parameterList.Add(new SqlParameter("@Status", filter.Status == null ? "" : filter.Status.ToUpper()));
                parameterList.Add(new SqlParameter("@startdate",
                    filter.StartDate == null ? DtNowSt : filter.StartDate));
                parameterList.Add(new SqlParameter("@enddate", filter.EndDate == null ? DtNowEd : filter.EndDate));
                var filterColumns = string.Empty;
                if (filter.filterColumns != null && filter.filterColumns.Count > 0)
                    foreach (var col in filter.filterColumns)
                        if (col.value != null && col.value != "")
                        {
                            if (col.field == "ExpectedTimeLoading")
                                filterColumns += string.Format(" AND {0} LIKE '%{1}%'",
                                    "CONVERT(VARCHAR(25), ExpectedTimeLoading, 126)", col.value);
                            else
                                filterColumns += string.Format(" AND {0} LIKE '%{1}%'", col.field, col.value);
                        }

                parameterList.Add(new SqlParameter("@filters", filterColumns));

                var parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<ReportDeliveryRequisition>
                (@"exec [dbo].[SP_GetReportDeliveryRequesition] @SerialNumber,@Activity, @Status, @startdate,@enddate",
                    parameters).ToList();

                return data;
            }
        }

        public static List<DeliveryRequisitionRef> GetListForTemplate()
        {
            var key = string.Format(cacheName);
            using (var db = new DTSContext())
            {
                db.Database.CommandTimeout = 600;
                var data = (from p in db.DeliveryRequisition
                            join q in db.DeliveryRequisitionUnit on p.ID equals q.HeaderID
                            where (p.Status == "complete" || p.Status == "rerouted") && p.ActivityTracking != "POD" &&
                                  p.StatusTracking != "BAST"
                            select new DeliveryRequisitionRef
                            {
                                ID = p.ID,
                                KeyCustom = p.KeyCustom,
                                RefNo = q.RefNo,
                                ItemId = q.RefItemId,
                                Model = q.Model,
                                SerialNumber = q.SerialNumber,
                                Batch = q.Batch
                            }
                    ).ToList();

                return data;
            }
        }

        public static List<DRStatusGroup> GroupByStatusBefore(string userID)
        {
            var key = string.Format(cacheName);
            using (var db = new DTSContext())
            {
                db.Database.CommandTimeout = 600;
                var data = (from p in db.DeliveryRequisition
                            where p.ReqID == userID || p.Sales1ID == userID || p.Sales2ID == userID
                            group p by p.Status
                        into g
                            select new
                            {
                                Status = g.Key,
                                Count_Id = g.Count()
                            }
                    ).ToList();
                var listdata = new List<DRStatusGroup>();
                foreach (var d in data) listdata.Add(new DRStatusGroup { Status = d.Status, Count_Id = d.Count_Id });
                return listdata;
            }
        }

        public static List<DRStatusGroup> GroupByStatus(string userID, bool isSPChain)
        {
            var listdata = new List<DRStatusGroup>();
            using (var db = new DTSContext())
            {
                db.Database.CommandTimeout = 600;
                if (isSPChain)
                {
                    var data = (from p in db.DeliveryRequisition
                                group p by p.Status
                            into g
                                select new
                                {
                                    Status = g.Key,
                                    Count_Id = g.Count()
                                }
                        ).ToList();
                    foreach (var d in data)
                        listdata.Add(new DRStatusGroup { Status = d.Status, Count_Id = d.Count_Id });
                }
                else
                {
                    var data = (from p in db.DeliveryRequisition
                                where p.ReqID == userID || p.Sales1ID == userID || p.Sales2ID == userID
                                group p by p.Status
                            into g
                                select new
                                {
                                    Status = g.Key,
                                    Count_Id = g.Count()
                                }
                        ).ToList();

                    foreach (var d in data)
                        listdata.Add(new DRStatusGroup { Status = d.Status, Count_Id = d.Count_Id });
                }


                return listdata;
            }
        }

        public static int GroupByStatusToday(string userID, bool isSPChain)
        {
            var CountToday = 0;
            var startDateTime = DateTime.Today; //Today at 00:00:00
            var endDateTime = DateTime.Today.AddDays(1).AddTicks(-1); //Today at 23:59:59
            var key = string.Format(cacheName);
            using (var db = new DTSContext())
            {
                db.Database.CommandTimeout = 600;
                if (isSPChain)
                {
                    var data = from p in db.DeliveryRequisition
                               where (p.Status == "submit" || p.Status == "rerouted") && p.CreateDate >= startDateTime &&
                                     p.CreateDate <= endDateTime
                               select p;
                    CountToday = data.Count();
                }
                else
                {
                    var data = from p in db.DeliveryRequisition
                               where p.CreateDate >= startDateTime && p.CreateDate <= endDateTime && p.CreateBy == userID &&
                                     p.Status == "submit" && p.ReqID == userID
                               select p;
                    CountToday = data.Count();
                }

                return CountToday;
            }
        }

        public static int CountNotifAll(string userID, bool isSPChain)
        {
            var Count = 0;
            var startDateTime = DateTime.Today; //Today at 00:00:00
            var endDateTime = DateTime.Today.AddDays(1).AddTicks(-1); //Today at 23:59:59
            var key = string.Format(cacheName);
            using (var db = new DTSContext())
            {
                db.Database.CommandTimeout = 600;
                if (isSPChain)
                {
                    var data = from p in db.DeliveryRequisition
                               where p.CreateDate >= startDateTime && p.CreateDate <= endDateTime && p.Status == "submit"
                               select p;

                    Count = data.Count();
                }
                else
                {
                    var data = from p in db.DeliveryRequisition
                               where p.CreateDate >= startDateTime && p.CreateDate <= endDateTime && p.ReqID == userID &&
                                     p.Status == "approve"
                               select p;

                    Count = data.Count();
                }

                return Count;
            }
        }

        /// <summary>
        ///     Get Data Shipment Inbound By MSO Number
        /// </summary>
        /// <param name="id"> id master job code</param>
        /// <seealso cref="int"></seealso>
        public static Data.Domain.DeliveryRequisition GetId(long ID)
        {
            var db = new DTSContext();
            var tb = db.DeliveryRequisition;
            var item = tb.Where(i => i.ID == ID).FirstOrDefault();
            return item;
        }

        public static Data.Domain.DeliveryRequisition GetDetail(long key)
        {
            var db = new DTSContext();
            var tb = db.DeliveryRequisition;
            var item = tb.ToList().Where(i => i.ID == key).FirstOrDefault();
            return item;
        }

        public static Data.Domain.DeliveryRequisition GetDRExistDetail(string key)
        {
            var db = new DTSContext();
            var tb = db.DeliveryRequisition;
            var item = tb.ToList().Where(i => i.RefNo == key && i.IsDemob == false && i.Status != "reject")
                .FirstOrDefault();
            return item;
        }

        public static Data.Domain.DeliveryRequisition GetStatusDR(long Id)
        {
            var db = new DTSContext();
            var tb = db.DeliveryRequisition;
            var item = tb.ToList().Where(i => i.ID == Id && i.IsDemob == false && i.Status != "reject")
                .FirstOrDefault();
            return item;
        }

        public static Data.Domain.DeliveryRequisition GetByKeyCustom(string key)
        {
            var db = new DTSContext();
            var tb = db.DeliveryRequisition;
            var item = tb.Where(i => i.KeyCustom.Equals(key)).FirstOrDefault();
            return item;
        }

        public static Data.Domain.DeliveryRequisition GetDetailOutbound(string key)
        {
            var db = new DTSContext();

            var data = (from p in db.DeliveryRequisition
                        join q in db.DeliveryRequisitionUnit on p.ID equals q.HeaderID into tmp
                        from q in tmp.DefaultIfEmpty()
                        where p.KeyCustom == key || q.SerialNumber == key
                        select p).FirstOrDefault();

            return data;
        }

        public static void UpdateReviseLog(long id) {
            var db = new DTSContext();

            var log = db.ReviseLog.Where(x => x.HeaderId == id && x.Status == "Under Revision").ToList();

            foreach (var item in log) {
                item.Status = "Revised";
                item.UpdatedOn = DateTime.Now;
            }

            db.SaveChanges();
        }

        public static void SaveReviseLog(
            long id, 
            string destinationField, 
            string subDistField, 
            string distField, 
            string provinceField, 
            string attachmentField,
            string origin,
            string ddp,
            string shiproute,
            string transObli
        ) 
        {
           
            var db = new DTSContext();

            if (Convert.ToBoolean(destinationField)) {

                var newLog = new ReviseLog {
                    HeaderId = id,
                    KeyCustom = "DR-" + id,
                    FieldCode = "DEST",
                    Status = "Under Revision",
                    CreatedBy = "SYSTEM",
                    CreatedOn = DateTime.Now,
                    UpdatedBy = "SYSTEM",
                    UpdatedOn = DateTime.Now
                };

                db.ReviseLog.Add(newLog);
                db.SaveChanges();

            }

            if (Convert.ToBoolean(subDistField)) {

                var newLog = new ReviseLog {
                    HeaderId = id,
                    KeyCustom = "DR-" + id,
                    FieldCode = "SUBDIS",
                    Status = "Under Revision",
                    CreatedBy = "SYSTEM",
                    CreatedOn = DateTime.Now,
                    UpdatedBy = "SYSTEM",
                    UpdatedOn = DateTime.Now
                };

                db.ReviseLog.Add(newLog);
                db.SaveChanges();

            }

            if (Convert.ToBoolean(distField)) { 

                var newLog = new ReviseLog {
                    HeaderId = id,
                    KeyCustom = "DR-" + id,
                    FieldCode = "DIST",
                    Status = "Under Revision",
                    CreatedBy = "SYSTEM",
                    CreatedOn = DateTime.Now,
                    UpdatedBy = "SYSTEM",
                    UpdatedOn = DateTime.Now
                };

                db.ReviseLog.Add(newLog);
                db.SaveChanges();

            }

            if (Convert.ToBoolean(provinceField)) {

                var newLog = new ReviseLog {
                    HeaderId = id,
                    KeyCustom = "DR-" + id,
                    FieldCode = "PROV",
                    Status = "Under Revision",
                    CreatedBy = "SYSTEM",
                    CreatedOn = DateTime.Now,
                    UpdatedBy = "SYSTEM",
                    UpdatedOn = DateTime.Now
                };

                db.ReviseLog.Add(newLog);
                db.SaveChanges();

            }

            if (Convert.ToBoolean(attachmentField)) { 

                var newLog = new ReviseLog {
                    HeaderId = id,
                    KeyCustom = "DR-" + id,
                    FieldCode = "ATT",
                    Status = "Under Revision",
                    CreatedBy = "SYSTEM",
                    CreatedOn = DateTime.Now,
                    UpdatedBy = "SYSTEM",
                    UpdatedOn = DateTime.Now
                };

                db.ReviseLog.Add(newLog);
                db.SaveChanges();
            }

            if (Convert.ToBoolean(origin)) {

                var newLog = new ReviseLog {
                    HeaderId = id,
                    KeyCustom = "DR-" + id,
                    FieldCode = "ORG",
                    Status = "Under Revision",
                    CreatedBy = "SYSTEM",
                    CreatedOn = DateTime.Now,
                    UpdatedBy = "SYSTEM",
                    UpdatedOn = DateTime.Now
                };

                db.ReviseLog.Add(newLog);
                db.SaveChanges();
            }

            if (Convert.ToBoolean(ddp)) {

                var newLog = new ReviseLog {
                    HeaderId = id,
                    KeyCustom = "DR-" + id,
                    FieldCode = "DDP",
                    Status = "Under Revision",
                    CreatedBy = "SYSTEM",
                    CreatedOn = DateTime.Now,
                    UpdatedBy = "SYSTEM",
                    UpdatedOn = DateTime.Now
                };

                db.ReviseLog.Add(newLog);
                db.SaveChanges();
            }

            if (Convert.ToBoolean(shiproute)) {

                var newLog = new ReviseLog {
                    HeaderId = id,
                    KeyCustom = "DR-" + id,
                    FieldCode = "SHPR",
                    Status = "Under Revision",
                    CreatedBy = "SYSTEM",
                    CreatedOn = DateTime.Now,
                    UpdatedBy = "SYSTEM",
                    UpdatedOn = DateTime.Now
                };

                db.ReviseLog.Add(newLog);
                db.SaveChanges();
            }

            if (Convert.ToBoolean(transObli)) {

                var newLog = new ReviseLog {
                    HeaderId = id,
                    KeyCustom = "DR-" + id,
                    FieldCode = "TRO",
                    Status = "Under Revision",
                    CreatedBy = "SYSTEM",
                    CreatedOn = DateTime.Now,
                    UpdatedBy = "SYSTEM",
                    UpdatedOn = DateTime.Now
                };

                db.ReviseLog.Add(newLog);
                db.SaveChanges();
            }
        }

        public static App.Data.Domain.UserAccess GetDetailUser(string UserID)
        {
            var db = new EfDbContext();
            var tb = db.UserAccesses;
            var item = tb.Where(a => a.UserID.Equals(UserID)).FirstOrDefault();
            return item;
        }

        public static List<DeliveryRequisitionRef> GetReferenceReroute(string keyNumber)
        {
            var key = string.Format(cacheName);
            try
            {
                using (var db = new RepositoryFactory(new DTSContext()))
                {
                    db.DbContext.Database.CommandTimeout = 600;
                    var parameterList = new List<SqlParameter>();
                    if (keyNumber != null) keyNumber = Regex.Replace(keyNumber, @"\s+\$|\s+(?=\w+$)", "");

                    parameterList.Add(new SqlParameter("@keyNumber", keyNumber == null ? "" : keyNumber));

                    var parameters = parameterList.ToArray();
                    var data = db.DbContext.Database.SqlQuery<DeliveryRequisitionRef>
                            (@"exec [dbo].[SP_GetDRReferenceReroute]  @keyNumber", parameters)
                        .ToList();
                    return data;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static List<DeliveryRequisitionRef> GetReference(string keyType, string keyNumber)
        {
            var key = string.Format(cacheName);
            try
            {
                using (var db = new RepositoryFactory(new DTSContext()))
                {
                    db.DbContext.Database.CommandTimeout = 600;
                    var parameterList = new List<SqlParameter>();
                    if (keyNumber != null)
                        //Regex.Replace(stw, @"\s+\$|\s+(?=\w+$)", ",");
                        keyNumber = Regex.Replace(keyNumber, @"\s+\$|\s+(?=\w+$)", "");


                    parameterList.Add(new SqlParameter("@keyType", keyType == null ? "SO" : keyType));
                    parameterList.Add(new SqlParameter("@keyNumber", keyNumber == null ? "" : keyNumber));

                    var parameters = parameterList.ToArray();
                    var data = db.DbContext.Database.SqlQuery<DeliveryRequisitionRef>
                            (@"exec [dbo].[SP_GetDRReference] @keyType, @keyNumber", parameters)
                        .ToList();
                    return data;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void SendMailUpdateTrackingDelivery(long id, string serialNumber, string action) {
            try {
                using (var db = new RepositoryFactory(new DTSContext())) {
                    db.DbContext.Database.CommandTimeout = 600;
                    var parameterList = new List<SqlParameter>();
                    parameterList.Add(new SqlParameter("@DRNumber", id));
                    parameterList.Add(new SqlParameter("@SerialNumber", serialNumber));
                    parameterList.Add(new SqlParameter("@Status", action));
                    //parameterList.Add(new SqlParameter("@Model", model));
                    var parameters = parameterList.ToArray();
                    db.DbContext.Database.ExecuteSqlCommand(@"exec [dbo].[sp_SendEmailUpdateDeliveryTracking] @DRNumber, @SerialNumber, @Status",
                        parameters);
                }
            }
            catch (Exception ex) {
                throw ex;
            }
        }

        public static void SendDBMail(long headerId, string EmailType, string EmailCode, long LogId)
        {
            try
            {
                using (var db = new RepositoryFactory(new DTSContext()))
                {
                    db.DbContext.Database.CommandTimeout = 600;
                    var parameterList = new List<SqlParameter>();
                    if (EmailType == "DI")
                    {
                        parameterList.Add(new SqlParameter("@ID", headerId));
                        parameterList.Add(new SqlParameter("@EmailCode", EmailCode == null ? "" : EmailCode));
                        var parameters = parameterList.ToArray();
                        db.DbContext.Database.ExecuteSqlCommand(@"exec [dbo].[SP_SendEmailDI] @ID, @EmailCode",
                            parameters);
                    }
                    else
                    {
                        parameterList.Add(new SqlParameter("@ID", headerId));
                        parameterList.Add(new SqlParameter("@EmailType", EmailType == null ? "" : EmailType));
                        parameterList.Add(new SqlParameter("@EmailCode", EmailCode == null ? "" : EmailCode));
                        parameterList.Add(new SqlParameter("@LogId", LogId));
                        var parameters = parameterList.ToArray();
                        db.DbContext.Database.ExecuteSqlCommand(
                            @"exec [dbo].[SP_SendEmailDR] @ID, @EmailType, @EmailCode, @LogId", parameters);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static List<DeliveryRequisitionUnitRef> GetListSNOption(string SN)
        {
            var key = string.Format(cacheName);
            try
            {
                using (var db = new RepositoryFactory(new DTSContext()))
                {
                    db.DbContext.Database.CommandTimeout = 600;
                    var parameterList = new List<SqlParameter>();
                    parameterList.Add(new SqlParameter("@SN", SN == null ? "" : SN));

                    var parameters = parameterList.ToArray();
                    var data = db.DbContext.Database.SqlQuery<DeliveryRequisitionUnitRef>
                        (@"exec [dbo].[SP_GetSNOption] @SN", parameters).ToList();
                    return data;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static DeliveryRequisitionRef GetDataWithReference(string keyType, string keyNumber)
        {
            var key = string.Format(cacheName);
            try
            {
                using (var db = new RepositoryFactory(new DTSContext()))
                {
                    db.DbContext.Database.CommandTimeout = 600;
                    var parameterList = new List<SqlParameter>();
                    parameterList.Add(new SqlParameter("@keyType", keyType == null ? "SO" : keyType));
                    parameterList.Add(new SqlParameter("@keyNumber", keyNumber == null ? "" : keyNumber));
                    parameterList.Add(new SqlParameter("@formType", "U"));

                    var parameters = parameterList.ToArray();
                    var data = db.DbContext.Database.SqlQuery<DeliveryRequisitionRef>
                            (@"exec [dbo].[SP_GetDRReference] @keyType, @keyNumber, @formType", parameters)
                        .First();
                    return data;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static string GetRoleName(string UserID)
        {
            var RoleName = "";
            try
            {
                using (var db = new EfDbContext())
                {
                    var UserRole = (from p in db.UserAccesses
                                    join q in db.RoleAccesses on p.RoleID equals q.RoleID
                                    where p.UserID == UserID
                                    select q
                        ).FirstOrDefault();
                    if (UserRole != null) RoleName = UserRole.RoleName;
                    return RoleName;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static string MonthName(int monthdate)
        {
            var strmonth = "";
            if (monthdate == 1)
                strmonth = "JANUARY";
            else if (monthdate == 2)
                strmonth = "FEBRUARY";
            else if (monthdate == 3)
                strmonth = "MARCH";
            else if (monthdate == 4)
                strmonth = "APRIL";
            else if (monthdate == 5)
                strmonth = "MEI";
            else if (monthdate == 6)
                strmonth = "JUNI";
            else if (monthdate == 7)
                strmonth = "JULY";
            else if (monthdate == 8)
                strmonth = "AGUSTUS";
            else if (monthdate == 9)
                strmonth = "SEPTEMBER";
            else if (monthdate == 10)
                strmonth = "OCTOBER";
            else if (monthdate == 11)
                strmonth = "NOVEMBER";
            else if (monthdate == 12) strmonth = "DECEMBER";
            return strmonth;
        }

        public static bool DRHisOwned(long id, string userId)
        {
            using (var db = new DTSContext())
            {
                var result = false;

                var tb = db.DeliveryRequisition.FirstOrDefault(a => a.ID == id && a.CreateBy == userId);
                if (tb != null) result = true;

                return result;
            }
        }

        public static bool GetRoleDRApproval(long number, string userId)
        {
            var result = false;
            using (var db = new EfDbContext())
            {
                var UserRole = (from p in db.UserAccesses where p.UserID == userId select p).FirstOrDefault();
                if (UserRole.RoleID == 11 || UserRole.RoleID == 20 || UserRole.RoleID == 21 || UserRole.RoleID == 56)
                {
                    result = true;
                }
                else if (UserRole.RoleID == 12)
                {
                    if (number == 0)
                    {
                        result = true;
                    }
                    else
                    {
                        if (DRHisOwned(number, userId)) result = true;
                    }
                }
            }

            return result;
        }

        public static void UploadDrAttachment(List<DeliveryRequisitionAttachment> filesAttachmentRefs, long drId)
        {
            //using (var db = new RepositoryFactory(new DTSContext()))
            //{
            //    var noOfRowDeleted = db.DbContext.Database
            //        .ExecuteSqlCommand(
            //            $"Delete from DR_Attachment where DR_Id = {drId} and (DocumentType = 'Requestor' or DocumentType = 'Migration')");
            //}

            using (var db = new RepositoryFactory(new DTSContext())) {
                var noOfRowDeleted = db.DbContext.Database
                    .ExecuteSqlCommand(
                        $"Delete from DR_Attachment where DR_Id = {drId}");
            }

            using (var db = new DTSContext())
            {
                db.DeliveryRequisitionAttachments.AddRange(filesAttachmentRefs);
                db.SaveChanges();
            }
        }

        public static void UploadDrAttachmentApproval(List<DeliveryRequisitionAttachment> filesAttachmentRefs,
            long drId)
        {
            using (var db = new RepositoryFactory(new DTSContext()))
            {
                var noOfRowDeleted = db.DbContext.Database
                    .ExecuteSqlCommand(
                        $"Delete from DR_Attachment where DR_Id = {drId} and DocumentType = 'Approval'");
            }

            using (var db = new DTSContext())
            {
                db.DeliveryRequisitionAttachments.AddRange(filesAttachmentRefs);
                db.SaveChanges();
            }
        }

        public static void UploadDrCVAAttachment(DeliveryRequisitionAttachment cva) { 
            using (var db = new DTSContext()) {
                db.DeliveryRequisitionAttachments.Add(cva);
                db.SaveChanges();
            }
        }
    }
}