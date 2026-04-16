using System;
using System.Net;
using System.Net.Mail;
using App.Data.BodyRequest;
using App.Data.Domain.PR;
using App.Data;

namespace App.Service.PR
{
    public class EmailConfigPR
    {
        public string SMTPAddress { get; } = "mail.tmt.co.id";
        public bool SMTPSSL { get; } = false;
        public bool SMTPAuthAnonymous { get; } = false;
        public int SMTPPort { get; } = 25;
        public int SMTPTimeOut { get; } = 1000000;
        public string SMTPUserName { get; } = "noreply@trakindo.co.id";
        public string SMTPPassword { get; } = "trakindo#1909";
    }

    public class EmailServicePR : PRContext
    {
        private readonly EmailConfigPR _emailConfig = new EmailConfigPR();

        public GeneralContentPR EmailSenderPR(string emailReceiver, string typeNotification, string subject, 
            RequestPR data, string requestNumber, string requestorName, string PrPurpose,
            string description, string quantity, string totalAmount, string rejectedNote,
            string SAPNumber, string totalLine, string unitOfMeasure, string plant)
        {
            MailMessage mailMessage = new MailMessage
            {
                From = new MailAddress(_emailConfig.SMTPUserName),
                IsBodyHtml = true,
                Subject = subject
            };

            string environment = System.Configuration.ConfigurationManager.AppSettings["Environment"];
            string baseUrl = string.Empty;
            if (environment == "Production") {
                mailMessage.To.Add(emailReceiver);
                baseUrl = "https://netapps.trakindo.co.id";
            } else if(environment == "Development" || environment == "QA") {
                mailMessage.To.Add("ict.bpm07@trakindo.co.id");
                mailMessage.To.Add("ict.bpm08@trakindo.co.id");
                mailMessage.To.Add("ict.dev10@trakindo.co.id");
                // mailMessage.CC.Add("robiyanto@sisi.sig.id"); 
                // mailMessage.CC.Add("revi.hahmi@sisi.sig.id");               
                baseUrl = "https://devapps.trakindo.co.id";

            } else {
                mailMessage.To.Add("ict.bpm07@trakindo.co.id");
                mailMessage.To.Add("ict.bpm08@trakindo.co.id");
                mailMessage.To.Add("ict.dev10@trakindo.co.id");
                baseUrl = "https://devapps.trakindo.co.id";
            }
           
            
            

            string htmlContent = GenerateHtmlContent(data, typeNotification,
            requestNumber, requestorName, PrPurpose, 
            description, quantity, totalAmount, rejectedNote,
            SAPNumber, totalLine, unitOfMeasure, plant, baseUrl);

            mailMessage.Body = htmlContent;

            this.Database.ExecuteSqlCommand(
                "INSERT INTO [dbo].[PrEmailLog] (PrNumber, EmailReceiver, EmailType, EmailBody, SentDate) VALUES (@p0, @p1, @p2, @p3, @p4)",
                requestNumber, emailReceiver, typeNotification, htmlContent, DateTime.Now
            );

            using (var client = new SmtpClient(_emailConfig.SMTPAddress))
            {
                client.UseDefaultCredentials = false;
                client.Credentials = new NetworkCredential(_emailConfig.SMTPUserName, _emailConfig.SMTPPassword);
                client.Port = _emailConfig.SMTPPort;
                client.EnableSsl = _emailConfig.SMTPSSL;
                
                client.Send(mailMessage);
            }

            GeneralContentPR response = new GeneralContentPR
            {
                Error = false,
                Message = "OK",
            };

            return response;
        }

