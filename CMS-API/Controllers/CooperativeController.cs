using Application_Layer.Interfaces;
using CMS_API.Models;
using CMS_API.Services;
using Crop_Management_System.Services;
using Domain_Layer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace CMS_API.Controllers
{
    //Farmer
    [AllowAnonymous]
    public class CooperativeController : BaseController
    {
        private readonly IDataService _db;
        public JsonResponse _response = new JsonResponse();
        public ResponseModel responseBody = new ResponseModel();
        public DynamicResponse _farmerResponse;
        List<ResponseModel> jsonResponseArray = new List<ResponseModel>();

        public CooperativeController(IDataService db)
        {
            _db = db;
        }

        //--create
        [HttpPost]
        [Route("createCooperative")]
        public async Task<ActionResult<CooperativeModel>> createCooperative([FromBody] CooperativeRequestModel model)
        {
            EmailHandlerApi email = new EmailHandlerApi();
            int attempt = 1;

            try
            {
                foreach (var modelData in model.Results)
                {
                    try
                    {
                        var cooperativeData = await _db.CooperativeGet(modelData.Id);
                        if (cooperativeData == null)
                        {
                            var output = await _db.CooperativeCreate(modelData);
                            jsonResponseArray.Add(new ResponseModel
                            {
                                error = false,
                                results = output
                            });

                        }
                        else
                        {

                            var output = await _db.CooperativeUpdate(modelData);

                            jsonResponseArray.Add(new ResponseModel
                            {
                                error = false,
                                results = output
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
                await email.emailLogger("muyangwam@netone.co.zm", e.Message, "API Exception");
                return _response.errorResponse(e.Message);
            }
        }

        [HttpPost]
        [Route("createMembershipFee")]
        public async Task<ActionResult<MembershipModel>> createMembershipFee([FromBody] MembershipRequestModel model)
        {
            EmailHandlerApi email = new EmailHandlerApi();
            int attempt = 1;

            try
            {
                foreach (var modelData in model.Results)
                {
                    try
                    {
                        var output = await _db.MembershipFeeCreate(modelData);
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
                await email.emailLogger("muyangwam@netone.co.zm", e.Message, "API Exception");
                return _response.errorResponse(e.Message);
            }
        }

        //get
        [HttpGet]
        [Route("getCooperative")]
        public async Task<ActionResult<CooperativeModel>> getCooperativeById(int id)
        {
            try
            {
                var output = await _db.CooperativeGet(id);
                return _response.getResponse(output, "Cooperative not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("getCooperativesByLocation")]
        public async Task<ActionResult<IEnumerable<CooperativeModel>>> getCooperativesByLocation(string location, int page = 1)
        {
            try
            {
                var output = await _db.CooperativesGetByLocation(location, page);
                if (output != null)
                {
                    PaginationData paginationData = new PaginationData
                    {
                        tablename = "Cooperatives",
                        Column = "ProvinceCode",
                        Id = location,
                        rowCount = 750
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
                        errorMessage = "Cooperatives does not exist"
                    };
                    return Ok(response);
                }
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        //getAll
        [HttpGet]
        [Route("getAllCooperative")]
        public async Task<ActionResult<IEnumerable<CooperativeModel>>> getAllCooperative()
        {
            try
            {
                var output = await _db.CooperativeGetAll();
                return _response.getResponse(output, "Cooperative not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        //update
        [HttpPost]
        [Route("updateCooperative")]
        public async Task<ActionResult<CooperativeModel>> updateCooperative([FromBody] CooperativeModel model)
        {
            try
            {
                await _db.CooperativeUpdate(model);
                return _response.getResponse("", "Cooperative not updated");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        //delete
        [HttpGet]
        [Route("deleteCooperative")]
        public async Task<ActionResult<CooperativeModel>> deleteCooperative(int id)
        {
            try
            {
                var userData = await _db.CooperativeGet(id);
                await _db.CooperativeDelete(id);
                return _response.getResponse("", "Cooperative Could not be deleted");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        //getAll
        [HttpGet]
        [Route("getAllMembershipFees")]
        public async Task<ActionResult<IEnumerable<MembershipModel>>> getAllMembershipFees()
        {
            try
            {
                var output = await _db.MembershipFeesGetAll();
                return _response.getResponse(output, "Membership Fees not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("getMembershipFeesByLocation")]
        public async Task<ActionResult<IEnumerable<MembershipModel>>> getMembershipFeesByLocation(string location, int page = 1)
        {
            try
            {
                var output = await _db.MembershipFeesGetByLocation(location, page);
                if (output != null)
                {
                    PaginationData paginationData = new PaginationData
                    {
                        tablename = "MembershipFees",
                        Column = "ChiefdomCode",
                        Id = location,
                        rowCount = 750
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
                        errorMessage = "Membership Fees does not exist"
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