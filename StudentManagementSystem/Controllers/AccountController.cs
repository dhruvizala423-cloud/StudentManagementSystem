using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Models;
using StudentManagementSystem.ViewModel;
using System.Text.Encodings.Web;
using System.Text.Json;
using StudentManagementSystem.Helper;

namespace StudentManagementSystem.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        private readonly SignInManager<Users> signInManager;
        private readonly UserManager<Users> userManager;
        private readonly RoleManager<IdentityRole> roleManager;

        public AccountController(SignInManager<Users> signInManager, UserManager<Users> userManager, RoleManager<IdentityRole> roleManager)
        {
            this.signInManager = signInManager;
            this.userManager = userManager;
            this.roleManager = roleManager;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register()
        {

            return View();
        }
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                Users u = new Users()
                {
                    Name = model.Name,
                    Email = model.Email,
                    NormalizedEmail = model.Email,
                    UserName = model.Email,
                    NormalizedUserName = model.Email
                };

                var res = await userManager.CreateAsync(u, model.Password);
                if (res.Succeeded)
                {
                    await userManager.AddToRoleAsync(u, "Student");

                    EmailSender sender = new EmailSender();
                    string msg = "Dear" + model.Name + ",<br/><br/> You have sucessfuly Rigester on our Web Appication.<br/><b>Your User Id:" + model.Email + "<br/>Password:" + model.Password + ".<b/><br/><br/><font color='blue' size ='3px'>Dhruvi Yogeshbhai Zala<br/>thakkarbapa nagar ahmedabad</font>";
                    bool status = EmailSender.SendMail(model.Email, "Signup Completed...", msg);


                    return RedirectToAction("Index", "Home");

                }
                else
                {
                    foreach (var err in res.Errors)
                    {
                        ModelState.AddModelError("", err.Description);
                    }
                }
            }
            return View(model);

        }
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Login(Users users)
        {
            if (users != null)
            {
                var usr = await userManager.FindByEmailAsync(users.Email);
                if (usr != null)
                {
                    var res = await signInManager.PasswordSignInAsync(usr, users.PasswordHash, false, false);
                    if (res.Succeeded)
                    {
                        return RedirectToAction("Index", "Home");
                    }
                    else
                    {
                        TempData["Message"] = "Invalid Password";
                    }
                }
                else
                {
                    TempData["Message"] = "Invalid Email Id";
                }
            }
            else
            {
                TempData["Message"] = "Something went wrong";
            }
            return View(users);
        }
        //[HttpGet]
        //public IActionResult Login()
        //{
        //    return View();
        //}
        //[HttpPost]
        //public async Task<IActionResult> Login(LoginViewModel model)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        var result = await signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, false);
        //        if (result.Succeeded)
        //        {
        //            return RedirectToAction("Index", "Home");
        //        }
        //        else
        //        {
        //            ModelState.AddModelError("", "Invalid Email Id or Password...");
        //        }
        //    }
        //    return View(model);
        //}
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            if (signInManager.IsSignedIn(User))
            {
                await signInManager.SignOutAsync();
            }
            return RedirectToAction("Index", "Home");
        }
        public IActionResult AccessDenied() => View();
        [Authorize]
        public async Task<IActionResult> ChangePassword()
        {
            if (signInManager.IsSignedIn(User))
            {
                var user = await userManager.Users.FirstOrDefaultAsync(x => x.Email == userManager.GetUserName(User));
                if (user != null)
                {
                    ViewData["Email"] = user.UserName;
                }
                return View();
            }
            return RedirectToAction("Account");
        }
        [HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            var user = await userManager.Users.FirstOrDefaultAsync(item => item.Email == userManager.GetUserName(User));
            if (ModelState.IsValid)
            {
                var result = await userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
                if (result.Succeeded)
                {
                    return RedirectToAction("Index", "Home");
                }
            }

            if (user != null)
            {

                ViewData["Email"] = user.UserName;
            }
            return View(model);
        }
        [HttpGet]
        [AllowAnonymous]
        public IActionResult ForgotPassword()
        {
            return View();
        }
        public async Task sendForgotPasswordEmail(string? email, Users? user)
        {
            //generate the reset password token
            var token = await userManager.GeneratePasswordResetTokenAsync(user);

            //build the password reset link
            var passwordResetLink = Url.Action("ResetPassword", "Account", new { Email = email, Token = token }, protocol: HttpContext.Request.Scheme);

            //encode the link to prevent xss attacks
            var safeLink = HtmlEncoder.Default.Encode(passwordResetLink);

            //create the email subject
            var subject = "Reset Your Password";

            //carft HTML message body
            var messageBody = $@"<div style=""font-family:Ariall, Helvetica, sans-serif; font-size:16px; color:#333; line-height:1.5; padding:20px"">
                <h2 style=""color:#0070ff;text-align:center;"">Password Reset Request</2>
                  <p style=""margin-bottom:20px;"">Hi{user.UserName},</p>
                  <p>We received a request to reset your password for your <strong>Dhruvi yogeshbhai zala</strong>account. if you made this request,please click the button below to reset your password:</p>
                  <div style=""text-align:center; margin:20px 0;"">
                     <a href=""{safeLink}"" style=""background-color:#007bff; color:#fff; padding:10px 20px; text-decoration:none; font-weight:bold; border-radius:5px; display:inline-block;""> Reset Password</a>
                       </div>

                       <p> If the button above doesn't work, copy and past the following URL into your browser:</p>
                       <p style=""background-color:#f8f9fa; padding:10px; border:1px solid #ddd; border-radius:5px;"">
                       <a href =""{safeLink}"" style=""color:#007bff; text-decoration:none;"">{safeLink}</a>
                        </p>
            
                        <p>If you did not request to reset your password, please ignore this email or contact support if you have concerns.</p>

                         <p style=""margin-top:30px;"">Thank you,</br> The Dot Net Tutoriials Team</p>
                         </div>";

            ////send the email
            EmailSender sender = new EmailSender();
            EmailSender.SendMail(email, subject, messageBody);

        }
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await userManager.FindByEmailAsync(model.Email);

                if (user != null)
                {


                    await sendForgotPasswordEmail(user.Email, user);
                    return RedirectToAction("ForgotPasswordConfirmation");
                }
                else
                {
                    ViewData["Message"] = "Email id does not exists ";
                    return RedirectToAction("Forgotpassword", "Account");
                }

            }

            return View(model);
        }
        public IActionResult ForgotPasswordConfirmation()
        {
            return View();
        }
        [HttpGet]
        [AllowAnonymous]
        public IActionResult ResetPassword(string Token, string Email)
        {
            //if password reset token or email is null , most likely the
            //user tried to tamper the password reset link
            if (Token == null || Email == null)
            {
                ViewBag.ErroTitle = "Invalid Password Reset Token";
                ViewBag.ErrorMessage = "The Link is Expired or Invalid";
                return View("Error");
            }
            else
            {
                ResetPasswordViewModel model = new ResetPasswordViewModel();
                model.Token = Token;
                model.Email = Email;
                return View(model);
            }




        }
        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await userManager.FindByEmailAsync(model.Email);
                if (user != null)
                {
                    await userManager.ResetPasswordAsync(user, model.Token, model.Password);
                    return RedirectToAction("ResetPasswordConfirmation");
                }

            }
            return View(model);

        }
        public IActionResult ResetPasswordConfirmation()
        {
            return View();
        }

    }
}