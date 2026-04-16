using App.Data.Domain.ESM;
using App.Data.Domain;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using static App.Data.Domain.ESM.GeneralContent;
using App.Data;

namespace App.Service.ESM
{
    public class ServiceMail : SMContext
    {
        public GeneralContent SendMail(string user, string EmailReceiver, string Subject, SMRequestDetail Data,
         string Description, int Step, string RequestNumber, string Notes, string SAPNumber)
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
                //approval jalan
                if (Step == 2 || Step == 5 || Step == 7 || Step == 8)
                {
                    mailMessage.Body =
                    " Dear e-Service Master Approver, <br><br>" +
                    " Please be informed that you have a new Service Master Request" +
                    " that is required to be reviewed and approved" +
                    "<br>" +
                    "<br>" +
                    "Here is the overview of the Service Master Request : " +
                    "<table>" +
                    " <tr><td>e-SM Request No </td><td>: " + Data.RequestNumber + "</td></tr>" +
                    " <tr><td>Requestor Name </td><td>: " + user + "</td></tr>" +
                    " <tr><td>New SM Request Purpose </td><td>: " + Data.Purpose + "</td></tr>" +
                    " <tr><td>Material Description </td><td>: " + Data.ServiceDesc + "</td></tr>" +
                    " <tr><td> UOM </td><td>: " + Data.UOM + "</td></tr>" +
                    " <tr><td>GL No </td><td>: " + Data.GL + "</td></tr>" +
                    " <tr><td>Valuation Class No </td><td>: " + Data.ValuationClass + "</td></tr>" +
                    " <tr><td>Plant </td><td>: " + Data.PlantCode + "</td></tr>" +
                    "</table>" +
                    "<br/>" +
                    "<br/>" +
                    "You can log in to the e-SM System via Portal to review, adjust, revise, approve/reject by clicking <br/>" +
                    "below link : <br/>" +
                    "https://scis.trakindo.co.id/EMM/mmapprovalRequestViewnonTrading <br/>" +
                    "Thank You <br/>" +
                    "Workflow Automation";
                }

                if (Step == 28)
                {
                    mailMessage.Body =
                  " Dear e-Service Master Approver, <br><br>" +
                  " Please be informed that you have a new Modify Service Master Request" +
                  " that is required to be reviewed and approved" +
                  "<br>" +
                  "<br>" +
                  "Here is the overview of the Service Master Request : " +
                  "<table>" +
                  " <tr><td>e-SM Request No </td><td>: " + Data.RequestNumber + "</td></tr>" +
                  " <tr><td>Requestor Name </td><td>: " + user + "</td></tr>" +
                  " <tr><td>New SM Request Purpose </td><td>: " + Data.Purpose + "</td></tr>" +
                  " <tr><td>Service Description </td><td>: " + (!string.IsNullOrEmpty(Data.MaterialDescription) ? Data.MaterialDescription : Data.ServiceDesc) + "</td></tr>" +
                  " <tr><td> UOM </td><td>: " + Data.UOM + "</td></tr>" +
                  " <tr><td>GL No </td><td>: " + Data.GL + "</td></tr>" +
                  " <tr><td>Valuation Class No </td><td>: " + Data.ValuationClass + "</td></tr>" +
                  "</table>" +
                  "<br/>" +
                  "<br/>" +
                  "You can log in to the e-SM System via Portal to review, adjust, revise, approve/reject by clicking <br/>" +
                  "below link : <br/>" +
                  "https://scis.trakindo.co.id/ESM/SMApproval <br/>" +
                  "Thank You <br/>" +
                  "Workflow Automation";
                }

                if (Step == 29) // Modied Rejected For Requestor
                {
                    mailMessage.Body = "Dear e-Service Master Requestor, <br/>" +
                       "<br/>" +
                       "<br/>" +
                       "Please be informed that your Modify SM Request is Rejected with a note " + Notes +
                       "<br/>" +
                        "<br/>" +
                       "Here is the overview of rejection of SAP Service Master Request :" +
                       "<br/>" +
                       "<br/>" +
                       "<table>" +
                       " <tr><td>e-SM Request No </td><td>: " + Data.RequestNumber + "</td></tr>" +
                       " <tr><td>New SM  Request Purpose </td><td>: " + Data.Purpose + "</td></tr>" +
                       " <tr><td>Service Description </td><td>: " + Data.MaterialDescription + "</td></tr>" +
                       "</table>" +
                        "<br/> " +
                         "<br/> " +
                       "You can log in to the e-SM System via Portal to check the request by clicking <br/>" +
                       "below link : <br/>" +
                       "https://scis.trakindo.co.id/ESM/SMCompletedList <br/>" +
                       "Thank You <br/>" +
                       "Workflow Automation";
                }

