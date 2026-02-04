using CMCS_PartOne.Areas.Identity.Data;
using CMCS_PartOne.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CMCS_PartOne.Controllers
{
    public class IndependentLecturerController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager; 

        public IndependentLecturerController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        // GET: IndependentLecturerController
        public ActionResult Index()
        {
            var sessionKeys = HttpContext.Session.Keys.Where(k => k.StartsWith("ClaimNotification_"));
            foreach (var key in sessionKeys)
            {
                var message = HttpContext.Session.GetString(key);
                TempData[key] = message;
                HttpContext.Session.Remove(key); //clear after use
            }

            return View();
        }

        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                //setting the desiredRole to lecturer 
                var desiredRole = "Lecturer";

                //setting the actual role as "Pending" until admin approval
                var role = "Pending";

                var user = new ApplicationUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    Department = model.Department,
                    SignUpDate = DateTime.Now,
                    Role = role, 
                    desiredRole = desiredRole,
                    EmailConfirmed = true
                };

                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    return RedirectToAction("SignUpConfirmation", "Home");
                }
                else
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                }
            }

            return View(model);
        }

        // GET: IndependentLecturerController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: IndependentLecturerController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: IndependentLecturerController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: IndependentLecturerController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: IndependentLecturerController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: IndependentLecturerController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: IndependentLecturerController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
