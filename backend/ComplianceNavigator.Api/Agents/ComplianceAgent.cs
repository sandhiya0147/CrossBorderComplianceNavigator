using ComplianceNavigator.Api.Models;
using ComplianceNavigator.Api.Services;

namespace ComplianceNavigator.Api.Agents
{
    public class ComplianceAgent
    {
        private readonly ComplianceRuleService _ruleService;
        private readonly AuditLogService _auditService;

        public ComplianceAgent(
            ComplianceRuleService ruleService,
            AuditLogService auditService)
        {
            _ruleService = ruleService;
            _auditService = auditService;
        }

        // PLAN → DECIDE → ACT
        public ComplianceDecision Evaluate(BusinessAction action)
        {
            // PLAN: understand context
            var rule = _ruleService.GetRule(
                action.SourceCountry,
                action.ActionType,
                action.DataType ?? "NA"
            );

            // DECIDE: evaluate compliance
            var decision = rule == null
                ? new ComplianceDecision
                {
                    Status = "Allow",
                    Reason = "No specific restriction found.",
                    SuggestedAction = "Proceed"
                }
                : new ComplianceDecision
                {
                    Status = rule.Decision,
                    Reason = rule.Reason,
                    SuggestedAction = rule.Decision == "Block"
                        ? "Escalate to legal team"
                        : "Proceed with caution"
                };

            // ACT: log decision for audit
            _auditService.AddLog(action, decision);

            return decision;
        }
    }
}
