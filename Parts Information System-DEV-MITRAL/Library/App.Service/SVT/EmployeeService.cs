using App.Data.Caching;
using App.Data.Domain.EMCS;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Service.SVT
{
    public class EmployeeService
    {
        private const string cacheName = "App.SVT.EmployeeService";
        private readonly static ICacheManager _cacheManager = new MemoryCacheManager();

        public static List<Data.DTO.SVT.EmployeeDTO> GetList()
        {
            using (var db = new Data.SVTMstEmpContext())
            {
                var qryEmployee = @"SELECT NEWID() AS Id, Employee_Id, Employee_Name, Employee_xupj, Email FROM [dbo].[EmployeeMaster] ORDER BY Id OFFSET 0 ROWS FETCH FIRST 10 ROWS ONLY";
                return db.Database.SqlQuery<Data.DTO.SVT.EmployeeDTO>(qryEmployee).ToList();
            }
        }

        public static List<Data.DTO.SVT.EmployeeDTO> GetOneByEmployeeXupj(string EmployeeXupj)
        {
            using (var db = new Data.SVTMstEmpContext())
            {
                var qryEmployee = @"SELECT NEWID() AS Id, Employee_Id, Employee_Name, Employee_xupj,Email FROM [dbo].[EmployeeMaster] WHERE Employee_xupj LIKE @EmployeeXupj ";
                return db.Database.SqlQuery<Data.DTO.SVT.EmployeeDTO>(qryEmployee, new SqlParameter("EmployeeXupj", "%" + EmployeeXupj + "%")).ToList();
            }
        }

        public static List<Data.DTO.SVT.EmployeeDTO> GetOneByName(string Name)
        {
            using (var db = new Data.SVTMstEmpContext())
            {
                var qryEmployee = @"SELECT NEWID() AS Id, Employee_Id, Employee_Name, Employee_xupj,Email FROM [dbo].[EmployeeMaster] WHERE Employee_Name LIKE @Name ";
                return db.Database.SqlQuery<Data.DTO.SVT.EmployeeDTO>(qryEmployee, new SqlParameter("Name", "%" + Name + "%")).ToList();
            }
        }
    }
}