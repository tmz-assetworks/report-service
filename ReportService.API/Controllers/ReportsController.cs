using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReportService.Application.Queries;
using ReportService.Core.ConstantResponse;
using ReportService.Core.Entities.Charger;
using ReportService.Core.Response;
using ReportService.Infrastructure.Helper;
using Serilog;
using System.Net;

namespace ReportService.API.Controllers
{
    [Route("api/v1/[controller]/")]
    [ApiController]
    [Authorize]
    public class ReportsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IConfiguration _configuration;
        TokenBase _tokenBase;

        private readonly double perkwtRate = 0;
        private readonly double gasolineInKiloWatt = 0;
        private readonly double lbsofCO2emitted = 0;
      

        public ReportsController(IMediator mediator, IConfiguration configuration,TokenBase token)
        {
            _mediator = mediator;
            _configuration = configuration;
            gasolineInKiloWatt = (double)Convert.ToDouble(this._configuration.GetSection("GasolineIoKiloWatt").GetSection("GallongasolineKiloWatt").Value);
            lbsofCO2emitted = (double)Convert.ToDouble(this._configuration.GetSection("GasolineIoKiloWatt").GetSection("lbsofCO2emitted").Value);
            perkwtRate = (double)Convert.ToDouble(this._configuration.GetSection("EneryRatePerKg").GetSection("perkwtRate").Value);
            _tokenBase=token;
        }
        [HttpPost("ChargingSession")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<ChargingSessionByLocationForChartResponse>>> ChargingSession([FromBody] ChargerSessionRequest chargerSessionRequest)
        {
            try
            {
                _tokenBase.acces_token = await HttpContext.GetTokenAsync("access_token");

                var result = await _mediator.Send(new GetAllChargingSessionQuery(chargerSessionRequest.LocationIds, chargerSessionRequest.Duration, chargerSessionRequest.ChargerBoxId));
                return result == null ? NotFound() : this.Ok(result);
            }
            catch (Exception ex)
            {
                Log.Information("error occurred :" + ex.Message);
                return this.BadRequest($"Exception: {ex.Message}");
            }
        }
        [HttpPost("ChargingSessionlength")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<ChargingSessionLenghtByLocationForChartResponse>>> ChargingSessionlength([FromBody] ChargerSessionRequest chargerSessionRequest)
        {
            try
            {
                _tokenBase.acces_token = await HttpContext.GetTokenAsync("access_token");

                var result = await _mediator.Send(new GetAllChargingSessionLenghtQuery(chargerSessionRequest.LocationIds, chargerSessionRequest.Duration, chargerSessionRequest.ChargerBoxId));
                return result == null ? NotFound() : this.Ok(result);
            }
            catch (Exception ex)
            {
                Log.Information("error occurred :" + ex.Message);
                return this.BadRequest($"Exception: {ex.Message}");
            }
        }

        [HttpPost("GetUpComingSession")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<UpcomingSessionBOForChartResponse>>> GetUpComingSessionByLocationID([FromBody] LocationOpratorRequest locationOpratorRequest)
        {
            try
            {
                _tokenBase.acces_token = await HttpContext.GetTokenAsync("access_token");

                var result = await _mediator.Send(new GetUpcomingSessionsByLocationIDQuery(locationOpratorRequest.LocationIds, locationOpratorRequest.OperatorId));
                return result == null ? NotFound() : this.Ok(result);
            }
            catch (Exception ex)
            {
                Log.Information("error occurred :" + ex.Message);
                return this.BadRequest($"Exception: {ex.Message}");
            }
        }

        [HttpGet("GetInvalidBootChartData")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<ChartResult>> GetInvalidBootChartData([FromQuery] ChartDuration request)
        {
            _tokenBase.acces_token = await HttpContext.GetTokenAsync("access_token");
            var result = await _mediator.Send(new GetChartQuery(request.Duration));
            return Ok(result);
            
        }

        [HttpPost("GetInvalidSessions")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<InvalidSessionForChartResponse>> GetInvalidSessions([FromBody] ChartDuration request)
        {
            _tokenBase.acces_token = await HttpContext.GetTokenAsync("access_token");
            var result = await _mediator.Send(new GetInvalidSessionQuery(request.Duration));
            return Ok(result);
        }

        [HttpPost("GetInvalidOCPPCommands")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<InvalidBootNotificationDetailResponse>> GetInvalidOCPPCommands([FromBody] InvalidCommandRequest request)
            {
            _tokenBase.acces_token = await HttpContext.GetTokenAsync("access_token");
            var result = await _mediator.Send(new GetInvalidCommandDetailsListQuery(request.RequestType, request.Duration, request.LocationIds, request.StartDate, request.EndDate));
            return Ok(result);
        }

        [HttpGet("GetCommandAlerts")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<AlertChartResponse>> GetCommandAlerts([FromQuery] ChartDuration duration)
        {
            _tokenBase.acces_token = await HttpContext.GetTokenAsync("access_token");
            var result = await _mediator.Send(new GetCommandAlertsQuery(duration.Duration));
            return Ok(result);
        }

        [HttpGet("GetLocations")]
        [ProducesResponseType(typeof(AllLocationNameResponse), StatusCodes.Status200OK)]
        public async Task<ActionResult<AllLocationNameResponse>> GetLocations(CancellationToken cancellationToken)
        {
            _tokenBase.acces_token = await HttpContext.GetTokenAsync("access_token");
            AllLocationNameResponse allLocationNameResponse = new AllLocationNameResponse();
            List<LocationData> location = await _mediator.Send(
                new GetLocationsQuery(),
                cancellationToken);

            allLocationNameResponse.StatusMessage = RespnoseMessage.Record_found;
            allLocationNameResponse.StatusCode = (int)HttpStatusCode.OK;
            allLocationNameResponse.data = location;

            return allLocationNameResponse;
        }

        #region Energy Reports

        /// <summary>
        /// MTCo2SavedEnergy Graph API
        /// </summary>
        /// <param name="mt_Co2SavedRequest"></param>
        /// <returns></returns>
        [HttpPost("GetMTCoSavedEnergy")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<MT_CO2SavedResponse>> GetMTCoSavedEnergy([FromBody] MT_CO2SavedRequest mt_Co2SavedRequest)
        {
            MT_CO2SavedResponse mT_CO2SavedResponse = new MT_CO2SavedResponse();
            try
            {
                _tokenBase.acces_token = await HttpContext.GetTokenAsync("access_token");
                var result = await _mediator.Send(new GetMTCoSavedEnergyQuery(mt_Co2SavedRequest.duration, mt_Co2SavedRequest.locationIds, mt_Co2SavedRequest.operatorId));
                mT_CO2SavedResponse.StatusCode = (int)HttpStatusCode.OK;
                mT_CO2SavedResponse.data = result;
                if (result is not null && result.Count()> 0) mT_CO2SavedResponse.StatusMessage = RespnoseMessage.Record_found;
                else mT_CO2SavedResponse.StatusMessage = RespnoseMessage.Record_not_found;
                return mT_CO2SavedResponse;
            }
            catch (Exception ex)
            {
                Log.Information("error occurred : " + ex.Message);
                mT_CO2SavedResponse.StatusCode = (int)HttpStatusCode.BadRequest;
                mT_CO2SavedResponse.StatusMessage = RespnoseMessage.Opeartion_Failed;
                return mT_CO2SavedResponse;
            }
        }
        #endregion  Energy Reports

        [HttpPost("GetEnergyUsed")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<List<EnergyUsedBOForChartResponse>>> GetEnergyUsedByLocationID([FromBody] ChargerSessionRequest chargerSessionRequest)
        {
            try
            {
                _tokenBase.acces_token = await HttpContext.GetTokenAsync("access_token");

                var result = await _mediator.Send(new GetEnergyByLocationIDQuery(chargerSessionRequest.LocationIds, chargerSessionRequest.Duration, chargerSessionRequest.ChargerBoxId));
                return result == null ? NotFound() : this.Ok(result);
            }
            catch (Exception ex)
            {
                Log.Information("error occurred :" + ex.Message);
                return this.BadRequest($"Exception: {ex.Message}");
            }
        }
        [HttpPost("GetMilesAddedByLocation")]
        [Produces("application/json")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(403)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<List<MilesAddedByLocation>>> GetMilesAddedByLocation([FromBody] MilesAddedByLocationRequest milesAddedByLocationRequest)
        {
            try
            {
                _tokenBase.acces_token = await HttpContext.GetTokenAsync("access_token");

                var result = await _mediator.Send(new GetMilesAddedByLocationQuery(milesAddedByLocationRequest.LocationIds, milesAddedByLocationRequest.Duration, milesAddedByLocationRequest.chargerBoxId));
                return result == null ? NotFound() : this.Ok(result);
            }
            catch (Exception ex)
            {
                return this.BadRequest($"Exception: {ex.Message}");
            }
        }

        [HttpPost("Getgasolinegallon")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<GasolinegallonChartResponse>> Getgasolinegallon([FromBody] ChargerSessionRequest chargerSessionRequest)
        {
            GasolinegallonChartResponse obj = new GasolinegallonChartResponse();
            try
            {
                _tokenBase.acces_token = await HttpContext.GetTokenAsync("access_token");

                var result = await _mediator.Send(new GetAllChargingSessionLenghtQuery(chargerSessionRequest.LocationIds, chargerSessionRequest.Duration, chargerSessionRequest.ChargerBoxId));
                foreach (ChargingSessionLenghtByLocationChartBO item in result.data)
                {
                    GasolinegallonChart finalon = new GasolinegallonChart();
                    finalon.Gasolinegallon = Math.Round(Convert.ToDouble(item.SessionLenght.Value) / gasolineInKiloWatt, 2).ToString("0.00");
                    finalon.svalue = item.svalue;
                    finalon.times = item.times;
                    obj.data.Add(finalon);
                }
                if (obj.data.Count > 0)
                {
                    obj.StatusMessage = RespnoseMessage.Record_found;
                    obj.StatusCode = 200;
                }              
                else
                {
                    
                    obj.StatusMessage = RespnoseMessage.Record_not_found;
                    obj.StatusCode = 200;
                }
                obj.data = obj.data.OrderBy(x => x.svalue).ToList();
                return obj == null ? NotFound() : this.Ok(obj);
            }
            catch (Exception ex)
            {
                obj.StatusMessage = RespnoseMessage.Opeartion_Failed;
                obj.StatusCode = 404;
                obj.data = null;

                Log.Information("error occurred :" + ex.Message);
                return obj;
            }
        }

        [HttpPost("GetAvialableChargerCountMonthWise")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<AvialableChargerResponse>> GetAvialableChargerCountMonthWise([FromBody] AvialableChargerRequest chargerAvialableRequest)
        {
            AvialableChargerResponse obj = new AvialableChargerResponse();
            try
            {
                _tokenBase.acces_token = await HttpContext.GetTokenAsync("access_token");

                obj = await _mediator.Send(new GetAvialableChargerQuery(chargerAvialableRequest.LastDurationMonth));
                if (obj.data?.Count > 0)
                {
                    obj.StatusMessage = RespnoseMessage.Record_found;
                    obj.StatusCode = 200;
                }
                else
                {
                    obj.StatusMessage = RespnoseMessage.Record_not_found;
                    obj.StatusCode = 200;
                }
                return obj == null ? NotFound() : this.Ok(obj);
            }
            catch (Exception ex)
            {
                Log.Error($"Error occurred: {ex.Message}", ex);
                obj.StatusMessage = RespnoseMessage.Opeartion_Failed;
                obj.StatusCode = 404;
                obj.data = null;

                Log.Information("error occurred :" + ex.Message);
                return obj;
            }
        }

        [HttpPost("GetPaymentReportMonthWise")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<PaymentReportResponse>> GetPaymentReportMonthWise([FromBody] PaymentReportRequest chargerAvialableRequest)
        {
            PaymentReportResponse obj = new PaymentReportResponse();
            try
            {
                _tokenBase.acces_token = await HttpContext.GetTokenAsync("access_token");

                obj = await _mediator.Send(new GetPaymentReportQuery(chargerAvialableRequest.LastDurationMonth));
                if (obj.data?.Count > 0)
                {
                    obj.StatusMessage = RespnoseMessage.Record_found;
                    obj.StatusCode = 200;
                }
                else
                {
                    obj.StatusMessage = RespnoseMessage.Record_not_found;
                    obj.StatusCode = 200;
                }
                return obj == null ? NotFound() : this.Ok(obj);
            }
            catch (Exception ex)
            {
                obj.StatusMessage = RespnoseMessage.Opeartion_Failed;
                obj.StatusCode = 404;
                obj.data = null;

                Log.Information("error occurred :" + ex.Message);
                return obj;
            }
        }
    }
}
