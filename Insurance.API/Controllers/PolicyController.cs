using Insurance.Application.DTOs;
using Insurance.Application.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Insurance.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PolicyController : ControllerBase
    {
        private readonly PolicyService _policyService;

        public PolicyController(PolicyService policyService)
        {
            _policyService = policyService;
        }

        [HttpPost("purchase")]
        public async Task<IActionResult> Purchase(PurchasePolicyRequestDto request)
        {
            var result = await _policyService.PurchasePolicyAsync(request);
            return Ok(result);
        }
    }
}
