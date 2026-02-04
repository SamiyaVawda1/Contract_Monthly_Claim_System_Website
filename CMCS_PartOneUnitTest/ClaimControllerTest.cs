using CMCS_PartOne.Areas.Identity.Data;
using CMCS_PartOne.Controllers;
using CMCS_PartOne.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using Org.BouncyCastle.Bcpg;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Claims;
using System.Text;

namespace CMCS_PartOneUnitTest
{
    public class ClaimControllerTest
    {
        private readonly ClaimController _controller;

        //using Moq here
        private readonly ApplicationDbContext _context;
        private readonly Mock<IWebHostEnvironment> _mockHostEnvironment;
        private readonly ClaimValidationService _claimValidationService;

        public ClaimControllerTest()
        {
            //setting up the in-memory (Entityframeowork package) database with options
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: "CMCS_PartOne")
                .Options;

            //creating a new instance of ApplicationDbContext with in-memory options
            _context = new ApplicationDbContext(options);

            //mock IWebHostEnvironment
            _mockHostEnvironment = new Mock<IWebHostEnvironment>();

            //creating the controller with the in-memory context and mocked environment
            _controller = new ClaimController(_context, _mockHostEnvironment.Object, _claimValidationService);
        }

        //testing whether lecturer submission of claim is successful
        [Fact]
        public void Claims_Properties_SetAndGetCorrectly()
        {
            //fact -- arrange -- assetrt -- act

            //1. Arrange 
            var claim = new CMCS_PartOne.Models.Claim
            {
                ClaimID = 1, 
                UserId = "05f09747 - 68dd - 4c6e - 9de1 - 5913fbfb219d", 
                LecturerID = 600, 
                LecturerName = "Jane", 
                LecturerSurname = "Doe",
                ClaimsPeriodStart = new DateOnly(2024, 3, 1),
                ClaimsPeriodEnd = new DateOnly(2024, 3, 31),
                HoursWorked = 80, 
                RatePerHour = 100, 
                TotalAmount = 8000, 
                DescriptionOfWork = "Testing",
                SupportingDocuments = new List<IFormFile>(),
                filePath = "C:\\Users\\Sami\\Source\\Testing Document 2.pdf", 
                fileName = "Test Document 2.pdf", 
                ClaimStatus = "Approved"
            };

            //2. Assert 
            Assert.Equal(1, claim.ClaimID);
            Assert.Equal("05f09747 - 68dd - 4c6e - 9de1 - 5913fbfb219d", claim.UserId);
            Assert.Equal(600, claim.LecturerID);
            Assert.Equal("Jane", claim.LecturerName);
            Assert.Equal("Doe", claim.LecturerSurname);
            Assert.Equal(new DateOnly(2024, 3, 1), claim.ClaimsPeriodStart);
            Assert.Equal(new DateOnly(2024, 3, 31), claim.ClaimsPeriodEnd);
            Assert.Equal(80, claim.HoursWorked);
            Assert.Equal(100, claim.RatePerHour);
            Assert.Equal(8000, claim.TotalAmount);
            Assert.Equal("Testing", claim.DescriptionOfWork);
            Assert.Empty(claim.SupportingDocuments);
            Assert.Equal("C:\\Users\\Sami\\Source\\Testing Document 2.pdf", claim.filePath);
            Assert.Equal("Test Document 2.pdf", claim.fileName);
            Assert.Equal("Approved", claim.ClaimStatus);
        }

        //test whether supporting documents are mapped or not to the database (we want it to not be mapped)
        [Fact]
        public void SupportingDocs_NotMapped()
        {
            //1. arrange 
            var property = typeof(CMCS_PartOne.Models.Claim).GetProperty(nameof(CMCS_PartOne.Models.Claim.SupportingDocuments));

            //2. act 
            var notMapped = property.GetCustomAttributes(typeof(NotMappedAttribute), false);

            //3. assert 
            Assert.NotEmpty(notMapped);
        }

        //testing whether the ViewClaimStatus method works as intended 
        [Fact]
        public void ViewClaimStatus_UserWithClaims_ReturnsViewWithClaims()
        {
            //1. Arrange
            var userId = "800";

            _context.Claims.Add(new CMCS_PartOne.Models.Claim
            {
                ClaimID = 1,
                UserId = userId,
                LecturerID = 603,
                LecturerName = "John",
                LecturerSurname = "Doe",
                ClaimsPeriodStart = new DateOnly(2024, 4, 1),
                ClaimsPeriodEnd = new DateOnly(2024, 4, 30),
                HoursWorked = 40,
                RatePerHour = 75,
                TotalAmount = 3000,
                DescriptionOfWork = "Testing",
                SupportingDocuments = new List<IFormFile>(),
                filePath = "C:\\Users\\Sami\\Source\\Testing Document 3.pdf",
                fileName = "Test Document 3.pdf",
                ClaimStatus = "Pending"
            });

            _context.SaveChanges();

            var claimsPrincipal = new ClaimsPrincipal(new ClaimsIdentity(new[]
            {
                 new System.Security.Claims.Claim(ClaimTypes.NameIdentifier, userId)
            }));


            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = claimsPrincipal }
            };

            //2. Act
            var result = _controller.ViewClaimStatus() as ViewResult;
            var model = result?.Model as List<CMCS_PartOne.Models.Claim>;

            //3. Assert
            Assert.NotNull(result);
            Assert.NotNull(model);
            Assert.Single(model);
            Assert.Equal("Pending", model[0].ClaimStatus);
            Assert.Equal(3000, model[0].TotalAmount);
        }
    }
}
