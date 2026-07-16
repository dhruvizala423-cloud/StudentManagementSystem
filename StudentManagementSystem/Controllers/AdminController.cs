using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Helper;
using StudentManagementSystem.Models;
using StudentManagementSystem.ViewModel;

namespace StudentManagementSystem.Controllers
{
    [Authorize]
    public class AdminController : Controller
    {
        public readonly RoleManager<IdentityRole> roleManager;
        public readonly UserManager<Users> userManager;

        public AdminController(RoleManager<IdentityRole> roleManager, UserManager<Users> userManager)
        {
            this.roleManager = roleManager;
            this.userManager = userManager;
        }
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ListRoles()
        {
            var roles = await roleManager.Roles.ToListAsync();
            return View(roles);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult AddRole()
        {
            return View();
        }
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddRole(IdentityRole role)
        {
            var rl = await roleManager.Roles.FirstOrDefaultAsync(x => x.Name == role.Name);
            if (rl == null)
            {
                var res = await roleManager.CreateAsync(role);
                if (res.Succeeded)
                {
                    TempData["Message"] = "Role Created Sucessfully...";
                }
                else
                {
                    TempData["Message"] = "Unable to Create Role...";
                    return RedirectToAction("ListRoles");
                }
            }
            else
            {
                TempData["Message"] = "Role Already Exists...";
            }
            return View();
        }
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> EditRole(string Id)
        {
            var rl = await roleManager.Roles.FirstOrDefaultAsync(x => x.Id == Id);
            if (rl != null)
            {
                return View(rl);
            }
            TempData["Message"] = "Unable to Find Role...";
            return RedirectToAction("ListRoles");
        }
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> EditRole(IdentityRole role)
        {
            var rl = await roleManager.Roles.FirstOrDefaultAsync(x => x.Name == role.Name);
            if (rl == null)
            {
                var res = await roleManager.UpdateAsync(role);
                if (res.Succeeded)
                {
                    TempData["Message"] = "Role Update Sucessfully...";
                }
                else
                {
                    TempData["Message"] = "Unble to Update Role....";
                }
                return RedirectToAction("ListRoles");
            }
            TempData["Message"] = "Role Already Exists..";
            return View(rl);
        }
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ListUser()
        {
            var users = await userManager.Users.ToListAsync();
            return View(users);
        }
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddUser()
        {
            var roles = new SelectList(await roleManager.Roles.ToListAsync());
            ViewData["roles"] = roles;
            return View();
        }
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddUser(UserViewModel user)
        {
            if (ModelState.IsValid)
            {
                var usr = await userManager.Users.FirstOrDefaultAsync(x => x.Email == user.EmailId);
                if (usr == null)
                {
                    string pass = PassWordHelper.GetPassword();
                    Users newUser = new Users()
                    {
                        UserName = user.EmailId,
                        Email = user.EmailId
                    };
                    var res = await userManager.CreateAsync(newUser, pass);
                    if (res.Succeeded)
                    {
                        res = await userManager.AddToRoleAsync(newUser, user.Role);
                        if (res.Succeeded)
                        {
                            string msg = "Dear Employee, <br/><br/>Your login account is sucessfully created in out system.<br/><br/>User Id:" + user.EmailId + "<br/>Password:" + pass + "<br/>Role:" + user.Role + "<br/><br/>Regards,<br/>User Admin<br/>ABC Pvt.Ltd";
                            string subject = "Login Information";
                            EmailSender.SendMail(user.EmailId, subject, msg);
                            TempData["Message"] = "User Sucessfully Registred...";
                            return RedirectToAction("ListUser");
                        }
                        else
                        {
                            TempData["Message"] = "Unable to assign role..";
                        }
                    }
                    else
                    {
                        TempData["Message"] = "User to Register User....";
                    }
                }
                else
                {
                    TempData["Message"] = "Email Id Already used for existing user...";
                }

            }
            return View(user);
        }
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ViewUser(string Id)
        {
            var user = await userManager.Users.FirstOrDefaultAsync(x => x.Id == Id);
            if (user != null)
            {
                var roles = await userManager.GetRolesAsync(user);
                string rl = "";
                foreach (var r in roles)
                {
                    rl += rl + r + ",";
                }
                ViewBag.UserName = user.UserName;
                ViewBag.roles = rl;
                return View();
            }
            return RedirectToAction("ListUser");
        }
        public async Task<IActionResult> EditUser(string Id)
        {
            var user = await userManager.Users.FirstOrDefaultAsync(x => x.Id == Id);
            var rl = await roleManager.Roles.ToListAsync();
            if (user != null)
            {
                var roles = await userManager.GetRolesAsync(user);
                UserViewModel model = new UserViewModel();
                model.EmailId = user.Email;
                if (roles.Count > 0)
                    model.Role = roles[0];
                else
                    model.Role = null;
                ViewBag.Roles = new SelectList(rl);
                return View(model);
            }


            return RedirectToAction("ListUser");
        }
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> EditUser(UserViewModel model)
        {
            var user = await userManager.Users.FirstOrDefaultAsync(x => x.Email == model.EmailId);
            var roles = await userManager.GetRolesAsync(user);
            if (user != null)
            {
                var res = await userManager.RemoveFromRolesAsync(user, roles);
                if (res.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, model.Role);
                    return RedirectToAction("ListUser");
                }
            }


            return View();
        }
    }
}
