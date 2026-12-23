using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.tool.xml;
using HtmlAgilityPack;
using System.IO;
using iTextSharp.text.html.simpleparser;
using MailKit.Security;
using MimeKit;
using NLog;
using SendGrid.Helpers.Mail;
using System;
using System.Collections.Generic;
using MailKit.Net.Smtp;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Configuration;
using System.Net.Mail;
using System.Net.Mime;
using System.Text;
using System.Threading.Tasks;
using System.Web.Configuration;




using Attachment = System.Net.Mail.Attachment;


namespace Eng360Web.Models.Utility
{
    public static class AppSettings
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();

        private static string DateTimeFormat = "DateTimeFormat";
        private static string MAIL_SETTINGS_SECTION = "system.net/mailSettings";
        //private static string DEFAULT_FROM_MAIL_ADDRESS = ConfigurationManager.AppSettings["defaultEmail"];
        private static string DEFAULT_FROM_MAIL_ADDRESS = ConfigurationManager.AppSettings["defaultFrom"];
        private static string WEB_CONFIG_FILE = "~\\Web.config";
        private static string MAIL_SETTINGS_STS = "mailSettings/sts";

        //private static string DEFAULT_FROM = ConfigurationManager.AppSettings["defaultFrom"];



        public static string GetDateFormat()
        {
            return ConfigurationManager.AppSettings[DateTimeFormat];
        }

        public static void sendEmailPaySlip(string subject, string body, string toEmailAddress, string attachments, byte[] pdfStream)
        {
            MailMessage mail = new MailMessage();
            try
            {
                mail.IsBodyHtml = true;
                //mail.BodyEncoding = System.Text.Encoding.UTF8;
                mail.BodyEncoding = Encoding.GetEncoding(1252);

                //htmlBody is a string containing the entire body text
                var htmlView = AlternateView.CreateAlternateViewFromString(body, new System.Net.Mime.ContentType("text/html"));
                //This does the trick
                htmlView.ContentType.CharSet = Encoding.UTF8.WebName;
                mail.AlternateViews.Add(htmlView);
                var mConfigurationFile = WebConfigurationManager.OpenWebConfiguration(WEB_CONFIG_FILE);
                //MailSettingsSectionGroup mMailSettings = mConfigurationFile.GetSectionGroup(MAIL_SETTINGS_SECTION) as MailSettingsSectionGroup;
                SmtpSection smtpSection = (SmtpSection)ConfigurationManager.GetSection(MAIL_SETTINGS_STS);

                MemoryStream ms = new MemoryStream(pdfStream);
                // Email attachment
                Attachment emailAttachment = new Attachment(ms, new System.Net.Mime.ContentType("application/pdf"));
                emailAttachment.ContentDisposition.FileName = subject + ".pdf";

                //set the addresses
                if (smtpSection != null)
                {
                    mail.From = new MailAddress(smtpSection.From, "STS Admin");
                }
                else
                {
                    mail.From = new MailAddress(DEFAULT_FROM_MAIL_ADDRESS, "STS Admin");
                }
                string[] TOId = toEmailAddress.Split(';');
                foreach (string TOEmail in TOId)
                {
                    mail.To.Add(new MailAddress(TOEmail)); //Adding Multiple To email Id
                }

                //string[] CCId = ccEmailAddress.Split(',');
                //foreach (string CCEmail in CCId)
                //{
                //    mail.CC.Add(new MailAddress(CCEmail)); //Adding Multiple CC email Id
                //}
                string[] AttId = attachments.Split(',');
                //foreach (string attach in AttId)
                //{
                //    if(attach != "" && attach != null)
                //    mail.Attachments.Add(new Attachment(attach)); //Adding Multiple Attachements
                //}
                mail.Attachments.Add(emailAttachment); //Adding Multiple Attachements
                mail.Subject = subject;
                //AlternateView plainView = AlternateView.CreateAlternateViewFromString(body, null, "text/plain");
                //mail.AlternateViews.Add(plainView);
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls
                                      | SecurityProtocolType.Tls11
                                      | SecurityProtocolType.Tls12;
                //DEFAULT_FROM = "STS Admin";
                //using (SmtpClient client = new SmtpClient(smtpSection.Network.Host, smtpSection.Network.Port))
                //{
                //    //var emailuser = ConfigurationManager.AppSettings["sEmailuser"];
                //    //var emailpass = ConfigurationManager.AppSettings["sEmailpass"];
                //    client.Credentials = new System.Net.NetworkCredential(smtpSection.Network.UserName, smtpSection.Network.Password);
                //    client.EnableSsl = true;

                //    client.Send(mail);
                //}
                //}
                string apiKey = ConfigurationManager.AppSettings["SendGridApiKey"] ?? "";
                using (System.Net.Mail.SmtpClient smtpClient = new System.Net.Mail.SmtpClient("smtp.sendgrid.net", 587))
                {
                    smtpClient.Credentials = new NetworkCredential("apikey", apiKey);
                    smtpClient.Send(mail);
                }

            }
            catch (Exception ex)
            {
                logger.Error("Error occured in SendMail():");
                logger.Error(ex.Message);
                logger.Error(ex.StackTrace);
                throw ex;

            }
            finally
            {
                mail.Dispose();
            }
        }


