public enum ClaimStatus
{
    Submitted,
    VerifiedByCoordinator,
    RejectedByCoordinator,
    ApprovedByManager,
    RejectedByManager
}

public class Claim
{
    public string StaffNumber { get; set; }
    public double HoursWorked { get; set; }
    public double HourlyRate { get; set; }
    public ClaimStatus Status { get; set; }
    
}