                //rejected For Requestor
                if (Step == 3 || Step == 55 || Step == 77 || Step == 88)
                {
                    mailMessage.Body = "Dear Service Master Requestor, <br/>" +
                        "<br/>" +
                        "<br/>" +
                        "Please be informed that your SAP Service Master Request is Rejected with a note " + Notes +
                        "<br/>" +
                         "<br/>" +
                        "Here is the overview of rejection of SAP Service Master Request :" +
                        "<br/>" +
                        "<br/>" +
                        "<table>" +
                        " <tr><td>e-SM Request No </td><td>: " + Data.RequestNumber + "</td></tr>" +
                        " <tr><td>New SM  Request Purpose </td><td>: " + Data.Purpose + "</td></tr>" +
                        " <tr><td>Service Description </td><td>: " + Data.ServiceDesc + "</td></tr>" +
                        "</table>" +
                         "<br/> " +
                          "<br/> " +
                        "You can log in to the e-SM System via Portal to check the request by clicking <br/>" +
                        "below link : <br/>" +
                        "https://scis.trakindo.co.id/ESM/SMRequest <br/>" +
                        "Thank You <br/>" +
                        "Workflow Automation";
                }
                //completed
                if (Step == 9)
                {
                    mailMessage.Body = "Dear e-Material / Service Master Requestor, <br/>" +
                        "<br/>" +
                        "Please be informed that a new SAP Material / Service Master Request has been created in SAP." +
                        "<br/>" +
                         "<br/>" +
                        " SAP MM/SM No : " + SAPNumber +
                        "<br/>" +
                        "Here is the overview of the Material / Service Master Detail : " +
                        "<table>" +
                        " <tr><td>e-MM/SM Request No </td><td>: " + Data.RequestNumber + "</td></tr>" +
                        " <tr><td>Material Description </td><td>: " + Data.ServiceDesc + "</td></tr>" +
                        " <tr><td>UOM </td><td>: " + Data.UOM + "</td></tr>" +
                        " <tr><td>Plant </td><td>: " + Data.PlantCode + "</td></tr>" +
                        "</table>" +
                         "<br/>" +
                          "<br/>" +
                        "You can log in to the e-SM System via Portal to check the request by clicking <br/>" +
                        "below link : <br/>" +
                        "https://scis.trakindo.co.id/ESM/SMCompletedList <br/>" +
                        "Thank You <br/>" +
                        "Workflow Automation";

                }

