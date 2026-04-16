using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.Data.Caching;
using App.Data.Domain;
using App.Data.Domain.IW;
using App.Data.DTO.SVT;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;

namespace App.Service.SVT
{
    public class AssessmentService
    {
        private const string cacheName = "App.SVT.AssessmentService";
        private readonly static ICacheManager _cacheManager = new MemoryCacheManager();

        public static int CountSVLCompleted(List<string> Branches)
        {
            using (var db = new Data.SVTContext())
            {
                try
                {
                    var list = db.Assessments.Where(w => w.Type == "strategic" && w.Status == "completed" && w.IsActive == 1).Where(w => Branches.Contains(w.BusinessArea)).ToList();
                    return list.Count();
                }
                catch (Exception e)
                {
                    return 0;
                }

            }
        }

        public static int CountSVLOnProgress(List<string> Branches, Boolean IsSuperior = false)
        {
            using (var db = new Data.SVTContext())
            {
                try
                {
                    if (IsSuperior)
                    {
                        var l = db.Assessments.Where(w => w.Type == "strategic" && w.Status != "completed" && w.Status != "new" && w.Status != "draft" && w.IsActive == 1).Where(w => Branches.Contains(w.BusinessArea)).ToList();
                        return l.Count();
                    }

                    var list = db.Assessments.Where(w => w.Type == "strategic" && w.Status != "completed" && w.Status != "new" && w.IsActive == 1).Where(w => Branches.Contains(w.BusinessArea)).ToList();
                    return list.Count();
                }
                catch (Exception e)
                {
                    return 0;
                }

            }
        }

        public static int CountSVLOutstanding(List<string> Branches, Boolean IsSuperior = false)
        {
            using (var db = new Data.SVTContext())
            {
                try
                {
                    if (IsSuperior) 
                    {
                        var l = db.Assessments.Where(w => w.Type == "strategic" && (w.Status == "new" || w.Status == "draft") && w.IsActive == 1).Where(w => Branches.Contains(w.BusinessArea)).ToList();
                        return l.Count();
                    }

                    var list = db.Assessments.Where(w => w.Type == "strategic" && w.Status == "new" && w.IsActive == 1).Where(w => Branches.Contains(w.BusinessArea)).ToList();
                    return list.Count();
                }
                catch (Exception e)
                {
                    return 0;
                }

            }
        }

        public static int CountVPRCompleted(List<string> Branches)
        {
            using (var db = new Data.SVTContext())
            {
                try
                {
                    var list = db.Assessments.Where(w => w.Type == "vpr" && w.Status == "completed" && w.IsActive == 1).Where(w => Branches.Contains(w.BusinessArea)).ToList();
                    return list.Count();
                }
                catch (Exception e)
                {
                    return 0;
                }

            }
        }

        public static int CountVPROnProgress(List<string> Branches)
        {
            using (var db = new Data.SVTContext())
            {
                try
                {
                    var list = db.Assessments.Where(w => w.Type == "vpr" && w.Status != "completed" && w.Status != "new" && w.IsActive == 1).Where(w => Branches.Contains(w.BusinessArea)).ToList();
                    return list.Count();
                }
                catch (Exception e)
                {
                    return 0;
                }

            }
        }

        public static int CountVPROutstanding(List<string> Branches)
        {
            using (var db = new Data.SVTContext())
            {
                try
                {
                    var list = db.Assessments.Where(w => w.Type == "vpr" && (w.Status).ToLower() == "new" && w.IsActive == 1).Where(w => Branches.Contains(w.BusinessArea)).ToList();
                    return list.Count();
                }
                catch (Exception e)
                {
                    return 0;
                }

            }
        }

        public static int CountBranchSVLCompleted(List<string> Branches)
        {
            using (var db = new Data.SVTContext())
            {
                try
                {
                    var list = db.Assessments.Where(w => w.Type == "strategic" && w.Status == "completed" && w.IsActive == 1).Where(w => !Branches.Contains(w.BusinessArea)).ToList();
                    return list.Count();
                }
                catch (Exception e)
                {
                    return 0;
                }

            }
        }

