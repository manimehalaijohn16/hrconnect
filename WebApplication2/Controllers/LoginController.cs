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
        public ActionResult Index(LoginViewModel model, string returnUrl)
        {
            // Log entry point for debugging
            logger.Info("trace0:");

            // Retrieve security key from configuration
            var sKey = ConfigurationManager.AppSettings["PtStK"];
            logger.Info("trace1s:");

            // Instantiate the SecurityController to handle encryption
            SecurityController Scon = new SecurityController();
            logger.Info("trace2s:");

            // Encrypt the user-entered password with the security key
            var encWord = Scon.Encrypt(sKey, model.Password);
            logger.Info("trace3s:");

            // Validate the user's credentials with encrypted password
            var returnUser = userService.ValidateUserLogin(model.UserName, encWord);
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
            // Define the set of characters allowed in the password
            const string chars = "0123456789";

            // StringBuilder is used to construct the password efficiently
            StringBuilder sb = new StringBuilder();

            // Instantiate the random number generator
            Random rnd = new Random();

            // Generate a password of the specified length
            for (int i = 0; i < length; i++)
            {
                // Get a random index within the character set
                int index = rnd.Next(chars.Length);

                // Append the selected character to the password
                sb.Append(chars[index]);
            }

            // Return the final password as a string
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
            var length = 4;

            if (returnUser != null)
            {
                // Check if the user account is active
                if (returnUser.IsActive == 1)
                {
                    // Set flag to indicate valid user
                    model.flag = 1;

                    // Generate a random numeric OTP
                    string otp = GetRandomPassword(length);

                    // Update user entity with OTP and generation time
                    returnUser.Otp = otp;
                    returnUser.UserName = model.Email;
                    returnUser.Otp_generate_time = DateTime.Now;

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
            // Retrieve the user whose OTP matches the one entered
            var returnUser = userService.getAllUsers().Where(a => a.Otp == model.Otp).SingleOrDefault();

            if (returnUser != null)
            {
                // Capture current time to compare with OTP generation time
                DateTime otptime = DateTime.Now;

                // Calculate the time difference between now and OTP generation
                var diff = otptime - returnUser.Otp_generate_time ?? default(TimeSpan);

                // Proceed if OTP is within the 10-minute valid window
                if (diff.Minutes < 10)
                {
                    // Double check if OTP still matches (redundant, but adds extra safety)
                    if (returnUser.Otp == model.Otp)
                    {
                        // Redirect to ResetPassword page if OTP is valid
                        return RedirectToAction("ResetPassword", "Login");
                    }
                    else
                    {
                        // Set flag for incorrect OTP
                        model.PasswordFlag = 1;
                    }
                }
                else
                {
                    // Set flag indicating OTP has expired
                    model.PasswordFlag = 2;
                }
            }
            else
            {
                // Set flag for invalid OTP or user not found
                model.PasswordFlag = 1;
            }

            // Return the OTP view with updated model state
            return View(model);
        }



        public ActionResult ResetPassword()
        {
            return View();
        }
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult ResetPassword(ForgotPasswordViewModel model)
        {
            // Fetch the user based on the email provided
            var returnUser = userService.getAllUsers().Where(a => a.UserName == model.Email).SingleOrDefault();

            // Retrieve the secret key for encryption from config
            var sKey = ConfigurationManager.AppSettings["PtStK"];

            // Create instance of SecurityController to handle encryption
            SecurityController Scon = new SecurityController();

            // Encrypt the new password with the security key
            var encWord = Scon.Encrypt(sKey, model.Password);

            // Update user's password and reset OTP
            returnUser.Password = encWord;
            returnUser.Otp = null;

            // Save the updated user record
            var result = userService.SaveUser(returnUser);

            // Prepare password reset confirmation email
            var sub = "";
            var to = "";
            // var cc = ""; // Optional CC field
            var body = "";

            // Set email subject and recipient
            sub = sub + "Reset Password Confirmation";
            var cpy = "Smart Timesheet System Admin";
            to = model.Email;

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