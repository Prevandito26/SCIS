using App.Data;
using App.Data.Domain;
using App.Data.Domain.IW;
using App.Data.Domain.IW.Request;
using App.Data.DTO.IW;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Net.Mail;
using static App.Data.DTO.IW.EnumCustomHelper;

namespace WindowsServiceInvoiceWarehouse
{
    public static class Program
    {
        private static readonly string baseUrl = ConfigurationManager.AppSettings["IWHosrUrl"];
        private static void Main(string[] args)
        {
            var context = new InvoiceWarehouseContext();
            CreateDailyBatch();
            var batchid = context.Batches.OrderByDescending(x => x.CreatedDate).FirstOrDefault()?.BatchID;
            SendEmailInfoBacth(batchid);
            SendEmailReminderHardCopyBefore();
            SendEmailReminderHardCopyAfter();
            UpdateDocumentStatusBySap();
        }
        public static List<DocumentDTO> GetDummyInvoiceSap()
        {
            return new List<DocumentDTO>()
            {
                new DocumentDTO()
                {
                    InvoiceNumber = "2618161222"
                },
                new DocumentDTO()
                {
                    InvoiceNumber = "2618150804"
                },
                new DocumentDTO()
                {
                    InvoiceNumber = "2618160173"
                }
            };
        }
        public static void UpdateDocumentStatusBySap()
        {
            // Get list of documents
            var documentList = GetDocumetSubmittedToFinanceList();
            if (documentList.Any() || documentList != null)
            {
                var invoiceNumbers = documentList.Select(x => x.InvoiceNumber).Distinct().ToList();
                // get list of invoice number from sap based on filtered invoice numbers
                var invoiceNumbersToUpdate = GetInvoiceNumberFromSAP(invoiceNumbers);
                // upadate clearing date, clearing number and document statuses
                UpdateDocumentStatuses(invoiceNumbersToUpdate);
            }
        }

