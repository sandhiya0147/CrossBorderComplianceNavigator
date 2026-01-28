namespace ComplianceNavigator.Api.Models
{
    public class BusinessAction
    {
        public required string ActionType { get; set; }   // DataShare, HireEmployee
        public required string SourceCountry { get; set; }
        public required string TargetCountry { get; set; }
        public required string DataType { get; set; }     // Personal, Financial
    }
}
