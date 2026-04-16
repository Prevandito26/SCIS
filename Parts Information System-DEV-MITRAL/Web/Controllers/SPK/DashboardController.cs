using App.Data;
using App.Data.Domain.SPK;
using App.Web.App_Start;
using App.Web.Helper;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Configuration;
using System.Web.Mvc;

namespace App.Web.Controllers.SPK
{
    [RoutePrefix("SPK")]
    public class DashboardController : App.Framework.Mvc.BaseController
    {
        [AuthorizeAcces(ActionType = AuthorizeAcces.IsRead, UrlMenu = "SPK/Dashboard")]
        [HttpGet, Route("Dashboard")]
        public ActionResult Dashboard()
        {
            ViewBag.AllowRead = AuthorizeAcces.AllowRead;
            ViewBag.AllowCreate = AuthorizeAcces.AllowCreated;
            ViewBag.AllowUpdate = AuthorizeAcces.AllowUpdated;
            ViewBag.AllowDelete = AuthorizeAcces.AllowDeleted;
            string roleRaw;
            GetCurrentUserRole(out roleRaw);
            ViewBag.UserRole = roleRaw ?? "";
            return View("~/Views/SPK/Dashboard.cshtml");
        }

        private void GetCurrentIdentity(out string username, out string email)
        {
            var u = "";
            if (User != null && User.Identity != null && User.Identity.Name != null)
                u = User.Identity.Name;

            var e = "";
            if (Session != null && Session["Email"] != null)
                e = Session["Email"] as string;

            if (string.IsNullOrWhiteSpace(e)) e = u;

            username = (u ?? "").Trim();
            email = (e ?? "").Trim();
        }

