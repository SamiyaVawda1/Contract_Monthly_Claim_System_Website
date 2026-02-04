using CMCS_PartOne.Areas.Identity.Data;
using CMCS_PartOne.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.IO; //for file handling
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;


namespace CMCS_PartOne.Controllers
{
    public class ClaimController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        //added this to validate claims against claim policies i.e hours worked, max claim period days and rate per hour
        private readonly ClaimValidationService _claimValidationService;

        public ClaimController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment, ClaimValidationService claimValidationService)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
            _claimValidationService = claimValidationService;
        }

        // GET: ClaimController
        public ActionResult Index()
        {
            return View();
        }


        public ActionResult SubmitClaim()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Lecturer")]
        public ActionResult SubmitClaim(CMCS_PartOne.Models.Claim model, List<IFormFile> supportingDocuments)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (userId == null)
                {
                    TempData["ErrorMessage"] = "User ID not found. Please ensure you are logged in.";
                    return View(model);
                }

                model.UserId = userId;

                //validate claim using the claim validation service
                if (!_claimValidationService.ValidateClaim(model, out string validationMessage))
                {
                    TempData["ErrorMessage"] = validationMessage;
                    return View(model);
                }

                if (ModelState.IsValid)
                {
                    //calculating total amount
                    model.TotalAmount = model.HoursWorked * model.RatePerHour;

                    //if supporting documents are uploaded
                    if (supportingDocuments != null && supportingDocuments.Count > 0)
                    {
                        //restricting the file types 
                        string[] allowedFileExtensions = { ".pdf", ".docx", ".xlsx" };

                        //uploading the files to a folder in my wwroot called uploads
                        string uploadFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");

                        if (!Directory.Exists(uploadFolder))
                        {
                            Directory.CreateDirectory(uploadFolder);
                        }

                        foreach (var file in supportingDocuments)
                        {
                            //checking for allowed file extensions
                            var fileExtension = Path.GetExtension(file.FileName).ToLower();
                            if (!allowedFileExtensions.Contains(fileExtension))
                            {
                                TempData["ErrorMessage"] = "Sorry only PDF, DOCX, and XLSX files are allowed!";
                                return View(model);
                            }

                            //generating a unique file name and saving it
                            string uniqueFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
                            string filePath = Path.Combine(uploadFolder, uniqueFileName);

                            using (var fileStream = new FileStream(filePath, FileMode.Create))
                            {
                                file.CopyTo(fileStream);
                            }

                            //saving file path and file name to Claim table in database
                            model.filePath = filePath;
                            model.fileName = file.FileName;  //storing the original file name

                            //saving file details to Files table
                            Files fileEntity = new Files
                            {
                                FileName = file.FileName,
                                Data = System.IO.File.ReadAllBytes(filePath), //storing file data
                                Length = file.Length,
                                contentType = file.ContentType
                            };

                            _context.Files.Add(fileEntity);
                        }
                    }

                    //setting default claim status
                    model.ClaimStatus = "Pending";

                    //saving the claim to the database
                    _context.Claims.Add(model);
                    _context.SaveChanges();

                    //tempData used to pass messages to Toastr
                    TempData["SuccessMessage"] = "Claim successfully submitted!";
                    TempData["AmountMessage"] = $"Total amount of R{model.TotalAmount}";

                    return RedirectToAction("SubmitClaim", "Claim");
                }

                return View(model);
            }
            catch
            {
                TempData["ErrorMessage"] = "There was an error submitting the claim. Please try again!";
                return View(model);
            }
        }

        //this is for the admins to be able to view all supporting documents
        [Authorize(Roles = "Admin")]
        public ActionResult SupportingDocuments()
        {
            var documents = _context.Files
                .Join(_context.Claims,
                      file => file.FileName, //linking Files with Claims using FileName
                      claim => claim.fileName,
                      (file, claim) => new
                      {
                          FileID = file.FileID,
                          FileName = file.FileName,
                          LecturerID = claim.LecturerID,
                          LecturerName = $"{claim.LecturerName} {claim.LecturerSurname}",
                          FileLength = file.Length,
                          ContentType = file.contentType
                      })
                .ToList();

            return View(documents);
        }

        //this is for the admins to be able to download the documents
        [Authorize(Roles = "Admin")]
        public FileResult DownloadDocument(int fileId)
        {
            var file = _context.Files.FirstOrDefault(f => f.FileID == fileId);
            if (file == null)
            {
                return null; // Handle not found case
            }

            return File(file.Data, file.contentType, file.FileName);
        }

        public ActionResult ViewClaimStatus()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var lecturerClaims = _context.Claims
                                         .Where(c => c.UserId == userId)
                                         .ToList();

            if (lecturerClaims.Count > 0)
            {
                return View(lecturerClaims);
            }
            else
            {
                ViewBag.Message = "You have not submitted any claims yet. Head over to 'Submit Claim' to submit a claim.";
                return View(new List<CMCS_PartOne.Models.Claim>());
            }
        }

        //this is for the lecturers to view their specific claim histories
        public ActionResult ViewClaimHistory()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var lecturerClaims = _context.Claims
                                         .Where(c => c.UserId == userId)
                                         .ToList();

            if (lecturerClaims.Count > 0)
            {
                return View(lecturerClaims);
            }
            else
            {
                ViewBag.Message = "You have not submitted any claims yet.";
                return View(new List<CMCS_PartOne.Models.Claim>());
            }
        }

        //fetching a list of Pending claims for the coordinator to either review or reject
        public ActionResult ReviewClaim()
        {
            var claims = _context.Claims.Where(c => c.ClaimStatus == "Pending").ToList();
            return View(claims);
        }

        [HttpPost]
        [Authorize(Roles = "Coordinator")]
        public IActionResult ReviewClaim(int claimId)
        {
            var claim = _context.Claims.FirstOrDefault(c => c.ClaimID == claimId);
            if (claim != null)
            {
                //logging
                Console.WriteLine($"Current Claim Status: {claim.ClaimStatus}");

                //updating claim status to reviewed
                claim.ClaimStatus = "Reviewed";

                HttpContext.Session.SetString($"ClaimNotification_{claim.ClaimID}", $"Your claim with ID {claim.ClaimID} has been {claim.ClaimStatus}.");

                //logging new status for debugging
                Console.WriteLine($"Updated Claim Status: {claim.ClaimStatus}");

                _context.SaveChanges();
                TempData["SuccessMessage"] = "Claim reviewed successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Claim not found.";
            }

            return RedirectToAction("ReviewClaim");
        }

        //coordinator reject claim
        [HttpPost]
        [Authorize(Roles = "Coordinator")]
        public IActionResult RejectClaim(int claimId)
        {
            var claim = _context.Claims.FirstOrDefault(c => c.ClaimID == claimId);
            if (claim != null)
            {
                claim.ClaimStatus = "Rejected";
                HttpContext.Session.SetString($"ClaimNotification_{claim.ClaimID}", $"Your claim with ID {claim.ClaimID} has been {claim.ClaimStatus}.");

                _context.SaveChanges();
                TempData["SuccessMessage"] = "Claim rejected successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Claim not found.";
            }

            return RedirectToAction("ReviewClaim");
        }

        //fetching a list of reviewed claims for the Manager to either approve or reject
        public ActionResult ApproveClaim()
        {
            var claims = _context.Claims.Where(c => c.ClaimStatus == "Reviewed").ToList();
            return View(claims);
        }

        //coordinator review claim
        [HttpPost]
        [Authorize(Roles = "Manager")]
        public IActionResult ApproveClaim(int claimId)
        {
            var claim = _context.Claims.FirstOrDefault(c => c.ClaimID == claimId);
            if (claim != null)
            {
                claim.ClaimStatus = "Approved";
                HttpContext.Session.SetString($"ClaimNotification_{claim.ClaimID}", $"Your claim with ID {claim.ClaimID} has been {claim.ClaimStatus}.");

                _context.SaveChanges();
                TempData["SuccessMessage"] = "Claim approved successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Claim not found.";
            }

            return RedirectToAction("ApproveClaim");
        }

        //coordinator reject claim
        [HttpPost]
        [Authorize(Roles = "Manager")]
        public IActionResult RejectClaimManager(int claimId)
        {
            var claim = _context.Claims.FirstOrDefault(c => c.ClaimID == claimId);
            if (claim != null)
            {
                claim.ClaimStatus = "Rejected";
                HttpContext.Session.SetString($"ClaimNotification_{claim.ClaimID}", $"Your claim with ID {claim.ClaimID} has been {claim.ClaimStatus}.");

                _context.SaveChanges();
                TempData["SuccessMessage"] = "Claim rejected successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Claim not found.";
            }

            return RedirectToAction("ApproveClaim");
        }

        //for the coordinator to view all the lecturer claims
        [Authorize(Roles = "Coordinator")]
        public ActionResult ViewAllClaimStatus()
        {
            var allClaims = _context.Claims.ToList();
            return View(allClaims);
        }

        //for the manager to view all the lecturer claims
        [Authorize(Roles = "Manager")]
        public ActionResult ViewAllClaimStatusManager()
        {
            var allClaims = _context.Claims.ToList();
            return View(allClaims);
        }

        public ActionResult ViewAllClaimHistory()
        {
            return View();
        }

        // GET: ClaimController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: ClaimController/Edit/5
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

        // GET: ClaimController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: ClaimController/Delete/5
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
