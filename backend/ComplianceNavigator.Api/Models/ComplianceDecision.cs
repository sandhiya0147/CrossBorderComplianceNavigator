namespace ComplianceNavigator.Api.Models
{
    public class ComplianceDecision
    {
        public required string Status { get; set; } // Allow, Warn, Block
        public required string Reason { get; set; }
        public required string SuggestedAction { get; set; }
    }
}
