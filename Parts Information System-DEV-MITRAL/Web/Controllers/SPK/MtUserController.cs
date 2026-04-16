using App.Web.App_Start;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Mvc;

namespace App.Web.Controllers.SPK
{
    [RoutePrefix("SPK")]
    public class MtUserController : App.Framework.Mvc.BaseController
    {
        private string SpkConn { get { return ConfigurationManager.ConnectionStrings["spkConnection"].ConnectionString; } }
        private string EmpConn { get { return ConfigurationManager.ConnectionStrings["employeeConnection"].ConnectionString; } }
        private string PisConn { get { return ConfigurationManager.ConnectionStrings["pisConnection"].ConnectionString; } }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead, UrlMenu = "SPK/MtUserManagement")]
        [Route("MtUserManagement")]
        public ActionResult MtUserManagement()
        {
            ViewBag.AllowRead = AuthorizeAcces.AllowRead;
            ViewBag.AllowCreate = AuthorizeAcces.AllowCreated;
            ViewBag.AllowUpdate = AuthorizeAcces.AllowUpdated;
            ViewBag.AllowDelete = AuthorizeAcces.AllowDeleted;
            PaginatorBoot.Remove("SessionMtUser");
            return View("~/Views/SPK/MtUserManagement.cshtml");
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead, UrlMenu = "SPK/MtUserManagement")]
        [Route("MtUserManagementPage")]
        public ActionResult MtUserManagementPage()
        {
            PaginatorBoot.Remove("SessionMtUser");
            return MtUserManagementPageXt();
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead, UrlMenu = "SPK/MtUserManagement")]
        [Route("MtUserManagementPageXt")]
        public ActionResult MtUserManagementPageXt()
        {
            var request = System.Web.HttpContext.Current.Request;
            int limit;
            if (!int.TryParse(request["limit"], out limit)) limit = 5;
            int offset;
            if (!int.TryParse(request["offset"], out offset)) offset = 0;
            string search = request["search"] ?? "";
            string sort = request["sort"];
            string order = ((request["order"] ?? "asc").ToLower() == "desc") ? "DESC" : "ASC";

            var allowedSort = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "Employee_Name","Position_Name","Department_Name","Division_Name","Location_Name","Email","Employee_Role","SPK_Type_of_Product","SPK_Division"
            };
            if (string.IsNullOrWhiteSpace(sort) || !allowedSort.Contains(sort)) sort = "Employee_Name";

            var rows = new List<object>();
            long total;

            using (var cn = new SqlConnection(SpkConn))
            {
                cn.Open();

                using (var cmd = new SqlCommand(@"
SELECT COUNT(1)
FROM [dbo].[mt_user] WITH (NOLOCK)
WHERE (@search='' OR Employee_Name LIKE @q OR Position_Name LIKE @q OR Department_Name LIKE @q OR Division_Name LIKE @q OR Location_Name LIKE @q OR Email LIKE @q OR Employee_Role LIKE @q OR SPK_Type_of_Product LIKE @q OR SPK_Division LIKE @q)
", cn))
                {
                    cmd.Parameters.AddWithValue("@search", search);
                    cmd.Parameters.AddWithValue("@q", "%" + search + "%");
                    total = Convert.ToInt64(cmd.ExecuteScalar());
                }

                string sql = @"
SELECT Employee_Id,Employee_Name,Position_Name,Department_Name,Division_Name,Location_Name,Email,Employee_Role,SPK_Type_of_Product,SPK_Division
FROM [dbo].[mt_user] WITH (NOLOCK)
WHERE (@search='' OR Employee_Name LIKE @q OR Position_Name LIKE @q OR Department_Name LIKE @q OR Division_Name LIKE @q OR Location_Name LIKE @q OR Email LIKE @q OR Employee_Role LIKE @q OR SPK_Type_of_Product LIKE @q OR SPK_Division LIKE @q)
ORDER BY " + sort + " " + order + @"
OFFSET @offset ROWS FETCH NEXT @limit ROWS ONLY
";

                using (var cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@search", search);
                    cmd.Parameters.AddWithValue("@q", "%" + search + "%");
                    cmd.Parameters.Add("@offset", SqlDbType.Int).Value = offset;
                    cmd.Parameters.Add("@limit", SqlDbType.Int).Value = limit;

                    using (var rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            rows.Add(new
                            {
                                Employee_Id = rd["Employee_Id"],
                                Employee_Name = rd["Employee_Name"] as string,
                                Position_Name = rd["Position_Name"] as string,
                                Department_Name = rd["Department_Name"] as string,
                                Division_Name = rd["Division_Name"] as string,
                                Location_Name = rd["Location_Name"] as string,
                                Email = rd["Email"] as string,
                                Employee_Role = rd["Employee_Role"] as string,
                                SPK_Type_of_Product = rd["SPK_Type_of_Product"] as string,
                                SPK_Division = rd["SPK_Division"] as string
                            });
                        }
                    }
                }
            }

            return Json(new { total = total, rows = rows }, JsonRequestBehavior.AllowGet);
        }

        private Dictionary<string, object> GetUserById(int id)
        {
            using (var cn = new SqlConnection(SpkConn))
            using (var cmd = new SqlCommand(@"
SELECT TOP 1 Employee_Id,Employee_xupj,Employee_Name,Position_Name,Department_Name,Division_Name,Location_Name,Email,Employee_Role,SPK_Type_of_Product,SPK_Division,scis_id
FROM [dbo].[mt_user] WITH (NOLOCK) WHERE Employee_Id=@id
", cn))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                cn.Open();
                using (var rd = cmd.ExecuteReader())
                {
                    if (!rd.Read()) return null;
                    return new Dictionary<string, object>
                    {
                        { "Employee_Id", rd["Employee_Id"] },
                        { "Employee_xupj", rd["Employee_xupj"] as string },
                        { "Employee_Name", rd["Employee_Name"] as string },
                        { "Position_Name", rd["Position_Name"] as string },
                        { "Department_Name", rd["Department_Name"] as string },
                        { "Division_Name", rd["Division_Name"] as string },
                        { "Location_Name", rd["Location_Name"] as string },
                        { "Email", rd["Email"] as string },
                        { "Employee_Role", rd["Employee_Role"] as string },
                        { "SPK_Type_of_Product", rd["SPK_Type_of_Product"] as string },
                        { "SPK_Division", rd["SPK_Division"] as string },
                        { "scis_id", rd["scis_id"] as string }
                    };
                }
            }
        }

        private Dictionary<string, object> GetEmployeeMasterByEmail(string email)
        {
            using (var cn = new SqlConnection(EmpConn))
            using (var cmd = new SqlCommand(@"
SELECT TOP 1 Employee_Id,Employee_xupj,Employee_Name,Position_Name,Department_Name,Division_Name,Location_Name,Email
FROM EmployeeMaster WITH (NOLOCK) WHERE Email=@Email
", cn))
            {
                cmd.Parameters.AddWithValue("@Email", email ?? "");
                cn.Open();
                using (var rd = cmd.ExecuteReader())
                {
                    if (!rd.Read()) return null;
                    return new Dictionary<string, object>
                    {
                        { "Employee_Id", rd["Employee_Id"] },
                        { "Employee_xupj", rd["Employee_xupj"] as string },
                        { "Employee_Name", rd["Employee_Name"] as string },
                        { "Position_Name", rd["Position_Name"] as string },
                        { "Department_Name", rd["Department_Name"] as string },
                        { "Division_Name", rd["Division_Name"] as string },
                        { "Location_Name", rd["Location_Name"] as string },
                        { "Email", rd["Email"] as string }
                    };
                }
            }
        }

        private string GetScisIdByEmail(string email)
        {
            using (var cn = new SqlConnection(PisConn))
            using (var cmd = new SqlCommand(@"
SELECT TOP 1 UserID FROM UserAccess WITH (NOLOCK) WHERE Email=@Email
", cn))
            {
                cmd.Parameters.AddWithValue("@Email", email ?? "");
                cn.Open();
                var o = cmd.ExecuteScalar();
                return o == null || o == DBNull.Value ? null : o.ToString();
            }
        }

        [HttpGet]
        [Route("MtUserEmailSearch")]
        public ActionResult MtUserEmailSearch(string q, int top = 20)
        {
            var list = new List<object>();
            using (var cn = new SqlConnection(EmpConn))
            using (var cmd = new SqlCommand(@"
SELECT TOP (@top) Email,Employee_Name
FROM EmployeeMaster WITH (NOLOCK)
WHERE (@q='' OR Email LIKE @p OR Employee_Name LIKE @p)
ORDER BY Email
", cn))
            {
                cmd.Parameters.AddWithValue("@top", top);
                cmd.Parameters.AddWithValue("@q", q ?? "");
                cmd.Parameters.AddWithValue("@p", "%" + (q ?? "") + "%");
                cn.Open();
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        list.Add(new
                        {
                            Email = rd["Email"] as string,
                            Employee_Name = rd["Employee_Name"] as string
                        });
                    }
                }
            }
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        [Route("MtUserEmployeeByEmail")]
        public ActionResult MtUserEmployeeByEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return Json(new { ok = false }, JsonRequestBehavior.AllowGet);
            var emp = GetEmployeeMasterByEmail(email);
            if (emp == null) return Json(new { ok = false }, JsonRequestBehavior.AllowGet);
            var scis = GetScisIdByEmail(email);
            emp["scis_id"] = scis;
            return Json(new { ok = true, data = emp }, JsonRequestBehavior.AllowGet);
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead, UrlMenu = "SPK/MtUserManagement")]
        [HttpGet]
        [Route("MtUserManagementCreate")]
        public ActionResult MtUserManagementCreate()
        {
            ViewBag.crudMode = "I";
            ViewBag.RoleList = new List<SelectListItem>
            {
                new SelectListItem{ Value="PPSC Allor", Text="PPSC Allor"},
                new SelectListItem{ Value="SCCP Sourcing Non Trading", Text="SCCP Sourcing Non Trading"},
                new SelectListItem{ Value="SCCP Sourcing Trading", Text="SCCP Sourcing Trading"},
                new SelectListItem{ Value="Sourcing Lead Non Trading", Text="Sourcing Lead Non Trading"},
                new SelectListItem{ Value="Sourcing Lead Trading", Text="Sourcing Lead Trading"},
                new SelectListItem{ Value="Super Admin", Text="Super Admin"}
            };
            return PartialView("~/Views/SPK/MtUserManagement.iud.cshtml");
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsCreated, UrlMenu = "SPK/MtUserManagement")]
        [HttpPost, ValidateInput(false)]
        [ValidateAntiForgeryToken]
        [Route("MtUserManagementCreate")]
        public ActionResult MtUserManagementCreate(FormCollection f)
        {
            var email = f["Email"] ?? "";
            var role = f["Employee_Role"] ?? "";
            var spkTypeOfProduct = f["SPK_Type_of_Product"];
            var spkDivision = f["SPK_Division"];
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(role)) return Json(new { Status = 1, Msg = "Email dan Role wajib" });
            var exists = 0;
            using (var cn = new SqlConnection(SpkConn))
            using (var chk = new SqlCommand("SELECT COUNT(1) FROM [dbo].[mt_user] WITH (NOLOCK) WHERE Email=@Email", cn))
            {
                chk.Parameters.AddWithValue("@Email", email);
                cn.Open();
                exists = Convert.ToInt32(chk.ExecuteScalar());
            }
            if (exists > 0) return Json(new { Status = 1, Msg = "Email sudah terdaftar" });

            var emp = GetEmployeeMasterByEmail(email);
            if (emp == null) return Json(new { Status = 1, Msg = "Email tidak ditemukan di EmployeeMaster" });
            var scis = GetScisIdByEmail(email);

            using (var cn = new SqlConnection(SpkConn))
            using (var cmd = new SqlCommand(@"
INSERT INTO [dbo].[mt_user]
(Employee_Id,Employee_xupj,Employee_Name,Position_Name,Department_Name,Division_Name,Location_Name,Email,Employee_Role,SPK_Type_of_Product,SPK_Division,scis_id,Created_By,Created_Date,Updated_By,Updated_Date)
VALUES
(@Employee_Id,@Employee_xupj,@Employee_Name,@Position_Name,@Department_Name,@Division_Name,@Location_Name,@Email,@Employee_Role,@SPK_Type_of_Product,@SPK_Division,@scis_id,@Created_By,GETDATE(),@Updated_By,GETDATE())
", cn))
            {
                cmd.Parameters.AddWithValue("@Employee_Id", emp["Employee_Id"] ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Employee_xupj", emp["Employee_xupj"] ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Employee_Name", emp["Employee_Name"] ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Position_Name", emp["Position_Name"] ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Department_Name", emp["Department_Name"] ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Division_Name", emp["Division_Name"] ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Location_Name", emp["Location_Name"] ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Email", emp["Email"] ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Employee_Role", role);
                cmd.Parameters.AddWithValue("@SPK_Type_of_Product", string.IsNullOrWhiteSpace(spkTypeOfProduct) ? (object)DBNull.Value : spkTypeOfProduct);
                cmd.Parameters.AddWithValue("@SPK_Division", string.IsNullOrWhiteSpace(spkDivision) ? (object)DBNull.Value : spkDivision);
                cmd.Parameters.AddWithValue("@scis_id", (object)scis ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Created_By", User.Identity.Name ?? "");
                cmd.Parameters.AddWithValue("@Updated_By", User.Identity.Name ?? "");
                cn.Open();
                cmd.ExecuteNonQuery();
            }
            return Json(new { Status = 0, Msg = "Created" });
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead, UrlMenu = "SPK/MtUserManagement")]
        [HttpGet]
        [Route("MtUserManagementEdit/{id:int}")]
        public ActionResult MtUserManagementEdit(int id)
        {
            ViewBag.crudMode = "U";
            ViewBag.Item = GetUserById(id);
            if (ViewBag.Item == null) return HttpNotFound();
            ViewBag.RoleList = new List<SelectListItem>
            {
                new SelectListItem{ Value="Requester", Text="Requester"},
                new SelectListItem{ Value="Super Admin", Text="Super Admin"},
                new SelectListItem{ Value="PPSC Allor", Text="PPSC Allor"},
                new SelectListItem{ Value="SCCP Sourcing Trading", Text="SCCP Sourcing Trading"},
                new SelectListItem{ Value="SCCP Sourcing Non Trading", Text="SCCP Sourcing Non Trading"},
                new SelectListItem{ Value="Sourcing Lead Trading", Text="Sourcing Lead Trading"},
                new SelectListItem{ Value="Sourcing Lead Non Trading", Text="Sourcing Lead Non Trading"}

            };
            return PartialView("~/Views/SPK/MtUserManagement.iud.cshtml");
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsUpdated, UrlMenu = "SPK/MtUserManagement")]
        [HttpPost, ValidateInput(false)]
        [ValidateAntiForgeryToken]
        [Route("MtUserManagementEdit")]
        public ActionResult MtUserManagementEdit(FormCollection f)
        {
            var employeeId = f["Employee_Id"];
            var email = f["Email"] ?? "";
            var role = f["Employee_Role"] ?? "";
            var spkTypeOfProduct = f["SPK_Type_of_Product"];
            var spkDivision = f["SPK_Division"];

            if (string.IsNullOrWhiteSpace(employeeId)) return Json(new { Status = 1, Msg = "Employee Id wajib" });
            if (string.IsNullOrWhiteSpace(email)) return Json(new { Status = 1, Msg = "Email wajib" });
            if (string.IsNullOrWhiteSpace(role)) return Json(new { Status = 1, Msg = "Role wajib" });

            using (var cn = new SqlConnection(SpkConn))
            using (var cmd = new SqlCommand(@"
UPDATE [dbo].[mt_user]
SET Employee_Role = @Employee_Role,
    SPK_Type_of_Product = @SPK_Type_of_Product,
    SPK_Division = @SPK_Division,
    Updated_By = @Updated_By,
    Updated_Date = GETDATE()
WHERE Employee_Id = @Employee_Id
", cn))
            {
                cmd.Parameters.Add("@Employee_Role", SqlDbType.NVarChar, 200).Value = role;
                cmd.Parameters.Add("@SPK_Type_of_Product", SqlDbType.NVarChar, 200).Value = string.IsNullOrWhiteSpace(spkTypeOfProduct) ? (object)DBNull.Value : spkTypeOfProduct;
                cmd.Parameters.Add("@SPK_Division", SqlDbType.NVarChar, 200).Value = string.IsNullOrWhiteSpace(spkDivision) ? (object)DBNull.Value : spkDivision;
                cmd.Parameters.Add("@Updated_By", SqlDbType.NVarChar, 200).Value = User.Identity.Name ?? "";
                cmd.Parameters.Add("@Employee_Id", SqlDbType.NVarChar, 50).Value = employeeId;
                cn.Open();
                cmd.ExecuteNonQuery();
            }

            return Json(new { Status = 0, Msg = "Updated" });
        }




        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead, UrlMenu = "SPK/MtUserManagement")]
        [HttpGet]
        [Route("MtUserManagementDelete/{id:int}")]
        public ActionResult MtUserManagementDelete(int id)
        {
            ViewBag.crudMode = "D";
            ViewBag.Item = GetUserById(id);
            if (ViewBag.Item == null) return HttpNotFound();
            return PartialView("~/Views/SPK/MtUserManagement.iud.cshtml");
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsDeleted, UrlMenu = "SPK/MtUserManagement")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("MtUserManagementDelete")]
        public ActionResult MtUserManagementDelete(FormCollection f)
        {
            int id;
            if (!int.TryParse(f["Employee_Id"], out id)) return Json(new { Status = 1, Msg = "Invalid Id" });
            using (var cn = new SqlConnection(SpkConn))
            using (var cmd = new SqlCommand("DELETE FROM [dbo].[mt_user] WHERE Employee_Id=@id", cn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
            return Json(new { Status = 0, Msg = "Deleted" });
        }

        [AuthorizeAcces(ActionType = AuthorizeAcces.IsDeleted, UrlMenu = "SPK/MtUserManagement")]
        [HttpPost]
        [Route("MtUserManagementDeleteById")]
        public ActionResult MtUserManagementDeleteById(int id)
        {
            using (var cn = new SqlConnection(SpkConn))
            using (var cmd = new SqlCommand("DELETE FROM [dbo].[mt_user] WHERE Employee_Id=@id", cn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
            return Json(new { Status = 0, Msg = "Deleted" });
        }
    }
}
