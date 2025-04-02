using Application_Layer.Interfaces;
using CMS_API.Models;
using CMS_API.Services;
using Crop_Management_System.Services;
using Domain_Layer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_API.Controllers
{
    [AllowAnonymous]
    public class TransporterController : BaseController
    {
        private readonly IDataService _db;
        public JsonResponse _response = new JsonResponse();
        public ResponseModel responseBody = new ResponseModel();
        List<ResponseModel> jsonResponseArray = new List<ResponseModel>();

        public TransporterController(IDataService db)
        {
            _db = db;
        }

        #region Transporter
        [HttpPost]
        [Route("CreateTransporter")]
        public async Task<ActionResult<TransporterModel>> createTransporter([FromBody] TransporterRequestModel model)
        {
            EmailHandlerApi email = new EmailHandlerApi();
            int attempt = 1;

            try
            {
                foreach (var modelData in model.Results)
                {
                    try
                    {
                        var output = await _db.TransporterCreate(modelData);
                        jsonResponseArray.Add(new ResponseModel
                        {
                            error = false,
                            results = output
                        });
                    }
                    catch (Exception e)
                    {
                        jsonResponseArray.Add(new ResponseModel
                        {
                            error = true,
                            errorMessage = e.Message
                        });

                    }
                }
                return _response.getResponse(jsonResponseArray, "");
            }
            catch (Exception e)
            {
                await email.emailLogger("mukuni.muyangwa@hotmail.com", e.Message, "API Exception");
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("getTransporterByLocation")]
        public async Task<ActionResult<TransporterModel>> getTransporterByLocation(string satelite, string location, int page = 1, int rowCount = 80)
        {
            try
            {
                var output = await _db.TransporterGetByLocation(satelite, location, page, rowCount);
                if (output != null)
                {
                    TransporterPaginationData paginationData = new TransporterPaginationData
                    {
                        tablename = "tblTransporters",
                        Column = "FromLoc",
                        Id = satelite,
                        Column2 = "ToLoc",
                        Id2 = location,
                        rowCount = rowCount
                    };
                    var paginationDataa = await _db.TransporterPaginationData(paginationData);
                    DynamicResponse response = new DynamicResponse
                    {
                        error = false,
                        TotalRows = paginationDataa.TotalRows,
                        TotalPage = paginationDataa.TotalPage,
                        results = output
                    };
                    return Ok(response);
                }
                else
                {
                    ResponseModel response = new ResponseModel
                    {
                        error = true,
                        errorMessage = "Transporter does not exist"
                    };
                    return Ok(response);
                }
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("getTransporterByRegion")]
        public async Task<ActionResult<TransporterModel>> getTransporterByRegion(string location)
        {
            try
            {
                var output = await _db.TransporterGetByRegion(location);
                return _response.getResponse(output, "Transporters not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("getTransporterLocation")]
        public async Task<ActionResult<TransporterModel>> getTransporterLocation(string location)
        {
            try
            {
                var output = await _db.TransporterGetLocation(location);
                return _response.getResponse(output, "Transporters not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }
        #endregion
    }
}
