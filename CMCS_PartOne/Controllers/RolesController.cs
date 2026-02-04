using CMCS_PartOne.Areas.Identity.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CMCS_PartOne.Controllers
{
    //this is to make sure only admins can add or assign roles
    [Authorize(Roles = "Admin")]
    public class RolesController : Controller
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public RolesController(RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager)
        {
            _roleManager = roleManager;
            _userManager = userManager;
        }

        // GET: RolesController
        public ActionResult Index()
        {
            return View();
        }

        // GET: RolesController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }


        // GET: RolesController/Create
        public ActionResult Create()
        {
            return View();
        }

        //method for creating a role for a user
        // POST: RolesController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult>Create (string roleName)
        {
            if (!string.IsNullOrEmpty(roleName))
            {
                var roleExist = await _roleManager.RoleExistsAsync(roleName);
                if (!roleExist)
                {
                    var roleResult = await _roleManager.CreateAsync(new IdentityRole(roleName));
                    if (roleResult.Succeeded)
                    {
                        return RedirectToAction("Index", "Admin");
                    }
                }
            }

            return View();
        }

        public async Task<IActionResult> AssignRole()
        {
            //fetching users who have Pending role
            var assignRole = await _userManager.Users
                                 .Where(u => u.Role == "Pending")
                                 .ToListAsync();

            return View(assignRole);
        }

        //method to assign user role
        [HttpPost]
        public async Task<IActionResult> AssignRole(string email, string role)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(role))
            {
                ViewBag.ErrorMessage = "Invalid user or role!";
                return View("AssignRole");
            }

            //finding user by email
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                ViewBag.ErrorMessage = "User not found!";
                return View("AssignRole");
            }

            //removing the user from their Pending role, if they have one
            var currentRoles = await _userManager.GetRolesAsync(user);
            if (currentRoles.Contains("Pending"))
            {
                await _userManager.RemoveFromRoleAsync(user, "Pending");
            }

            //assigning new role to user
            var result = await _userManager.AddToRoleAsync(user, role);
            if (!result.Succeeded)
            {
                ViewBag.ErrorMessage = "Error while assigning the role!";
                return View("AssignRole");
            }

            //updating the Role property in the ApplicationUser table to reflect the approved role
            user.Role = role;
            var updateResult = await _userManager.UpdateAsync(user);

            if (!updateResult.Succeeded)
            {
                ViewBag.ErrorMessage = "Error while updating the user's role!";
                return View("AssignRole");
            }

            return RedirectToAction("AssignRole");
        }


        // GET: RolesController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: RolesController/Edit/5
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

        // GET: RolesController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: RolesController/Delete/5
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