                if (Step == 10)
                {
                    mailMessage.Body = "Dear e-Service Master Requestor, <br/>" +
                        "<br/>" +
                        "Please be informed that a  SAP Service Master Request has been Active." +
                        "<br/>" +
                         "<br/>" +
                        " SAP SM No : " + SAPNumber +
                        "<br/><br/>" +
                        "Here is the overview of the Service Master Detail : " +
                        "<table>" +
                        " <tr><td>e-SM Request No </td><td>: " + RequestNumber + "</td></tr>" +
                        " <tr><td>Service Description </td><td>: " + Data.ServiceDesc + "</td></tr>" +
                        " <tr><td>UOM </td><td>: " + Data.UOM + "</td></tr>" +
                        "</table>" +
                         "<br/>" +
                          "<br/>" +
                        "You can log in to the e-SM System via Portal to check the request by clicking <br/>" +
                        "below link : <br/>" +
                        "https://scis.trakindo.co.id/ESM/SMCompletedList <br/>" +
                        "Thank You <br/>" +
                        "Workflow Automation";

                }
                if (Step == 11) // deletion Approved for Requestor
                {
                    mailMessage.Body = "Dear e-Service Master Requestor, <br/>" +
                        "<br/>" +
                        "Please be informed that Approval For Deletion Has Been Successfully Made on SAP and the Request has been In-Active." +
                        "<br/>" +
                         "<br/>" +
                        " SAP SM No : " + SAPNumber +
                        "<br/>" +
                        "Here is the overview of the Service Master Detail : " +
                        "<table>" +
                        " <tr><td>e-SM Request No </td><td>: " + RequestNumber + "</td></tr>" +
                        " <tr><td>Service Description </td><td>: " + Data.MaterialDescription + "</td></tr>" +
                        " <tr><td>UOM </td><td>: " + Data.UOM + "</td></tr>" +
                        "</table>" +
                         "<br/>" +
                          "<br/>" +
                        "You can log in to the e-SM System via Portal to check the request by clicking <br/>" +
                        "below link : <br/>" +
                        "https://scis.trakindo.co.id/ESM/SMCompletedList <br/>" +
                        "Thank You <br/>" +
                        "Workflow Automation";
                }
                if (Step == 110) // For Requestor SM-NR Undeletion Approved
                {
                    mailMessage.Body = "Dear e-Service Master Requestor, <br/>" +
                        "<br/>" +
                        "Please be informed that a SAP Service Master Request has been Active." +
                        "<br/>" +
                         "<br/>" +
                        " SAP SM No : " + SAPNumber +
                        "<br/>" +
                        "Here is the overview of the Service Master Detail : " +
                        "<table>" +
                        " <tr><td>e-SM Request No </td><td>: " + RequestNumber + "</td></tr>" +
                        " <tr><td>Service Description </td><td>: " + Data.MaterialDescription + "</td></tr>" +
                        " <tr><td>UOM </td><td>: " + Data.UOM + "</td></tr>" +
                        "</table>" +
                         "<br/>" +
                          "<br/>" +
                        "You can log in to the e-SM System via Portal to check the request by clicking <br/>" +
                        "below link : <br/>" +
                        "https://scis.trakindo.co.id/ESM/SMCompletedList <br/>" +
                        "Thank You <br/>" +
                        "Workflow Automation";

                }
                if (Step == 101) // for approver, request of deletion
                {
                    mailMessage.Body =
                    " Dear e-Service / Service Master Approver, <br><br>" +
                    " Please be informed that you have a new Deletion" + " Service Request" +
                    " that is required to be reviewed and approved" +
                    "<br>" +
                    "<br>" +
                    "Here is the overview of the Service Master Request : " +
                    "<table>" +
                    " <tr><td>e-SM Request No (SAP) </td><td>: " + SAPNumber + "</td></tr>" +
                    " <tr><td>Requestor Name </td><td>: " + user + "</td></tr>" +
                    " <tr><td>New SM Request Purpose </td><td>: " + Notes + "</td></tr>" +
                    " <tr><td>Material Description </td><td>: " + Data.ServiceDesc + "</td></tr>" +
                    " <tr><td> UOM </td><td>: " + Data.UOM + "</td></tr>" +
                    "</table>" +
                    "<br/>" +
                    "<br/>" +
                    "You can log in to the e-SM System via Portal to review, adjust, revise, approve/reject by clicking <br/>" +
                    "below link : <br/>" +
                    "https://scis.trakindo.co.id/esm/smapproval <br/>" +
                    "Thank You <br/>" +
                    "Workflow Automation";
                }
                if (Step == 14) //  For Approver, Request Un-Deletion SM-BR
                {
                    mailMessage.Body =
                    " Dear e-Service / Service Master Approver, <br><br>" +
                    " Please be informed that you have a new Un-Deletion" + " Service Request" +
                    " that is required to be reviewed and approved" +
                    "<br>" +
                    "<br>" +
                    "Here is the overview of the Service Master Request : " +
                    "<table>" +
                    " <tr><td>e-SM Request No (SAP) </td><td>: " + SAPNumber + "</td></tr>" +
                    " <tr><td>Requestor Name </td><td>: " + user + "</td></tr>" +
                    " <tr><td>New SM Request Purpose </td><td>: " + Notes + "</td></tr>" +
                    " <tr><td>Material Description </td><td>: " + Data.ServiceDesc + "</td></tr>" +
                    " <tr><td> UOM </td><td>: " + Data.UOM + "</td></tr>" +
                    "</table>" +
                    "<br/>" +
                    "<br/>" +
                    "You can log in to the e-SM System via Portal to review, adjust, revise, approve/reject by clicking <br/>" +
                    "below link : <br/>" +
                    "https://scis.trakindo.co.id/esm/smapproval <br/>" +
                    "Thank You <br/>" +
                    "Workflow Automation";

                } 
                if (Step == 15) // Undeletion Approved for Requestor
                {
                    mailMessage.Body = "Dear e-Service Master Requestor, <br/>" +
                        "<br/>" +
                        "Please be informed that Approval For Un-Deletion Has Been Successfully Made on SAP and the Request has been Active." +
                        "<br/>" +
                         "<br/>" +
                        " SAP SM No : " + SAPNumber +
                        "<br/>" +
                        "Here is the overview of the Service Master Detail : " +
                        "<table>" +
                        " <tr><td>e-SM Request No </td><td>: " + RequestNumber + "</td></tr>" +
                        " <tr><td>Service Description </td><td>: " + Data.MaterialDescription + "</td></tr>" +
                        " <tr><td>UOM </td><td>: " + Data.UOM + "</td></tr>" +
                        "</table>" +
                         "<br/>" +
                          "<br/>" +
                        "You can log in to the e-SM System via Portal to check the request by clicking <br/>" +
                        "below link : <br/>" +
                        "https://scis.trakindo.co.id/ESM/SMCompletedList <br/>" +
                        "Thank You <br/>" +
                        "Workflow Automation";
                }
                if (Step == 20) // Modify Approved for Requestor
                {
                    mailMessage.Body = "Dear e-Service Master Requestor, <br/>" +
                        "<br/>" +
                        "Please be informed that Approval For Modified request Has Been Successfully Made on SAP " +
                        "<br/>" +
                         "<br/>" +
                        " SAP SM No : " + SAPNumber +
                        "<br/>" +
                        "Here is the overview of the Service Master Detail : " +
                        "<table>" +
                        " <tr><td>e-SM Request No </td><td>: " + RequestNumber + "</td></tr>" +
                        " <tr><td>Service Description </td><td>: " + Data.MaterialDescription + "</td></tr>" +
                        " <tr><td>UOM </td><td>: " + Data.UOM + "</td></tr>" +
                        "</table>" +
                         "<br/>" +
                          "<br/>" +
                        "You can log in to the e-SM System via Portal to check the request by clicking <br/>" +
                        "below link : <br/>" +
                        "https://scis.trakindo.co.id/ESM/SMCompletedList <br/>" +
                        "Thank You <br/>" +
                        "Workflow Automation";
                }
                if (Step == 90)//NR Modified Approved For Requestor
                {
                    mailMessage.Body = "Dear e-Material / Service Master Requestor, <br/>" +
                        "<br/>" +
                        "Please be informed that a new SAP Material / Service Master Request has been modified in SAP." +
                        "<br/>" +
                         "<br/>" +
                        " SAP SM No : " + SAPNumber +
                        "<br/>" +
                        "Here is the overview of the Material / Service Master Detail : " +
                        "<table>" +
                        " <tr><td>e-SM Request No </td><td>: " + RequestNumber + "</td></tr>" +
                        " <tr><td>Service Description </td><td>: " + Data.ServiceDesc + "</td></tr>" +
                        " <tr><td>UOM </td><td>: " + Data.UOM + "</td></tr>" +
                        "</table>" +
                         "<br/>" +
                          "<br/>" +
                        "You can log in to the e-SM System via Portal to check the request by clicking <br/>" +
                        "below link : <br/>" +
                        "https://scis.trakindo.co.id/ESM/SMCompletedList <br/>" +
                        "Thank You <br/>" +
                        "Workflow Automation";

                }

