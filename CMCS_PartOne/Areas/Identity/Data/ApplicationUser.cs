using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace CMCS_PartOne.Areas.Identity.Data;

public class ApplicationUser : IdentityUser
{

    public string FirstName { get; set; }

    public string LastName { get; set; }

    public string Department { get; set; }

    public DateTime SignUpDate { get; set; }

    public string desiredRole { get; set; } //the users desired role when signing up

    public string Role { get; set; } = "Pending"; //default role status is pending because admin needs to approve their request for signing up as 
                                                  //specified role
}

