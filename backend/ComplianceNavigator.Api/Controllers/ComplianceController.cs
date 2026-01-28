using Microsoft.AspNetCore.Mvc;
using ComplianceNavigator.Api.Agents;
using ComplianceNavigator.Api.Models;

namespace ComplianceNavigator.Api.Controllers
{
    [ApiController]
    [Route("api/compliance")]
    public class ComplianceController : ControllerBase
    {
        private readonly ComplianceAgent _agent;

        public ComplianceController(ComplianceAgent agent)
        {
            _agent = agent;
        }

        [HttpPost("evaluate")]
        public IActionResult EvaluateAction([FromBody] BusinessAction action)
        {
            var decision = _agent.Evaluate(action);
            return Ok(decision);
        }
    }
}