        public static int CountBranchSVLOnProgress(List<string> Branches)
        {
            using (var db = new Data.SVTContext())
            {
                try
                {
                    var list = db.Assessments.Where(w => w.Type == "strategic" && w.Status != "completed" && w.Status != "new" && w.IsActive == 1).Where(w => !Branches.Contains(w.BusinessArea)).ToList();
                    return list.Count();
                }
                catch (Exception e)
                {
                    return 0;
                }

            }
        }

        public static int CountBranchSVLOutstanding(List<string> Branches)
        {
            using (var db = new Data.SVTContext())
            {
                try
                {
                    var list = db.Assessments.Where(w => w.Type == "strategic" && w.Status == "new" && w.IsActive == 1).Where(w => !Branches.Contains(w.BusinessArea)).ToList();
                    return list.Count();
                }
                catch (Exception e)
                {
                    return 0;
                }

            }
        }

        public static int CountBranchVPRCompleted(List<string> Branches)
        {
            using (var db = new Data.SVTContext())
            {
                try
                {
                    var list = db.Assessments.Where(w => w.Type == "vpr" && w.Status == "completed" && w.IsActive == 1).Where(w => !Branches.Contains(w.BusinessArea)).ToList();
                    return list.Count();
                }
                catch (Exception e)
                {
                    return 0;
                }

            }
        }

        public static int CountBranchVPROnProgress(List<string> Branches)
        {
            using (var db = new Data.SVTContext())
            {
                try
                {
                    var list = db.Assessments.Where(w => w.Type == "vpr" && w.Status != "completed" && w.Status != "new" && w.IsActive == 1).Where(w => !Branches.Contains(w.BusinessArea)).ToList();
                    return list.Count();
                }
                catch (Exception e)
                {
                    return 0;
                }

            }
        }

        public static int CountBranchVPROutstanding(List<string> Branches)
        {
            using (var db = new Data.SVTContext())
            {
                try
                {
                    var list = db.Assessments.Where(w => w.Type == "vpr" && w.Status == "new" && w.IsActive == 1).Where(w => !Branches.Contains(w.BusinessArea)).ToList();
                    return list.Count();
                }
                catch (Exception e)
                {
                    return 0;
                }

            }
        }

        public static Boolean changeStatusOpen(long Id, string UserID)
        {
            using (var db = new Data.SVTContext())
            {
                try
                {
                    if (Id < 0 || String.IsNullOrEmpty(UserID)) return false;

                    string query = "UPDATE StrategicVendorTools.dbo.Assessments SET OpenedBy = @UserID, LastOpenedDate = GETDATE() WHERE Id = @Id";
                    db.Database.SqlQuery<AssessmentSLADTO>(query, 
                        new SqlParameter("UserID", UserID),
                        new SqlParameter("Id", Id)
                        ).ToList();

                    return true;
                } catch(Exception e)
                {
                    return false;
                }
            }
        }

        public static List<Assessments> GetAssessmentsAndBranch(int Take, int Skip, List<string> Branches,string Type = "strategic")
        {
            using (var db = new Data.SVTContext())
            {
                try
                {
                    if(Take >= 0 && Skip >= 0)
                    {
                        if (Branches.Count <= 0)
                            return db.Assessments
                                .Include("Branch")
                                .Where(w => w.Type == Type)
                                .Where(w => w.IsActive == 1)
                                .OrderByDescending(o => o.Id)
                                .Skip(Skip)
                                .Take(Take)
                                .ToList();

                        return db.Assessments
                        .Include("Branch")
                        .Where(w => w.Type == Type)
                        .Where(w => Branches.Any(branch => w.BusinessArea == branch))
                        .Where(w => w.IsActive == 1)
                        .OrderByDescending(o => o.Id)
                        .Skip(Skip)
                        .Take(Take)
                        .ToList();
                    }

                    return db.Assessments
                        .Include("Branch")
                        .Where(w => w.Type == Type)
                        .Where(w => w.IsActive == 1)
                        .ToList();

                } catch (Exception e)
                {
                    return new List<Assessments>();
                }
            }
        }

