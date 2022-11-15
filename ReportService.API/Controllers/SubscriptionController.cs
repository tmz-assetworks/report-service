using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nest;
using ReportService.Application.Queries;
using ReportService.Core.ConstantResponse;
using ReportService.Core.Entities;
using ReportService.Core.Response;
using ReportService.Infrastructure.Helper;
using System.Net;

namespace ReportService.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SubscriptionController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<SubscriptionController> _logger;
        TokenBase _tokenBase;
        public SubscriptionController(IMediator mediator, ILogger<SubscriptionController> logger, TokenBase tokenBase)
        {
            _mediator = mediator;
            _logger = logger;
            _tokenBase = tokenBase;
        }

        [HttpPost("Subscription")]
        [ProducesResponseType(StatusCodes.Status200OK)]

        public async Task<SubscriptionRPResponse> GetMonthWiseReport([FromBody] SubscriptionRequest subscriptionRequest)
        {
            SubscriptionRPResponse subsciptionReponse = new SubscriptionRPResponse();
            try
            {
                _tokenBase.acces_token = await HttpContext.GetTokenAsync("access_token");

                subsciptionReponse = new SubscriptionRPResponse();
                var result = await _mediator.Send(new GetAllSubscriptionQueries(subscriptionRequest));              
                return result;
            }
            catch (Exception ex)
            {
                subsciptionReponse.StatusCode = (int)HttpStatusCode.BadRequest;
                subsciptionReponse.StatusMessage = RespnoseMessage.Record_not_found;
                subsciptionReponse.data = null;
            }
            return subsciptionReponse;
        }
    }
}
