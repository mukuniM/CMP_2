using Application_Layer.Interfaces;
using CMS_API.Models;
using CMS_API.Services;
using Domain_Layer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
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
    public class TransportationController : BaseController
    {
        private readonly IDataService _db;
        public JsonResponse _response = new JsonResponse();
        public ResponseModel responseBody = new ResponseModel();
        List<ResponseModel> jsonResponseArray = new List<ResponseModel>();

        public TransportationController(IDataService db)
        {
            _db = db;
        }

        #region Truck Loads
        //getAll
        [HttpGet]
        [Route("TruckLoadsByLocation")]
        public async Task<ActionResult<IEnumerable<TruckLoadModel>>> GetAllTruckLoads(string location, int page = 1, int rowCount = 80)
        {
            try
            {
                var output = await _db.GetAllTruckLoads(location, page, rowCount);
                if (output != null)
                {
                    PaginationData paginationData = new PaginationData
                    {
                        tablename = "TruckLoads",
                        Column = "ChiefdomCode",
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
                        errorMessage = "Truck Load does not exist"
                    };
                    return Ok(response);
                }
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }
        #endregion

        #region IDTs

        [HttpPost]
        [Route("LOCreate")]
        public async Task<ActionResult<LOModel>> LOCreate([FromBody] IDTRequestModel model)
        {
            try
            {
                foreach (var modelData in model.Results)
                {
                    try
                    {

                        var locationData = await _db.NetLocationGet(modelData.FromLoc);
                        if (locationData != null)
                        {
                            var output = await _db.LOCreate(modelData);
                            await _db.LogActivity("Mobile", $"Success: '{output}' passed", modelData.DocNo, "Create Loading Order", modelData.CreatedBy, JsonConvert.SerializeObject(modelData));
                            if(output == -1)
                            {
                                jsonResponseArray.Add(new ResponseModel
                                {
                                    error = true,
                                    errorMessage = "Total Transferred Quantity Exceeds Budget Quantity",
                                    results = output
                                });
                            } else
                            {
                                jsonResponseArray.Add(new ResponseModel
                                {
                                    error = false,
                                    results = output
                                });
                            }
                                
                        }
                        else
                        {
                            await _db.LogActivity("Mobile", $"Invalid location '{modelData.FromLoc}' passed", modelData.DocNo, "Create Loading Order", modelData.CreatedBy, JsonConvert.SerializeObject(modelData));
                            jsonResponseArray.Add(new ResponseModel
                            {
                                error = true,
                                errorMessage = $"Invalid location '{modelData.FromLoc}' passed"
                            });
                        }
                    }
                    catch (Exception e)
                    {
                        await _db.LogActivity("Mobile", $"Exception: '{e.Message}' passed", modelData.DocNo, "Create Loading Order", modelData.CreatedBy, JsonConvert.SerializeObject(modelData));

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
                await _db.LogActivity("Mobile", $"Exception '{e.Message}'", "Unknown", "Create Loading Order", "Unknown", JsonConvert.SerializeObject(model));

                return _response.errorResponse(e.Message);
            }
        }

        [HttpPost]
        [Route("createLoadingOrder")]
        public async Task<ActionResult<LOModel>> createLoadingOrder([FromBody] LOModel modelData)
        {
            try
            {
                /*GRNModel loModel = await _db.GRNGetByDocNo(modelData.GRNRefNo);
                modelData.TransporterCost = loModel.TransporterCost;
                modelData.DSACost1 = loModel.DSACost1;
                modelData.DSACost1Description = loModel.DSACost1Description;
                modelData.DSACost2 = loModel.DSACost2;
                modelData.DSACost2Description = loModel.DSACost2Description;
                modelData.DSACost3 = loModel.DSACost3;
                modelData.DSACost3Description = loModel.DSACost3Description;
                modelData.DSACost4 = loModel.DSACost4;
                modelData.DSACost4Description = loModel.DSACost4Description;
                modelData.DSACost5 = loModel.DSACost5;
                modelData.DSACost5Description = loModel.DSACost5Description;*/

                var locationData = await _db.NetLocationGet(modelData.WarehouseCode);
                if (locationData != null)
                {
                    var output = await _db.CreateLoadingOrder(modelData);
                    jsonResponseArray.Add(new ResponseModel
                    {
                        error = false,
                        results = output
                    });
                }
                else
                {
                    jsonResponseArray.Add(new ResponseModel
                    {
                        error = true,
                        errorMessage = $"Invalid location '{modelData.FromLoc}' passed"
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

            return _response.getResponse(jsonResponseArray, "");

        }

        [HttpPost]
        [Route("updateLO")]
        public async Task<ActionResult<LOModel>> updateLO([FromBody] LOModel model)
        {
            try
            {
                await _db.LOUpdate(model);
                return _response.getResponse("Loading Order Updated", "Loading Order not updated");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpPost]
        [Route("updateLOStatus")]
        public async Task<ActionResult<LOModel>> updateLOStatus([FromBody] LOModel model)
        {
            try
            {
                await _db.LOUpdateStatus(model);
                return _response.getResponse("", "Loading Order Status not updated");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("LOGetByLocation")]
        public async Task<ActionResult<LOModel>> LOGetByLocation(string location, int page = 1, int rowCount = 80)
        {
            try
            {
                var output = await _db.LOGetByLocation(location, page, rowCount);
                if (output != null)
                {
                    PaginationData paginationData = new PaginationData
                    {
                        tablename = "LoadingOrders",
                        Column = "FromLoc",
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
                        errorMessage = "Loading Order does not exist"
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
        [Route("LOGetById")]
        public async Task<ActionResult<LOModel>> LOGetById(int id)
        {
            try
            {
                var output = await _db.LOGetById(id);
                return _response.getResponse(output, "Loading Order not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpPost]
        [Route("LOGetByLocationFiltered")]
        public async Task<ActionResult<LOModel>> LOGetByLocationFiltered([FromBody] TransactionFilter model)
        {
            try
            {
                var output = await _db.LOGetByLocationFiltered(model);
                return _response.getResponse(output, "Loading Order not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("getLoadingOrderByDocNo")]
        public async Task<ActionResult<LOModel>> LoadingOrderGetByDocNo(string docNo)
        {
            try
            {
                var output = await _db.LoadingOrderGetByDocNo(docNo);
                return _response.getResponse(output, "Loading Order not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("searchLoadingOrderByDocNo")]
        public async Task<ActionResult<LOModel>> SearchLoadingOrderGetByDocNo(string docNo)
        {
            try
            {
                var output = await _db.LoadingOrderSearchByDocNo(docNo);
                return _response.getResponse(output, "Loading Order not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }


        //get
        [HttpGet]
        [Route("getLoadingOrdersExcel")]
        public async Task<IActionResult> GetLoadingOrdersExcel(string location, string filterBy)
        {
            try
            {
                List<LOModel> invList = await _db.LOGetByLocationReport(location, filterBy);

                var stringBuilder = new StringBuilder();
                stringBuilder.AppendLine("DocNo,EntryDate,BudgetReq,WarehouseCode,WarehouseName,FromLoc,FromLocName,ToLoc,ToLocName,ItemNo,ItemDesc,ItemUnit,ItemUnitWeight,BagsLoaded,QtyLoaded,UnitPrice,TransporterCode,TransporterName,Driver,Id,Vehicle,Notes,TransporterCost,DSACost1,DSACost1Description,DSACost2,DSACost2Description,DSACost3,DSACost3Description,DSACost4,DSACost4Description,DSACost5,DSACost5Description,Created,GRNCreated,GRNNo,LORefNo,Complete,Draft,Printed,Integrate,Synced,Source,PaidBy,CreatedBy,CreatedOn,ModifiedBy,ModifiedOn,Status");

                foreach (var product in invList)
                {
                    var row_product = $"\"{product.DocNo}\",\"{product.EntryDate}\",\"{product.BudgetReq}\",\"{product.WarehouseCode}\",\"{product.WarehouseName}\",\"{product.FromLoc}\",\"{product.FromLocName}\",\"{product.ToLoc}\",\"{product.ToLocName}\",\"{product.ItemNo}\",\"{product.ItemDesc}\",\"{product.ItemUnit}\",\"{product.ItemUnitWeight}\",\"{product.BagsLoaded}\",\"{product.QtyLoaded}\",\"{product.UnitPrice}\",\"{product.TransporterCode}\",\"{product.TransporterName}\",\"{product.Driver}\",\"{product.Id}\",\"{product.Vehicle}\",\"{product.Notes}\",\"{product.TransporterCost}\",\"{product.DSACost1}\",\"{product.DSACost1Description}\",\"{product.DSACost2}\",\"{product.DSACost2Description}\",\"{product.DSACost3}\",\"{product.DSACost3Description}\",\"{product.DSACost4}\",\"{product.DSACost4Description}\",\"{product.DSACost5}\",\"{product.DSACost5Description}\",\"{product.Created}\",\"{product.GRNCreated}\",\"{product.GRNNo}\",\"{product.LORefNo}\",\"{product.Complete}\",\"{product.Draft}\",\"{product.Printed}\",\"{product.Integrate}\",\"{product.Synced}\",\"{product.Source}\",\"{product.PaidBy}\",\"{product.CreatedBy}\",\"{product.CreatedOn}\",\"{product.ModifiedBy}\",\"{product.ModifiedOn}\",\"{product.Status}\"";
                    stringBuilder.AppendLine(row_product);
                }

                byte[] byteArray = Encoding.UTF8.GetBytes(stringBuilder.ToString());
                string fileName = $"LoadingOrders.csv";

                return File(byteArray, "application/vnd.ms-excel", fileName);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Loading Orders Report Generation/Download Failed. Contact Technical Support");
            }
        }

        #endregion IDTs

        #region GRNs

        [HttpPost]
        [Route("createGoodsReceivedNote")]
        public async Task<ActionResult<GRNModel>> createGoodsReceivedNote([FromBody] GRNModel modelData)
        {
            try
            {
                LOModel loModel = await _db.LoadingOrderGetByDocNo(modelData.LONo);
                modelData.TransporterCost = loModel.TransporterCost;
                modelData.DSACost1 = loModel.DSACost1;
                modelData.DSACost1Description = loModel.DSACost1Description;
                modelData.DSACost2 = loModel.DSACost2;
                modelData.DSACost2Description = loModel.DSACost2Description;
                modelData.DSACost3 = loModel.DSACost3;
                modelData.DSACost3Description = loModel.DSACost3Description;
                modelData.DSACost4 = loModel.DSACost4;
                modelData.DSACost4Description = loModel.DSACost4Description;
                modelData.DSACost5 = loModel.DSACost5;
                modelData.DSACost5Description = loModel.DSACost5Description;
                modelData.Status = loModel.Source == 0 ? "Integrate" : "Pending";
                modelData.LORefNo = loModel.LORefNo;

                var locationData = await _db.NetLocationGet(modelData.WarehouseCode);
                if (locationData != null)
                {
                    var output = await _db.CreateGoodsReceivedNote(modelData);
                    jsonResponseArray.Add(new ResponseModel
                    {
                        error = false,
                        results = output
                    });
                }
                else
                {
                    jsonResponseArray.Add(new ResponseModel
                    {
                        error = true,
                        errorMessage = $"Invalid location '{modelData.FromLoc}' passed"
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

            return _response.getResponse(jsonResponseArray, "");

        }

        [HttpPost]
        [Route("GRNCreate")]
        public async Task<ActionResult<GRNModel>> GRNCreate([FromBody] GRNRequestModel model)
        {
            try
            {
                foreach (var modelData in model.Results)
                {
                    try
                    {
                        var output = await _db.GRNCreate(modelData);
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
                return _response.errorResponse(e.Message);
            }
        }

        [HttpPost]
        [Route("updateGRN")]
        public async Task<ActionResult<GRNModel>> updateGRN([FromBody] GRNModel model)
        {
            try
            {
                await _db.GRNUpdate(model);
                return _response.getResponse("GRN Updated", "GRN not updated");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("GRNGetByLocation")]
        public async Task<ActionResult<GRNModel>> GRNGetByLocation(string location, int page = 1, int rowCount = 80)
        {
            try
            {
                var output = await _db.GRNGetByLocation(location, page, rowCount);
                if (output != null)
                {
                    PaginationData paginationData = new PaginationData
                    {
                        tablename = "GoodsReceivedNote",
                        Column = "ToLoc",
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
                        errorMessage = "GRN does not exist"
                    };
                    return Ok(response);
                }
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpPost]
        [Route("GRNGetByLocationFiltered")]
        public async Task<ActionResult<GRNModel>> GRNGetByLocationFiltered(TransactionFilter model)
        {
            try
            {
                try
                {
                    var output = await _db.GRNGetByLocationFiltered(model);
                    return _response.getResponse(output, "GRN Retrieved");
                }
                catch (Exception e)
                {
                    return _response.errorResponse(e.Message);
                }
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("getGrnByDocNo")]
        public async Task<ActionResult<GRNModel>> GRNGetByDocNo(string docNo)
        {
            try
            {
                var output = await _db.GRNGetByDocNo(docNo);
                return _response.getResponse(output, "GRN not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("searchGrnByDocNo")]
        public async Task<ActionResult<GRNModel>> GRNSearchByDocNo(string docNo)
        {
            try
            {
                var output = await _db.GRNSearchByDocNo(docNo);
                return _response.getResponse(output, "GRN not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        //get
        [HttpGet]
        [Route("getGoodsReceivedExcel")]
        public async Task<IActionResult> GetGoodsReceivedExcel(string location, string filterBy)
        {
            try
            {
                List<GRNModel> invList = await _db.GRNGetByLocationReport(location, filterBy);

                var stringBuilder = new StringBuilder();
                stringBuilder.AppendLine("DocNo,EntryDate,LONo,PONo,BudgetReq,WarehouseCode,WarehouseName,FromLoc,FromLocName,ToLoc,ToLocName,ItemNo,ItemDesc,ItemUnit,ItemUnitWeight,BagsReceived,BagsVariance,QtyReceived,QtyVariance,UnitPrice,TransporterCode,TransporterName,Driver,Id,Vehicle,Notes,TransporterCost,DSACost1,DSACost1Description,DSACost2,DSACost2Description,DSACost3,DSACost3Description,DSACost4,DSACost4Description,DSACost5,DSACost5Description,Complete,Printed,Integrate,Synced,Source,CreatedBy,CreatedOn,ModifiedBy,ModifiedOn,Status");

                foreach (var product in invList)
                {
                    var row_product = $"\"{product.DocNo}\",\"{product.EntryDate}\",\"{product.LONo}\",\"{product.PONo}\",\"{product.BudgetReq}\",\"{product.WarehouseCode}\",\"{product.WarehouseName}\",\"{product.FromLoc}\",\"{product.FromLocName}\",\"{product.ToLoc}\",\"{product.ToLocName}\",\"{product.ItemNo}\",\"{product.ItemDesc}\",\"{product.ItemUnit}\",\"{product.ItemUnitWeight}\",\"{product.BagsReceived}\",\"{product.BagsVariance}\",\"{product.QtyReceived}\",\"{product.QtyVariance}\",\"{product.UnitPrice}\",\"{product.TransporterCode}\",\"{product.TransporterName}\",\"{product.Driver}\",\"{product.Id}\",\"{product.Vehicle}\",\"{product.Notes}\",\"{product.TransporterCost}\",\"{product.DSACost1}\",\"{product.DSACost1Description}\",\"{product.DSACost2}\",\"{product.DSACost2Description}\",\"{product.DSACost3}\",\"{product.DSACost3Description}\",\"{product.DSACost4}\",\"{product.DSACost4Description}\",\"{product.DSACost5}\",\"{product.DSACost5Description}\",\"{product.Complete}\",\"{product.Printed}\",\"{product.Integrate}\",\"{product.Synced}\",\"{product.Source}\",\"{product.CreatedBy}\",\"{product.CreatedOn}\",\"{product.ModifiedBy}\",\"{product.ModifiedOn}\",\"{product.Status}\"";
                    stringBuilder.AppendLine(row_product);
                }

                byte[] byteArray = Encoding.UTF8.GetBytes(stringBuilder.ToString());
                string fileName = $"GoodsReceived.csv";

                return File(byteArray, "application/vnd.ms-excel", fileName);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Goods Received Report Generation/Download Failed. Contact Technical Support");
            }
        }


        #endregion GRNs

        #region Loading Orders

        [HttpPost]
        [Route("LoadingOrdersCreate")]
        public async Task<ActionResult<LoadingOrdersModel>> LoadingOrdersCreate([FromBody] LORequestModel model)
        {
            try
            {
                foreach (var modelData in model.Results)
                {
                    try
                    {
                        int seed = DateTime.Now.Millisecond;
                        Random random = new Random(seed);
                        // Generate a random 5-digit number
                        int minRange = 10000; // Minimum 5-digit number
                        int maxRange = 99999; // Maximum 5-digit number

                        var locationData = await _db.NetLocationGet(modelData.FromLoc);
                        var locationData2 = await _db.NetLocationGet(modelData.ToLoc);
                        var crop = await _db.CropsGetByName(modelData.sItemNo);
                        DateTime currentDateTime = DateTime.Now;
                        if (locationData != null && locationData2 != null)
                        {
                            modelData.FromLocName = locationData.NAME;
                            modelData.ToLocName = locationData2.NAME;
                            modelData.LOComplete = "N";
                            modelData.LODate = currentDateTime.ToString();
                            modelData.LONumber = "LO/" + modelData.FromLoc + "/" + random.Next(minRange, maxRange + 1);
                            modelData.LOonhold = "N";
                            modelData.LOPreparedBy = "Admin";
                            modelData.ManualLO = "N";
                            modelData.Printed = "N";
                            modelData.RateType = "S";
                            modelData.sContrLoc = "LS";
                            modelData.sDesc = crop.Title;
                            modelData.SQtyBagsMoved = 0;
                            modelData.sUnit = "50KGBAG";
                            modelData.sVendor = "TRN0001";
                            modelData.Vatable = "Y";
                            modelData.TOTAL = modelData.AmtBfrVAT + modelData.AmtVAT;

                            var output = await _db.LoadingOrdersCreate(modelData);
                            jsonResponseArray.Add(new ResponseModel
                            {
                                error = false,
                                results = output
                            });
                        }
                        else
                        {
                            jsonResponseArray.Add(new ResponseModel
                            {
                                error = true,
                                errorMessage = $"Invalid location '{modelData.FromLoc}' passed"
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
        [Route("LoadingOrdersGetByLocation")]
        public async Task<ActionResult<LoadingOrdersModel>> LoadingOrdersGetByLocation(string location, int page = 1, int rowCount = 80)
        {
            try
            {
                var output = await _db.LoadingOrdersGetByLocation(location, page, rowCount);
                if (output != null)
                {
                    PaginationData paginationData = new PaginationData
                    {
                        tablename = "LoadingOrders",
                        Column = "FromLoc",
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
                        errorMessage = "Loading Order does not exist"
                    };
                    return Ok(response);
                }
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }


        #endregion Loading Orders

        #region Delivery Orders

        [HttpGet]
        [Route("DeliveryOrdersGetByLocation")]
        public async Task<ActionResult<DeliveryOrdersModel>> DeliveryOrdersGetByLocation(string location, int page = 1, int rowCount = 80)
        {
            try
            {
                var output = await _db.DeliveryOrdersGetByLocation(location, page, rowCount);
                if (output != null)
                {
                    PaginationData paginationData = new PaginationData
                    {
                        tablename = "tblOrders",
                        Column = "sLocationID",
                        Id = location,
                        rowCount = rowCount
                    };
                    var paginationDataa = await _db.PaginationDataSrpos(paginationData);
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
                        errorMessage = "Delivery Order does not exist"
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
        [Route("DeliveryOrdersDetailsGetByLocation")]
        public async Task<ActionResult<DeliveryOrdersDetailsModel>> DeliveryOrdersDetailsGetByLocation(string location, int page = 1, int rowCount = 80)
        {
            try
            {
                var output = await _db.DeliveryOrdersDetailsGetByLocation(location, page, rowCount);
                if (output != null)
                {
                    PaginationData paginationData = new PaginationData
                    {
                        tablename = "tblOrderDetail",
                        Column = "sLocationID",
                        Id = location,
                        rowCount = rowCount
                    };
                    var paginationDataa = await _db.PaginationDataSrpos(paginationData);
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
                        errorMessage = "Delivery Order Details does not exist"
                    };
                    return Ok(response);
                }
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        #endregion Delivery Orders

        #region GINs

        [HttpPost]
        [Route("GINCreate")]
        public async Task<ActionResult<GINModel>> GINCreate([FromBody] GINRequestModel model)
        {
            try
            {
                foreach (var modelData in model.Results)
                {
                    try
                    {
                        var output = await _db.GINCreate(modelData);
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
                return _response.errorResponse(e.Message);
            }
        }

        [HttpPost]
        [Route("GINDetailsCreate")]
        public async Task<ActionResult<GINDetailsModel>> GINDetailsCreate([FromBody] GINDetailsRequestModel model)
        {
            try
            {
                foreach (var modelData in model.Results)
                {
                    try
                    {
                        //get location
                        var locationData = await _db.NetLocationGet(modelData.SLocationID);
                        if (locationData != null)
                        {
                            //modelData.GITLOC = locationData.GITLOC;
                            var output = await _db.GINDetailsCreate(modelData);
                            jsonResponseArray.Add(new ResponseModel
                            {
                                error = false,
                                results = output
                            });
                        }
                        else
                        {
                            jsonResponseArray.Add(new ResponseModel
                            {
                                error = true,
                                errorMessage = $"Invalid location '{modelData.SLocationID}' passed"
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
        [Route("GINUpdate")]
        public async Task<ActionResult<GINModel>> updateGIN([FromBody] GINModel model)
        {
            try
            {
                await _db.GINUpdate(model);
                return _response.getResponse("GIN Updated", "GIN not updated");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpPost]
        [Route("updateGINDetails")]
        public async Task<ActionResult<GINDetailsModel>> updateGINDetails([FromBody] GINDetailsModel model)
        {
            try
            {
                await _db.GINDetailsUpdate(model);
                return _response.getResponse("GIN Details Updated", "GIN Details not updated");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpPost]
        [Route("updateGINStatus")]
        public async Task<ActionResult<GINModel>> updateGINStatus([FromBody] GINModel model)
        {
            try
            {
                await _db.GINUpdateStatus(model);
                return _response.getResponse("", "GIN Status not updated");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("GINGetByLocation")]
        public async Task<ActionResult<GINModel>> GINGetByLocation(string location, int page = 1, int rowCount = 80)
        {
            try
            {
                var output = await _db.GINGetByLocation(location, page, rowCount);
                if (output != null)
                {
                    PaginationData paginationData = new PaginationData
                    {
                        tablename = "netTrpTGin",
                        Column = "STerminal",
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

        [HttpGet]
        [Route("GINDetailsGetByLocation")]
        public async Task<ActionResult<GINDetailsModel>> GINDetailsGetByLocation(string location, int page = 1, int rowCount = 80)
        {
            try
            {
                var output = await _db.GINDetailsGetByLocation(location, page, rowCount);
                if (output != null)
                {
                    PaginationData paginationData = new PaginationData
                    {
                        tablename = "tblOrderDetail",
                        Column = "sLocationID",
                        Id = location,
                        rowCount = rowCount
                    };
                    var paginationDataa = await _db.PaginationDataSrpos(paginationData);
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
                        errorMessage = "GIN Details does not exist"
                    };
                    return Ok(response);
                }
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        #endregion GINs

        #region Transporter
        /*[HttpGet]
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
        }*/
        #endregion
    }
}
