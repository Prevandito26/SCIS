using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using App.Data;
using App.Data.Caching;
using App.Data.DTO.EMP;

namespace App.Service.DTS
{
    /// <summary>
    ///     User Access data.
    /// </summary>
    public class MasterUsers
    {
        public const string cacheName = "App.DTS.MasterUsers";

        public static readonly ICacheManager _cacheManager = new MemoryCacheManager();

        /// <summary>
        ///     Get List from Shipment inbound data
        /// </summary>
        /// <returns></returns>
        public static List<Data.Domain.MasterUsers> GetListFilter(string keySearch)
        {
            var key = string.Format(cacheName);

            using (var db = new RepositoryFactory(new DTSContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                var parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@key", keySearch == null ? "" : keySearch));

                var parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<Data.Domain.MasterUsers>
                    (@"exec [dbo].[SP_GetUserAccess] @key", parameters).ToList();

                return data;
            }
        }

        public static List<Data.Domain.MasterUsers> GetEmployeeListFilter(string keySearch)
        {
            var key = string.Format(cacheName);

            using (var db = new RepositoryFactory(new DTSContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                var where = keySearch == null ? "" : "WHERE Employee_Name LIKE '%" + keySearch + "%'";

                var data = db.DbContext.Database.SqlQuery<Data.Domain.MasterUsers>
                ("Select Employee_xupj as UserID,Employee_Name +' - ' + Position_Name as FullName, Phone_No as Phone from dbo.[vEmployeeMaster] " +
                 where).ToList();

                return data;
            }
        }

        public static List<DivisionNameDTO> GetFilterDivisionName(string keySearch)
        {
            //using (var db = new RepositoryFactory(new EmployeeMasterContext()))
            using (var db = new RepositoryFactory(new DTSContext())) 
            {
                db.DbContext.Database.CommandTimeout = 600;

                var where = keySearch == null ? "" : "WHERE Location_Name LIKE '%" + keySearch + "%'";

                var areaCoverages = db.DbContext.Database.SqlQuery<DivisionNameDTO>
                    ("Select DISTINCT(Location_Name) as LocationName, Division_Name as DivisionName from dbo.[EmployeeMaster] " +
                     where)
                    .ToList();

                var divisionNames = new List<DivisionNameDTO>();

                foreach (var area in areaCoverages)
                {
                    if (area.LocationName.ToLower().Contains("area") ||
                        area.LocationName.ToLower().Contains("scc") ||
                        area.LocationName.ToLower().Contains("sos") ||
                        area.LocationName.ToLower().Contains("head office"))
                        continue;

                    divisionNames.Add(new DivisionNameDTO
                    {
                        DivisionName = area.DivisionName,
                        LocationName = area.LocationName
                    });
                }

                return divisionNames;
            }
        }

        public static List<EmployeeMasterDTO> GetBranchManagerByLocation(string keySearch, string location,
            string division)
        {
            var key = keySearch == null ? "" : keySearch;

            //using (var db = new RepositoryFactory(new EmployeeMasterContext()))
            using (var dbx = new RepositoryFactory(new DTSContext()))
            {
                //db.DbContext.Database.CommandTimeout = 600;
                dbx.DbContext.Database.CommandTimeout = 600;

                //var branchManagers = db.DbContext.Database.SqlQuery<EmployeeMasterDTO>
                //    ("SELECT Employee_Id, Employee_Name, Business_Area_Desc, Division_Name, Location_Name, Position_name, Department_Name, Email FROM dbo.[EmployeeMaster] " +
                //     $"where (Location_Name = '{location}' or Division_Name = '{division}') " +
                //     $"and Employee_Name like '%{key}%' " +
                //     "and  Position_Name in ('Branch Manager', 'Branch Head', 'Site Manager', 'Site Leader') " +
                //     "order by Location_Name asc")
                //    .ToList();

                var parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@Key", key));
                parameterList.Add(new SqlParameter("@Location", location));
                parameterList.Add(new SqlParameter("@Division", division));

                var parameters = parameterList.ToArray();

                var branchManagers = dbx.DbContext.Database.SqlQuery<EmployeeMasterDTO>
                    (@"exec [dbo].[sp_GetBranchManagerByLocation] @Key, @Location, @Division", parameters).ToList();

                return branchManagers;
            }
        }

        public static List<EmployeeMasterDTO> GetPpsr(string keySearch, string soNumber, string type, string location)
        {
            var key = keySearch == null ? "" : keySearch;

            using (var db = new RepositoryFactory(new DTSContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;

                var parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@Type", type));
                parameterList.Add(new SqlParameter("@SoNumber", soNumber));

                var parameters = parameterList.ToArray();

                var ppsrFromSo = db.DbContext.Database.SqlQuery<EmployeeMasterDTO>
                    (@"exec [dbo].[SP_Get_Ppsr] @Type, @SoNumber", parameters).ToList();

                var ppsr = new List<EmployeeMasterDTO>();

                if (ppsrFromSo.Count > 0) ppsr.Add(ppsrFromSo.First());

                //var ppsrFromEmployee = db.DbContext.Database.SqlQuery<EmployeeMasterDTO>
                //    ("select Division_name, Location_name, Employee_name, Position_name, Email " +
                //     "from [DTS].[dbo].[EmployeeMaster] " +
                //     $"where Location_Name = '{location}' " +
                //     $"and Employee_Name like '%{key}%' " +
                //     "and Position_Name = 'Sales Representative Machine' " +
                //     "order by Employee_Name")
                //    .ToList();

                var parameterList1 = new List<SqlParameter>();
                parameterList1.Add(new SqlParameter("@Key", key));
                parameterList1.Add(new SqlParameter("@Location", location));

                var parameters1 = parameterList1.ToArray();

                var ppsrFromEmployee = db.DbContext.Database.SqlQuery<EmployeeMasterDTO>
                    (@"exec [dbo].[sp_GetPPSRFromEmployee] @Key, @Location", parameters1).ToList();

                foreach (var emp in ppsrFromEmployee.Select((v, i) => new { v, i }))
                    if (ppsrFromSo.Count > 0)
                    {
                        if (emp.v.Employee_Name != ppsrFromSo.First().Employee_Name)
                            ppsr.Add(emp.v);
                    }
                    else
                    {
                        ppsr.Add(emp.v);
                    }

                return ppsr.Where(x => x.Email != null).ToList();
            }
        }

        public static List<EmployeeMasterDTO> GetPssr(string keySearch, string location, string division)
        {
            var key = keySearch == null ? "" : keySearch;

            //using (var db = new RepositoryFactory(new EmployeeMasterContext()))
            using (var dbx = new RepositoryFactory(new DTSContext()))
            {
                //db.DbContext.Database.CommandTimeout = 600;
                dbx.DbContext.Database.CommandTimeout = 600;

                //var pssrs = db.DbContext.Database.SqlQuery<EmployeeMasterDTO>
                //    ("SELECT  Employee_Name, Employee_Id, Business_Area_Desc, Division_Name, Location_Name, Position_name, Department_Name, Email FROM dbo.[EmployeeMaster] " +
                //     "where Department_Id = 'FZ' " +
                //     "and (Department_Name like '%PS Sales Reps%' or Department_Name like '%sales executive%' or Department_Name like '%Inside Sales Reps%' or Position_Name = 'Supervisor PS Sales') " +
                //     $"and Division_Name = '{division}' " +
                //     $"and ( Employee_Name like '%{key}%' or Location_Name like '%{key}%' ) " +
                //     "order by Location_Name asc")
                //    .ToList();

                var parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@Key", key));
                parameterList.Add(new SqlParameter("@Division", division));

                var parameters = parameterList.ToArray();

                var pssrs = dbx.DbContext.Database.SqlQuery<EmployeeMasterDTO>
                    (@"exec [dbo].[sp_GetPssr] @Key, @Division", parameters).ToList();

                return pssrs;
            }
        }

        public static List<EmployeeMasterDTO> GetScc(string keySearch, string location, string division)
        {
            var key = keySearch == null ? "" : keySearch;

            //using (var db = new RepositoryFactory(new EmployeeMasterContext()))
            using (var dbx = new RepositoryFactory(new DTSContext()))
            {
                //db.DbContext.Database.CommandTimeout = 600;
                dbx.DbContext.Database.CommandTimeout = 600;

                //var sccs = db.DbContext.Database.SqlQuery<EmployeeMasterDTO>
                //    ("SELECT  Employee_Name, Employee_Id, Email, Business_Area_Desc, Division_Name, Location_Name, Position_name, Department_Name, Email FROM dbo.[EmployeeMaster] " +
                //     "where Business_Area_Desc like '%SCC%' " +
                //     $"and Employee_Name like '%{key}%' " +
                //     "and Position_Name like '%head%' " +
                //     $"and ( location_name  like '%{location}%'  or Division_Name = '{division}') " +
                //     "order by Employee_Name asc")
                //    .ToList();

                var parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@Key", key));
                parameterList.Add(new SqlParameter("@Location", location));
                parameterList.Add(new SqlParameter("@Division", division));

                var parameters = parameterList.ToArray();

                var sccs = dbx.DbContext.Database.SqlQuery<EmployeeMasterDTO>
                    (@"exec [dbo].[sp_GetScc] @Key, @Location, @Division", parameters).ToList();

                return sccs;
            }
        }

        public static List<EmployeeMasterDTO> GetService(string keySearch, string location, string division)
        {
            var key = keySearch == null ? "" : keySearch;

            //using (var db = new RepositoryFactory(new EmployeeMasterContext()))
            using (var dbx = new RepositoryFactory(new DTSContext()))
            {
                dbx.DbContext.Database.CommandTimeout = 600;
                //db.DbContext.Database.CommandTimeout = 600;

                //var services = db.DbContext.Database.SqlQuery<EmployeeMasterDTO>
                //    ("SELECT Division_Name, Location_Name, Position_name, Department_Name, Employee_Name, Business_Area_Desc, Email FROM dbo.[EmployeeMaster] " +
                //     "where Department_Id = 'HG' " +
                //     $"and ( Employee_Name like '%{key}%' or Location_Name like '%{key}%' ) " +
                //     "and Department_Name like '%Service%' " +
                //     $"and ( Division_Name = '{division}' or Location_Name = '{location}' ) " +
                //     "order by Location_Name asc")
                //    .ToList();

                var parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@Key", key));
                parameterList.Add(new SqlParameter("@Location", location));
                parameterList.Add(new SqlParameter("@Division", division));

                var parameters = parameterList.ToArray();

                var services = dbx.DbContext.Database.SqlQuery<EmployeeMasterDTO>
                    (@"exec [dbo].[sp_GetService] @Key, @Location, @Division", parameters).ToList();


                return services;
            }
        }
    }
}