        public static void sendEmail(string subject, string body, string toEmailAddress, string ccEmailAddress)
        {

            MailMessage mail = new MailMessage();

            try
            {
                mail.IsBodyHtml = true;
                //mail.BodyEncoding = System.Text.Encoding.UTF8;
                mail.BodyEncoding = Encoding.GetEncoding(1252);

                //htmlBody is a string containing the entire body text
                var htmlView = AlternateView.CreateAlternateViewFromString(body, new System.Net.Mime.ContentType("text/html"));
                //This does the trick
                htmlView.ContentType.CharSet = Encoding.UTF8.WebName;
                mail.AlternateViews.Add(htmlView);
                var mConfigurationFile = WebConfigurationManager.OpenWebConfiguration(WEB_CONFIG_FILE);
                //MailSettingsSectionGroup mMailSettings = mConfigurationFile.GetSectionGroup(MAIL_SETTINGS_SECTION) as MailSettingsSectionGroup;
                SmtpSection smtpSection = (SmtpSection)ConfigurationManager.GetSection(MAIL_SETTINGS_STS);

                //set the addresses
                //if (mMailSettings != null)

                if (smtpSection != null)
                {
                    mail.From = new MailAddress(smtpSection.From, "STS Admin");
                }
                else
                {
                    mail.From = new MailAddress(DEFAULT_FROM_MAIL_ADDRESS, "STS Admin");
                }

                string[] TOId = toEmailAddress.Split(';');
                foreach (string TOEmail in TOId)
                {
                    mail.To.Add(new MailAddress(TOEmail)); //Adding Multiple To email Id
                }
                //mail.To.Add(toEmailAddress);


                string[] CCId = ccEmailAddress.Split(',');

                foreach (string CCEmail in CCId)
                {
                    mail.CC.Add(new MailAddress(CCEmail)); //Adding Multiple CC email Id
                }

                //if (attachments != "Reminder")
                //{
                //    string[] AttId = attachments.Split(';');
                //    foreach (string attach in AttId)
                //    {
                //        if (attach != "" && attach != null)
                //            mail.Attachments.Add(new Attachment(attach)); //Adding Multiple Attachements
                //    }
                //}


                // mail.Attachments.Add(emailAttachment); //Adding Multiple Attachements
                // mail.Attachments.Add(new Attachment("F:\\Proj-Pandees\\EBI\\BuildInspect_UITest\\BuildInspect\\images\\CLPdfFiles\\CL_1.pdf"));

                mail.Subject = subject;

                //if (attachments == "Reminder")
                //{
                //    AlternateView plainView = AlternateView.CreateAlternateViewFromString(body, null, "text/html");
                //    mail.AlternateViews.Add(plainView);
                //}
                //else
                //{
                //    AlternateView plainView = AlternateView.CreateAlternateViewFromString(body, null, "text/plain");
                //    mail.AlternateViews.Add(plainView);
                //}
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls
                                      | SecurityProtocolType.Tls11
                                      | SecurityProtocolType.Tls12;
                //DEFAULT_FROM = "STS Admin";
                //using (SmtpClient client = new SmtpClient(smtpSection.Network.Host, smtpSection.Network.Port))
                //{
                //    //var emailuser = ConfigurationManager.AppSettings["sEmailuser"];
                //    //var emailpass = ConfigurationManager.AppSettings["sEmailpass"];

                //    client.Credentials = new System.Net.NetworkCredential(smtpSection.Network.UserName, smtpSection.Network.Password);

                //    client.EnableSsl = true;




                //    client.Send(mail);
                //}
                //}
                string apiKey = ConfigurationManager.AppSettings["SendGridApiKey"] ?? "";
                using (System.Net.Mail.SmtpClient smtpClient = new System.Net.Mail.SmtpClient("smtp.sendgrid.net", 587))
                {
                    smtpClient.Credentials = new NetworkCredential("apikey", apiKey);
                    smtpClient.Send(mail);
                }
            }
            catch (Exception ex)
            {

                logger.Error("Error occured in SendMail():");
                logger.Error(ex.Message);
                logger.Error(ex.StackTrace);
                throw ex;


            }
            finally
            {
                mail.Dispose();
            }
        }
        public static void sendEmailPassword(string subject, string body, string toEmailAddress)
        {

            MailMessage mail = new MailMessage();
            logger.Info("check 1");
            try
            {
                mail.IsBodyHtml = true;
                //mail.BodyEncoding = System.Text.Encoding.UTF8;
                mail.BodyEncoding = Encoding.GetEncoding(1252);
                logger.Info("check 2");
                //htmlBody is a string containing the entire body text
                var htmlView = AlternateView.CreateAlternateViewFromString(body, new System.Net.Mime.ContentType("text/html"));
                //This does the trick
                htmlView.ContentType.CharSet = Encoding.UTF8.WebName;
                logger.Info("check 3");
                mail.AlternateViews.Add(htmlView);
                logger.Info("check 4");
                var mConfigurationFile = WebConfigurationManager.OpenWebConfiguration(WEB_CONFIG_FILE);
                //MailSettingsSectionGroup mMailSettings = mConfigurationFile.GetSectionGroup(MAIL_SETTINGS_SECTION) as MailSettingsSectionGroup;
                logger.Info("check 5");
                SmtpSection smtpSection = (SmtpSection)ConfigurationManager.GetSection(MAIL_SETTINGS_STS);
                logger.Info("check 6");
                //set the addresses
                //if (mMailSettings != null)

                if (smtpSection != null)
                {
                    mail.From = new MailAddress(smtpSection.From, "STS Admin");
                    logger.Info("check 7");
                }
                else
                {
                    mail.From = new MailAddress(DEFAULT_FROM_MAIL_ADDRESS, "STS Admin");
                    logger.Info("check 8");
                }

                string[] TOId = toEmailAddress.Split(';');
                logger.Info("check 9");
                foreach (string TOEmail in TOId)
                {
                    mail.To.Add(new MailAddress(TOEmail)); //Adding Multiple To email Id
                }
                //DEFAULT_FROM = "STS Admin";
                //mail.To.Add(toEmailAddress);


                //string[] CCId = ccEmailAddress.Split(',');

                //foreach (string CCEmail in CCId)
                //{
                //    mail.CC.Add(new MailAddress(CCEmail)); //Adding Multiple CC email Id
                //}

                //if (attachments != "Reminder")
                //{
                //    string[] AttId = attachments.Split(';');
                //    foreach (string attach in AttId)
                //    {
                //        if (attach != "" && attach != null)
                //            mail.Attachments.Add(new Attachment(attach)); //Adding Multiple Attachements
                //    }
                //}


                // mail.Attachments.Add(emailAttachment); //Adding Multiple Attachements
                // mail.Attachments.Add(new Attachment("F:\\Proj-Pandees\\EBI\\BuildInspect_UITest\\BuildInspect\\images\\CLPdfFiles\\CL_1.pdf"));

                mail.Subject = subject;
                logger.Info("check 9");
                //if (attachments == "Reminder")
                //{
                //    AlternateView plainView = AlternateView.CreateAlternateViewFromString(body, null, "text/html");
                //    mail.AlternateViews.Add(plainView);
                //}
                //else
                //{
                //    AlternateView plainView = AlternateView.CreateAlternateViewFromString(body, null, "text/plain");
                //    mail.AlternateViews.Add(plainView);
                //}
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls
                                      | SecurityProtocolType.Tls11
                                      | SecurityProtocolType.Tls12;
                logger.Info("check 10");

                //using (SmtpClient client = new SmtpClient(smtpSection.Network.Host, smtpSection.Network.Port))
                //{
                //    //var emailuser = ConfigurationManager.AppSettings["sEmailuser"];
                //    //var emailpass = ConfigurationManager.AppSettings["sEmailpass"];

                //    client.Credentials = new System.Net.NetworkCredential(smtpSection.Network.UserName, smtpSection.Network.Password);

                //    client.EnableSsl = true;


                //    logger.Info("check 11");


                //    client.Send(mail);
                //}
                //}
                string apiKey = ConfigurationManager.AppSettings["SendGridApiKey"] ?? "";
                using (System.Net.Mail.SmtpClient smtpClient = new System.Net.Mail.SmtpClient("smtp.sendgrid.net", 587))
                {
                    smtpClient.Credentials = new NetworkCredential("apikey", apiKey);
                    smtpClient.Send(mail);
                }
            }
            catch (Exception ex)
            {

                logger.Error("Error occured in SendMail():");
                logger.Error(ex.Message);
                logger.Error(ex.StackTrace);
                throw ex;


            }
            finally
            {
                mail.Dispose();
            }
        }
       


