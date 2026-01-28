using Microsoft.AspNetCore.Mvc;
using ComplianceNavigator.Api.Services;

namespace ComplianceNavigator.Api.Controllers
{
    [ApiController]
    [Route("api/audit")]
    public class AuditController : ControllerBase
    {
        private readonly AuditLogService _auditService;

        public AuditController(AuditLogService auditService)
        {
            _auditService = auditService;
        }

        [HttpGet("logs")]
        public IActionResult GetLogs()
        {
            return Ok(_auditService.GetLogs());
        }
    }
}
