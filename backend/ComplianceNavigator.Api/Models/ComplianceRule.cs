namespace ComplianceNavigator.Api.Models
{
    public class ComplianceRule
    {
        public required string Country { get; set; }
        public required string ActionType { get; set; }   // DataShare, HireEmployee
        public required string DataType { get; set; }     // Personal, Financial
        public required string Decision { get; set; }     // Allow, Warn, Block
        public required string Reason { get; set; }
    }
}
