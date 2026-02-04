namespace CMCS_PartOne.Models
{
    public class ClaimPolicy
    {
        public int ClaimPolicyID { get; set; }
        public decimal MaxHoursWorked { get; set; } = 744; //there are 744 hours in a 31 day month
        public decimal MaxHourlyRate { get; set; } = 10000;
        public int MaxClaimDurationDays { get; set; } = 31; //assuming that the max claim period is a month because 
                                                           //it is a contract monhtly claim system. So it works month by month
    }
}
