using CMCS_PartOne.Areas.Identity.Data;
using CMCS_PartOne.Controllers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace CMCS_PartOneUnitTest
{
    public class RolesControllerTest
    {
        private readonly RolesController _controller;
        private readonly Mock<RoleManager<IdentityRole>> _mockRoleManager;
        private readonly Mock<UserManager<ApplicationUser>> _mockUserManager;
        private readonly Mock<IWebHostEnvironment> _mockHostEnvironment;

        public RolesControllerTest()
        {
            // Setting up the mock objects
            _mockRoleManager = new Mock<RoleManager<IdentityRole>>(
                Mock.Of<IRoleStore<IdentityRole>>(),
                null, null, null, null);

            _mockUserManager = new Mock<UserManager<ApplicationUser>>(
                Mock.Of<IUserStore<ApplicationUser>>(),
                null, null, null, null, null, null, null, null);

            _mockHostEnvironment = new Mock<IWebHostEnvironment>();

            // Creating the controller instance with mocked dependencies
            _controller = new RolesController(_mockRoleManager.Object, _mockUserManager.Object);
        }

        //testing whether create role works as intended
        [Fact]
        public async Task Create_ValidRole_ReturnsRedirectToAdminIndex()
        {
            //1. Arrange
            var roleName = "NewTestRole";
            _mockRoleManager.Setup(r => r.RoleExistsAsync(roleName))
                            .ReturnsAsync(false);  //role
            _mockRoleManager.Setup(r => r.CreateAsync(It.IsAny<IdentityRole>()))
                            .ReturnsAsync(IdentityResult.Success);  //role creation 

            //2. Act
            var result = await _controller.Create(roleName);

            //3. Assert
            var redirectResult = Assert.IsType<RedirectToActionResult>(result);
        }


        //testing to see if assign role works as intended
        [Fact]
        public async Task AssignRole_ValidUserAndRole_ReturnsRedirectToAssignRole()
        {
            // Arrange
            var email = "testuser@example.com";
            var role = "ApprovedRole";
            var user = new ApplicationUser { Email = email, Role = "Pending" };

            _mockUserManager.Setup(u => u.FindByEmailAsync(email))
                            .ReturnsAsync(user);  // Find user by email
            _mockUserManager.Setup(u => u.GetRolesAsync(user))
                            .ReturnsAsync(new List<string> { "Pending" });  // User has "Pending" role
            _mockUserManager.Setup(u => u.RemoveFromRoleAsync(user, "Pending"))
                            .ReturnsAsync(IdentityResult.Success);  // Role removal succeeds
            _mockUserManager.Setup(u => u.AddToRoleAsync(user, role))
                            .ReturnsAsync(IdentityResult.Success);  // Role assignment succeeds
            _mockUserManager.Setup(u => u.UpdateAsync(user))
                            .ReturnsAsync(IdentityResult.Success);  // User role update succeeds

            // Act
            var result = await _controller.AssignRole(email, role);

            // Assert
            var redirectResult = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("AssignRole", redirectResult.ActionName);
        }
    }
}
