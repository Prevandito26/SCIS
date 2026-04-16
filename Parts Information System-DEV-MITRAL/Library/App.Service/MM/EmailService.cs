using App.Data;
using App.Data.Domain;
using App.Data.Domain.ESM;
using App.Data.Domain.MM;
using App.Data.DTO.MM.EnumDTO;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using GeneralContent = App.Data.Domain.MM.GeneralContent;

namespace App.Service.MM
{

    public class EmailService : MMContext
    {
        ClassConfig _Config = new ClassConfig();
        public Data.Domain.MM.GeneralContent EmailSender(string user, string EmailReceiver, string Subject, MMRequestDetail Data,
           string Description, int Step, string RequestNumber, string Notes, string SAPNumber)
        {
            MailMessage mailMessage = new MailMessage();
            bool IsSend = false;
            string Descriptions = "";
            try
            {
                var client = new System.Net.Mail.SmtpClient(ConfigurationManager.AppSettings["SMTPAddress"]);
                //var stringTo = new List<string>();
                client.UseDefaultCredentials = bool.Parse(ConfigurationManager.AppSettings["SMTPAuthAnonymous"]);
                client.Credentials = new NetworkCredential(ConfigurationManager.AppSettings["SMTPUserName"], ConfigurationManager.AppSettings["SMTPPassword"]);
                client.Port = Convert.ToInt32(ConfigurationManager.AppSettings["SMTPPort"]);
                client.EnableSsl = bool.Parse(ConfigurationManager.AppSettings["SMTPSSL"]);
                mailMessage.From = new MailAddress(ConfigurationManager.AppSettings["SMTPUserName"]);
                mailMessage.IsBodyHtml = true;
                // mailMessage.Body = "test";
                mailMessage.Subject = Subject;
                //approval jalan
                if (Step == 2 || Step == 5 || Step == 7 || Step == 8)
                {
                    mailMessage.Body =
                    " Dear e-Material  Material Master Approver, <br><br>" +
                    " Please be informed that you have a new SAP Material Master Request" +
                    " that is required to be reviewed and approved" +
                    "<br>" +
                    "<br>" +
                    "Here is the overview of the Material Master Request : " +
                    "<table>" +
                    " <tr><td>e-MM/SM Request No </td><td>: " + Data.RequestNumber + "</td></tr>" +
                    " <tr><td>Requestor Name </td><td>: " + user + "</td></tr>" +
                    " <tr><td>New MM/SM Request Purpose </td><td>: " + Data.Purpose + "</td></tr>" +
                    " <tr><td>Material Description </td><td>: " + Data.MaterialDescription + "</td></tr>" +
                    " <tr><td> UOM </td><td>: " + Data.UOM + "</td></tr>" +
                    " <tr><td>GL No </td><td>: " + Data.GL + "</td></tr>" +
                    " <tr><td>Valuation Class No </td><td>: " + Data.ValuationClass + "</td></tr>" +
                    " <tr><td>Plant </td><td>: " + Data.PlantCode + "</td></tr>" +
                    "</table>" +
                    "<br/>" +
                    "<br/>" +
                    "You can log in to the e-MM/SM System via Portal to review, adjust, revise, approve/reject by clicking <br/>" +
                    "below link : <br/>" +
                   _Config.GetUrlApproverView()+" <br/>" +
                    "Thank You <br/>" +
                    "Workflow Automation";
                }
                if(Step==18)
                {
                    mailMessage.Body =
                  " Dear e-Material  Material Master Approver, <br><br>" +
                  " Please be informed that you have a new Modify Material Master Request" +
                  " that is required to be reviewed and approved" +
                  "<br>" +
                  "<br>" +
                  "Here is the overview of the Material Master Request : " +
                  "<table>" +
                  " <tr><td>e-MM/SM Request No </td><td>: " + Data.RequestNumber + "</td></tr>" +
                  " <tr><td>Requestor Name </td><td>: " + user + "</td></tr>" +
                  " <tr><td>New MM/SM Request Purpose </td><td>: " + Data.Purpose + "</td></tr>" +
                  " <tr><td>Material Description </td><td>: " + Data.MaterialDescription + "</td></tr>" +
                  " <tr><td> UOM </td><td>: " + Data.UOM + "</td></tr>" +
                  " <tr><td>GL No </td><td>: " + Data.GL + "</td></tr>" +
                  " <tr><td>Valuation Class No </td><td>: " + Data.ValuationClass + "</td></tr>" +
                  " <tr><td>Plant </td><td>: " + Data.PlantCode + "</td></tr>" +
                  "</table>" +
                  "<br/>" +
                  "<br/>" +
                  "You can log in to the e-MM/SM System via Portal to review, adjust, revise, approve/reject by clicking <br/>" +
                  "below link : <br/>" +
                _Config.GetUrlApproverView() + " <br/>" +
                  "Thank You <br/>" +
                  "Workflow Automation";
                }
                //rejected
                if (Step == 3 || Step == 55 || Step == 77 || Step == 88)
                {
                    mailMessage.Body = "Dear e-Material Master Requestor, <br/>" +
                        "<br/>" +
                        "<br/>" +
                        "Please be informed that your SAP Material Master Request is Rejected with a note " + Notes +
                        "<br/>" +
                         "<br/>" +
                        "Here is the overview of rejection of SAP Material Master Request :" +
                        "<br/>" +
                        "<br/>" +
                        "<table>" +
                        " <tr><td>e-MM/SM Request No </td><td>: " + Data.RequestNumber + "</td></tr>" +
                        " <tr><td>New MM/SM  Request Purpose </td><td>: " + Data.Purpose + "</td></tr>" +
                        " <tr><td>Material Description </td><td>: " + Data.MaterialDescription + "</td></tr>" +
                        "</table>" +
                         "<br/> " +
                          "<br/> " +
                        "You can log in to the e-MM/SM System via Portal to review, adjust, revise, approve/reject by clicking <br/>" +
                        "below link : <br/>" +
                       _Config.GetUrlApproverView() + " <br/>" +
                        "Thank You <br/>" +
                        "Workflow Automation";
                }
                if(Step==19)
                {
                    mailMessage.Body = "Dear e-Material Master Requestor, <br/>" +
                       "<br/>" +
                       "<br/>" +
                       "Please be informed that your Modify MM Request is Rejected with a note " + Notes +
                       "<br/>" +
                        "<br/>" +
                       "Here is the overview of rejection of SAP Material Master Request :" +
                       "<br/>" +
                       "<br/>" +
                       "<table>" +
                       " <tr><td>e-MM/SM Request No </td><td>: " + Data.RequestNumber + "</td></tr>" +
                       " <tr><td>New MM/SM  Request Purpose </td><td>: " + Data.Purpose + "</td></tr>" +
                       " <tr><td>Material Description </td><td>: " + Data.MaterialDescription + "</td></tr>" +
                       "</table>" +
                        "<br/> " +
                         "<br/> " +
                       "You can log in to the e-MM/SM System via Portal to review, adjust, revise, approve/reject by clicking <br/>" +
                       "below link : <br/>" +
                        _Config.GetUrlRequestNonTrading() + " <br/>" +
                       "Thank You <br/>" +
                       "Workflow Automation";
                }
                //completed
                if (Step == 9)
                {
                    mailMessage.Body = "Dear e-Material Master Requestor, <br/>" +
                        "<br/>" +
                        "Please be informed that a new SAP Material Master Request has been created in SAP." +
                        "<br/>" +
                         "<br/>" +
                        " SAP MM/SM No : " + SAPNumber +
                        "<br/>" +
                        "Here is the overview of the Material Master Detail : " +
                        "<table>" +
                        " <tr><td>e-MM/SM Request No </td><td>: " + Data.RequestNumber + "</td></tr>" +
                        " <tr><td>Material Description </td><td>: " + Data.MaterialDescription + "</td></tr>" +
                        " <tr><td>UOM </td><td>: " + Data.UOM + "</td></tr>" +
                        " <tr><td>Plant </td><td>: " + Data.PlantCode + "</td></tr>" +
                        "</table>" +
                         "<br/>" +
                          "<br/>" +
                        "You can log in to the e-MM/SM System via Portal to review, adjust, revise, approve/reject by clicking <br/>" +
                        "below link : <br/>" +
                       _Config.GetUrlRequestNonTrading() + " <br/>" +
                        "Thank You <br/>" +
                        "Workflow Automation";

                }
                if (Step == 10)
                {
                    mailMessage.Body = "Dear e-Material Master Requestor, <br/>" +
                        "<br/>" +
                        "Please be informed that a  SAP Material Master Request has been InActive." +
                        "<br/>" +
                         "<br/>" +
                        " SAP MM/SM No : " + SAPNumber +
                        "<br/>" +
                        "Here is the overview of the Material Master Detail : " +
                        "<table>" +
                        " <tr><td>e-MM/SM Request No </td><td>: " + Data.RequestNumber + "</td></tr>" +
                        " <tr><td>Material Description </td><td>: " + Data.MaterialDescription + "</td></tr>" +
                        " <tr><td>UOM </td><td>: " + Data.UOM + "</td></tr>" +
                        " <tr><td>Plant </td><td>: " + Data.PlantCode + "</td></tr>" +
                        "</table>" +
                         "<br/>" +
                          "<br/>" +
                        "You can log in to the e-MM/SM System via Portal to review, adjust, revise, approve/reject by clicking <br/>" +
                        "below link : <br/>" +
                        _Config.GetUrlRequestNonTrading() + " <br/>" +
                        "Thank You <br/>" +
                        "Workflow Automation";

                }
                if (Step == 14)
                {
                    mailMessage.Body = "Dear e-Material Master Requestor, <br/>" +
                        "<br/>" +
                        "Please be informed that a  SAP Material Master Request has been Active." +
                        "<br/>" +
                         "<br/>" +
                        " SAP MM/SM No : " + SAPNumber +
                        "<br/>" +
                        "Here is the overview of the Material Master Detail : " +
                        "<table>" +
                        " <tr><td>e-MM/SM Request No </td><td>: " + Data.RequestNumber + "</td></tr>" +
                        " <tr><td>Material Description </td><td>: " + Data.MaterialDescription + "</td></tr>" +
                        " <tr><td>UOM </td><td>: " + Data.UOM + "</td></tr>" +
                        " <tr><td>Plant </td><td>: " + Data.PlantCode + "</td></tr>" +
                        "</table>" +
                         "<br/>" +
                          "<br/>" +
                        "You can log in to the e-MM/SM System via Portal to review, adjust, revise, approve/reject by clicking <br/>" +
                        "below link : <br/>" +
                         _Config.GetUrlRequestNonTrading() + " <br/>" +
                        "Thank You <br/>" +
                        "Workflow Automation";

                }
                if (Step == 99)
                {
                    mailMessage.Body = "Dear e-Material Master Requestor, <br/>" +
                        "<br/>" +
                        "Please be informed that your SAP Material Master Request Can not Be Created in SAP Because of Some Failures on the SAP Server" +
                        "<br/>" +
                        " SAP MM/SM No : " + SAPNumber +
                        "<br/>" +
                        "Here is the overview of the Material Master Detail :" +
                        "<table>" +
                        " <tr><td>emm/SM Request </td><td>:: " + Data.RequestNumber + "</td></tr>" +
                        " <tr><td>Material Description </td><td>:: " + Data.MaterialDescription + "</td></tr>" +
                        " <tr><td>UOM </td><td>:: " + Data.UOM + "</td></tr>" +
                        " <tr><td>Plant </td><td>:: " + Data.PlantCode + "</td></tr>" +
                        "</table>" +
                        "<br/>" +
                         "<br/>" +
                        "You can log in to the e-MM/SM System via Portal to review, adjust, revise, approve/reject by clicking <br/>" +
                        "below link : <br/>" +
                        _Config.GetUrlCompletedList() + " <br/>" +
                        "Thank You <br/>" +
                        "Workflow Automation";

                }
                if (Step == 999)
                {
                    mailMessage.Body = "Dear e-Material Master Requestor, <br/>" +
                        "<br/>" +
                        "Please be informed that your Modify SAP MM Request Can not Be Created in SAP Because of Some Failures on the SAP Server" +
                        "<br/>" +
                        " SAP MM/SM No : " + SAPNumber +
                        "<br/>" +
                        "Here is the overview of the Material Master Detail :" +
                        "<table>" +
                        " <tr><td>emm/SM Request </td><td>:: " + Data.RequestNumber + "</td></tr>" +
                        " <tr><td>Material Description </td><td>:: " + Data.MaterialDescription + "</td></tr>" +
                        " <tr><td>UOM </td><td>:: " + Data.UOM + "</td></tr>" +
                        " <tr><td>Plant </td><td>:: " + Data.PlantCode + "</td></tr>" +
                        "</table>" +
                        "<br/>" +
                         "<br/>" +
                        "You can log in to the e-MM/SM System via Portal to review, adjust, revise, approve/reject by clicking <br/>" +
                        "below link : <br/>" +
                         _Config.GetUrlCompletedList() + " <br/>" +
                        "Thank You <br/>" +
                        "Workflow Automation";

                }
                //client.SendMailAsync(mailMessage);
                //await Task.Delay(3000);
                mailMessage.To.Add(EmailReceiver);
                client.Send(mailMessage);
                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    EmailNotification = new EmailNotif()
                    {
                        Error = false,
                        Message = "Email Notification Berhasil Terkirim"
                    }

                };
                IsSend = true;
                Descriptions = "ok";
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = ex.Message + " " + ex.InnerException,
                    EmailNotification = new EmailNotif()
                    {
                        Error = true,
                        Message = "Email Notification Tidak Berhasil Terkirim"
                    }
                };
                IsSend = false;
                Descriptions = ex.Message + " " + ex.InnerException;
                return Return;
            }
            finally
            {
                var DataLogEmail = new MMEmailLog()
                {
                    Step = Step,
                    Subjects = Subject,
                    Body = mailMessage.Body,
                    IsSend = IsSend,
                    Descriptions = Descriptions,
                    createdby = user,
                    createddated = DateTime.Now,
                    RequestNumber = Data.RequestNumber,
                    Receiver = EmailReceiver
                };
                MMEmailLog.Add(DataLogEmail);
                SaveChanges();
            }
        }



        public Data.Domain.MM.GeneralContent EmailSenderDeletionNonRequest(string user, string EmailReceiver, string Subject, MMDeletionNonRequest Data,
             string Description, int Step, string RequestNumber, string Notes, string Reason,string SAPNumber)
        {
            // var _EmailConfig = new EmailConfig();
            MailMessage mailMessage = new MailMessage();
            bool IsSend = false;
            string Descriptions = "";
            try
            {
                var client = new System.Net.Mail.SmtpClient(ConfigurationManager.AppSettings["SMTPAddress"]);
                //var stringTo = new List<string>();
                client.UseDefaultCredentials = bool.Parse(ConfigurationManager.AppSettings["SMTPAuthAnonymous"]);
                client.Credentials = new NetworkCredential(ConfigurationManager.AppSettings["SMTPUserName"], ConfigurationManager.AppSettings["SMTPPassword"]);
                client.Port = Convert.ToInt32(ConfigurationManager.AppSettings["SMTPPort"]);
                client.EnableSsl = bool.Parse(ConfigurationManager.AppSettings["SMTPSSL"]);
                mailMessage.From = new MailAddress(ConfigurationManager.AppSettings["SMTPUserName"]);
                mailMessage.IsBodyHtml = true;
                // mailMessage.Body = "test";
                mailMessage.Subject = Subject;
                //waiting deletion
                if (Step == 10)
                {
                    mailMessage.Body =
                    " Dear e-Material / Material Master Approver, <br><br>" +
                    " Please be informed that you have a new Deletion Master Request" +
                    " that is required to be reviewed and approved" +
                    "<br>" +
                    "<br>" +
                    "Here is the overview of the Material Master Request : " +
                    "<table>" +
                    " <tr><td>e-MM/SM Request No </td><td>: " + Data.RequestNumber + "</td></tr>" +
                    " <tr><td>Requestor Name </td><td>: " + user + "</td></tr>" +
                    " <tr><td>New MM/SM Request Purpose </td><td>: " + Notes + "</td></tr>" +
                    " <tr><td>Material Description </td><td>: " + Data.Descriptions + "</td></tr>" +
                    " <tr><td> UOM </td><td>: " + Data.UOM + "</td></tr>" +
                    " <tr><td>Plant </td><td>: " + Data.Plant + "</td></tr>" +
                    "</table>" +
                    "<br/>" +
                    "<br/>" +
                    "You can log in to the e-MM System via Portal to review, adjust, revise, approve/reject by clicking <br/>" +
                    "below link : <br/>" +
                    "https://scis.trakindo.co.id/EMM/mmapprovalRequestViewnonTrading <br/>" +
                    "Thank You <br/>" +
                    "Workflow Automation";
                }
                //waiting undeletion
                if (Step == 14)
                {
                    mailMessage.Body =
                       " Dear e-Material MM Service Master Approver, <br><br>" +
                    " Please be informed that you have a new UnDeletion Master Request" +
                    " that is required to be reviewed and approved" +
                    "<br>" +
                    "<br>" +
                    "Here is the overview of the Material Master Request : " +
                    "<table>" +
                    " <tr><td>e-MM/SM Request No </td><td>: " + Data.RequestNumber + "</td></tr>" +
                    " <tr><td>Requestor Name </td><td>: " + user + "</td></tr>" +
                    " <tr><td>New MM/SM Request Purpose </td><td>: " + Notes + "</td></tr>" +
                    " <tr><td>Material Description </td><td>: " + Data.Descriptions + "</td></tr>" +
                    " <tr><td> UOM </td><td>: " + Data.UOM + "</td></tr>" +
                    " <tr><td>Plant </td><td>: " + Data.Plant + "</td></tr>" +
                    "</table>" +
                    "<br/>" +
                    "<br/>" +
                    "You can log in to the e-MM System via Portal to review, adjust, revise, approve/reject by clicking <br/>" +
                    "below link : <br/>" +
                    "https://scis.trakindo.co.id/EMM/mmapprovalRequestViewnonTrading <br/>" +
                    "Thank You <br/>" +
                    "Workflow Automation";
                }
                //completed
                if (Step == 15 || Step == 16)
                {
                    mailMessage.Body =
                     " Dear e-Material Master Requestor, <br><br>" +
                    " Please be informed that you Request Have Been Rejected" +

                    "<br>" +
                    "<br>" +
                    "Here is the overview of the Material Master Request : " +
                    "<table>" +
                    " <tr><td>e-MM/SM Request No </td><td>: " + Data.RequestNumber + "</td></tr>" +
                    " <tr><td>Requestor Name </td><td>: " + user + "</td></tr>" +
                    " <tr><td>New MM/SM Request Purpose </td><td>: " + Notes + "</td></tr>" +
                    " <tr><td>Material Description </td><td>: " + Data.Descriptions + "</td></tr>" +
                    " <tr><td> UOM </td><td>: " + Data.UOM + "</td></tr>" +
                    " <tr><td>Plant </td><td>: " + Data.Plant + "</td></tr>" +
                    "</table>" +
                    "<br/>" +
                    "<br/>" +

                    "Thank You <br/>" +
                    "Workflow Automation";
                }

                //client.SendMailAsync(mailMessage);
                //await Task.Delay(3000);
                mailMessage.To.Add(EmailReceiver);
                client.Send(mailMessage);
                var Return = new GeneralContent()
                {
                    Error = false,
                    Message = "OK",
                    EmailNotification = new EmailNotif()
                    {
                        Error = false,
                        Message = "Email Notification Berhasil Terkirim"
                    }

                };
                IsSend = true;
                Descriptions = "ok";
                return Return;
            }
            catch (Exception ex)
            {
                var Return = new GeneralContent()
                {
                    Error = true,
                    Message = ex.Message + " " + ex.InnerException,
                    EmailNotification = new EmailNotif()
                    {
                        Error = true,
                        Message = "Email Notification Tidak Berhasil Terkirim"
                    }
                };
                IsSend = false;
                Descriptions = ex.Message + " " + ex.InnerException;
                return Return;
            }
            finally
            {
                var DataLogEmail = new MMEmailLog()
                {
                    Step = Step,
                    Subjects = Subject,
                    Body = mailMessage.Body,
                    IsSend = IsSend,
                    Descriptions = Descriptions,
                    createdby = user,
                    createddated = DateTime.Now,
                    RequestNumber = Data.RequestNumber,
                    Receiver = EmailReceiver
                };
                MMEmailLog.Add(DataLogEmail);
                SaveChanges();
            }
        }
    }
} 