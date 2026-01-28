using ComplianceNavigator.Api.Models;

namespace ComplianceNavigator.Api.Services
{
    public class AuditLogService
    {
        private readonly List<ComplianceAuditLog> _logs = new();

        public void AddLog(BusinessAction action, ComplianceDecision decision)
        {
            _logs.Add(new ComplianceAuditLog
            {
                Timestamp = DateTime.UtcNow,
                ActionType = action.ActionType,
                SourceCountry = action.SourceCountry,
                Decision = decision.Status,
                Reason = decision.Reason
            });
        }

        public List<ComplianceAuditLog> GetLogs()
        {
            return _logs;
        }
    }
}
