using Application_Layer.Interfaces;
using CMS_API.Models;
using CMS_API.Services;
using Domain_Layer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CMS_API.Controllers
{
    [AllowAnonymous]
    public class SalesController : BaseController
    {
        private readonly IDataService _db;
        public ResponseModel responseBody = new ResponseModel();
        public JsonResponse _response = new JsonResponse();

        public SalesController(IDataService db)
        {
            _db = db;
        }

        [HttpPost]
        [Route("createGIN")]
        public async Task<ActionResult<GINModel>> createGIN([FromBody] GINRequestModel model)
        {
            try
            {
                List<ResponseModel> jsonResponseArray = new List<ResponseModel>();
                foreach (var modelData in model.Results)
                {
                    try
                    {
                        if (modelData.DOPreparedBy != null)
                        {
                            modelData.GINStatus = "Approved";
                        }

                        //get crop details
                        var cropDetails = await _db.CropsGetByName(modelData.ItemDescr);
                        modelData.ItemNum = cropDetails.ItemNo;
                        //modelData.sUnit = cropDetails.StockUnit;

                        var output = await _db.GINCreate(modelData);
                        if (output == 0)
                        {
                            jsonResponseArray.Add(new ResponseModel
                            {
                                error = false,
                                results = await _db.GINGetById(modelData.STranNo)
                            });
                        }
                        else
                        {
                            jsonResponseArray.Add(new ResponseModel
                            {
                                error = true,
                                errorMessage = "Error while making sale"
                            });
                        }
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
                return _response.errorResponse(e.Message);
            }
        }

        //get
        [HttpGet]
        [Route("getGIN")]
        public async Task<ActionResult<GINModel>> getGINById(string id)
        {
            try
            {
                var output = await _db.GINGetById(id);
                return _response.getResponse(output, "GIN not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpPost]
        [Route("updateGIN")]
        public async Task<ActionResult<TransactionsModel>> updateGIN([FromBody] GINModel model)
        {
            try
            {
                await _db.GINUpdate(model);
                return _response.getResponse("", "GIN not updated");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        //getAll
        [HttpPost]
        [Route("getAllGIN")]
        public async Task<ActionResult<IEnumerable<GINModel>>> getAllGIN([FromBody] TransactionFilter model)
        {
            try
            {
                var output = await _db.GINGetAll(model);
                return _response.getResponse(output, "GIN not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        //getAll
        [HttpGet]
        [Route("getGINByLocation")]
        public async Task<ActionResult<IEnumerable<GINModel>>> GINGetByLocation(String location, int page = 1, int rowCount = 80)
        {
            try
            {
                var output = await _db.GINGetByLocation(location, page, rowCount);
                if (output != null)
                {
                    PaginationData paginationData = new PaginationData
                    {
                        tablename = "netTrpTGin",
                        Column = "SLocationID",
                        Id = location,
                        rowCount = rowCount
                    };
                    var paginationDataa = await _db.PaginationData(paginationData);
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
                        errorMessage = "GIN does not exist"
                    };
                    return Ok(response);
                }
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }
    }
}
