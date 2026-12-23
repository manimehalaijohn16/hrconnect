using Eng360Web.Models.Repository.Interface;
using Eng360Web.Models.Service.Imp;
using Eng360Web.Models.Service.Interface;
using Eng360Web.Models.Utility;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using NLog;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;


public class MailService
{

    private readonly EmailSettings _emailSettings;
    Logger logger = LogManager.GetCurrentClassLogger();

    public MailService()
    {
        _emailSettings = new EmailSettings();
    }
    public static void SendBirthdayReminderToHR()
    {
        try
        {
            var today = DateTime.Today;
            var repository = new EmployeeRepository();
            var service = new EmployeeServices(repository);

            // ✅ Get active employees
            var employees = service.getAllEmployees()
                                   .Where(e => e.IsActive == 1)
                                   .ToList();

            // ✅ Get HR email (first one or multiple if needed)
            var hrmail = service.getAllEmployees()
                                .Where(e => e.GroupID == 1030 && e.IsActive == 1)
                                .Select(e => e.eng_address_master.Email)
                                .FirstOrDefault();

            var employeesMail = service.getAllEmployees()
                                .Where(a => a.IsActive == 1)
                                .Select(a => a.eng_address_master.Email).ToList();

            // ✅ Find today’s birthdays
            var todaysBirthdays = employees
                                   .Where(emp =>
                                   {
                                       if (string.IsNullOrEmpty(emp.DoB))
                                           return false;

                                       DateTime dob;
                                       if (!DateTime.TryParse(emp.DoB, out dob))
                                           return false;

                                       return dob.Month == today.Month && dob.Day == today.Day;
                                   })
                                   .ToList();

            // 🚨 Only send if we actually have birthdays
            if (todaysBirthdays.Any() && !string.IsNullOrEmpty(hrmail))
            {
                string body = $@"
                            <h2 style='color:#2d89ef;'>🎉 Birthday Reminder - {today:dd/MM/yyyy} 🎉</h2>
                            <p>Dear Team,</p>
                            <p>We’re excited to share that the following employees are celebrating their birthday today:</p>
                            <ul style='font-size:14px; line-height:1.6;'>
                            ";

                foreach (var emp in todaysBirthdays)

                {
                    var dob = Convert.ToDateTime(emp.DoB);
                    body += $"<li><b>{emp.FullName}</b> 🎂 ({dob:dd/MM/yyyy})</li>";
                }

                body += @"
                            </ul>
                            <hr>
                            <p style='color:#444;'>✅ Let’s celebrate our employees and boost morale!</p>
                            <p style='font-size:12px;color:#999;'>This is an automated reminder from SmartDigitalBuild360.</p>
                            ";

                var mailService = new MailService();
                mailService.SendMailUsingMailKit(hrmail, "🎂 Birthday Reminder", body, employeesMail, true);
            }
        }
        catch (Exception ex)
        {
            // Log error here
            ExceptionHelper.LogExceptionToDB("BirthdayReminder", "SendBirthdayReminderToHR", ex);
            throw;
        }
    }




    public bool SendMailUsingMailKit(string toEmail, string subject, string body, List<string> ccEmails = null, bool isHtml = false)
    {
        try
        {
            var message = new MimeMessage();
            var displayName = string.IsNullOrWhiteSpace(_emailSettings.SmtpDisplayName) ? "CyberVault Admin" : _emailSettings.SmtpDisplayName;

            // From
            message.From.Add(new MailboxAddress(displayName, _emailSettings.SmtpFrom));
            // To
            message.To.Add(MailboxAddress.Parse(toEmail));

            // CC (if any)
            if (ccEmails != null)
            {
                foreach (var cc in ccEmails)
                {
                    message.Cc.Add(MailboxAddress.Parse(cc));
                }
            }

            message.Subject = subject;

            // Body
            message.Body = new TextPart(isHtml ? "html" : "plain")
            {
                Text = body
            };

            using (var client = new SmtpClient())
            {
                client.ServerCertificateValidationCallback = (s, c, h, e) => true;

                client.Connect(_emailSettings.SmtpHost, _emailSettings.SmtpPort, SecureSocketOptions.StartTls);
                client.Authenticate(_emailSettings.SmtpUsername, _emailSettings.SmtpPassword);

                client.Send(message);
                client.Disconnect(true);
            }

            return true;
        }
        catch (Exception ex)
        {
            // Log error as needed
            Console.WriteLine(ex.ToString());
            return false;
        }
    }






    public bool SendPaySlipUsingMailKit(string toEmail, string subject, string body, byte[] pdfBytes, List<string> ccEmails = null)
    {
        try
        {
            var message = new MimeMessage();

            var displayName = string.IsNullOrWhiteSpace(_emailSettings.SmtpDisplayName) ? "CyberVault Admin" : _emailSettings.SmtpDisplayName;

            // From
            message.From.Add(new MailboxAddress(displayName, _emailSettings.SmtpFrom));

            // To
            message.To.Add(MailboxAddress.Parse(toEmail));

            // CC (if any)
            if (ccEmails != null)
            {
                foreach (var cc in ccEmails)
                {
                    message.Cc.Add(MailboxAddress.Parse(cc));
                }
            }

            message.Subject = subject;

            // Create PDF attachment
            var attachment = new MimePart("application", "pdf")
            {
                Content = new MimeContent(new MemoryStream(pdfBytes), ContentEncoding.Default),
                ContentDisposition = new ContentDisposition(ContentDisposition.Attachment),
                ContentTransferEncoding = ContentEncoding.Base64,
                FileName = subject + ".pdf"
            };

            // Build message body
            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = body
            };
            bodyBuilder.Attachments.Add(attachment);

            message.Body = bodyBuilder.ToMessageBody();

            using (var client = new SmtpClient())
            {
                client.ServerCertificateValidationCallback = (s, c, h, e) => true;

                // Connect using explicit TLS
                client.Connect(_emailSettings.SmtpHost, _emailSettings.SmtpPort, SecureSocketOptions.StartTls);

                // Use API key if configured (SendGrid-style)
                if (_emailSettings.SmtpUsername == "apikey")
                {
                    client.Authenticate("apikey", _emailSettings.SmtpPassword); // _SmtpPassword = actual SendGrid API key
                }
                else
                {
                    client.Authenticate(_emailSettings.SmtpUsername, _emailSettings.SmtpPassword);
                }

                client.Send(message);
                client.Disconnect(true);
            }

            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error sending payslip: " + ex);
            return false;
        }
    }

}


