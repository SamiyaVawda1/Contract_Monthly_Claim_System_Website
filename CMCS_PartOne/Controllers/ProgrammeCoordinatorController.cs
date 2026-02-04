using CMCS_PartOne.Areas.Identity.Data;
using CMCS_PartOne.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CMCS_PartOne.Controllers
{
    public class ProgrammeCoordinatorController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager; 
        private readonly ApplicationDbContext _context;

        public ProgrammeCoordinatorController(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        // GET: ProgrammeCoordinatorController
        public ActionResult Index()
        {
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
                var desiredRole = "Coordinator";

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

        public ActionResult Contact()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SubmitContactRequest(ContactRequests model)
        {
            if (ModelState.IsValid)
            {
                //saving the contact request to the database
                _context.ContactRequests.Add(model);
                _context.SaveChanges();

                //notify user of success using Toastr
                TempData["SuccessMessage"] = "Contact request successfully sent!";
            }
            else
            {
                // Notify user of failure using Toastr
                TempData["ErrorMessage"] = "There was an error submitting your contact request. Please ensure all fields are filled correctly.";
            }

            return RedirectToAction("Contact");
        }

        // GET: ProgrammeCoordinatorController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: ProgrammeCoordinatorController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ProgrammeCoordinatorController/Create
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

        // GET: ProgrammeCoordinatorController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: ProgrammeCoordinatorController/Edit/5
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

        // GET: ProgrammeCoordinatorController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: ProgrammeCoordinatorController/Delete/5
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
