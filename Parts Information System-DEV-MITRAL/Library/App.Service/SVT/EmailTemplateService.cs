using App.Data.Caching;
using App.Data.Domain;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Service.SVT
{
    public class EmailTemplateService
    {
        private const string cacheName = "App.SVT.EmailTemplateService";
        private readonly static ICacheManager _cacheManager = new MemoryCacheManager();

        public static List<Data.Domain.EmailTemplate> GetList(string Search = null)
        {
            using (var db = new Data.SVTContext())
            {
                var query = db.EmailTemplate.AsQueryable();

                if (Search != null) query = query.Where(w => w.Name.Contains(Search));


                return query.ToList();
            }
        }

        public static List<Data.Domain.EmailTemplate> GetListFilter(int Skip, int Take, string Search = null)
        {
            using (var db = new Data.SVTContext())
            {
                var query = db.EmailTemplate.AsQueryable();

                if (Search != null) query = query.Where(w => w.Name.Contains(Search));

                return query.OrderBy(emailTemplate => emailTemplate.Id).Skip(Skip).Take(Take).ToList();
            }
        }

        public static Data.Domain.EmailTemplate GetOneById(long EmailTemplateId)
        {
            using (var db = new Data.SVTContext())
            {
                return db.EmailTemplate.Where(w => w.Id == EmailTemplateId).FirstOrDefault();
            }
        }

        public static Boolean AddBranch(Data.Domain.EmailTemplate EmailTemplate)
        {
            using (var db = new Data.SVTContext())
            {
                var model = db.EmailTemplate.Where(x => x.Id == EmailTemplate.Id).SingleOrDefault();
                if (model == null)
                {
                    EmailTemplate.UpdatedBy = "System";
                    EmailTemplate.CreatedBy = "System";
                    EmailTemplate.UpdatedDate = DateTime.Now;
                    EmailTemplate.CreatedDate = DateTime.Now;

                    db.EmailTemplate.Add(EmailTemplate);
                    db.SaveChanges();
                    return true;
                }
                return false;
            }
        }

        public static Boolean SaveEmailTemplate(Data.Domain.EmailTemplate EmailTemplate)
        {
            using (var db = new Data.SVTContext())
            {
                var model = db.EmailTemplate.Where(x => x.Id == EmailTemplate.Id).SingleOrDefault();
                if (model != null)
                {
                    EmailTemplate.UpdatedBy = "System";
                    EmailTemplate.CreatedBy = model.CreatedBy;
                    EmailTemplate.UpdatedDate = DateTime.Now;
                    EmailTemplate.CreatedDate = model.CreatedDate;

                    db.Entry(model).CurrentValues.SetValues(EmailTemplate);
                    db.SaveChanges();
                    return true;
                }
                return false;
            }
        }

        public static Boolean RemoveEmailTemplate(long Id)
        {
            using (var db = new Data.SVTContext())
            {
                var model = db.EmailTemplate.Where(x => x.Id == Id).SingleOrDefault();
                if (model != null)
                {
                    db.EmailTemplate.Remove(model);
                    db.SaveChanges();
                    return true;
                }
                return false;
            }
        }

        public static Boolean SendNotification(string Subject, string BusinessArea, int EmailTemplateId, object Params)
        {
            try
            {
                using (var db = new Data.SVTContext())
                {
                    var qSearchDestination = "SELECT Id, LanId, Name, Email, RoleName, BusinessArea FROM vw_UserEmail WHERE BusinessArea = @BusinessArea";

                    var destinations = db.Database.SqlQuery<EmailDestination>(
                            qSearchDestination, 
                            new SqlParameter("BusinessArea", BusinessArea)
                        ).ToList();

                    
                        var template = db.EmailTemplate.Where(w => w.Id == EmailTemplateId).SingleOrDefault();

                        var bodyEmail = template.Message;

                        foreach (var property in Params.GetType().GetProperties())
                        {
                            var name = property.Name;
                            var value = property.GetValue(Params)?.ToString() ?? " ";
                            bodyEmail = bodyEmail.Replace("{{" + name + "}}", value);
                        }
                        var subject = template.Subject ?? Subject;
                        var toRoles = (template.To ?? "")
                            .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                            .Select(role => role.Trim());

                        var ccRoles = (template.CC ?? "")
                            .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                            .Select(role => role.Trim());

                    string recipients = string.Join(";", destinations.Select(d => d.Email));
                        string cc = "";


                        if (template.To != null)
                        {
                            var toRec = destinations.Where(d => toRoles.Contains(d.RoleName)).ToList();
                            recipients = string.Join(";", toRec.Select(d => d.Email));
                            if (template.CC != null)
                            {
                                var ccRec = destinations.Where(d => ccRoles.Contains(d.RoleName)).ToList();
                                cc = string.Join(";", ccRec.Select(d => d.Email));
                            }
                        }

                        var qEmail = @"
                                    EXEC msdb.dbo.sp_send_dbmail 
                                        @profile_name = @profileName,
                                        @recipients = @recipients,
                                        @copy_recipients = @cc,
                                        @body = @body,
                                        @body_format = 'HTML',
                                        @subject = @subject";

                        db.Database.ExecuteSqlCommand(qEmail,
                            new SqlParameter("@profileName", "StrategicVendor"),
                            new SqlParameter("@recipients", recipients),
                            new SqlParameter("@cc", cc),
                            new SqlParameter("@body", bodyEmail),
                            new SqlParameter("@subject", subject)
                        );

                        var log = @"
                                    INSERT INTO StrategicVendorTools.dbo.MailLogs ([To], CC, Subject, Message, query) 
                                    VALUES (@To, @CC, @Subject, @Message, @Query)";
                        db.Database.ExecuteSqlCommand(log,
                            new SqlParameter("@To", recipients),
                            new SqlParameter("@CC", cc),
                            new SqlParameter("@Subject", subject),
                            new SqlParameter("@Message", bodyEmail),
                            new SqlParameter("@Query", qEmail)
                        );
                    
                }

                return true;
            }
            catch (Exception ex)
            {
                return false;
                throw new Exception(ex.Message);
            }
        }
    }
}