        public static async Task sendEmailPassword1(string subject, string body, string toEmailAddress)
        {
            try
            {
                var fromEmail = "stsadmin@cybervault.uk";
                var fromName = "STS Admin";
                var host = "smtpout.secureserver.net";
                var port = 465;
                var username = "stsadmin@cybervault.uk";
                var password = "STSAdminCIT@2022";

                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(fromName, fromEmail));

                var tos = toEmailAddress
                    .Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(email => MailboxAddress.Parse(email.Trim()));

                message.To.AddRange(tos);
                message.Subject = subject;

                var builder = new BodyBuilder { HtmlBody = body };
                message.Body = builder.ToMessageBody();

                using (var smtp = new MailKit.Net.Smtp.SmtpClient())
                {
                    await smtp.ConnectAsync(host, port, SecureSocketOptions.SslOnConnect);
                    await smtp.AuthenticateAsync(username, password);
                    await smtp.SendAsync(message);
                    await smtp.DisconnectAsync(true);
                }
            }
            catch (Exception ex)
            {
                logger.Error("MailKit Send Error: " + ex.Message);
                logger.Error(ex.StackTrace);
                throw;
            }
        }


        

        public static MemoryStream ConvertHTMLToPDF(string htmlContent)
        {
            try
            {
                logger.Info("");
                if (string.IsNullOrWhiteSpace(htmlContent))
                {
                    htmlContent = "<html><body><p>No content available.</p></body></html>";
                }

                MemoryStream ms = new MemoryStream();

                using (var doc = new iTextSharp.text.Document(PageSize.A4))
                {
                    var writer = PdfWriter.GetInstance(doc, ms);
                    writer.CloseStream = false;

                    doc.Open();

                    bool contentAdded = false;

                    try
                    {
                        using (var htmlWorker = new HtmlWorkerExtended(doc))
                        using (var sr = new StringReader(htmlContent))
                        {
                            htmlWorker.Parse(sr);
                            contentAdded = writer.PageNumber > 0;
                        }
                    }
                    catch
                    {
                        contentAdded = false; // Parsing failed
                    }

                    if (!contentAdded)
                    {
                        doc.NewPage();
                        doc.Add(new Paragraph("No content could be rendered from the provided HTML."));
                    }

                    doc.Close();
                }

                ms.Position = 0;
                return ms;
            }
            catch (Exception excep)
            {
                logger.Error(excep.StackTrace + "\n\n" + excep.Message);
                return null;
            }
        }



        



        public static void getWorkTimeHours(decimal nwh, decimal wwh, decimal lbh, string startTime, string endTime, bool wehFlag, bool lbFlag, out decimal workHours, out decimal otHours)
        {
            var normal_work_hours = nwh;
            var weekend_work_hours = wwh;
            var lunch_break_hours = lbh;
            decimal normal_ot_work_hours = normal_work_hours;
            decimal weekend_ot_work_hours = weekend_work_hours;

            TimeSpan workhours = Convert.ToDateTime(endTime) - Convert.ToDateTime(startTime);

            var totWorkHours = Convert.ToDecimal(workhours.TotalHours);

            if (wehFlag)
            {
                normal_work_hours = wwh;

            }

            if (totWorkHours <= normal_work_hours)
            {
                workHours = totWorkHours;
                otHours = 0;
            }
            else
            {
                if (lbFlag)
                {
                    workHours = normal_work_hours;
                    otHours = totWorkHours - normal_work_hours - lunch_break_hours;

                }
                else
                {
                    workHours = normal_work_hours;
                    otHours = totWorkHours - normal_work_hours;
                }

            }

            //if (wehFlag)
            //{

            //    if (totWorkHours >= weekend_work_hours)
            //    {
            //        workHours = weekend_work_hours;
            //        otHours = totWorkHours - weekend_ot_work_hours;
            //        if (otHours < 0)
            //            otHours = 0;
            //    }
            //    else
            //    {
            //        workHours = totWorkHours;
            //        otHours = 0;
            //    }


            //}
            //else
            //{
            //    if (totWorkHours >= normal_work_hours)
            //    {
            //        workHours = normal_work_hours;
            //        otHours = totWorkHours - normal_ot_work_hours;
            //        if (otHours < 0)
            //            otHours = 0;
            //    }
            //    else
            //    {
            //        workHours = totWorkHours;
            //        otHours = 0;
            //    }

            //}

        }


        public static string NumberToCurrencyText(decimal number, MidpointRounding midpointRounding)
        {
            // Round the value just in case the decimal value is longer than two digits
            number = decimal.Round(number, 2, midpointRounding);

            string wordNumber = string.Empty;

            // Divide the number into the whole and fractional part strings
            string[] arrNumber = number.ToString().Split('.');

            // Get the whole number text
            long wholePart = long.Parse(arrNumber[0]);
            string strWholePart = NumberToText(wholePart);

            // For amounts of zero dollars show 'No Dollars...' instead of 'Zero Dollars...'
            //wordNumber = (wholePart == 0 ? "No" : strWholePart) + (wholePart == 1 ? " Singapore Dollar and " : " Singapore Dollars and ");
            // wordNumber = (wholePart == 0 ? "No" : strWholePart) + (wholePart == 1 ? " and " : " and ");

            wordNumber = (wholePart == 0 ? "No" : strWholePart) + (wholePart == 1 ? " " : " "); ;

            // If the array has more than one element then there is a fractional part otherwise there isn't
            // just add 'No Cents' to the end
            if (arrNumber.Length > 1)
            {
                // If the length of the fractional element is only 1, add a 0 so that the text returned isn't,
                // 'One', 'Two', etc but 'Ten', 'Twenty', etc.
                long fractionPart = long.Parse((arrNumber[1].Length == 1 ? arrNumber[1] + "0" : arrNumber[1]));
                string strFarctionPart = NumberToText(fractionPart);
                //wordNumber += (fractionPart == 0 ? " No " : strFarctionPart) + (fractionPart == 1 ? " Cent" : " Cents");

                if (fractionPart != 0)
                    wordNumber += " and " + (fractionPart == 0 ? "" : strFarctionPart) + (fractionPart == 1 ? " Cent" : " Cents");
            }
            else
                wordNumber += "";
            //wordNumber += "No Cents";

            return wordNumber;
        }


        public static string NumberToText(long number)
        {
            StringBuilder wordNumber = new StringBuilder();

            string[] powers = new string[] { "Thousand ", "Million ", "Billion " };
            string[] tens = new string[] { "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety" };
            string[] ones = new string[] { "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten",
                                       "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eighteen", "Nineteen" };

            if (number == 0) { return "Zero"; }
            if (number < 0)
            {
                wordNumber.Append("Negative ");
                number = -number;
            }

            long[] groupedNumber = new long[] { 0, 0, 0, 0 };
            int groupIndex = 0;

            while (number > 0)
            {
                groupedNumber[groupIndex++] = number % 1000;
                number /= 1000;
            }

            for (int i = 3; i >= 0; i--)
            {
                long group = groupedNumber[i];

                if (group >= 100)
                {
                    wordNumber.Append(ones[group / 100 - 1] + " Hundred ");
                    group %= 100;

                    if (group == 0 && i > 0)
                        wordNumber.Append(powers[i - 1]);
                }

                if (group >= 20)
                {
                    if ((group % 10) != 0)
                        wordNumber.Append(tens[group / 10 - 2] + " " + ones[group % 10 - 1] + " ");
                    else
                        wordNumber.Append(tens[group / 10 - 2] + " ");
                }
                else if (group > 0)
                    wordNumber.Append(ones[group - 1] + " ");

                if (group != 0 && i > 0)
                    wordNumber.Append(powers[i - 1]);
            }

            return wordNumber.ToString().Trim();
        }

        internal static void sendEmail(string sub, string body, string to)
        {
            throw new NotImplementedException();
        }
    }


}



public class EmailSettings
{
    public string SmtpHost => ConfigurationManager.AppSettings["SmtpHost"];
    public int SmtpPort => int.Parse(ConfigurationManager.AppSettings["SmtpPort"]);
    public string SmtpUsername => ConfigurationManager.AppSettings["SmtpUser"];
    public string SmtpPassword => ConfigurationManager.AppSettings["SmtpPass"];
    public string SmtpFrom => ConfigurationManager.AppSettings["SmtpFrom"];
    public string SmtpDisplayName => ConfigurationManager.AppSettings["SmtpDisplayName"];
}

public class HtmlWorkerExtended : HTMLWorker
{
    public HtmlWorkerExtended(IDocListener document)
        : base(document)
    {

    }
    public override void StartElement(string tag, IDictionary<string, string> str)
    {
        if (tag.Equals("newpage"))
            document.Add(Chunk.NEXTPAGE);
        else
        {
            if (!tag.ToLower().Trim().Equals("hr"))
                base.StartElement(tag, str);
        }

    }

}
