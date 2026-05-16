using ADAS.Data;
using ADAS.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace ADAS.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext context;

        public HomeController(AppDbContext context)
        {
            this.context = context;
        }

     

        public IActionResult Login()
        {
            
            if (HttpContext.Session.GetString("UserSession") != null)
            {
                return RedirectToAction("Index", "Dashboard");
            }
            return View();
        }

        [HttpPost]
        public IActionResult Login(User user)
        {
            var myUser = context.Users
                .FirstOrDefault(x => x.UserId == user.UserId && x.Password == user.Password);

            if (myUser != null)
            {
                HttpContext.Session.SetString("UserSession", myUser.UserId);

                return RedirectToAction("Index", "Dashboard");
            }

            ViewBag.Message = "Login Failed.";
            return View();
        }

        

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

       

        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ForgotPassword(User user)
        {
            var myUser = context.Users
                .FirstOrDefault(x => x.UserId == user.UserId);

            if (myUser != null)
            {
                ForgotPasswordRequest req = new ForgotPasswordRequest()
                {
                    UserId = user.UserId
                };

                context.ForgotPasswordRequests.Add(req);
                context.SaveChanges();

                ViewBag.Message = "Request sent to Admin.";
            }
            else
            {
                ViewBag.Message = "User not found.";
            }

            return View();
        }

       

        public IActionResult AdminRequests()
        {
            var data = context.ForgotPasswordRequests.ToList();
            return View(data);
        }

        public IActionResult ResetPassword(int id)
        {
            var req = context.ForgotPasswordRequests.Find(id);

            if (req != null)
            {
                var user = context.Users
                    .FirstOrDefault(x => x.UserId == req.UserId);

                if (user != null)
                {
                    user.Password = "123"; 
                    req.IsResolved = true;

                    context.SaveChanges();
                }
            }

            return RedirectToAction("AdminRequests");
        }

       

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(User user)
        {
            if (ModelState.IsValid)
            {
                context.Users.Add(user);
                context.SaveChanges();

                return RedirectToAction("Login");
            }

            return View(user);
        }

       

        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}