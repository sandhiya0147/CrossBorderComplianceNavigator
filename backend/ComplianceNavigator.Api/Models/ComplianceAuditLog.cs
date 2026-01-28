namespace ComplianceNavigator.Api.Models
{
    public class ComplianceAuditLog
    {
        public DateTime Timestamp { get; set; }
        public required string ActionType { get; set; }
        public required string SourceCountry { get; set; }
        public required string Decision { get; set; }
        public required string Reason { get; set; }
    }
}
