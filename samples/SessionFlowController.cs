using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Core.Common;
using Core.Security;
using Core.SessionFlow;
using Core.SessionFlow.Requests;
using Core.Subscriptions;

namespace API_HealingStudio.Controllers
{
    [ApiController]
    [Route("api/v1/session-flow")]
    public class SessionFlowController : ControllerBase
    {
        private readonly ISessionFlowRepository _sessionFlow;
        private readonly ISubscriptionRepository _subscriptionRepository;

        public SessionFlowController(ISessionFlowRepository sessionFlow, ISubscriptionRepository subscription)
        {
            _sessionFlow = sessionFlow;
            _subscriptionRepository = subscription;
        }

        /*
        [Authorize]
        [HttpGet]
        public async Task<ActionResult<ApiResponse<object>>> GetDashboard([FromQuery] string? momentEnergyCode, CancellationToken ct)
        {
            var userId = User.GetUserIdOrThrow();
            var hasActiveSubscription = await _subscriptionRepository.HasActiveSubscriptionAsync(userId);

            if (!hasActiveSubscription)
            {
                return Ok(new
                {
                    success = true,
                    message = "Subscription required.",
                    data = new
                    {
                        hasSubscription = false,
                        isLocked = true
                    }
                });
            }

            var data = await _sessionFlow.GetDashboardAsync(userId, momentEnergyCode, ct);

            return Ok(ApiResponse<object>.Ok(data, "Session flow dashboard fetched successfully."));
        }
        */

        [Authorize]
        [HttpGet]
        public async Task<ActionResult<ApiResponse<object>>> GetDashboard(
        [FromQuery] string? momentEnergyCode,
        CancellationToken ct)
        {
            var userId = User.GetUserIdOrThrow();

            var eligibility = await _subscriptionRepository.GetEligibilityAsync(userId);

            if (!eligibility.HasActiveSubscription)
            {
                return Ok(ApiResponse<object>.Ok(new
                {
                    hasSubscription = false,
                    isLocked = true,
                    hasUsedTrial = eligibility.HasUsedTrial,
                    canStartTrial = eligibility.CanStartTrial
                }, "Subscription required."));
            }

            var data = await _sessionFlow.GetDashboardAsync(userId, momentEnergyCode, ct);

            return Ok(ApiResponse<object>.Ok(data, "Session flow dashboard fetched successfully."));
        }

        [Authorize]
        [HttpPost("complete")]
        public async Task<ActionResult<ApiResponse<object>>> Complete([FromBody] SessionFlowCompleteRequest request, CancellationToken ct)
        {
            if (request is null)
                return BadRequest(ApiResponse<object>.Fail("Request body is required."));

            if (request.SessionId <= 0)
                return BadRequest(ApiResponse<object>.Fail("Invalid sessionId."));

            if (string.IsNullOrWhiteSpace(request.CompletionSource))
                return BadRequest(ApiResponse<object>.Fail("CompletionSource is required."));

            if (request.CompletionSource.Length > 20)
                return BadRequest(ApiResponse<object>.Fail("CompletionSource is invalid."));

            var userId = User.GetUserIdOrThrow();

            var data = await _sessionFlow.CompleteAsync(userId, request, ct);

            return Ok(ApiResponse<object>.Ok(data, "Session completed successfully."));
        }

        [Authorize]
        [HttpPost("answer")]
        public async Task<ActionResult<ApiResponse<object>>> Answer([FromBody] SessionFlowAnswerRequest request, CancellationToken ct)
        {
            if (request is null)
                return BadRequest(ApiResponse<object>.Fail("Request body is required."));

            if (request.QuestionId <= 0)
                return BadRequest(ApiResponse<object>.Fail("Invalid questionId."));

            if (request.OptionId <= 0)
                return BadRequest(ApiResponse<object>.Fail("Invalid optionId."));

            var userId = User.GetUserIdOrThrow();

            var data = await _sessionFlow.SaveAnswerAsync(userId, request, ct);

            return Ok(ApiResponse<object>.Ok(data, "Answer saved successfully."));
        }
    }
}