        public static List<AssessmentSLADTO> GetAssessmentsAndSLA(int? Skip = 0, int? Take = 0, string Type = "strategic", List<string> Branches = null, List<string> Years = null)
        {
            using (var db = new Data.SVTContext())
            {
                try
                {
                    var query = "SELECT * FROM [StrategicVendorTools].[dbo].[vw_SLASummary] WHERE Type = @Type";

                    if (Branches != null && Branches.Any())
                    {
                        var quotedBranches = Branches.Select(b => $"'{b.Replace("'", "''")}'");
                        query += $" AND BusinessArea IN ({string.Join(", ", quotedBranches)})";
                    }

                    if (Years != null && Years.Any())
                    {
                        var quotedYears = Years.Select(y => $"'{y.Replace("'", "''")}'");
                        query += $" AND [Year] IN ({string.Join(", ", quotedYears)})";
                    }
                    query += " ORDER BY Name";
                    if (Skip >= 0 && Take > 0) query += " OFFSET "+ Skip +" ROWS FETCH NEXT "+ Take +" ROWS ONLY";

                    return db.Database.SqlQuery<AssessmentSLADTO>(query, new SqlParameter("Type", Type)).ToList();
                }
                catch (Exception e)
                {
                    return new List<AssessmentSLADTO>();
                }
            }
        }

        public static List<VPRScoreGTAndLTDTO> GetVPRScore(string Branches)
        {
            using (var db = new Data.SVTContext())
            {
                string b = string.Join(",", Branches.Split(',').Select(s => $"'{s.Trim()}'"));

                var query = "EXEC StrategicVendorTools.dbo.sp_getvprscore @Branches";
                return db.Database.SqlQuery<VPRScoreGTAndLTDTO>(query, 
                    new SqlParameter("Branches", Branches)
                ).ToList();
            }
        }

        public static List<BranchStatusAssessmentDTO> GetBranchStatusAssessment(string Type, int? Skip, int? Take, string Search = "", string Status = "")
        {
            using (var db = new Data.SVTContext())
            {
                try
                {
                    string query = "SELECT * FROM StrategicVendorTools.dbo.vw_BranchStatusAssessment";

                    if (Type == "vpr")  query += "VPR";

                    if (!string.IsNullOrEmpty(Status) || !string.IsNullOrEmpty(Search)) query += " WHERE ";
                    if (!string.IsNullOrEmpty(Status)) query += "IsCompleted = '"+ Status +"'";
                    if (!string.IsNullOrEmpty(Search)) query += "Name LIKE '%"+ Search + "%'";

                    if (Skip == null || Take == null) return db.Database.SqlQuery<BranchStatusAssessmentDTO>(query).ToList();

                    query += " ORDER BY IsCompleted DESC, Name ASC OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";

                    return db.Database.SqlQuery<BranchStatusAssessmentDTO>(
                        query,
                        new SqlParameter("@Offset", Skip),
                        new SqlParameter("@PageSize", Take)
                    ).ToList();
                }
                catch (Exception e)
                {
                    return new List<BranchStatusAssessmentDTO>();
                }
            }
        }


        public static Boolean RemoveAssessmentVendor(long Id)
        {
            using (var db = new Data.SVTContext())
            {
                try
                {
                    var model = db.AssessmentVendors.Where(w => w.Id == Id).FirstOrDefault();
                    if (model != null)
                    {
                        db.AssessmentVendors.Remove(model);
                        return true;
                    }
                    return false;
                } catch(Exception e)
                {
                    return false;
                }
            }
        }

    }
}