        private string GenerateHtmlContent(RequestPR data, string typeNotification,
            string requestNumber, string requestorName, string PrPurpose, 
            string description, string quantity, string totalAmount, string rejectedNote,
            string SAPNumber, string totalLine, string unitOfMeasure, string plant, string baseUrl)
        {   
            if (typeNotification.Equals("rejected", StringComparison.OrdinalIgnoreCase))
            {
                return $@"
                <!DOCTYPE html>
                <html lang='en'>
                <head>
                    <meta charset='UTF-8'>
                    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
                    <title>Email Notification</title>
                </head>
                <body style='font-family: Arial, sans-serif; background-color: #f7f7f7; padding: 30px;'>
                    <div style='max-width: 600px; margin: 0 auto; background-color: #ffffff; padding: 20px; border-radius: 5px; box-shadow: 0px 0px 10px rgba(0,0,0,0.1);'>
                        <header>
                            <img src='https://trakindo.co.id/cfind/convert/webp/thumb/images/dev/cover_w200_h53_logo.png.webp' alt='Company Logo' style='max-width: 180px; display: block;'>
                            <h2 style='text-align: center; margin-top: 3rem; margin-bottom: 3rem;'>e-PR Rejection Notification</h2>
                        </header>
                        <main>
                            <p>Dear e-PR Requestor,</p>
                            <p>Please be informed that your e-PR request is rejected with a note : <strong>{rejectedNote}</strong></p>
                            <p style='margin-top: 1.5rem;'>Here is the overview of rejection of  your request:</p>
                            <table style='width: 100%; border-collapse: collapse; margin-bottom: 20px;'>
                            <tbody>
                                <tr>
                                    <th style='width: 200px; padding: 8px; border-top: 1px solid #ddd; text-align: left;'>e-PR #:</th>
                                    <td style='padding: 8px; border-top: 1px solid #ddd;'>{requestNumber}</td>
                                </tr>
                                <tr>
                                    <th style='padding: 8px; border-top: 1px solid #ddd; text-align: left;'>Material/Service Description:</th>
                                    <td style='padding: 8px; border-top: 1px solid #ddd;'>{description}</td>
                                </tr>
                            </tbody>
                            </table>
                        </main>
                        <footer style='margin-top: 1.5rem;'>
                            <p>You can log in to the e-PR System via Portal to check more details by clicking the <a href='https://scis.trakindo.co.id/EPR/PurchaseRequest' style='color: #007BFF; text-decoration: none;'>link</a>.</p>
                            <p>Thank You</p>
                            <p><strong>Workflow Automation</strong></p>
                        </footer>
                    </div>
                </body>
                </html>
                ";
            } 
            else if (typeNotification.Equals("rejected_by_sap", StringComparison.OrdinalIgnoreCase))

            {
                return $@"
                <!DOCTYPE html>
                <html lang='en'>
                <head>
                    <meta charset='UTF-8'>
                    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
                    <title>Email Notification</title>
                </head>
                <body style='font-family: Arial, sans-serif; background-color: #f7f7f7; padding: 30px;'>
                    <div style='max-width: 600px; margin: 0 auto; background-color: #ffffff; padding: 20px; border-radius: 5px; box-shadow: 0px 0px 10px rgba(0,0,0,0.1);'>
                        <header>
                            <img src='https://trakindo.co.id/cfind/convert/webp/thumb/images/dev/cover_w200_h53_logo.png.webp' alt='Company Logo' style='max-width: 180px; display: block;'>
                            <h2 style='text-align: center; margin-top: 3rem; margin-bottom: 3rem;'>e-PR Rejection Notification</h2>
                        </header>
                        <main>
                            <p>Dear e-PR Requestor,</p>
                            <p>Please be informed that your e-PR request is rejected by SAP with a note : <strong>{rejectedNote}</strong></p>
                            <p style='margin-top: 1.5rem;'>Here is the overview of rejection of  your request:</p>
                            <table style='width: 100%; border-collapse: collapse; margin-bottom: 20px;'>
                            <tbody>
                                <tr>
                                    <th style='width: 200px; padding: 8px; border-top: 1px solid #ddd; text-align: left;'>e-PR #:</th>
                                    <td style='padding: 8px; border-top: 1px solid #ddd;'>{requestNumber}</td>
                                </tr>
                            </tbody>
                            </table>
                        </main>
                        <footer style='margin-top: 1.5rem;'>
                            <p>You can log in to the e-PR System via Portal to check more details by clicking the <a href='https://scis.trakindo.co.id/EPR/PurchaseRequest' style='color: #007BFF; text-decoration: none;'>link</a>.</p>
                            <p>Thank You</p>
                            <p><strong>Workflow Automation</strong></p>
                        </footer>
                    </div>
                </body>
                </html>
                ";
            } 
            else if (typeNotification.Equals("rejected_deletion", StringComparison.OrdinalIgnoreCase))
            {
                return $@"
                <!DOCTYPE html>
                <html lang='en'>
                <head>
                    <meta charset='UTF-8'>
                    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
                    <title>Email Notification</title>
                </head>
                <body style='font-family: Arial, sans-serif; background-color: #f7f7f7; padding: 30px;'>
                    <div style='max-width: 600px; margin: 0 auto; background-color: #ffffff; padding: 20px; border-radius: 5px; box-shadow: 0px 0px 10px rgba(0,0,0,0.1);'>
                        <header>
                            <img src='https://trakindo.co.id/cfind/convert/webp/thumb/images/dev/cover_w200_h53_logo.png.webp' alt='Company Logo' style='max-width: 180px; display: block;'>
                            <h2 style='text-align: center; margin-top: 3rem; margin-bottom: 3rem;'>e-PR Rejected Deletion Notification</h2>
                        </header>
                        <main>
                            <p>Dear e-PR Requestor,</p>
                            <p>Please be informed that your e-PR deletion is rejected with a note : <strong>{rejectedNote}</strong></p>
                            <p style='margin-top: 1.5rem;'>Here is the overview of reject deletion of  your request:</p>
                            <table style='width: 100%; border-collapse: collapse; margin-bottom: 20px;'>
                            <tbody>
                                <tr>
                                    <th style='width: 200px; padding: 8px; border-top: 1px solid #ddd; text-align: left;'>e-PR #:</th>
                                    <td style='padding: 8px; border-top: 1px solid #ddd;'>{requestNumber}</td>
                                </tr>
                                <tr>
                                    <th style='padding: 8px; border-top: 1px solid #ddd; text-align: left;'>Material/Service Description:</th>
                                    <td style='padding: 8px; border-top: 1px solid #ddd;'>{description}</td>
                                </tr>
                            </tbody>
                            </table>
                        </main>
                        <footer style='margin-top: 1.5rem;'>
                            <p>You can log in to the e-PR System via Portal to check more details by clicking the <a href='https://scis.trakindo.co.id/EPR/PurchaseRequest' style='color: #007BFF; text-decoration: none;'>link</a>.</p>
                            <p>Thank You</p>
                            <p><strong>Workflow Automation</strong></p>
                        </footer>
                    </div>
                </body>
                </html>
                ";
            }
            else if (typeNotification.Equals("deletion_requestor", StringComparison.OrdinalIgnoreCase))
            {
                return $@"
                <!DOCTYPE html>
                <html lang='en'>
                <head>
                    <meta charset='UTF-8'>
                    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
                    <title>Email Notification</title>
                </head>
                <body style='font-family: Arial, sans-serif; background-color: #f7f7f7; padding: 30px;'>
                    <div style='max-width: 600px; margin: 0 auto; background-color: #ffffff; padding: 20px; border-radius: 5px; box-shadow: 0px 0px 10px rgba(0,0,0,0.1);'>
                        <header>
                            <img src='https://trakindo.co.id/cfind/convert/webp/thumb/images/dev/cover_w200_h53_logo.png.webp' alt='Company Logo' style='max-width: 180px; display: block;'>
                            <h2 style='text-align: center; margin-top: 3rem; margin-bottom: 3rem;'>e-PR Deletion Notification</h2>
                        </header>
                        <main>
                            <p>Dear e-PR Requestor, please be informed that e-PR is deleted</p>
                            <p style='margin-top: 1.5rem;'>Here is the overview of deletion detail:</p>
                            <table style='width: 100%; border-collapse: collapse; margin-bottom: 20px;'>
                            <tbody>
                                <tr>
                                    <th style='width: 200px; padding: 8px; border-top: 1px solid #ddd; text-align: left;'>e-PR #:</th>
                                    <td style='padding: 8px; border-top: 1px solid #ddd;'>{requestNumber}</td>
                                </tr>
                                <tr>
                                    <th style='padding: 8px; border-top: 1px solid #ddd; text-align: left;'>Material/Service Description:</th>
                                    <td style='padding: 8px; border-top: 1px solid #ddd;'>{description}</td>
                                </tr>
                            </tbody>
                            </table>
                        </main>
                        <footer style='margin-top: 1.5rem;'>
                            <p>You can log in to the e-PR System via Portal to check more details by clicking the <a href='https://scis.trakindo.co.id/EPR/ApprovalPurchaseRequest/{requestNumber}' style='color: #007BFF; text-decoration: none;'>link</a>.</p>
                            <p>Thank You</p>
                            <p><strong>Workflow Automation</strong></p>
                        </footer>
                    </div>
                </body>
                </html>
                ";
            }
            else if (typeNotification.Equals("deletion_approval", StringComparison.OrdinalIgnoreCase))
            {
                return $@"
                <!DOCTYPE html>
                <html lang='en'>
                <head>
                    <meta charset='UTF-8'>
                    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
                    <title>Email Notification</title>
                </head>
                <body style='font-family: Arial, sans-serif; background-color: #f7f7f7; padding: 30px;'>
                    <div style='max-width: 600px; margin: 0 auto; background-color: #ffffff; padding: 20px; border-radius: 5px; box-shadow: 0px 0px 10px rgba(0,0,0,0.1);'>
                        <header>
                            <img src='https://trakindo.co.id/cfind/convert/webp/thumb/images/dev/cover_w200_h53_logo.png.webp' alt='Company Logo' style='max-width: 180px; display: block;'>
                            <h2 style='text-align: center; margin-top: 3rem; margin-bottom: 3rem;'>e-PR Deletion Notification</h2>
                        </header>
                        <main>
                            <p>Dear e-PR Approval, please be informed that e-PR request to delete</p>
                            <p style='margin-top: 1.5rem;'>Here is the overview of deletion request:</p>
                            <table style='width: 100%; border-collapse: collapse; margin-bottom: 20px;'>
                            <tbody>
                                <tr>
                                    <th style='width: 200px; padding: 8px; border-top: 1px solid #ddd; text-align: left;'>e-PR #:</th>
                                    <td style='padding: 8px; border-top: 1px solid #ddd;'>{requestNumber}</td>
                                </tr>
                                <tr>
                                    <th style='padding: 8px; border-top: 1px solid #ddd; text-align: left;'>Material/Service Description:</th>
                                    <td style='padding: 8px; border-top: 1px solid #ddd;'>{description}</td>
                                </tr>
                            </tbody>
                            </table>
                        </main>
                        <footer style='margin-top: 1.5rem;'>
                            <p>You can log in to the e-PR System via Portal to check more details by clicking the <a href='https://scis.trakindo.co.id/EPR/ApprovalPurchaseRequest/{requestNumber}' style='color: #007BFF; text-decoration: none;'>link</a>.</p>
                            <p>Thank You</p>
                            <p><strong>Workflow Automation</strong></p>
                        </footer>
                    </div>
                </body>
                </html>
                ";
            }            
            else if (typeNotification.Equals("completed", StringComparison.OrdinalIgnoreCase))
            {
                return $@"
                <!DOCTYPE html>
                <html lang='en'>
                <head>
                    <meta charset='UTF-8'>
                    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
                    <title>Email Notification</title>
                </head>
                <body style='font-family: Arial, sans-serif; background-color: #f7f7f7; padding: 30px;'>
                    <div style='max-width: 600px; margin: 0 auto; background-color: #ffffff; padding: 20px; border-radius: 5px; box-shadow: 0px 0px 10px rgba(0,0,0,0.1);'>
                        <header>
                            <img src='https://trakindo.co.id/cfind/convert/webp/thumb/images/dev/cover_w200_h53_logo.png.webp' alt='Company Logo' style='max-width: 180px; display: block;'>
                            <h2 style='text-align: center; margin-top: 3rem; margin-bottom: 3rem;'>e-PR Completed Notification</h2>
                        </header>
                        <main>
                            <p>Dear e-PR Requestor,</p>
                            <p>Please be informed that your PR has been approved and created in SAP.</p>
                            <p>SAP PR No: <strong>{SAPNumber} .</strong></p>
                            <p>Line Item No:  <strong>{totalLine} .</stromg></p>
                            <p style='margin-top: 1.5rem;'>Here is the overview of the Purchase Request:</p>
                            <table style='width: 100%; border-collapse: collapse; margin-bottom: 20px;'>
                            <tbody>
                                <tr>
                                    <th style='width: 200px; padding: 8px; border-top: 1px solid #ddd; text-align: left;'>e-PR #:</th>
                                    <td style='padding: 8px; border-top: 1px solid #ddd;'>{requestNumber}</td>
                                </tr>
                                <tr>
                                    <th style='padding: 8px; border-top: 1px solid #ddd; text-align: left;'>Requestor Name:</th>
                                    <td style='padding: 8px; border-top: 1px solid #ddd;'>{requestorName}</td>
                                </tr>
                                <tr>
                                    <th style='padding: 8px; border-top: 1px solid #ddd; text-align: left;'>PR Purpose:</th>
                                    <td style='padding: 8px; border-top: 1px solid #ddd;'>{PrPurpose}</td>
                                </tr>
                                <tr>
                                    <th style='padding: 8px; border-top: 1px solid #ddd; text-align: left;'>Material/Service Description:</th>
                                    <td style='padding: 8px; border-top: 1px solid #ddd;'>{description}</td>
                                </tr>
                                <tr>
                                    <th style='padding: 8px; border-top: 1px solid #ddd; text-align: left;'>UOM:</th>
                                    <td style='padding: 8px; border-top: 1px solid #ddd;'>{unitOfMeasure}</td>
                                </tr>
                                <tr>
                                    <th style='padding: 8px; border-top: 1px solid #ddd; text-align: left;'>Qty:</th>
                                    <td style='padding: 8px; border-top: 1px solid #ddd;'>{quantity}</td>
                                </tr>
                                <tr>
                                    <th style='padding: 8px; border-top: 1px solid #ddd; text-align: left;'>Total Budget Amount:</th>
                                    <td style='padding: 8px; border-top: 1px solid #ddd;'>{totalAmount}</td>
                                </tr>
                                <tr>
                                    <th style='padding: 8px; border-top: 1px solid #ddd; text-align: left;'>Plant:</th>
                                    <td style='padding: 8px; border-top: 1px solid #ddd;'>{plant}</td>
                                </tr>
                            </tbody>
                            </table>
                        </main>
                        <footer style='margin-top: 1.5rem;'>
                            <p>You can log in to the e-PR System via Portal to check more details by clicking the <a href='https://scis.trakindo.co.id/EPR/PurchaseRequest' style='color: #007BFF; text-decoration: none;'>link</a>.</p>
                            <p>Thank You</p>
                            <p><strong>Workflow Automation</strong></p>
                        </footer>
                    </div>
                </body>
                </html>
                ";
            }
            else if (typeNotification.Equals("reminder_approval", StringComparison.OrdinalIgnoreCase))
            {
                return $@"
                <!DOCTYPE html>
                <html lang='en'>
                <head>
                    <meta charset='UTF-8'>
                    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
                    <title>Email Notification</title>
                </head>
                <body style='font-family: Arial, sans-serif; background-color: #f7f7f7; padding: 30px;'>
                    <div style='max-width: 600px; margin: 0 auto; background-color: #ffffff; padding: 20px; border-radius: 5px; box-shadow: 0px 0px 10px rgba(0,0,0,0.1);'>
                        <header>
                            <img src='https://trakindo.co.id/cfind/convert/webp/thumb/images/dev/cover_w200_h53_logo.png.webp' alt='Company Logo' style='max-width: 180px; display: block;'>
                            <h2 style='text-align: center; margin-top: 3rem; margin-bottom: 3rem;'>e-PR Reminder Approval Notification</h2>
                        </header>
                        <main>
                            <p>Dear e-PR Approver,</p>
                            <p>Please be informed that you have a new electronic Purchase Request that requires your approval.</p>
                            <p style='margin-top: 1.5rem;'>Here is the overview of the Purchase Request:</p>
                            <table style='width: 100%; border-collapse: collapse; margin-bottom: 20px;'>
                            <tbody>
                                <tr>
                                    <th style='width: 200px; padding: 8px; border-top: 1px solid #ddd; text-align: left;'>e-PR #:</th>
                                    <td style='padding: 8px; border-top: 1px solid #ddd;'>{requestNumber}</td>
                                </tr>
                                <tr>
                                    <th style='padding: 8px; border-top: 1px solid #ddd; text-align: left;'>Requestor Name:</th>
                                    <td style='padding: 8px; border-top: 1px solid #ddd;'>{requestorName}</td>
                                </tr>
                                <tr>
                                    <th style='padding: 8px; border-top: 1px solid #ddd; text-align: left;'>PR Purpose:</th>
                                    <td style='padding: 8px; border-top: 1px solid #ddd;'>{PrPurpose}</td>
                                </tr>
                                <tr>
                                    <th style='padding: 8px; border-top: 1px solid #ddd; text-align: left;'>Material/Service Description:</th>
                                    <td style='padding: 8px; border-top: 1px solid #ddd;'>{description}</td>
                                </tr>
                                <tr>
                                    <th style='padding: 8px; border-top: 1px solid #ddd; text-align: left;'>Qty:</th>
                                    <td style='padding: 8px; border-top: 1px solid #ddd;'>{quantity}</td>
                                </tr>
                                <tr>
                                    <th style='padding: 8px; border-top: 1px solid #ddd; text-align: left;'>Total Budget Amount:</th>
                                    <td style='padding: 8px; border-top: 1px solid #ddd;'>{totalAmount}</td>
                                </tr>
                            </tbody>
                            </table>
                        </main>
                      <footer style='margin-top: 1.5rem;'>
                            <p>You can log in to the EPR System via Portal to review and approve/reject by clicking the 
			                <ul>
				                <li>
					                <a href='https://scis.trakindo.co.id/EPR/ApprovalPurchaseRequest/{requestNumber}' style='color: #007BFF; text-decoration: none;'>EPR</a>.
				                </li>
				                <li>
					                <a href='{baseUrl}/Middleware-Frontend/task' style='color: #007BFF; text-decoration: none;'>Centralized Web (My Task)</a>.
				                </li>
			                </ul>
			                </p>
                            <p>Thank You</p>
                            <p><strong>Workflow Automation</strong></p>
                        </footer>
                    </div>
                </body>
                </html>
                ";
            }
            else
            {
                return $@"
                <!DOCTYPE html>
                <html lang='en'>
                <head>
                    <meta charset='UTF-8'>
                    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
                    <title>Email Notification</title>
                </head>
                <body style='font-family: Arial, sans-serif; background-color: #f7f7f7; padding: 30px;'>
                    <div style='max-width: 600px; margin: 0 auto; background-color: #ffffff; padding: 20px; border-radius: 5px; box-shadow: 0px 0px 10px rgba(0,0,0,0.1);'>
                        <header>
                            <img src='https://trakindo.co.id/cfind/convert/webp/thumb/images/dev/cover_w200_h53_logo.png.webp' alt='Company Logo' style='max-width: 180px; display: block;'>
                            <h2 style='text-align: center; margin-top: 3rem; margin-bottom: 3rem;'>e-PR Approval Notification</h2>
                        </header>
                        <main>
                            <p>Dear e-PR Approver,</p>
                            <p>Please be informed that you have a new electronic Purchase Request that requires your approval.</p>
                            <p style='margin-top: 1.5rem;'>Here is the overview of the Purchase Request:</p>
                            <table style='width: 100%; border-collapse: collapse; margin-bottom: 20px;'>
                            <tbody>
                                <tr>
                                    <th style='width: 200px; padding: 8px; border-top: 1px solid #ddd; text-align: left;'>e-PR #:</th>
                                    <td style='padding: 8px; border-top: 1px solid #ddd;'>{requestNumber}</td>
                                </tr>
                                <tr>
                                    <th style='padding: 8px; border-top: 1px solid #ddd; text-align: left;'>Requestor Name:</th>
                                    <td style='padding: 8px; border-top: 1px solid #ddd;'>{requestorName}</td>
                                </tr>
                                <tr>
                                    <th style='padding: 8px; border-top: 1px solid #ddd; text-align: left;'>PR Purpose:</th>
                                    <td style='padding: 8px; border-top: 1px solid #ddd;'>{PrPurpose}</td>
                                </tr>
                                <tr>
                                    <th style='padding: 8px; border-top: 1px solid #ddd; text-align: left;'>Material/Service Description:</th>
                                    <td style='padding: 8px; border-top: 1px solid #ddd;'>{description}</td>
                                </tr>
                                <tr>
                                    <th style='padding: 8px; border-top: 1px solid #ddd; text-align: left;'>Qty:</th>
                                    <td style='padding: 8px; border-top: 1px solid #ddd;'>{quantity}</td>
                                </tr>
                                <tr>
                                    <th style='padding: 8px; border-top: 1px solid #ddd; text-align: left;'>Total Budget Amount:</th>
                                    <td style='padding: 8px; border-top: 1px solid #ddd;'>{totalAmount}</td>
                                </tr>
                            </tbody>
                            </table>
                        </main>
                        <footer style='margin-top: 1.5rem;'>
                            <p>You can log in to the EPR System via Portal to review and approve/reject by clicking the 
			                <ul>
				                <li>
					                <a href='https://scis.trakindo.co.id/EPR/ApprovalPurchaseRequest/{requestNumber}' style='color: #007BFF; text-decoration: none;'>EPR</a>.
				                </li>
				                <li>
					                <a href='{baseUrl}/Middleware-Frontend/task' style='color: #007BFF; text-decoration: none;'>Centralized Web (My Task)</a>.
				                </li>
			                </ul>
			                </p>
                            <p>Thank You</p>
                            <p><strong>Workflow Automation</strong></p>
                        </footer>
                    </div>
                </body>
                </html>
                ";
            }
        }
    }
}
