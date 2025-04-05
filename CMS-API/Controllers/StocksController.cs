using Application_Layer.Interfaces;
using CMS_API.Services;
using Domain_Layer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using static Domain_Layer.Models.StatsModel;
using static Domain_Layer.Models.StocksModel;

namespace CMS_API.Controllers
{
    [AllowAnonymous]
    public class StocksController : BaseController
    {
        private readonly IDataService _db;
        public JsonResponse _response = new JsonResponse();

        public StocksController(IDataService db)
        {
            _db = db;
        }

        [HttpPost]
        [Route("getStockMovement")]
        public async Task<ActionResult<List<StockModel>>> StockMovementGet([FromBody] TransactionFilter model)
        {
            try
            {
                var output = await _db.StockMovementGet(model);
                return _response.getResponse(output, "Stock Movement Found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpPost]
        [Route("getStockTake")]
        public async Task<ActionResult<List<StockModel>>> StockTakeGet([FromBody] TransactionFilter model)
        {
            try
            {
                var output = await _db.StockTakeGet(model);
                return _response.getResponse(output, "Stock Take Found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }
    }
}