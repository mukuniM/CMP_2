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
    public class PRCNController : BaseController
    {
        private readonly IDataService _db;
        public ResponseModel responseBody = new ResponseModel();
        public JsonResponse _response = new JsonResponse();

        public PRCNController(IDataService db)
        {
            _db = db;
        }

        [HttpPost]
        [Route("createBRN")]
        public async Task<ActionResult<BRNModel>> createBRN([FromBody] PRCNRequestModel model)
        {
            try
            {
                List<ResponseModel> jsonResponseArray = new List<ResponseModel>();
                foreach (var modelData in model.Results)
                {
                    try
                    {
                        /*var cropDetails = await _db.CropsGetByName(modelData.ItemDescription);
                        modelData.ItemNo = cropDetails.ItemNo;
                        modelData.ItemUnit = cropDetails.StockUnit;*/

                        var output = await _db.BRNCreate(modelData);
                        if (output == 0)
                        {
                            jsonResponseArray.Add(new ResponseModel
                            {
                                error = false,
                                results = await _db.BRNGetById(modelData.DocNo)
                            });
                            await _db.LogActivity("Mobile", "Success: " + output, modelData.DocNo, "Create Bulking Receipt Note", modelData.CreatedBy, JsonConvert.SerializeObject(modelData));
                        }
                        /*else if (output == -1)
                        {
                            jsonResponseArray.Add(new ResponseModel
                            {
                                error = true,
                                errorMessage = "BRN Exists: " + modelData.DocNo;
                                results = -1
                            });
                            await _db.LogActivity("Mobile", "Success: " + output, modelData.DocNo, "Create Bulking Receipt Note", modelData.CreatedBy, JsonConvert.SerializeObject(modelData));
                        } */
                        else
                        {
                            jsonResponseArray.Add(new ResponseModel
                            {
                                error = true,
                                errorMessage = "Error while making purchase"
                            });
                            await _db.LogActivity("Mobile", "Error while making purchase", modelData.DocNo, "Create Bulking Receipt Note", modelData.CreatedBy, JsonConvert.SerializeObject(modelData));
                        }
                    }
                    catch (Exception e)
                    {
                        await _db.LogActivity("Mobile", "Exception: " + e.Message, modelData.DocNo, "Create Bulking Receipt Note", modelData.CreatedBy, JsonConvert.SerializeObject(model.Results));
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
                await _db.LogActivity("Mobile", "Exception: " + e.Message, model.Results.First().DocNo, "Create Bulking Receipt Note", model.Results.First().CreatedBy, JsonConvert.SerializeObject(model.Results));
                return _response.errorResponse(e.Message);
            }
        }

        //get
        [HttpGet]
        [Route("getBrn")]
        public async Task<ActionResult<BRNModel>> getBRNById(string id)
        {
            try
            {
                var output = await _db.BRNGet(id);
                return _response.getResponse(output, "BRN not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }


        [HttpPost]
        [Route("updateBRN")]
        public async Task<ActionResult<TransactionsModel>> updateBRN([FromBody] BRNModel model)
        {
            try
            {
                await _db.BRNUpdate(model);
                return _response.getResponse("", "BRN not updated");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        //getAll
        [HttpPost]
        [Route("getAllBRN")]
        public async Task<ActionResult<IEnumerable<BRNModel>>> getAllBRN([FromBody] TransactionFilter model)
        {
            try
            {
                var output = await _db.BRNGetAll(model);
                return _response.getResponse(output, "BRN not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        //getAll
        [HttpGet]
        [Route("getBRNByLocation")]
        public async Task<ActionResult<IEnumerable<BRNModel>>> BRNGetByLocation(string location, int page = 1, int rowCount = 80)
        {
            try
            {
                var output = await _db.BRNGetByLocation(location, page, rowCount);
                if (output != null)
                {
                    PaginationData paginationData = new PaginationData
                    {
                        tablename = "BulkingReceiptNote",
                        Column = "Chiefdom",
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
                        errorMessage = "BRN does not exist"
                    };
                    return Ok(response);
                }
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        //get
        [HttpGet]
        [Route("getBulkingReceiptsExcel")]
        public async Task<IActionResult> GetBulkingReceiptsExcel(string location, string filterBy)
        {
            try
            {
                List<BRNModel> invList = await _db.BRNGetByLocationReport(location, filterBy);

                var stringBuilder = new StringBuilder();
                stringBuilder.AppendLine("DocNo,BudgetReq,EntryDate,FarmerId,FarmerName,FarmerPhone,Province,District,Chiefdom,Satelite,Coordinates,BulkingPoint,ItemNo,ItemDescription,ItemUnit,QuantityWeight,QuantityBags,ItemUnitCost,DSACost1,DSACost1Description,DSACost2,DSACost2Description,DSACost3,DSACost3Description,DSACost4,DSACost4Description,DSACost5,DSACost5Description,Total,Posted,Synced,Validated,ValidatedBy,ValidatedOn,ModifiedBy,ModifiedOn,CreatedBy,CreatedOn,Status,ProvinceCode,DistrictCode,ChiefdomCode");

                foreach (var product in invList)
                {
                    var row_product = $"\"{product.DocNo}\",\"{product.BudgetReq}\",\"{product.EntryDate}\",\"{product.FarmerId}\",\"{product.FarmerName}\",\"{product.FarmerPhone}\",\"{product.Province}\",\"{product.District}\",\"{product.Chiefdom}\",\"{product.Satelite}\",\"{product.Coordinates}\",\"{product.BulkingPoint}\",\"{product.ItemNo}\",\"{product.ItemDescription}\",\"{product.ItemUnit}\",\"{product.QuantityWeight}\",\"{product.QuantityBags}\",\"{product.ItemUnitCost}\",\"{product.DSACost1}\",\"{product.DSACost1Description}\",\"{product.DSACost2}\",\"{product.DSACost2Description}\",\"{product.DSACost3}\",\"{product.DSACost3Description}\",\"{product.DSACost4}\",\"{product.DSACost4Description}\",\"{product.DSACost5}\",\"{product.DSACost5Description}\",\"{product.Total}\",\"{product.Posted}\",\"{product.Synced}\",\"{product.Validated}\",\"{product.ValidatedBy}\",\"{product.ValidatedOn}\",\"{product.ModifiedBy}\",\"{product.ModifiedOn}\",\"{product.CreatedBy}\",\"{product.CreatedOn}\",\"{product.Status}\",\"{product.ProvinceCode}\",\"{product.DistrictCode}\",\"{product.ChiefdomCode}\"";
                    stringBuilder.AppendLine(row_product);
                }

                byte[] byteArray = Encoding.UTF8.GetBytes(stringBuilder.ToString());
                string fileName = $"BulkingReceipt.csv";

                return File(byteArray, "application/vnd.ms-excel", fileName);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Bulking Receipt Report Generation/Download Failed. Contact Technical Support");
            }
        }

        [HttpPost]
        [Route("getFarmerGenderTransactionStats")]
        public async Task<ActionResult<List<FarmerDistribution>>> GenderDistributionByTransaction()
        {
            try
            {
                var output = await _db.GenderDistributionByTransaction();
                return _response.getResponse(output, "Gender Distribution Found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpPost]
        [Route("getFarmerAgeTransactionStats")]
        public async Task<ActionResult<List<FarmerDistribution>>> AgeDistributionByTransaction()
        {
            try
            {
                var output = await _db.AgeDistributionByTransaction();
                return _response.getResponse(output, "Gender Distribution Found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpPost]
        [Route("getRegionTransactionStats")]
        public async Task<ActionResult<List<FarmerDistribution>>> RegionDistributionByTransaction()
        {
            try
            {
                var output = await _db.RegionDistributionByTransaction();
                return _response.getResponse(output, "Region Distribution Found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("getProcurementExcel")]
        public async Task<IActionResult> GetProcurementExcel()
        {
            try
            {
                List<ProcurementIndicator> invList = await _db.GetAllProcurementReport();

                var stringBuilder = new StringBuilder();
                stringBuilder.AppendLine("BudgetReq,ChiefdomCode,ChiefdomName,CreatedBy,ItemNo,ItemDescription, TransactionCount, BudgetTonnage, ActualTonnage, BudgetCropAmount, ActualCropAmount, AvgPricePerKg, ProcurementTimeline");

                foreach (var product in invList)
                {
                    var row_product = $"\"{product.BudgetReq}\",\"{product.ChiefdomCode}\",\"{product.Chiefdom}\",\"{product.CreatedBy}\",\"{product.ItemNo}\",\"{product.ItemDescription}\",\"{product.NumberOfTransactions}\",\"{product.BudgetTonnage}\",\"{product.ActualTonnage}\",\"{product.BudgetCropAmount}\",\"{product.ActualCropAmount}\",\"{product.AvgPricePerKg}\",\"{product.ProcurementTimelines}\"";
                    stringBuilder.AppendLine(row_product);
                }

                byte[] byteArray = Encoding.UTF8.GetBytes(stringBuilder.ToString());
                string fileName = $"{Guid.NewGuid()}.csv";

                return File(byteArray, "application/vnd.ms-excel", fileName);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Budget Request Report Failed");
            }
        }

    }
}
