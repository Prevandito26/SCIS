using App.Data;
using App.Data.BodyRequest;
using App.Data.Domain;
using App.Data.Domain.ESM;
using App.Data.Domain.GR;
using App.Data.Domain.HitRate;
using App.Data.Domain.MM;
using App.Data.Domain.POST;
using App.Data.Domain.PR;
using App.Data.DTO.GR;
using App.Domain;
using App.Service.PR;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Web.UI.WebControls;

namespace App.Service.HitRate
{
    public class HitRateService : HitRateContext
    {
        public static string Multiple(string input)
        {
            string data = "";
            if (!string.IsNullOrEmpty(input) && input.Contains(','))
            {
                string[] strdata = strdata = input.Split(',');
                foreach (string sdata in strdata)
                {
                    data += "'" + sdata + "',";
                }

                data = data.Substring(0, data.Length - 1);
            } else
            {
                data = (input ?? "");
            }
            return data;
        }

        public static string SaveLogUser(string user, string role, string usertype, string aspxauth, string Email, string module)
        {
            using (var db = new Data.RepositoryFactory(new Data.HitRateContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@user", user ?? ""));
                parameterList.Add(new SqlParameter("@role", role ?? ""));
                parameterList.Add(new SqlParameter("@usertype", usertype ?? ""));
                parameterList.Add(new SqlParameter("@aspxauth", aspxauth ?? ""));
                parameterList.Add(new SqlParameter("@Email", Email ?? ""));
                parameterList.Add(new SqlParameter("@module", module ?? ""));
                SqlParameter[] parameters = parameterList.ToArray();

                var data = db.DbContext.Database.SqlQuery<string>(@"exec [dbo].[SP_InputLogUser]
                    @user,@role,@usertype,@aspxauth,@Email,@module
                    ", parameters).FirstOrDefault();
                return data;
            }
        }

        public static List<TopEmployee> GetTopEmployee(int year, int month, string area, string businessarea, string module, string selectTop)
        {
            try
            {
                using (var db = new Data.RepositoryFactory(new Data.HitRateContext()))
                {
                    //area = area.Replace("'", "");
                    //businessarea = businessarea.Replace("'", "");
                    db.DbContext.Database.CommandTimeout = 600;
                    List<SqlParameter> parameterList = new List<SqlParameter>();
                    parameterList.Add(new SqlParameter("@year", year));
                    parameterList.Add(new SqlParameter("@month", month));
                    if (area.Replace("'", "") != "null")
                    {
                        parameterList.Add(new SqlParameter("@area", area.Replace("'", "")));
                    }
                    else
                    {
                        parameterList.Add(new SqlParameter("@area", ""));
                    }
                    if (businessarea == "")
                    {
                        parameterList.Add(new SqlParameter("@businessarea", businessarea));
                    }
                    else
                    {
                        parameterList.Add(new SqlParameter("@businessarea", Multiple(businessarea)));
                    }
                    parameterList.Add(new SqlParameter("@module", module));
                    parameterList.Add(new SqlParameter("@select", selectTop));
                    SqlParameter[] parameters = parameterList.ToArray();

                    var data = db.DbContext.Database.SqlQuery<TopEmployee>(@"exec [dbo].[SP_DashboardHitCountTable]
                    @year, @month, @area, @businessarea, @module, @select", parameters).ToList();

                    return data;
                }
            } catch (Exception ex)
            {
                throw new Exception("An error occurred while fetching the Hit Rate Card data.", ex);
            }
        }

        public static List<HitRateCard> GetHitRateCard(int year, int month, string area, string businessarea, string module)
        {
            try {
                using (var db = new Data.RepositoryFactory(new Data.HitRateContext()))
                {
                    //area = area.Replace("'", "");
                    //businessarea = businessarea.Replace("'", "");
                    db.DbContext.Database.CommandTimeout = 600;
                    List<SqlParameter> parameterList = new List<SqlParameter>();
                    parameterList.Add(new SqlParameter("@year", year));
                    parameterList.Add(new SqlParameter("@month", month));
                    if (area.Replace("'", "") != "null")
                    {
                        parameterList.Add(new SqlParameter("@area", area));
                    }
                    else
                    {
                        parameterList.Add(new SqlParameter("@area", ""));
                    }
                    if (businessarea == "")
                    {
                        parameterList.Add(new SqlParameter("@businessarea", businessarea));
                    }
                    else
                    {
                        parameterList.Add(new SqlParameter("@businessarea", Multiple(businessarea)));
                    }
                    parameterList.Add(new SqlParameter("@module", module));
                    SqlParameter[] parameters = parameterList.ToArray();

                    var data = db.DbContext.Database.SqlQuery<HitRateCard>(@"exec [dbo].[SP_HitrateNumberOfVisit]
                        @year, @month, @area, @businessarea, @module", parameters).ToList();

                    return data;
                }
            } catch (Exception ex)
            {
                // Optionally log the exception here or handle it as needed
                throw new Exception("An error occurred while fetching the Hit Rate Card data.", ex);
            }
        }

        public static List<HitRateChart> GetHitRateChart(int year, string area, string businessarea, string module)
        {
            try
            {
                using (var db = new Data.RepositoryFactory(new Data.HitRateContext()))
                {
                    //area = area.Replace("'", "");
                    //businessarea = businessarea.Replace("'", "");
                    db.DbContext.Database.CommandTimeout = 600;
                    List<SqlParameter> parameterList = new List<SqlParameter>();
                    parameterList.Add(new SqlParameter("@year", year));
                    if (area.Replace("'", "") != "null")
                    {
                        parameterList.Add(new SqlParameter("@area", area.Replace("'", "")));
                    }
                    else
                    {
                        parameterList.Add(new SqlParameter("@area", ""));
                    }
                    if (businessarea == "")
                    {
                        parameterList.Add(new SqlParameter("@businessarea", businessarea));
                    }
                    else
                    {
                        parameterList.Add(new SqlParameter("@businessarea", Multiple(businessarea)));
                    }
                    parameterList.Add(new SqlParameter("@module", module));
                    SqlParameter[] parameters = parameterList.ToArray();

                    var data = db.DbContext.Database.SqlQuery<HitRateChart>(@"exec [dbo].[SP_HitrateBarChart]
                    @year, @area, @businessarea, @module", parameters).ToList();

                    return data;
                }
            } catch (Exception ex)
            {
                throw new Exception("An error occurred while fetching the Hit Rate Card data.", ex);
            }
        }

        public static List<Select2> GetArea(string search)
        {
            using (var db = new Data.RepositoryFactory(new Data.HitRateContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@search", search ?? ""));
                SqlParameter[] parameters = parameterList.ToArray();
                var data = db.DbContext.Database.SqlQuery<Select2>(@"exec [dbo].[SP_GetArea] @search", parameters).ToList();

                return data;
            }
        }
        public static List<Select2> GetBusinessAreaByArea(string area, string search)
        {
            using (var db = new Data.RepositoryFactory(new Data.HitRateContext()))
            {
                db.DbContext.Database.CommandTimeout = 600;
                List<SqlParameter> parameterList = new List<SqlParameter>();
                parameterList.Add(new SqlParameter("@area", area == null ? "" : area));
                parameterList.Add(new SqlParameter("@search", search ?? ""));

                SqlParameter[] parameters = parameterList.ToArray();
                var data = db.DbContext.Database.SqlQuery<Select2>(@"exec [dbo].[SP_GetBusinessAreaByArea] @area, @search", parameters).ToList();

                return data;
            }
        }

    }
}
