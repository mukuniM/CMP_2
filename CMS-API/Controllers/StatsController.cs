using Application_Layer.Interfaces;
using CMS_API.Services;
using Domain_Layer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using static Domain_Layer.Models.StatsModel;

namespace CMS_API.Controllers
{
    [AllowAnonymous]
    public class StatsController : BaseController
    {
        private readonly IDataService _db;
        public JsonResponse _response = new JsonResponse();

        public StatsController(IDataService db)
        {
            _db = db;
        }

        [HttpPost]
        [Route("getFarmerSalesCrop")]
        public async Task<ActionResult<List<DashboardFarmerSalesCropModel>>> DashboardFarmerSalesCrop()
        {
            try
            {
                var output = await _db.DashboardFarmerSalesCrop();
                return _response.getResponse(output, "DashboardStats found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpPost]
        [Route("getDashboardStats")]
        public async Task<ActionResult<DashboardStatsModel>> DashboardStats([FromBody] StatsFilterModel model)
        {
            try
            {
                var output = await _db.DashboardStats(model);
                return _response.getResponse(output, "DashboardStats found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("getAllLogs")]
        public async Task<ActionResult<List<LogsModel>>> LogsGetAll(string source, string action)
        {
            try
            {
                var output = await _db.LogsGetAll(source, action);
                return _response.getResponse(output, "Logs found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpPost]
        [Route("getDashboardStatsWeeklyOverview")]
        public async Task<ActionResult<List<DashboardWeeklyStatsModel>>> DashboardStatsWeeklyOverview()
        {
            try
            {
                var output = await _db.DashboardStatsWeeklyOverview();
                return _response.getResponse(output, "DashboardStats found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpPost]
        [Route("getDashboardStatsTonnage")]
        public async Task<ActionResult<List<DashboardStatsTonnageModel>>> DashboardStatsTonnage()
        {
            try
            {
                var output = await _db.DashboardStatsTonnage();
                return _response.getResponse(output, "DashboardStats found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpPost]
        [Route("getDashboardStatsTonnagePurchased")]
        public async Task<ActionResult<List<DashboardWeeklyStatsModel>>> DashboardStatsTonnagePurchased()
        {
            try
            {
                var output = await _db.DashboardStatsTonnagePurchased();
                return _response.getResponse(output, "DashboardStats found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        //get
        [HttpGet]
        [Route("getDeviceStats")]
        public async Task<ActionResult<DevicesModel>> DeviceStats()
        {
            try
            {
                var output = await _db.DeviceStats();
                return _response.getResponse(output, "Device Stats found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("getTransactionStats")]
        public async Task<ActionResult<TransactionStatsModel>> TransactionStats()
        {
            try
            {
                var output = await _db.SalesStats();
                return _response.getResponse(output, "Sales Stats found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("getFarmerStats")]
        public async Task<ActionResult<TransactionStatsModel>> FarmerStats()
        {
            try
            {
                var output = await _db.FarmerStats();
                return _response.getResponse(output, "Farmer Stats found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("getSalesStats")]
        public async Task<ActionResult<DevicesModel>> SalesStats()
        {
            try
            {
                var output = await _db.SalesStats();
                return _response.getResponse(output, "Transaction Stats found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("getTransactionStatsByDistrict")]
        public async Task<ActionResult<DevicesModel>> TransactionStatsByDistrict(string districtCode)
        {
            try
            {
                var output = await _db.TransactionStatsByDistrict(districtCode);
                return _response.getResponse(output, "Transaction Stats found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("getTransactionStatsByChiefdom")]
        public async Task<ActionResult<DevicesModel>> TransactionStatsByChiefdom(string chiefdomCode)
        {
            try
            {
                var output = await _db.TransactionStatsByChiefdom(chiefdomCode);
                return _response.getResponse(output, "Transaction Stats found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpPost]
        [Route("LoadingStatsGetFiltered")]
        public async Task<ActionResult<LoadingOrderDashboardStats>> LoadingStatsGetFiltered([FromBody] TransactionFilter model)
        {
            try
            {
                var output = await _db.LoadingStatsGetFiltered(model);
                return _response.getResponse(output, "Loading Order Stats not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("getLoadingStatsByChiefdom")]
        public async Task<ActionResult<DevicesModel>> LoadingStatsByChiefdom(string chiefdomCode)
        {
            try
            {
                var output = await _db.LoadingStatsByChiefdom(chiefdomCode);
                return _response.getResponse(output, "Loading Stats found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpPost]
        [Route("GoodsReceivedStatsGetFiltered")]
        public async Task<ActionResult<TransactionStatsModel>> GoodsReceivedStatsGetFiltered([FromBody] TransactionFilter model)
        {
            try
            {
                var output = await _db.GoodsReceivedStatsGetFiltered(model);
                return _response.getResponse(output, "Goods Received Stats not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("getGoodsReceivedStatsByChiefdom")]
        public async Task<ActionResult<DevicesModel>> GoodsReceivedStatsByChiefdom(string chiefdomCode)
        {
            try
            {
                var output = await _db.GoodsReceivedStatsByChiefdom(chiefdomCode);
                return _response.getResponse(output, "Goods Received Stats found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("getSalesStatsByDistrict")]
        public async Task<ActionResult<DevicesModel>> SalesStatsByDistrict(string districtCode)
        {
            try
            {
                var output = await _db.SalesStatsByDistrict(districtCode);
                return _response.getResponse(output, "Sales Stats found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }


        [HttpPost]
        [Route("getTransactionStatsByYear")]
        public async Task<ActionResult<StatsByYear>> TransactionStatsByYear([FromBody] StatsFilterModel model)
        {
            try
            {
                var output = await _db.TransactionStatsByYear(model);
                return _response.getResponse(output, " Stats found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpPost]
        [Route("getTransactionStatsByWeek")]
        public async Task<ActionResult<StatsByWeek>> TransactionStatsByWeek([FromBody] StatsFilterModel model)
        {
            try
            {
                var output = await _db.TransactionStatsByWeek(model);
                return _response.getResponse(output, " Stats found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpPost]
        [Route("getTransactionStatsBySatelietSales")]
        public async Task<ActionResult<StatsBySatelietSales>> TransactionStatsBySatelietSales([FromBody] StatsFilterModel model)
        {
            try
            {
                var output = await _db.TransactionStatsBySatelietSales(model);
                return _response.getResponse(output, " Stats found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpPost]
        [Route("getTransactionStatsByCropsSold")]
        public async Task<ActionResult<StatsBySatelietSales>> TransactionStatsByCropsSold([FromBody] StatsFilterModel model)
        {
            try
            {
                var output = await _db.TransactionStatsByCropsSold(model);
                return _response.getResponse(output, " Stats found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }
    }
}