                if (Step == 99)//Failure Approve BR For Requestor
                {
                    mailMessage.Body = "Dear e-Material / Service Master Requestor, <br/>" +
                        "<br/>" +
                        "Please be informed that your SAP Material / Service Master Request Can not Be Created in SAP Because of Some Failures on the SAP Server" +
                        "<br/>" +
                        " SAP MM/SM No : " + SAPNumber +
                        "<br/>" +
                        "Here is the overview of the Material / Service Master Detail :" +
                        "<table>" +
                        " <tr><td>SM Request </td><td>: " + Data.RequestNumber + "</td></tr>" +
                        " <tr><td>Service Description </td><td>:: " + Data.ServiceDesc + "</td></tr>" +
                        " <tr><td>UOM </td><td>: " + Data.UOM + "</td></tr>" +
                        " <tr><td>Plant </td><td>: " + Data.PlantCode + "</td></tr>" +
                        "</table>" +
                        "<br/>" +
                         "<br/>" +
                        "You can log in to the e-SM System via Portal to check the request by clicking <br/>" +
                        "below link : <br/>" +
                        "https://scis.trakindo.co.id/ESM/SMCompletedList <br/>" +
                        "Thank You <br/>" +
                        "Workflow Automation";

                }

                if (Step == 999)// Failure Approve NR For Requestor
                {
                    mailMessage.Body = "Dear e-Material / Service Master Requestor, <br/>" +
                        "<br/>" +
                        "Please be informed that your SAP Service Master Request Can not Be " + Notes + " in SAP Because of Some Failures on the SAP Server" +
                        "<br/>" +
                        " SAP SM No : " + SAPNumber +
                        "<br/>" +
                        "Here is the overview of the Service Master Detail :" +
                        "<table>" +
                        " <tr><td>SM Request </td><td>: " + RequestNumber + "</td></tr>" +
                        " <tr><td>Service Description </td><td>: " + Data.ServiceDesc + "</td></tr>" +
                        " <tr><td>UOM </td><td>: " + Data.UOM + "</td></tr>" +
                        "</table>" +
                        "<br/>" +
                         "<br/>" +
                        "You can log in to the e-SM System via Portal to check the request by clicking <br/>" +
                        "below link : <br/>" +
                        "https://scis.trakindo.co.id/ESM/SMCompletedList <br/>" +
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
                    MailNotification = new ResponseMail()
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
                    MailNotification = new ResponseMail()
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
                var DataLogEmail = new SMEmailLog()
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
                SMEmailLog.Add(DataLogEmail);
                SaveChanges();
            }
        }