        public static void UpdateDocumentStatuses(List<SapDataDTO> data)
        {
            using (var context = new InvoiceWarehouseContext())
            {
                var invoiceNumbers = data.Select(d => d.InvoiceNumber).ToList();
                var oldDocuments = context.Document.Where(x => invoiceNumbers.Contains(x.InvoiceNumber))
                    .Include(x => x.Files)
                    .ToList();
                if(oldDocuments.Any() || oldDocuments.Count != 0)
                {
                    var documentStatusHistoryList = new List<DocumentStatusHistory>();

                    foreach (var doc in oldDocuments)
                    {
                        var selectedParam = data.Find(x => x.InvoiceNumber == doc.InvoiceNumber);
                        doc.Status = (int)DocStatus.Completed;
                        doc.ClearingDate = selectedParam?.ClearingDate;
                        doc.ClearingNumber = selectedParam?.ClearingNo;
                        doc.UpdatedDate = DateTime.Now;
                        doc.UpdatedBy = "job";

                        var documentStatusHistoryDraft = new DocumentStatusHistory
                        {
                            EmployeeId = "job",
                            Status = Convert.ToInt32(DocStatus.Completed),
                            CreatedBy = "job",
                            CreatedDate = DateTime.Now
                        };
                        documentStatusHistoryList.Add(documentStatusHistoryDraft);
                        doc.DocumentStatusHistory.AddRange(documentStatusHistoryList);

                        foreach (var file in doc.Files)
                        {
                            file.FilesStatus = Convert.ToInt32(FileStatus.PaymentCompleted);
                            file.UpdatedBy = "job";
                            file.UpdatedDate = DateTime.Now;
                            file.UpdatedByEmployeeId = "job";
                            file.AssignedToEmployeeId = null;

                            var filesStatusHistoryList = new List<FilesStatusHistory>();
                            var filesStatusHistory = new FilesStatusHistory
                            {
                                EmployeeId = "job",
                                Status = Convert.ToInt32(EnumCustomHelper.FileStatus.SubmittedToFinance),
                                CreatedBy = "job",
                                CreatedDate = DateTime.Now
                            };
                            filesStatusHistoryList.Add(filesStatusHistory);

                            file.FilesStatusHistory = filesStatusHistoryList;
                        }
                    }
                    context.SaveChanges();
                }
            }
        }
        public static List<SapDataDTO> GetInvoiceNumberFromSAP(List<string> invoiceNumbers)
        {
            try
            {
                using (var context = new InvoiceWarehouseContext())
                {
                    var parameters = invoiceNumbers.Select((value) => $"'{value}'").ToList();
                    var queryHelper = $"SELECT BSAK.XBLNR as InvoiceNumber, CONVERT(datetime,BSAK.AUGDT) as ClearingDate, CONVERT(datetime,BSAK.AUGBL) as ClearingNo " +
                                      $"FROM BI_PROD.[EDW_STG_SAP_ECC_DAILY].dbo.BSAK BSAK " +
                                      $"join BI_PROD.[EDW_STG_SAP_ECC_DAILY].dbo.LFA1 LFA1 on BSAK.LIFNR = LFA1.LIFNR " +
                                      $"where BSAK.XBLNR in ({string.Join(", ", parameters)})";

                    var dbResult = context.Database.SqlQuery<SapDataDTO>(queryHelper).ToList();
                    return dbResult;
                }
            }
            catch
            {
                return new List<SapDataDTO>();
            }
        }
        public static List<Document> GetDocumetSubmittedToFinanceList()
        {
            try
            {
                using (var context = new InvoiceWarehouseContext())
                {
                    Expression<Func<Document, bool>> whereCondition = s => s.IsActive && s.Status == (int)DocStatus.Inprogress
                    && s.Status == (int)DocStatus.Inprogress
                    && s.BatchId != null
                    && s.Files.Any(y => (y.FilesStatus == (int)FileStatus.SubmittedToFinance));
                    var documents = context.Document.Where(whereCondition);
                    return documents.ToList();
                }
            }
            catch
            {
                return new List<Document>();
            }
        }
        public static void CreateDailyBatch()
        {
            using (var context = new InvoiceWarehouseContext())
            {
                var date = DateTime.Now;
                var title = date.ToString("ddMMyyyy");
                var documents = context.Document.Where(x => x.DeliveryDate != null && x.Status == 2)
                    .Include(x => x.Files).ToList();
                if (documents.Any())
                {
                    var batches = new Batches();
                    batches.Title = "Batch " + title;
                    batches.TotalInvoice = documents.Count;
                    batches.CreatedDate = date;
                    batches.SubmittedDate = date;
                    batches.Status = 10;
                    batches.CreatedBy = "job";
                    context.Batches.Add(batches);
                    context.SaveChanges();
                    foreach (var document in documents)
                    {
                        document.BatchId = batches.BatchID;
                        document.Status = Convert.ToInt32(DocStatus.Inprogress);

                        var documentStatusHistoryList = new List<DocumentStatusHistory>();
                        var documentStatusHistorySubmit = new DocumentStatusHistory
                        {
                            EmployeeId = "job",
                            Status = Convert.ToInt32(DocStatus.Inprogress),
                            CreatedBy = "job",
                            CreatedDate = DateTime.Now
                        };
                        documentStatusHistoryList.Add(documentStatusHistorySubmit);
                        document.DocumentStatusHistory = documentStatusHistoryList;

                        foreach (var file in document.Files)
                        {
                            file.FilesStatus = 10;
                            file.UpdatedBy = "job";
                            file.UpdatedDate = date;
                            file.UpdatedByEmployeeId = "job";
                            file.AssignedToEmployeeId = null;

                            var filesStatusHistoryList = new List<FilesStatusHistory>();
                            var filesStatusHistory = new FilesStatusHistory
                            {
                                EmployeeId = "job",
                                Status = Convert.ToInt32(EnumCustomHelper.FileStatus.SubmittedToFinance),
                                CreatedBy = "job",
                                CreatedDate = DateTime.Now
                            };
                            filesStatusHistoryList.Add(filesStatusHistory);

                            file.FilesStatusHistory = filesStatusHistoryList;
                        }
                        context.SaveChanges();
                    }
                }
            }
        }

        #region email

