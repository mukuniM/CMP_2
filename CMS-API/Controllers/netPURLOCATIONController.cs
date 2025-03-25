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
    public class netPURLOCATIONController : BaseController
    {
        private readonly IDataService _db;
        public JsonResponse _response = new JsonResponse();
        List<ResponseModel> jsonResponseArray = new List<ResponseModel>();

        public netPURLOCATIONController(IDataService db)
        {
            _db = db;
        }

        [HttpGet]
        [Route("getAllLocations")]
        public async Task<ActionResult<IEnumerable<netPurLocationModel>>> getAllLocations()
        {
            try
            {
                var output = await _db.LocationGetAll();
                return _response.getResponse(output, "Locations not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpPost]
        [Route("createProvinceWeb")]
        public async Task<ActionResult<netPurLocationModel>> createProvince([FromBody] LocationRequestModel model)
        {
            int attempt = 1;

            try
            {
                foreach (var modelData in model.Results)
                {
                    try
                    {
                        var modelRecord = await _db.NetLocationGet(modelData.LOCATION);
                        if (modelRecord == null)
                        {
                            var output = await _db.NetProvinceCreate(modelData);
                            jsonResponseArray.Add(new ResponseModel
                            {
                                error = false,
                                results = output
                            });

                        }
                        else
                        {

                            //var output = await _db.CooperativeUpdate(modelData);
                            var output = "Exists";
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
                return _response.errorResponse(e.Message);
            }
        }

        [HttpPost]
        [Route("updateProvinceWeb")]
        public async Task<ActionResult<netPurLocationModel>> updateProvince([FromBody] netPurLocationModel model)
        {
            int attempt = 1;

            try
            {
                var output = await _db.NetProvinceUpdate(model);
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
            return _response.getResponse(jsonResponseArray, "");
        }

        [HttpGet]
        [Route("getProvinces")]
        public async Task<ActionResult<IEnumerable<netPurLocationModel>>> getProvinces()
        {
            try
            {
                var output = await _db.NetProvinceGet();
                return _response.getResponse(output, "Province not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("getProvincesByCode")]
        public async Task<ActionResult<IEnumerable<netPurLocationModel>>> getProvincesByCode(string provinceCode)
        {
            try
            {
                var output = await _db.NetProvinceGetByCode(provinceCode);
                return _response.getResponse(output, "Province not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpPost]
        [Route("updateDistrictWeb")]
        public async Task<ActionResult<netPurLocationModel>> updateDistrict([FromBody] netPurLocationModel model)
        {
            int attempt = 1;

            try
            {
                var output = await _db.NetDistrictUpdate(model);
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

            return _response.getResponse(jsonResponseArray, "");
        }

        [HttpPost]
        [Route("createDistrictWeb")]
        public async Task<ActionResult<netPurLocationModel>> createDistrict([FromBody] LocationRequestModel model)
        {
            int attempt = 1;

            try
            {
                foreach (var modelData in model.Results)
                {
                    try
                    {
                        var modelRecord = await _db.NetLocationGet(modelData.LOCATION);
                        if (modelRecord == null)
                        {
                            var output = await _db.NetDistrictCreate(modelData);
                            jsonResponseArray.Add(new ResponseModel
                            {
                                error = false,
                                results = output
                            });

                        }
                        else
                        {

                            //var output = await _db.CooperativeUpdate(modelData);
                            var output = "Exists";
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
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("getDistrictsByCode")]
        public async Task<ActionResult<IEnumerable<netPurLocationModel>>> getDistrictsByCode(string districtCode)
        {
            try
            {
                var output = await _db.NetDistrictGetByCode(districtCode);
                return _response.getResponse(output, "District not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("getDistricts")]
        public async Task<ActionResult<IEnumerable<netPurLocationModel>>> getDistricts(string provinceCode)
        {
            try
            {
                var output = await _db.NetDistrictGet(provinceCode);
                return _response.getResponse(output, "Districts not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("getDistrictByName")]
        public async Task<ActionResult<IEnumerable<netPurLocationModel>>> getDistrictsByName(string provinceCode, string district)
        {
            try
            {
                var output = await _db.NetDistrictGetByName(provinceCode, district);
                return _response.getResponse(output, "Districts not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("getChiefdomByCode")]
        public async Task<ActionResult<IEnumerable<netPurLocationModel>>> getChiefdomByCode(string chiefdomCode)
        {
            try
            {
                var output = await _db.NetChiefdomGetByCode(chiefdomCode);
                return _response.getResponse(output, "Chiefdom not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpPost]
        [Route("updateChiefdomWeb")]
        public async Task<ActionResult<netPurLocationModel>> updateChiefdom([FromBody] netPurLocationModel model)
        {
            int attempt = 1;

            try
            {
                var output = await _db.NetChiefdomUpdate(model);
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
            return _response.getResponse(jsonResponseArray, "");
        }

        [HttpPost]
        [Route("updateWarehouseWeb")]
        public async Task<ActionResult<netPurLocationModel>> updateWarehouse([FromBody] netPurLocationModel model)
        {
            int attempt = 1;

            try
            {
                var output = await _db.NetWarehouseUpdate(model);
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
            return _response.getResponse(jsonResponseArray, "");
        }

        [HttpPost]
        [Route("createChiefdomWeb")]
        public async Task<ActionResult<netPurLocationModel>> createChiefdom([FromBody] LocationRequestModel model)
        {
            int attempt = 1;

            try
            {
                foreach (var modelData in model.Results)
                {
                    try
                    {
                        var modelRecord = await _db.NetLocationGet(modelData.LOCATION);
                        if (modelRecord == null)
                        {
                            var output = await _db.NetChiefdomCreate(modelData);
                            jsonResponseArray.Add(new ResponseModel
                            {
                                error = false,
                                results = output
                            });

                        }
                        else
                        {

                            //var output = await _db.CooperativeUpdate(modelData);
                            var output = "Exists";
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
                return _response.errorResponse(e.Message);
            }
        }

        [HttpPost]
        [Route("createWarehouseWeb")]
        public async Task<ActionResult<netPurLocationModel>> createWarehouse([FromBody] LocationRequestModel model)
        {
            int attempt = 1;

            try
            {
                foreach (var modelData in model.Results)
                {
                    try
                    {
                        var modelRecord = await _db.NetLocationGet(modelData.LOCATION);
                        if (modelRecord == null)
                        {
                            var output = await _db.NetWarehouseCreate(modelData);
                            jsonResponseArray.Add(new ResponseModel
                            {
                                error = false,
                                results = output
                            });

                        }
                        else
                        {

                            //var output = await _db.CooperativeUpdate(modelData);
                            var output = "Exists";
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
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("getSatelites")]
        public async Task<ActionResult<IEnumerable<netPurLocationModel>>> getSatelites(string disctrictCode)
        {
            try
            {
                var output = await _db.NetSateliteGet(disctrictCode);
                return _response.getResponse(output, "Satellite not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("getWarehouses")]
        public async Task<ActionResult<IEnumerable<netPurLocationModel>>> getWarehouse(string Code)
        {
            try
            {
                var output = await _db.NetWarehouseGet(Code);
                return _response.getResponse(output, "Warehouse not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("getLocationSites")]
        public async Task<ActionResult<IEnumerable<netPurLocationModel>>> getLocationSites(string sateliteCode)
        {
            try
            {
                var output = await _db.NetLocationSiteGet(sateliteCode);
                return _response.getResponse(output, "Location not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        /*[HttpGet]
        [Route("getByLocation")]
        public async Task<ActionResult<IEnumerable<netPurLocationModel>>> getByLocation(string location)
        {
            try
            {
                var output = await _db.NetLocationGet(location);
                return _response.getResponse(output, "Location not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }*/

        //getAll
        [HttpGet]
        [Route("getByLocation")]
        public async Task<ActionResult<IEnumerable<BudgetRequestModel>>> GetByLocation(string location)
        {
            try
            {
                var output = await _db.NetBulkingPointGet(location);
                if (output != null)
                {
                    PaginationData paginationData = new PaginationData
                    {
                        tablename = "netPURLOCATION",
                        Column = "LOCATION",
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
                        errorMessage = "Location does not exist"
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
        [Route("getBulkingPointByCode")]
        public async Task<ActionResult<IEnumerable<netPurLocationModel>>> getBulkingPointByCode(string bulkingCode)
        {
            try
            {
                var output = await _db.NetBulkingGetByCode(bulkingCode);
                return _response.getResponse(output, "Bulking Point not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpPost]
        [Route("updateBulkingPointWeb")]
        public async Task<ActionResult<netPurLocationModel>> updateBulkingPoint([FromBody] netPurLocationModel model)
        {
            int attempt = 1;

            try
            {
                var output = await _db.NetBulkingPointUpdate(model);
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
            return _response.getResponse(jsonResponseArray, "");
        }

        [HttpPost]
        [Route("createBulkingPointWeb")]
        public async Task<ActionResult<netPurLocationModel>> createBulkingPoint([FromBody] LocationRequestModel model)
        {
            int attempt = 1;

            try
            {
                foreach (var modelData in model.Results)
                {
                    try
                    {
                        var modelRecord = await _db.NetLocationGet(modelData.LOCATION);
                        if (modelRecord == null)
                        {
                            var output = await _db.NetBulkingPointCreate(modelData);
                            jsonResponseArray.Add(new ResponseModel
                            {
                                error = false,
                                results = output
                            });

                        }
                        else
                        {

                            //var output = await _db.CooperativeUpdate(modelData);
                            var output = "Exists";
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
                return _response.errorResponse(e.Message);
            }
        }
    }
}
