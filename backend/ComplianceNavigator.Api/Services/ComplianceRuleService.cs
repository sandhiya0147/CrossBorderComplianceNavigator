using System.Text.Json;
using ComplianceNavigator.Api.Models;

namespace ComplianceNavigator.Api.Services
{
    public class ComplianceRuleService
    {
        private readonly List<ComplianceRule> _rules;

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
        public ComplianceRuleService()
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
        {
            var json = File.ReadAllText("Rules/compliance-rules.json");
#pragma warning disable CS8601 // Possible null reference assignment.
            _rules = JsonSerializer.Deserialize<List<ComplianceRule>>(json);
#pragma warning restore CS8601 // Possible null reference assignment.
        }

        public ComplianceRule GetRule(string country, string actionType, string dataType)
        {
#pragma warning disable CS8603 // Possible null reference return.
            return _rules.FirstOrDefault(r =>
                r.Country == country &&
                r.ActionType == actionType &&
                (r.DataType == dataType || r.DataType == "NA"));
#pragma warning restore CS8603 // Possible null reference return.
        }
    }
}