        public static bool SendEmailInfoBacth(int? bacthId)
        {
            try
            {
                var _context = new InvoiceWarehouseContext();
                var emailConfig = _context.EmailAutomations.FirstOrDefault(x => x.Code.Equals("DOCUMENT_FINANCE"));
                var userdatas = GetListUserByRoleName(UserRoles.IW_Finance.ToString());
                var bacthData = _context.Batches.FirstOrDefault(X => X.BatchID.Equals(bacthId));
                // only batchid processed today (submitted date == current date) will be sent as email
                if (bacthData?.SubmittedDate?.ToString("dd/MM/yyyy") != DateTime.Now.ToString("dd/MM/yyyy")) return false;
                if (userdatas.Any() && emailConfig != null)
                {
                    var workbook = GenerateSummaryGlAccount(new GetInvoiceFinanceRequest { ID = bacthId });
                    byte[] excelBytes;
                    using (MemoryStream memoryStream = new MemoryStream())
                    {
                        workbook.Write(memoryStream);
                        excelBytes = memoryStream.ToArray();
                    }

                    using (MemoryStream excelstream = new MemoryStream(excelBytes))
                    {
                        string body = emailConfig.Body;
                        body = body.Replace("{{DATE_BATCH}}", bacthData?.SubmittedDate?.ToString("dd/MM/yyyy"));
                        body = body.Replace("{{LINK}}", baseUrl);

                        string subject = emailConfig.Subject;
                        subject = subject.Replace("{{DATE}}", DateTime.Now.ToString("dd/MM/yyyy"));
                        Attachment attachment = new Attachment(excelstream, $"GL_Batch {bacthData?.SubmittedDate?.ToString("ddMMyyyy")}.xlsx");
                        List<string> emails = userdatas?.Where(x => !string.IsNullOrEmpty(x?.Email)).Select(x => x.Email).ToList();
                        SendEmailIW(emails, subject, body, attachment);
                    }
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static void SendEmailReminderHardCopyBefore()
        {
            try
            {
                var _context = new InvoiceWarehouseContext();
                var emailConfig = _context.EmailAutomations.FirstOrDefault(x => x.Code.Equals("DOCUMENT_REMINDER_HARDCOPY_BEFORE"));
                var currentDate = DateTime.Now;
                int repeatAt = emailConfig?.RepeatAt ?? 24;
                if (currentDate.Day == repeatAt)
                {
                    var documentLate = _context.Document.Include(x => x.Files).Where(x => x.IsActive &&
                    x.Status == (int)DocStatus.ActionNeeded &&
                    x.DeliveryDate == null &&
                    (x.Files.Any() && x.Files.Where(y => (y.IsActive ?? false)).All(z => z.FilesStatus == (int)FileStatus.ActionNeededWaitingHardCopy))).ToList();
                    foreach (var document in documentLate)
                    {
                        var userdatas = GetUserByid(document?.CreatedBy);
                        if (userdatas != null && !string.IsNullOrEmpty(userdatas.Email))
                        {
                            List<string> emails = new List<string> { userdatas.Email };
                            string body = emailConfig?.Body.Replace("{{TO}}", userdatas.FullName).Replace("{{No-Invoice}}", document?.InvoiceNumber).Replace("{{LINK}}", baseUrl);
                            SendEmailIW(emails, emailConfig?.Subject, body);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public static void SendEmailReminderHardCopyAfter()
        {
            try
            {
                var _context = new InvoiceWarehouseContext();
                var currentDate = DateTime.Now;
                var emailConfig = _context.EmailAutomations.FirstOrDefault(x => x.Code.Equals("DOCUMENT_REMINDER_HARDCOPY_AFTER"));
                int repeatAt = emailConfig?.RepeatAt ?? 26;
                if (currentDate.Day == repeatAt)
                {
                    var documentLate = _context.Document.Include(x => x.Files).Where(x => x.IsActive &&
                    x.Status == (int)DocStatus.ActionNeeded &&
                    x.DeliveryDate == null &&
                    (x.Files.Any() && x.Files.Where(y => (y.IsActive ?? false)).All(z => z.FilesStatus == (int)FileStatus.ActionNeededWaitingHardCopy))).ToList();
                    foreach (var document in documentLate)
                    {
                        var userdatas = GetUserByid(document?.CreatedBy);
                        if (userdatas != null && !string.IsNullOrEmpty(userdatas.Email))
                        {
                            List<string> emails = new List<string> { userdatas.Email };
                            string body = emailConfig?.Body.Replace("{{TO}}", userdatas.FullName).Replace("{{No-Invoice}}", document?.InvoiceNumber).Replace("{{LINK}}", baseUrl);
                            SendEmailIW(emails, emailConfig?.Subject, body);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public static List<UserAccess> GetListUserByRoleName(string roleName)
        {
            List<UserAccess> userList = new List<UserAccess>();
            var _efDbContext = new EfDbContext();
            var roleId = _efDbContext.RoleAccesses.FirstOrDefault(x => x.RoleName.Equals(roleName))?.RoleID;
            if (roleId != null && roleId > 0)
            {
                var userIds = _efDbContext.UserAccess_Role.Where(x => x.RoleID == roleId).Select(x => x.UserID).ToList();
                var userListData = _efDbContext.UserAccesses.Where(x => userIds.Contains(x.UserID)).ToList();
                userList = userListData;
            }
            return userList;
        }

        public static UserAccess GetUserByid(string userId)
        {
            var _efDbContext = new EfDbContext();
            var userListData = _efDbContext.UserAccesses.FirstOrDefault(x => x.UserID.Equals(userId));
            return userListData;
        }

        public static bool SendEmailIW(List<string> receipents, string subject, string body, Attachment attachment = null)
        {
            MailMessage mailMessage = new MailMessage();
            try
            {
                var client = new SmtpClient(ConfigurationManager.AppSettings["SMTPAddress"])
                {
                    UseDefaultCredentials = bool.Parse(ConfigurationManager.AppSettings["SMTPAuthAnonymous"]),
                    Credentials = new NetworkCredential(ConfigurationManager.AppSettings["SMTPUserName"], ConfigurationManager.AppSettings["SMTPPassword"]),
                    Port = Convert.ToInt32(ConfigurationManager.AppSettings["SMTPPort"]),
                    EnableSsl = bool.Parse(ConfigurationManager.AppSettings["SMTPSSL"])
                };
                mailMessage.From = new MailAddress(ConfigurationManager.AppSettings["SMTPUserName"]);
                mailMessage.IsBodyHtml = true;
                mailMessage.Body = body;
                mailMessage.Subject = subject;
                foreach (var receipent in receipents)
                    mailMessage.To.Add(receipent);
                if (attachment != null)
                    mailMessage.Attachments.Add(attachment);

                client.Send(mailMessage);
                return true;
            }
            catch
            {
                return false;
            }
        }

        #endregion email

        #region set email Attachment

        public static IWorkbook GenerateSummaryGlAccount(GetInvoiceFinanceRequest param)
        {
            IWorkbook workbook = new XSSFWorkbook();
            var sheet = workbook.CreateSheet("Summary GL Account");
            int numberRow = 2;
            var rowHeader = sheet.CreateRow(numberRow);

            XSSFCellStyle defaultStyle = (XSSFCellStyle)workbook.CreateCellStyle();
            defaultStyle.BorderBottom = BorderStyle.Thin;
            defaultStyle.BorderTop = BorderStyle.Thin;
            defaultStyle.BorderLeft = BorderStyle.Thin;
            defaultStyle.BorderRight = BorderStyle.Thin;

            //header
            var font = workbook.CreateFont();
            font.IsBold = true;
            var style = workbook.CreateCellStyle();
            style.SetFont(font);

            ICell c1 = rowHeader.CreateCell(1);
            c1.SetCellValue("No");
            c1.CellStyle = defaultStyle;

            ICell c2 = rowHeader.CreateCell(2);
            c2.SetCellValue("ID Vendor");
            c2.CellStyle = defaultStyle;

            ICell c3 = rowHeader.CreateCell(3);
            c3.SetCellValue("Nomor Invoice");
            c3.CellStyle = defaultStyle;

            ICell c4 = rowHeader.CreateCell(4);
            c4.SetCellValue("No Contract");
            c4.CellStyle = defaultStyle;

            ICell c5 = rowHeader.CreateCell(5);
            c5.SetCellValue("Invoice Date");
            c5.CellStyle = defaultStyle;

            ICell c6 = rowHeader.CreateCell(6);
            c6.SetCellValue("Description Item");
            c6.CellStyle = defaultStyle;

            ICell c7 = rowHeader.CreateCell(7);
            c7.SetCellValue("IO Number");
            c7.CellStyle = defaultStyle;

            ICell c8 = rowHeader.CreateCell(8);
            c8.SetCellValue("GL Account");
            c8.CellStyle = defaultStyle;

            ICell c9 = rowHeader.CreateCell(9);
            c9.SetCellValue("Cost Center");
            c9.CellStyle = defaultStyle;

            ICell c10 = rowHeader.CreateCell(10);
            c10.SetCellValue("Amount");
            c10.CellStyle = defaultStyle;
            //end header
            var _context = new InvoiceWarehouseContext();
            var dataList = _context.Document.Where(x => x.IsActive && x.BatchId == param.ID).Include(y => y.PricingDetail).ToList();

            if (dataList.Any())
            {
                foreach (var data in dataList)
                {
                    numberRow++;
                    foreach (var detailPrice in data.PricingDetail)
                    {
                        var rowData = sheet.CreateRow(numberRow);
                        ICell d1 = rowData.CreateCell(1);
                        d1.SetCellValue(numberRow - 2);
                        d1.CellStyle = defaultStyle;
                        sheet.AutoSizeColumn(1);

                        ICell d2 = rowData.CreateCell(2);
                        d2.SetCellValue(data?.CreatedBy);
                        d2.CellStyle = defaultStyle;
                        sheet.AutoSizeColumn(2);

                        ICell d3 = rowData.CreateCell(3);
                        d3.SetCellValue(data?.InvoiceNumber);
                        d3.CellStyle = defaultStyle;
                        sheet.AutoSizeColumn(3);

                        ICell d4 = rowData.CreateCell(4);
                        d4.SetCellValue(data?.ContractNumber);
                        d4.CellStyle = defaultStyle;
                        sheet.AutoSizeColumn(4);

                        ICell d5 = rowData.CreateCell(5);
                        d5.SetCellValue(data?.InvoiceDate?.ToString("dd/MM/yyyy"));
                        d5.CellStyle = defaultStyle;
                        sheet.AutoSizeColumn(5);

                        ICell d6 = rowData.CreateCell(6);
                        d6.SetCellValue(detailPrice?.Description);
                        d6.CellStyle = defaultStyle;
                        sheet.AutoSizeColumn(6);

                        string txt = detailPrice?.IONumber;
                        int dashIndex = 0;
                        string resultSbstr = string.Empty;
                        if (txt != null)
                        {
                            dashIndex = txt.IndexOf("-");
                            resultSbstr = dashIndex < 0 ? string.Empty : txt.Substring(0, dashIndex);
                        }

                        ICell d7 = rowData.CreateCell(7);
                        d7.SetCellValue(resultSbstr);
                        d7.CellStyle = defaultStyle;
                        sheet.AutoSizeColumn(7);

                        txt = detailPrice?.GLAccount;
                        if (txt != null)
                        {
                            dashIndex = txt.IndexOf("-");
                            resultSbstr = dashIndex < 0 ? string.Empty : txt.Substring(0, dashIndex);
                        }

                        ICell d8 = rowData.CreateCell(8);
                        d8.SetCellValue(resultSbstr);
                        d8.CellStyle = defaultStyle;
                        sheet.AutoSizeColumn(8);

                        txt = detailPrice?.CostCenter;
                        if (txt != null)
                        {
                            dashIndex = txt.IndexOf("-");
                            resultSbstr = dashIndex < 0 ? string.Empty : txt.Substring(0, dashIndex);
                        }

                        ICell d9 = rowData.CreateCell(9);
                        d9.SetCellValue(resultSbstr);
                        d9.CellStyle = defaultStyle;
                        sheet.AutoSizeColumn(9);

                        ICell d10 = rowData.CreateCell(10);
                        d10.SetCellValue(string.Format(new System.Globalization.CultureInfo("id-ID"), "{0:C}", detailPrice?.Amount));
                        d10.CellStyle = defaultStyle;
                        sheet.AutoSizeColumn(10);
                    }
                }
            }
            return workbook;
        }

        #endregion set email Attachment
    }
}