using Recruiting.Models;
using Recruiting.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace Recruiting.Controllers
{

    public class AccountController : Controller
    {
        private RecruitingEntities1 db = new RecruitingEntities1();
        [AllowAnonymous]
        public ActionResult Login(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public ActionResult Login(LoginViewModel model, string returnUrl)
        {
            if (ModelState.IsValid)
            {
                var hashedInput = Utility.Util.HashPassword(model.Password);
                // بررسی اعتبار کاربر (به جای این کد، سیستم احراز واقعی پیاده‌سازی شود)
                if (db.Users.Any(t=>t.UserName==model.Username && t.Password == hashedInput))
                {
                    FormsAuthentication.SetAuthCookie(model.Username, false);
                    if (model.Username == "superadmin")
                    {
                        return RedirectToLocal("/Reports");
                    }
                    else
                        return RedirectToLocal(returnUrl);
                }
                else
                {
                    ModelState.AddModelError("", "نام کاربری یا رمز عبور اشتباه است");
                }
            }
            return View(model);
        }

        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            return RedirectToAction("Login");
        }

        private ActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);
            return RedirectToAction("Index", "Home");
        }
    }


}