        private bool TryGetMtUserRole(out string role)
        {
            role = null;

            var username = (User?.Identity?.Name ?? "").Trim();
            if (string.IsNullOrWhiteSpace(username)) return false;

            var cs = WebConfigurationManager.ConnectionStrings["spkConnection"]?.ConnectionString;
            if (string.IsNullOrWhiteSpace(cs)) return false;

            try
            {
                using (var cn = new SqlConnection(cs))
                using (var cmd = new SqlCommand(@"
SELECT TOP (1) Employee_Role
FROM [dbo].[mt_user]
WHERE scis_id = @scisId
ORDER BY Updated_Date DESC, Created_Date DESC;", cn))
                {
                    cmd.Parameters.Add("@scisId", SqlDbType.NVarChar, 200).Value = username;
                    cn.Open();
                    var roleObj = cmd.ExecuteScalar();
                    role = roleObj == null ? null : Convert.ToString(roleObj).Trim();
                    return !string.IsNullOrEmpty(role);
                }
            }
            catch
            {
                role = null;
                return false;
            }
        }

        private string GetCurrentUserSpkTypeOfProduct()
        {
            var username = (User?.Identity?.Name ?? "").Trim();
            var cs = WebConfigurationManager.ConnectionStrings["spkConnection"]?.ConnectionString;
            if (string.IsNullOrWhiteSpace(cs) || string.IsNullOrWhiteSpace(username)) return null;
            try
            {
                using (var cn = new SqlConnection(cs))
                using (var cmd = new SqlCommand(@"
SELECT TOP (1) NULLIF(LTRIM(RTRIM(SPK_Type_of_Product)), '')
FROM [dbo].[mt_user]
WHERE scis_id = @scisId
ORDER BY Updated_Date DESC, Created_Date DESC;", cn))
                {
                    cmd.Parameters.Add("@scisId", SqlDbType.NVarChar, 200).Value = username;
                    cn.Open();
                    var o = cmd.ExecuteScalar();
                    var t = (o == null || o == DBNull.Value) ? null : Convert.ToString(o);
                    if (string.IsNullOrWhiteSpace(t)) return null;
                    return t.Trim();
                }
            }
            catch
            {
                return null;
            }
        }

        private bool CurrentUserIsSuperAdmin()
        {
            string role;
            return TryGetMtUserRole(out role)
                && role != null
                && role.Equals("Super Admin", StringComparison.OrdinalIgnoreCase);
        }

        private bool CurrentUserExistsInMtUser()
        {
            string _role;
            return TryGetMtUserRole(out _role);
        }

        private bool IsRestrictedUser()
        {
            return !(CurrentUserIsSuperAdmin() || CurrentUserExistsInMtUser());
        }

        private IQueryable<TrRequest> ApplyCreatedByFilterIfRestricted(IQueryable<TrRequest> q)
        {
            if (!IsRestrictedUser()) return q;

            string username, email;
            GetCurrentIdentity(out username, out email);

            var u = (username ?? "").Trim();
            var e = (email ?? "").Trim();

            return q.Where(r => r.Created_By == e || r.Created_By == u);
        }

        private enum UserRole
        {
            SuperAdmin,
            PPSCAllor,
            SCCPSourcingTrading,
            SCCPSourcingNonTrading,
            SourcingLeadTrading,
            SourcingLeadNonTrading,
            Requester,
            Unknown
        }


        private UserRole GetCurrentUserRole(out string roleRaw)
        {
            roleRaw = null;
            string r;
            if (!TryGetMtUserRole(out r) || string.IsNullOrWhiteSpace(r))
                return UserRole.Unknown;

            roleRaw = r.Trim();

            if (roleRaw.Equals("Super Admin", StringComparison.OrdinalIgnoreCase)) return UserRole.SuperAdmin;
            if (roleRaw.Equals("PPSC Allor", StringComparison.OrdinalIgnoreCase)) return UserRole.PPSCAllor;
            if (roleRaw.Equals("SCCP Sourcing Trading", StringComparison.OrdinalIgnoreCase)) return UserRole.SCCPSourcingTrading;
            if (roleRaw.Equals("SCCP Sourcing Non Trading", StringComparison.OrdinalIgnoreCase)) return UserRole.SCCPSourcingNonTrading;
            if (roleRaw.Equals("Sourcing Lead Trading", StringComparison.OrdinalIgnoreCase)) return UserRole.SourcingLeadTrading;
            if (roleRaw.Equals("Sourcing Lead Non Trading", StringComparison.OrdinalIgnoreCase)) return UserRole.SourcingLeadNonTrading;
            if (roleRaw.Equals("Requester", StringComparison.OrdinalIgnoreCase)) return UserRole.Requester;

            return UserRole.Unknown;
        }


        private IQueryable<TrRequest> FilterByCreatedByOnly(IQueryable<TrRequest> q)
        {
            string username, email;
            GetCurrentIdentity(out username, out email);
            var u = (username ?? "").Trim();
            var e = (email ?? "").Trim();
            return q.Where(r => r.Created_By == e || r.Created_By == u);
        }

        private static string MapDisplayListLabel(string status)
        {
            if (string.IsNullOrWhiteSpace(status)) return "-";
            var s = status.Trim();

            if (s.Equals("Submitted", StringComparison.OrdinalIgnoreCase) ||
                s.Equals("Submit", StringComparison.OrdinalIgnoreCase))
                return "Waiting Review PPSC Allor";

            if (s.Equals("Approval 1", StringComparison.OrdinalIgnoreCase))
                return "Waiting Review SCCP Sourcing Trading";

            if (s.Equals("Approval 2", StringComparison.OrdinalIgnoreCase))
                return "Waiting Approval Sourcing Lead Trading";

            if (s.Equals("Complete Without SPK", StringComparison.OrdinalIgnoreCase)) return "Completed";
            if (s.StartsWith("Completed", StringComparison.OrdinalIgnoreCase)) return "SPK Completed";

            if (s.Equals("Rejected", StringComparison.OrdinalIgnoreCase)) return "Rejected";
            if (s.Equals("Revised", StringComparison.OrdinalIgnoreCase)) return "Revised";
            if (s.Equals("Draft", StringComparison.OrdinalIgnoreCase)) return "Draft";
            if (s.Equals("Verified", StringComparison.OrdinalIgnoreCase)) return "Verified";

            return s;
        }


        private static string CssOf(string status)
        {
            if (string.IsNullOrWhiteSpace(status)) return "neutral";
            var s = status.Trim();

            if (s.Equals("Draft", StringComparison.OrdinalIgnoreCase)) return "draft";
            if (s.Equals("Revised", StringComparison.OrdinalIgnoreCase)) return "revise";
            if (s.Equals("Rejected", StringComparison.OrdinalIgnoreCase)) return "reject";

            if (s.Equals("Complete Without SPK", StringComparison.OrdinalIgnoreCase)) return "completed-wos";
            if (s.StartsWith("Completed", StringComparison.OrdinalIgnoreCase)) return "completed";

            if (s.StartsWith("Approval", StringComparison.OrdinalIgnoreCase)) return "progress";
            if (s.Equals("Verified", StringComparison.OrdinalIgnoreCase)) return "progress";

            if (s.Equals("Submitted", StringComparison.OrdinalIgnoreCase) || s.Equals("Submit", StringComparison.OrdinalIgnoreCase)) return "waiting";

            return "neutral";
        }


        [HttpGet, Route("DashboardMyTask")]
        public ActionResult DashboardMyTask(string order = "desc", int take = 40)
        {
            using (var db = new SpkDbContext())
            {
                var q = db.TrRequests.AsQueryable();

                string roleRaw;
                var role = GetCurrentUserRole(out roleRaw);

                switch (role)
                {
                    case UserRole.SuperAdmin:
                    case UserRole.PPSCAllor:
                        q = q.Where(r => r.Status == "Submitted" || r.Status == "Submit");
                        break;

                    case UserRole.SCCPSourcingTrading:
                        q = q.Where(r => r.Status == "Approval 1" && r.Trading == "Yes");
                        var spkTypeMyTask = GetCurrentUserSpkTypeOfProduct();
                        if (!string.IsNullOrWhiteSpace(spkTypeMyTask))
                            q = q.Where(r => r.Type_Product == spkTypeMyTask);
                        break;

                    case UserRole.SourcingLeadTrading:
                        q = q.Where(r => r.Status == "Approval 2" && r.Trading == "Yes");
                        break;

                    case UserRole.SCCPSourcingNonTrading:
                        q = q.Where(r => r.Status == "Approval 1" && r.Trading == "No");
                        break;

                    case UserRole.SourcingLeadNonTrading:
                        q = q.Where(r => r.Status == "Approval 2" && r.Trading == "No");
                        break;

                    case UserRole.Requester:
                        q = FilterByCreatedByOnly(q)
                            .Where(r =>
                                r.Status == "Draft" ||
                                r.Status == "Revised" ||
                                r.Status == "Revise");
                        break;

                    default:
                        q = FilterByCreatedByOnly(q)
                            .Where(r => r.Status == "Revised" || r.Status == "Draft");
                        break;
                }


                var q2 = q.Select(r => new
                {
                    r.SPK_Number,
                    r.Project_Name,
                    r.Type_Product,
                    r.Status,
                    SortDate = (r.Updated_Date ?? r.Created_Date ?? r.Start_Date)
                });

                q2 = (order == "asc")
                    ? q2.OrderBy(x => x.SortDate ?? DateTime.MinValue)
                    : q2.OrderByDescending(x => x.SortDate ?? DateTime.MinValue);

                var data = q2.Take(take)
                             .AsEnumerable()
                             .Select(x => new
                             {
                                 x.SPK_Number,
                                 x.Project_Name,
                                 x.Type_Product,
                                 Status = MapDisplayListLabel(x.Status),
                                 StatusRaw = x.Status,
                                 StatusCss = CssOf(x.Status)
                             })
                             .ToArray();

                return Json(data, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet, Route("DashboardMyHistory")]
        public ActionResult DashboardMyHistory(string order = "desc", int take = 60)
        {
            using (var db = new SpkDbContext())
            {
                var q = db.TrRequests.AsQueryable();

                string roleRaw;
                var role = GetCurrentUserRole(out roleRaw);

                switch (role)
                {
                    case UserRole.SuperAdmin:
                        q = q.Where(r =>
                            r.Status != "Submitted" &&
                            r.Status != "Submit" &&
                            r.Status != "Draft");
                        break;

                    case UserRole.PPSCAllor:
                        q = q.Where(r =>
                            r.Status == "Approval 1" ||
                            r.Status == "Approval 2" ||
                            r.Status == "Completed" ||
                            r.Status == "Complete Without SPK" ||
                            r.Status == "Rejected");
                        break;


                    case UserRole.SCCPSourcingTrading:
                        q = q.Where(r =>
                            (r.Status == "Approval 1" ||
                             r.Status == "Approval 2" ||
                             r.Status == "Completed" ||
                             r.Status == "Rejected") &&
                            r.Trading == "Yes");
                        var spkTypeHistory = GetCurrentUserSpkTypeOfProduct();
                        if (!string.IsNullOrWhiteSpace(spkTypeHistory))
                            q = q.Where(r => r.Type_Product == spkTypeHistory);
                        break;

                    case UserRole.SourcingLeadTrading:
                        q = q.Where(r =>
                            (r.Status == "Approval 2" ||
                             r.Status == "Completed" ||
                             r.Status == "Rejected") &&
                            r.Trading == "Yes");
                        break;

                    case UserRole.SCCPSourcingNonTrading:
                        q = q.Where(r =>
                            (r.Status == "Approval 1" ||
                             r.Status == "Approval 2" ||
                             r.Status == "Completed" ||
                             r.Status == "Rejected") &&
                            r.Trading == "No");
                        break;

                    case UserRole.SourcingLeadNonTrading:
                        q = q.Where(r =>
                            (r.Status == "Approval 2" ||
                             r.Status == "Completed" ||
                             r.Status == "Rejected") &&
                            r.Trading == "No");
                        break;

                    case UserRole.Requester:
                        q = FilterByCreatedByOnly(q)
                            .Where(r =>
                                r.Status != "Draft" &&
                                r.Status != "Revised" &&
                                r.Status != "Revise");
                        break;

                    default:
                        q = FilterByCreatedByOnly(q)
                            .Where(r => r.Status != "Revised" && r.Status != "Draft");
                        break;
                }


                var q2 = q.Select(r => new
                {
                    r.SPK_Number,
                    r.Project_Name,
                    r.Type_Product,
                    r.Status,
                    SortDate = (r.Updated_Date ?? r.Created_Date ?? r.Start_Date)
                });

                q2 = (order == "asc")
                    ? q2.OrderBy(x => x.SortDate ?? DateTime.MinValue)
                    : q2.OrderByDescending(x => x.SortDate ?? DateTime.MinValue);

                var data = q2.Take(take)
                             .AsEnumerable()
                             .Select(x => new
                             {
                                 x.SPK_Number,
                                 x.Project_Name,
                                 x.Type_Product,
                                 Status = MapDisplayListLabel(x.Status),
                                 StatusRaw = x.Status,
                                 StatusCss = CssOf(x.Status)
                             })
                             .ToArray();

                return Json(data, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet, Route("DashboardSummary")]
        public ActionResult DashboardSummary()
        {
            using (var db = new SpkDbContext())
            {
                var q = db.TrRequests.AsQueryable();

                string roleRaw;
                var role = GetCurrentUserRole(out roleRaw);

                switch (role)
                {
                    case UserRole.SuperAdmin:
                    case UserRole.PPSCAllor:
                        break;

                    case UserRole.SCCPSourcingTrading:
                        q = q.Where(r => r.Trading == "Yes");
                        var spkTypeSummary = GetCurrentUserSpkTypeOfProduct();
                        if (!string.IsNullOrWhiteSpace(spkTypeSummary))
                            q = q.Where(r => r.Type_Product == spkTypeSummary);
                        break;

                    case UserRole.SourcingLeadTrading:
                        q = q.Where(r => r.Trading == "Yes");
                        break;

                    case UserRole.SCCPSourcingNonTrading:
                    case UserRole.SourcingLeadNonTrading:
                        q = q.Where(r => r.Trading == "No");
                        break;

                    default:
                        q = FilterByCreatedByOnly(q);
                        break;
                }

                var raw = q.GroupBy(r => r.Status)
                           .Select(g => new { Status = g.Key, Count = g.Count() })
                           .ToList();

                int waiting = 0, progress = 0, completed = 0, completedWos = 0, revised = 0, rejected = 0, draft = 0;
                foreach (var r in raw)
                {
                    var s = (r.Status ?? "").Trim();

                    if (s.Equals("Submitted", StringComparison.OrdinalIgnoreCase) ||
                        s.Equals("Submit", StringComparison.OrdinalIgnoreCase))
                        waiting += r.Count;
                    else if (s.Equals("Rejected", StringComparison.OrdinalIgnoreCase))
                        rejected += r.Count;
                    else if (s.Equals("Revised", StringComparison.OrdinalIgnoreCase))
                        revised += r.Count;
                    else if (s.Equals("Draft", StringComparison.OrdinalIgnoreCase))
                        draft += r.Count;
                    else if (s.Equals("Complete Without SPK", StringComparison.OrdinalIgnoreCase))
                        completedWos += r.Count;
                    else if (s.StartsWith("Completed", StringComparison.OrdinalIgnoreCase))
                        completed += r.Count;
                    else if (s.StartsWith("Approval", StringComparison.OrdinalIgnoreCase) ||
                             s.Equals("Verified", StringComparison.OrdinalIgnoreCase))
                        progress += r.Count;
                }

                int total = waiting + progress + completed + completedWos + revised + rejected + draft;

                var res = new
                {
                    WaitingApproval = waiting,
                    OnProgress = progress,
                    Completed = completed,
                    CompletedWithoutSpk = completedWos,
                    Revised = revised,
                    Reject = rejected,
                    Draft = draft,
                    Total = total
                };

                return Json(res, JsonRequestBehavior.AllowGet);

            }
        }
    }
}
