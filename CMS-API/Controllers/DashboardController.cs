using Application_Layer.Interfaces;
using CMS_API.Services;
using Domain_Layer.Models;
using Domain_Layer.Models.v2;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS_API.Controllers
{
    [AllowAnonymous]
    public class DashboardController : BaseController
    {
        private readonly IDataService _db;
        public JsonResponse _response = new JsonResponse();

        public DashboardController(IDataService db)
        {
            _db = db;
        }

        [HttpPost]
        [Route("v2/getDashboardStats")]
        public async Task<ActionResult<DashboardDataDto>> DashboardStatsVersion2()
        {
            try
            {
                var output = await _db.DashboardStatsVersion2();
                return _response.getResponse(output, "DashboardStats found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }
    }
}