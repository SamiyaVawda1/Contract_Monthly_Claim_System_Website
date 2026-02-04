using CMCS_PartOne.Areas.Identity.Data;
using CMCS_PartOne.Models;

public class ClaimValidationService
{
    private readonly ApplicationDbContext _context;

    public ClaimValidationService(ApplicationDbContext context)
    {
        _context = context;
    }

    public bool ValidateClaim(Claim claim, out string validationMessage)
    {
        var policy = _context.ClaimPolicy.FirstOrDefault();
        if (policy == null)
        {
            validationMessage = "Policy configuration not found";
            return false;
        }

        if (claim.HoursWorked > policy.MaxHoursWorked)
        {
            validationMessage = "You have exceeded maximum allowable hours";
            return false;
        }

        if (claim.RatePerHour > policy.MaxHourlyRate)
        {
            validationMessage = "You have exceeded maximum hourly rate";
            return false;
        }

        var duration = (claim.ClaimsPeriodEnd.ToDateTime(TimeOnly.MinValue) -
                        claim.ClaimsPeriodStart.ToDateTime(TimeOnly.MinValue)).Days;
        if (duration > policy.MaxClaimDurationDays)
        {
            validationMessage = "Claim duration exceeds allowable limit";
            return false;
        }

        validationMessage = "Claim is valid";
        return true;
    }
}
