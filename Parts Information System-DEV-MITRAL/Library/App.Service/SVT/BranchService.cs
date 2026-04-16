using App.Data.Caching;
using App.Data.DTO.SVT;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Service.SVT
{
    public class BranchService
    {
        private const string cacheName = "App.SVT.BranchService";
        private readonly static ICacheManager _cacheManager = new MemoryCacheManager();

        public static List<Data.DTO.SVT.BranchDTO> GetListBranchAndSite(string search = null, bool isCategorized = false)
        {
            using (var db = new Data.SVTContext())
            {
                try
                {
                    var query = db.Branch
                        .Where(w => w.Type == "branch" || w.Type == "site");

                    if (!string.IsNullOrEmpty(search))
                    {
                        query = query.Where(w => w.Name.Contains(search));
                    }

                    if (isCategorized)
                    {
                        query = query.Where(w => !string.IsNullOrEmpty(w.Category));
                    }

                    return query.Select(c => new BranchDTO
                    {
                        BusinessArea = c.BusinessArea,
                        Name = c.Name,
                        Category = c.Category,
                        Type = c.Type
                    }).ToList();
                }
                catch (Exception)
                {
                    return new List<Data.DTO.SVT.BranchDTO>();
                }
            }
        }


        public static List<Data.DTO.SVT.BranchDTO> GetList(string Type = null, string search = null)
        {
            using (var db = new Data.SVTContext())
            {
                try
                {
                    if(string.IsNullOrEmpty(Type))
                        return db.Branch
                            .Select(c => new BranchDTO { BusinessArea = c.BusinessArea, Name = c.Name, Category = c.Category })
                            .ToList();

                    if (string.IsNullOrEmpty(search))
                        return db.Branch
                            .Where(w => w.Type == Type)
                            .Select(c => new BranchDTO { BusinessArea = c.BusinessArea, Name = c.Name, Category = c.Category })
                            .ToList();

                    return db.Branch
                            .Where(w => w.Type == Type)
                            .Where(c => c.Name.Contains(search))
                            .Select(c => new BranchDTO { BusinessArea = c.BusinessArea, Name = c.Name, Category = c.Category })
                            .ToList();
                }
                catch (Exception e)
                {
                    return new List<Data.DTO.SVT.BranchDTO>();
                }

            }
        }

        public static List<Data.DTO.SVT.OptionDTO> GetAreaOptions()
        {
            using (var db = new Data.SVTMstEmpContext())
            {
                var query = @"SELECT DISTINCT [AREA_CODE] as Value,[AREA_NAME] as Text FROM [MDS].[ECC].[MT_BUSINESS_AREA] WHERE [AREA_NAME] != '' AND [AREA_CODE] NOT IN ('W', 'K', 'L') ORDER BY [AREA_NAME] ASC";
                return db.Database.SqlQuery<Data.DTO.SVT.OptionDTO>(query).ToList();
            }
        }

        public static List<Data.DTO.SVT.OptionDTO> GetRegionOptions(string code)
        {
            using (var db = new Data.SVTMstEmpContext())
            {
                string codeString = string.Join(",", code.Split(',').Select(s => $"'{s.Trim()}'"));
                var query = @"SELECT [region_code] as Value,[region_name] as Text FROM [MDS].[ECC].[MT_BUSINESS_AREA] WHERE [AREA_CODE] IN ("+ codeString +") AND [region_name] != '' ORDER BY [region_name] ASC";
                return db.Database.SqlQuery<Data.DTO.SVT.OptionDTO>(query).ToList();
            }
        }

        public static List<Data.DTO.SVT.OptionDTO> GetBranchOptions(string code)
        {
            using (var db = new Data.SVTMstEmpContext())
            {
                string codeString = string.Join(",", code.Split(',').Select(s => $"'{s.Trim()}'"));

                var query = @"SELECT [BUSINESS_AREA] as Value,[BUSINESS_AREA_NAME] as Text FROM [MDS].[ECC].[MT_BUSINESS_AREA] WHERE [region_code] IN ("+ codeString +") AND [BUSINESS_AREA_NAME] != '' ORDER BY [BUSINESS_AREA_NAME] ASC";
                return db.Database.SqlQuery<Data.DTO.SVT.OptionDTO>(query).ToList();
            }
        }

        public static List<Data.Domain.Branch> GetBranchesByName(string name)
        {
            using (var db = new Data.SVTMstEmpContext())
            {
                //var query = @"SELECT * FROM [StrategicVendorTools].[dbo].[Regional] WHERE Name LIKE '%" + name +"%' AND Type = 'branch'";
                var query = @"SELECT [BUSINESS_AREA] as BusinessArea,[BUSINESS_AREA_NAME] as Name FROM [MDS].[ECC].[MT_BUSINESS_AREA] WHERE [BUSINESS_AREA_NAME] LIKE '%" + name +"%' OR [BUSINESS_AREA] LIKE '%"+ name +"%' ORDER BY [BUSINESS_AREA_NAME] ASC";
                return db.Database.SqlQuery<Data.Domain.Branch>(query).ToList();
            }
        }

        public static List<Data.DTO.SVT.BranchDTO> GetListFilter(string Type, int Skip, int Take, string search = null)
        {
            using (var db = new Data.SVTContext())
            {
                try
                {
                    if(string.IsNullOrEmpty(search))
                        return db.Branch
                            .Where(w => w.Type == Type)
                            .Select(c => new BranchDTO { BusinessArea = c.BusinessArea, Name = c.Name, Category = c.Category })
                            .OrderBy(branch => branch.BusinessArea).Skip(Skip).Take(Take).ToList();

                    return db.Branch
                            .Where(w => w.Type == Type)
                            .Where(w => w.Name.Contains(search))
                            .Select(c => new BranchDTO { BusinessArea = c.BusinessArea, Name = c.Name, Category = c.Category })
                            .OrderBy(branch => branch.BusinessArea).Skip(Skip).Take(Take).ToList();
                }
                catch (Exception e)
                {
                    return new List<Data.DTO.SVT.BranchDTO>();
                }
            }
        }

        public static Data.Domain.Branch GetOneById(string BusinessArea)
        {
            using (var db = new Data.SVTContext())
            {
                return db.Branch.Where(w => w.BusinessArea == BusinessArea).FirstOrDefault();
            }
        }

        public static Boolean AddBranch(Data.Domain.Branch Branch)
        {
            using (var db = new Data.SVTContext())
            {
                var model = db.Branch.Where(x => x.BusinessArea == Branch.BusinessArea).SingleOrDefault();
                if (model == null)
                {
                    Branch.UpdatedBy = "System";
                    Branch.CreatedBy = "System";
                    Branch.UpdatedDate = DateTime.Now;
                    Branch.CreatedDate = DateTime.Now;

                    db.Branch.Add(Branch);
                    db.SaveChanges();
                    return true;
                }
                return false;
            }
        }

        public static Boolean SaveBranch(Data.Domain.Branch Branch)
        {
            using (var db = new Data.SVTContext())
            {
                var model = db.Branch.Where(x => x.BusinessArea == Branch.BusinessArea).SingleOrDefault();
                if (model != null)
                {
                    Branch.Type = model.Type;
                    Branch.UpdatedBy = "System";
                    Branch.CreatedBy = model.CreatedBy;
                    Branch.UpdatedDate = DateTime.Now;
                    Branch.CreatedDate = model.CreatedDate;

                    db.Entry(model).CurrentValues.SetValues(Branch);
                    db.SaveChanges();
                    return true;
                }
                return false;
            }
        }

        public static Boolean RemoveBranch(string Id)
        {
            using (var db = new Data.SVTContext())
            {
                var model = db.Branch.Where(x => x.BusinessArea == Id).SingleOrDefault();
                if (model != null)
                {
                    db.Branch.Remove(model);
                    db.SaveChanges();
                    return true;
                }
                return false;
            }
        }
    }
}