        public GeneralContent SendMailDeletionNonRequest(string user, string EmailReceiver, string Subject, SMDeletionNonRequest Data,
             string Description, int Step, string RequestNumber, string Notes, string Reason, string SAPNumber)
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
                    " Dear e-Service / Service Master Approver, <br><br>" +
                    " Please be informed that you have a new Deletion" + " Service Request" +
                    " that is required to be reviewed and approved" +
                    "<br>" +
                    "<br>" +
                    "Here is the overview of the Service Master Request : " +
                    "<table>" +
                    " <tr><td>e-SM Request No (SAP) </td><td>: " + Data.SAPReqNo + "</td></tr>" +
                    " <tr><td>Requestor Name </td><td>: " + user + "</td></tr>" +
                    " <tr><td>New SM Request Purpose </td><td>: " + Notes + "</td></tr>" +
                    " <tr><td>Material Description </td><td>: " + Data.Descriptions + "</td></tr>" +
                    " <tr><td> UOM </td><td>: " + Data.UOM + "</td></tr>" +
                    "</table>" +
                    "<br/>" +
                    "<br/>" +
                    "You can log in to the e-SM System via Portal to review, adjust, revise, approve/reject by clicking <br/>" +
                    "below link : <br/>" +
                    "https://scis.trakindo.co.id/esm/smapproval <br/>" +
                    "Thank You <br/>" +
                    "Workflow Automation";
                }
                //waiting undeletion
                if (Step == 14)
                {
                    mailMessage.Body =
                    " Dear e-SM Service Master Approver, <br><br>" +
                    " Please be informed that you have a new UnDeletion Service Request" +
                    " that is required to be reviewed and approved" +
                    "<br>" +
                    "<br>" +
                    "Here is the overview of the Material Master Request : " +
                    "<table>" +
                    " <tr><td>e-SM Request No </td><td>: " + Data.SAPReqNo + "</td></tr>" +
                    " <tr><td>Requestor Name </td><td>: " + user + "</td></tr>" +
                    " <tr><td>New SM Request Purpose </td><td>: " + Notes + "</td></tr>" +
                    " <tr><td>Service Description </td><td>: " + Data.Descriptions + "</td></tr>" +
                    " <tr><td> UOM </td><td>: " + Data.UOM + "</td></tr>" +
                    "</table>" +
                    "<br/>" +
                    "<br/>" +
                    "You can log in to the e-SM System via Portal to review, adjust, revise, approve/reject by clicking <br/>" +
                    "below link : <br/>" +
                    "https://scis.trakindo.co.id/esm/smapproval <br/>" +
                    "Thank You <br/>" +
                    "Workflow Automation";
                }
                //completed
                if (Step == 15 || Step == 16)
                {
                    mailMessage.Body =
                     " Dear e-Service Master Requestor, <br><br>" +
                    " Please be informed that your Request Has Been Rejected" +

                    "<br>" +
                    "<br>" +
                    "Here is the overview of the Service Master Request : " +
                    "<table>" +
                    " <tr><td>e-SM Request No </td><td>: " + Data.SAPReqNo + "</td></tr>" +
                    " <tr><td>Requestor Name </td><td>: " + user + "</td></tr>" +
                    " <tr><td>New SM Request Purpose </td><td>: " + Notes + "</td></tr>" +
                    " <tr><td>Service Description </td><td>: " + Data.Descriptions + "</td></tr>" +
                    " <tr><td> UOM </td><td>: " + Data.UOM + "</td></tr>" +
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
                    MailNotification = new ResponseMail()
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
                    MailNotification = new ResponseMail()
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
                var DataLogEmail = new SMEmailLog()
                {
                    Step = Step,
                    Subjects = Subject,
                    Body = mailMessage.Body,
                    IsSend = IsSend,
                    Descriptions = Descriptions,
                    createdby = user,
                    createddated = DateTime.Now,
                    RequestNumber = Data.SAPReqNo,
                    Receiver = EmailReceiver
                };
                SMEmailLog.Add(DataLogEmail);
                SaveChanges();
            }
        }
    }
}
