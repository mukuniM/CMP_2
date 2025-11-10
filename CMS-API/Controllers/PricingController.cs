using Application_Layer.Interfaces;
using CMS_API.Models;
using CMS_API.Services;
using Domain_Layer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_API.Controllers
{
    [AllowAnonymous]
    public class PricingController : BaseController
    {
        private readonly IDataService _db;
        public ResponseModel responseBody = new ResponseModel();
        public JsonResponse _response = new JsonResponse();

        public PricingController(IDataService db)
        {
            _db = db;
        }

        [HttpPost]
        [Route("createPricing")]
        public async Task<ActionResult<PricingModel>> createPricing([FromBody] PricingRequestModel model)
        {
            try
            {
                List<ResponseModel> jsonResponseArray = new List<ResponseModel>();
                foreach (var modelData in model.Results)
                {
                    try
                    {

                        var output = await _db.PricingCreate(modelData);
                        if (output > 0 || output == -1)
                        {
                            jsonResponseArray.Add(new ResponseModel
                            {
                                error = false,
                                results = await _db.PricingGetByReferenceNo(modelData.ReferenceNo)
                            });
                        } else 
                        {
                            jsonResponseArray.Add(new ResponseModel
                            {
                                error = true,
                                errorMessage = "Failed to insert pricing transaction " + modelData.ReferenceNo
                            });
                        }
                    }
                    catch (Exception e)
                    {
                        await _db.LogActivity("Mobile", "Exception: " + e.Message, modelData.ReferenceNo, "Create Pricing Transaction", modelData.CreatedBy.ToString(), JsonConvert.SerializeObject(model.Results));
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
                await _db.LogActivity("Mobile", "Exception: " + e.Message, model.Results.First().ReferenceNo, "Create Pricing Transaction", model.Results.First().CreatedBy.ToString(), JsonConvert.SerializeObject(model.Results));
                return _response.errorResponse(e.Message);
            }
        }

        //get
        [HttpGet]
        [Route("getPricing")]
        public async Task<ActionResult<PricingModel>> getPricingById(int id)
        {
            try
            {
                var output = await _db.PricingGet(id);
                return _response.getResponse(output, "Pricing not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        //getAll
        [HttpPost]
        [Route("getAllPricing")]
        public async Task<ActionResult<IEnumerable<PricingModel>>> getAllPricing([FromBody] TransactionFilter model)
        {
            try
            {
                var output = await _db.PricingGetAll(model);
                return _response.getResponse(output, "Pricing not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        //getAll
        [HttpGet]
        [Route("getPricingByLocation")]
        public async Task<ActionResult<IEnumerable<PricingModel>>> PricingGetByLocation(string location, int page = 1, int rowCount = 80)
        {
            try
            {
                var output = await _db.PricingGetByLocation(location, page, rowCount);
                if (output != null)
                {
                    PaginationData paginationData = new PaginationData
                    {
                        tablename = "PricingTransactions",
                        Column = "FscCode",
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
                        errorMessage = "Pricing does not exist"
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
