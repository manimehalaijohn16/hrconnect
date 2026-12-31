using Eng360Web.Models.Service.Imp;
using Eng360Web.Models.Service.Interface;
using Eng360Web.Models.Utility;
using Eng360Web.Models.ViewModel;
using NLog;
using System;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using System.Web.Security;
namespace Eng360Web.Controllers
{
    public class LoginController : SuperBaseController
    {
        private readonly IUserServices userService;
        private readonly ICompanyServices companyService;
        Logger logger = LogManager.GetCurrentClassLogger();

        /// <summary>
        /// Initializes the controller.
        /// </summary>
        /// <param name="_userService"></param>
        public LoginController(IUserServices _userService, ICompanyServices _companyService)
        {
            userService = _userService;
            companyService = _companyService;

        }

        // GET: Login
        public ActionResult Index()
        {
            if (Request.IsAuthenticated)
            {
                FormsAuthentication.SignOut();
                Session.Clear();
            }
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult Index(LoginViewModel model, string returnUrl)
        {
            // Log entry point for debugging
            logger.Info("trace0:");

            // Validate the user's credentials (supports PBKDF2-SHA256 and transparent legacy AES migration)
            var returnUser = userService.ValidateUserLogin(model.UserName, model.Password);
            logger.Info("trace4s:");

            // Retrieve company details
            var company = companyService.getCompany();
            logger.Info("trace5s:");

            // If user credentials are valid
            if (returnUser != null && returnUser.UserID > 0)
            {
                logger.Info("trace2:");

                // Check if the user account is active
                if (returnUser.IsActive == 1)
                {
                    logger.Info("trace3:");

                    // Set authentication cookie
                    FormsAuthentication.SetAuthCookie(returnUser.UserName, false);

                    // Store user-specific data in session
                    AppSession.SetCurrentUserId(returnUser.UserID);
                    AppSession.SetCurrentUserGroup(returnUser.GroupID ?? default(int));
                    AppSession.SetCurrentUserName(returnUser.DisplayName);
                    AppSession.SetCompanyDetail(company);

                    // Redirect to home page on successful login
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    // If account is inactive, show specific error
                    logger.Info("trace4:");
                    model.StatusFlag = 2;
                    return View(model);
                }
            }

            // If login fails, show generic login failure
            logger.Info("trace5:");
            model.StatusFlag = 1;
            return View(model);
        }

        public static string GetRandomPassword(int length)
        {
            const string chars = "0123456789";
            byte[] data = new byte[length];
            using (var rng = new System.Security.Cryptography.RNGCryptoServiceProvider())
            {
                rng.GetBytes(data);
            }
            StringBuilder sb = new StringBuilder(length);
            for (int i = 0; i < length; i++)
            {
                sb.Append(chars[data[i] % chars.Length]);
            }
            return sb.ToString();
        }

        public ActionResult ForgotPassword()
        {

            return View();
        }
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult ForgotPassword(ForgotPasswordViewModel model)
        {
            // Retrieve the user from the database based on the entered email (used as username here)
            var returnUser = userService.getAllUsers().Where(a => a.UserName == model.Email).SingleOrDefault();

            // Set the length of the OTP to be generated
            var length = 6;

            if (returnUser != null)
            {
                // Check if the user account is active
                if (returnUser.IsActive == 1)
                {
                    // Set flag to indicate valid user
                    model.flag = 1;

                    // Generate a cryptographically random numeric OTP
                    string otp = GetRandomPassword(length);

                    // Update user entity with OTP and generation time
                    returnUser.Otp = otp;
                    returnUser.UserName = model.Email;
                    returnUser.Otp_generate_time = DateTime.Now;
                    Session["ResetPasswordEmail"] = returnUser.UserName;
                    Session["OtpAttempts"] = 0;
                    Session.Remove("OtpVerifiedUser");
                    Session.Remove("OtpVerifiedAt");

                    // Prepare email content
                    var sub = "";
                    var to = "";
                    // var cc = ""; // optional: can be used for carbon copy
                    var body = "";

                    // Set subject and recipient
                    sub = sub + "Reset Password For: " + returnUser.UserName;
                    var cpy = "Smart Timesheet System Admin"; // sender display name
                    to = model.Email;

                    // Construct email body with OTP and security instructions
                    body = body + "<div>Hey there,</div><br>";
                    body = body + "<div>Need to reset your password?</div><br>";
                    body = body + "<div>Use your secret OTP!</div><br>";
                    body = body + "<div>" + otp + "</div><br>";
                    body = body + "<div>This OTP is only valid for the next 10 mins  </div><br>";
                    body = body + "<div>If you did not forget your password, you can ignore this email.<div>";
                    body = body + " **Please don't reply to this email and this is auto generated email from system.** ";

                    // Send the OTP email to the user
                    AppSettings.sendEmailPassword(sub, body, to);

                    // Save the updated user details with the new OTP
                    var result = userService.SaveUser(returnUser);

                    // Redirect to OTP entry page
                    return RedirectToAction("OTP", "Login");
                }
                else
                {
                    // Set flag for inactive user
                    model.flag = 2;
                    return View(model);
                }
            }
            else
            {
                // Set flag for user not found
                model.flag = 3;
                return View(model);
            }

            // Fallback view return (though logically unreachable due to return paths above)
            return View();
        }

        public ActionResult OTP()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult OTP(ForgotPasswordViewModel model)
        {
            int attempts = Session["OtpAttempts"] != null ? Convert.ToInt32(Session["OtpAttempts"]) : 0;
            if (attempts >= 5)
            {
                model.PasswordFlag = 2;
                return View(model);
            }

            string sessionEmail = Session["ResetPasswordEmail"] as string;
            if (string.IsNullOrWhiteSpace(model.Otp))
            {
                model.PasswordFlag = 1;
                return View(model);
            }

            // Bind OTP lookup to the initiating user session when available
            var returnUser = !string.IsNullOrWhiteSpace(sessionEmail)
                ? userService.getAllUsers().SingleOrDefault(a => a.UserName == sessionEmail && a.Otp == model.Otp)
                : userService.getAllUsers().SingleOrDefault(a => a.Otp == model.Otp);

            if (returnUser != null && returnUser.Otp_generate_time.HasValue)
            {
                DateTime otptime = DateTime.Now;
                var diff = otptime - returnUser.Otp_generate_time.Value;

                // Proceed only if OTP is within the strict 10-minute total window
                if (diff.TotalMinutes >= 0 && diff.TotalMinutes < 10)
                {
                    Session["OtpVerifiedUser"] = returnUser.UserName;
                    Session["OtpVerifiedAt"] = DateTime.UtcNow;
                    Session.Remove("OtpAttempts");
                    return RedirectToAction("ResetPassword", "Login");
                }
                else
                {
                    model.PasswordFlag = 2;
                }
            }
            else
            {
                Session["OtpAttempts"] = attempts + 1;
                model.PasswordFlag = 1;
            }

            return View(model);
        }



        public ActionResult ResetPassword()
        {
            var verifiedUser = Session["OtpVerifiedUser"] as string;
            if (string.IsNullOrWhiteSpace(verifiedUser))
            {
                return RedirectToAction("ForgotPassword", "Login");
            }
            return View(new ForgotPasswordViewModel { Email = verifiedUser });
        }
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult ResetPassword(ForgotPasswordViewModel model)
        {
            var verifiedUser = Session["OtpVerifiedUser"] as string;
            DateTime? verifiedAt = Session["OtpVerifiedAt"] as DateTime?;
            if (string.IsNullOrWhiteSpace(verifiedUser) || !verifiedAt.HasValue || (DateTime.UtcNow - verifiedAt.Value).TotalMinutes > 10)
            {
                return RedirectToAction("ForgotPassword", "Login");
            }

            if (string.IsNullOrWhiteSpace(model.Password))
            {
                model.PasswordFlag = 1;
                return View(model);
            }

            // Always use the OTP-verified username from session to prevent arbitrary account takeover
            var returnUser = userService.getAllUsers().SingleOrDefault(a => a.UserName == verifiedUser);
            if (returnUser == null)
            {
                return RedirectToAction("ForgotPassword", "Login");
            }

            // Hash the new password with PBKDF2-SHA256
            var encWord = PasswordSecurityHelper.HashPassword(model.Password);

            // Update user's password and invalidate OTP
            returnUser.Password = encWord;
            returnUser.Otp = null;
            returnUser.Otp_generate_time = null;

            // Save the updated user record
            var result = userService.SaveUser(returnUser);

            Session.Remove("OtpVerifiedUser");
            Session.Remove("OtpVerifiedAt");
            Session.Remove("ResetPasswordEmail");
            Session.Remove("OtpAttempts");

            // Prepare password reset confirmation email
            var sub = "Reset Password Confirmation";
            var cpy = "HR Connect System Admin";
            var to = returnUser.UserName;
            var body = "";

            // Construct email body with confirmation message and login link
            body = body + "<div>Your Password has been Reset Successfully.</div><br>";
            body = body + "<div>Please click here to login http://smartdigitalbuild360.com/smarttimesheet/Login/Index </div><br><br><br><br>";
            body = body + "<div>Thanks & Regards,</div>";
            body = body + cpy + "<br><br>";
            body = body + " **Please don't reply to this email and this is auto generated email from system.** ";

            // Send the confirmation email
            AppSettings.sendEmailPassword(sub, body, to);

            // Redirect user to login page after successful reset
            return RedirectToAction("Index", "Login");
        }

        public ActionResult SignOut()
        {
            FormsAuthentication.SignOut();
            Session.Clear();

            return RedirectToAction("Index", "Login");
        }
    }
}