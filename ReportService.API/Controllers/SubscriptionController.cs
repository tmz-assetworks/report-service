using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nest;
using ReportService.Application;
using ReportService.Application.Queries;
using ReportService.Core.ConstantResponse;
using ReportService.Core.Entities;
using ReportService.Core.Response;
using ReportService.Infrastructure.Helper;
using System.Net;
using Serilog;
using ReportService.Core.PagingHelper;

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
                Log.Error($"Error occurred: {ex.Message}", ex);
                subsciptionReponse.StatusCode = (int)HttpStatusCode.BadRequest;
                subsciptionReponse.StatusMessage = RespnoseMessage.Record_not_found;
                subsciptionReponse.data = null;
            }
            return subsciptionReponse;
        }

        [HttpPost("Transaction")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<TransationResponse> GetTransationReport([FromBody] TransationRequest transationRequest)
        {
            TransationResponse transationResponse = new TransationResponse();
            try
            {
                _tokenBase.acces_token = await HttpContext.GetTokenAsync("access_token");
                var result = await _mediator.Send(new GetAllTransationQuery(transationRequest));
                return result;
            }
            catch (Exception ex)
            {
                Log.Error($"Error occurred: {ex.Message}", ex);
                transationResponse.StatusCode = (int)HttpStatusCode.BadRequest;
                transationResponse.StatusMessage = RespnoseMessage.Record_not_found;
                transationResponse.data = null;
            }
            return transationResponse;
        }

        [HttpPost("CostTransaction")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<TransationResponse> GetCostReport([FromBody] TransationRequest request)
        {
            TransationResponse transationResponse = new TransationResponse();
            try
            {
                _tokenBase.acces_token = await HttpContext.GetTokenAsync("access_token");
                var result = await _mediator.Send(new GetCostQuery(request));
                return result;
            }
            catch (Exception ex)
            {
                Log.Error($"Error occurred: {ex.Message}", ex);
                transationResponse.StatusCode = (int)HttpStatusCode.BadRequest;
                transationResponse.StatusMessage = RespnoseMessage.Record_not_found;
                transationResponse.data = null;
            }
            return transationResponse;
        }

        [HttpPost("GetAllSubscription")]
        [ProducesResponseType(StatusCodes.Status200OK)]

        public async Task<AllSubscriptionResponse> GetAllSubscription([FromBody] AllSubscriptionRequest subscriptionRequest)
        {
            AllSubscriptionResponse allSubscriptionResponse = new AllSubscriptionResponse();
            try
            {
                if (subscriptionRequest.PageSize == 0) subscriptionRequest.PageSize = 10;
                if (subscriptionRequest.PageNumber == 0) subscriptionRequest.PageNumber = 1;
                var result = await _mediator.Send(new GetallListSubscriptionQuery(subscriptionRequest));
                if(result != null && result.Count>0)
                {
                    if (subscriptionRequest.IsExport == true)
                    {
                        if (result != null)
                        {
                            allSubscriptionResponse.data = result;
                            allSubscriptionResponse.StatusCode = 200;
                            allSubscriptionResponse.StatusMessage = RespnoseMessage.Record_found;
                            allSubscriptionResponse.paginationResponse = new PaginationResponse();
                        }
                        else
                        {
                            allSubscriptionResponse.data = new List<GetSubscription>();
                            allSubscriptionResponse.StatusCode = 200;
                            allSubscriptionResponse.StatusMessage = RespnoseMessage.Record_not_found;
                            allSubscriptionResponse.paginationResponse = new PaginationResponse();
                        }
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(subscriptionRequest.SearchParam))
                            result = result.Where(d => d.SubscriptionPlan.ToLower().Contains(subscriptionRequest.SearchParam.ToLower())
                         ).ToList<GetSubscription>();
                        var dataResult = PagedList<GetSubscription>.ToPagedList(result,
                         subscriptionRequest.PageNumber,
                         subscriptionRequest.PageSize);

                        if (dataResult != null)
                        {

                            allSubscriptionResponse.data = dataResult;
                            allSubscriptionResponse.paginationResponse = new PaginationResponse
                            {
                                TotalCount = dataResult.TotalCount,
                                PageSize = dataResult.PageSize,
                                CurrentPage = dataResult.CurrentPage,
                                TotalPages = dataResult.TotalPages,
                                HasNext = dataResult.HasNext,
                                HasPrevious = dataResult.HasPrevious
                            };
                            allSubscriptionResponse.StatusCode = 200;
                            allSubscriptionResponse.StatusMessage = RespnoseMessage.Record_found;
                        }
                        else
                        {

                            allSubscriptionResponse.StatusCode = 200;
                            allSubscriptionResponse.StatusMessage = RespnoseMessage.Record_not_found;
                            allSubscriptionResponse.data = null;
                            allSubscriptionResponse.paginationResponse = new PaginationResponse();
                        }
                        return allSubscriptionResponse;
                    }
                }
                else
                {
                    allSubscriptionResponse.StatusCode = 200;
                    allSubscriptionResponse.StatusMessage = RespnoseMessage.Record_not_found;
                    allSubscriptionResponse.data = null;
                    allSubscriptionResponse.paginationResponse = new PaginationResponse();
                }
                
            }
            catch (Exception ex)
            {
                Log.Information("error occurred :" + ex.Message);
                allSubscriptionResponse.StatusCode = 400;
                allSubscriptionResponse.StatusMessage = ex.Message;
                allSubscriptionResponse.data = null;
                allSubscriptionResponse.paginationResponse = null;
                return allSubscriptionResponse;

            }
            return allSubscriptionResponse;
        }

        [HttpPost("GetAllTransaction")]
        [ProducesResponseType(StatusCodes.Status200OK)]

        public async Task<AllTransactionResponse> GetAllTransaction([FromBody] AllTransactionRequest transactionRequest)
        {
            AllTransactionResponse allTransactionResponse = new AllTransactionResponse();
            try
            {
                _tokenBase.acces_token = await HttpContext.GetTokenAsync("access_token");
                if (transactionRequest.PageSize == 0) transactionRequest.PageSize = 10;
                if (transactionRequest.PageNumber == 0) transactionRequest.PageNumber = 1;
                var result = await _mediator.Send(new GetAllListTransactionQuery(transactionRequest));
                if (result != null && result.Count > 0)
                {
                    if (transactionRequest.IsExport == true)
                    {
                        if (result != null)
                        {
                            allTransactionResponse.data = result;
                            allTransactionResponse.StatusCode = 200;
                            allTransactionResponse.StatusMessage = RespnoseMessage.Record_found;
                            allTransactionResponse.paginationResponse = new PaginationResponse();
                        }
                        else
                        {
                            allTransactionResponse.data = null;
                            allTransactionResponse.StatusCode = 200;
                            allTransactionResponse.StatusMessage = RespnoseMessage.Record_not_found;
                            allTransactionResponse.paginationResponse = new PaginationResponse();
                        }
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(transactionRequest.SearchParam))
                            result = result.Where(d => d.LocationName.ToLower().Contains(transactionRequest.SearchParam.ToLower())
                         ).ToList<GetTransaction>();
                        var dataResult = PagedList<GetTransaction>.ToPagedList(result,
                         transactionRequest.PageNumber,
                         transactionRequest.PageSize);

                        if (dataResult != null)
                        {

                            allTransactionResponse.data = dataResult;
                            allTransactionResponse.paginationResponse = new PaginationResponse
                            {
                                TotalCount = dataResult.TotalCount,
                                PageSize = dataResult.PageSize,
                                CurrentPage = dataResult.CurrentPage,
                                TotalPages = dataResult.TotalPages,
                                HasNext = dataResult.HasNext,
                                HasPrevious = dataResult.HasPrevious
                            };
                            allTransactionResponse.StatusCode = 200;
                            allTransactionResponse.StatusMessage = RespnoseMessage.Record_found;
                        }
                        else
                        {

                            allTransactionResponse.StatusCode = 200;
                            allTransactionResponse.StatusMessage = RespnoseMessage.Record_not_found;
                            allTransactionResponse.data = null;
                            allTransactionResponse.paginationResponse = new PaginationResponse();
                        }
                        return allTransactionResponse;
                    }
                }
                else
                {
                    allTransactionResponse.StatusCode = 200;
                    allTransactionResponse.StatusMessage = RespnoseMessage.Record_not_found;
                    allTransactionResponse.data = null;
                    allTransactionResponse.paginationResponse = new PaginationResponse();
                }
            }
            catch (Exception ex)
            {
                Log.Information("error occurred :" + ex.Message);
                allTransactionResponse.StatusCode = 400;
                allTransactionResponse.StatusMessage = ex.Message;
                allTransactionResponse.data = null;
                allTransactionResponse.paginationResponse = null;
                return allTransactionResponse;

            }
            return allTransactionResponse;
        }
    }
}
