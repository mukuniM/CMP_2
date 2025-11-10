using Application_Layer.Interfaces;
using CMS_API.Models;
using CMS_API.Services;
using Domain_Layer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_API.Controllers
{
    [AllowAnonymous]
    public class BudgetRequestController : BaseController
    {
        private readonly IDataService _db;
        public JsonResponse _response = new JsonResponse();
        public ResponseModel responseBody = new ResponseModel();
        List<ResponseModel> jsonResponseArray = new List<ResponseModel>();

        public BudgetRequestController(IDataService db)
        {
            _db = db;
        }

        [HttpPost]
        [Route("createBudgetRequestAdjustment")]
        public async Task<ActionResult<BudgetRequestAdjustmentModel>> createBudgetRequestAdjustment(BudgetRequestAdjustmentModel model)
        {
            try
            {
                var output = await _db.InsertBudgetRequestAdjustment(model);
                if (output != null)
                {
                    return _response.getResponse(output, "Successfully created Budget Request");
                }
                else
                {
                    return _response.getResponse(output, "Error while creating Budget Request");

                }
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }


        //create
        [HttpPost]
        [Route("createBudgetRequest")]
        public async Task<ActionResult<BudgetRequestModel>> createBudgetRequest(BudgetRequestModel model)
        {
            try
            {
                var output = await _db.InsertBudgetRequest(model);
                if (output != null)
                {
                    return _response.getResponse(output, "Successfull creating Budget Request");
                }
                else
                {
                    return _response.getResponse(output, "Error while creating Budget Request");

                }
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpPost]
        [Route("BudgetRequestsReconciliationCreate")]
        public async Task<ActionResult<BudgetRequestReconciliationModel>> BudgetRequestsReconciliationCreate(BudgetRequestReconciliationRequestModel model)
        {
            try
            {
                List<ResponseModel> jsonResponseArray = new List<ResponseModel>();
                foreach (var modelData in model.Results)
                {
                    try
                    {
                        var output = await _db.InsertBudgetRequestReconciliation(modelData);
                        if (output == 0)
                        {
                            jsonResponseArray.Add(new ResponseModel
                            {
                                error = false,
                                results = output
                            });
                            await _db.LogActivity("Mobile", "Success: " + output, modelData.ReferenceNumber, "Create Budget Request Reconciliation", modelData.ReferenceNumber, JsonConvert.SerializeObject(modelData));
                        }
                        else
                        {
                            jsonResponseArray.Add(new ResponseModel
                            {
                                error = true,
                                errorMessage = "Error while making transaction"
                            });
                            await _db.LogActivity("Mobile", "Error while making Transaction", modelData.ReferenceNumber, "Create Budget Request Reconciliation", modelData.CreatedBy, JsonConvert.SerializeObject(modelData));
                      }
                    }
                    catch (Exception e)
                    {
                        await _db.LogActivity("Mobile", "Exception: " + e.Message, modelData.ReferenceNumber, "Create Budget Request Reconciliation", modelData.CreatedBy, JsonConvert.SerializeObject(model.Results));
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
                await _db.LogActivity("Mobile", "Exception: " + e.Message, model.Results.First().ReferenceNumber, "Create Budget Request Reconciliation", model.Results.First().CreatedBy, JsonConvert.SerializeObject(model.Results));
                return _response.errorResponse(e.Message);
            }
        }

        [HttpPost]
        [Route("BudgetRequestReconciliationCreate")]
        public async Task<ActionResult<BudgetRequestReconciliationModel>> BudgetRequestReconciliationCreate([FromBody] BudgetRequestReconciliationRequestModel model)
        {
            try
            {
                List<ResponseModel> jsonResponseArray = new List<ResponseModel>();
                foreach (var modelData in model.Results)
                {
                    try
                    {
                        var output = await _db.BudgetRequestReconciliationCreate(modelData);
                        if (output != null)
                        {
                            jsonResponseArray.Add(new ResponseModel
                            {
                                error = false,
                                results = output
                            });
                            await _db.LogActivity("Mobile", "Success: " + output, modelData.ReferenceNumber, "Create Budget Request Reconciliation", modelData.CreatedBy, JsonConvert.SerializeObject(modelData));
                        }
                        else
                        {
                            jsonResponseArray.Add(new ResponseModel
                            {
                                error = true,
                                errorMessage = "Error while making budget Request Reconciliation"
                            });
                            await _db.LogActivity("Mobile", "Error while making budget Request Reconciliation", modelData.ReferenceNumber, "Create Budget Request Reconciliation", modelData.CreatedBy, JsonConvert.SerializeObject(modelData));
                        }
                    }
                    catch (Exception e)
                    {
                        await _db.LogActivity("Mobile", "Exception: " + e.Message, modelData.ReferenceNumber, "Create Budget Request Reconciliation", modelData.CreatedBy, JsonConvert.SerializeObject(model.Results));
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
                await _db.LogActivity("Mobile", "Exception: " + e.Message, model.Results.First().ReferenceNumber, "Create Budget Request Reconciliation", model.Results.First().CreatedBy, JsonConvert.SerializeObject(model.Results));
                return _response.errorResponse(e.Message);
            }
        }

        //create
        [HttpPost]
        [Route("retireBudgetRequest")]
        public async Task<ActionResult<BudgetRequestRetirementModel>> retireBudgetRequest([FromBody] BudgetRequestRetirementModel model)
        {
            try
            {
                var output = await _db.RetireBudgetRequest(model);
                if (output != null)
                {
                    return _response.getResponse(output, "Successfully retired Budget Request");
                }
                else
                {
                    return _response.getResponse(output, "Error while retiring Budget Request");

                }
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }


        //update
        [HttpPost]
        [Route("updateBudgetRequest")]
        public async Task<ActionResult<BudgetRequestModel>> pdateBudgetRequest([FromBody] BudgetRequestModel model)
        {
            try
            {
                var output = await _db.UpdateBudgetRequest(model);
                if (output != null)
                {
                    return _response.getResponse(output, "Successfull updated Budget Request");
                }
                else
                {
                    return _response.getResponse(null, "Error while updated Budget Request");

                }
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        //get
        [HttpGet]
        [Route("getBudgetRequestById")]
        public async Task<ActionResult<BudgetRequestModel>> GetBudgetRequestById(int id)
        {
            try
            {
                var output = await _db.SelectBudgetRequestById(id);
                if (output != null)
                {
                    return _response.getResponse(output, "Budget Request found");
                }
                return _response.getResponse(output, "Budget Request not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("getAllBudgetRequestType")]
        public async Task<ActionResult<BudgetRequestTypeModel>> BudgetRequestTypeGetAll()
        {
            try
            {
                var output = await _db.BudgetRequestTypeGetAll();
                if (output != null)
                {
                    return _response.getResponse(output, "Budget Request Type found");
                }
                return _response.getResponse(output, "Budget Request Type not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("getAllCostDescriptions")]
        public async Task<ActionResult<BudgetRequestCostDescriptionModel>> GetAllCostDescriptions()
        {
            try
            {
                var output = await _db.GetAllCostDescriptions();
                if (output != null)
                {
                    return _response.getResponse(output, "Budget Request Cost Found");
                }
                return _response.getResponse(output, "Budget Request Cost not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("getBudgetRetirementList")]
        public async Task<ActionResult<BudgetRequestRetirementModel>> GetBudgetRequestRetirementList(string code, int user)
        {
            try
            {
                var output = await _db.SelectBudgetRetirementList(code, user);
                if (output != null)
                {
                    return _response.getResponse(output, "Budget Retirement found");
                }
                return _response.getResponse(output, "Budget Retirement not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpPost]
        [Route("getBudgetRetirementListFiltered")]
        public async Task<ActionResult<BudgetRequestRetirementModel>> GetBudgetRequestRetirementListFiltered([FromBody] TransactionFilter model)
        {
            try
            {
                var output = await _db.SelectBudgetRetirementListFiltered(model);
                if (output != null)
                {
                    return _response.getResponse(output, "Budget Retirement found");
                }
                return _response.getResponse(output, "Budget Retirement not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("getAllBudgetRequestAdjustments")]
        public async Task<ActionResult<BudgetRequestAdjustmentModel>> GetAllBudgetRequestAdjustmentsList(string budget)
        {
            try
            {
                var output = await _db.SelectBudgetAdjustmentsList(budget);
                if (output != null)
                {
                    return _response.getResponse(output, "Budget Retirement found");
                }
                return _response.getResponse(output, "Budget Retirement not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpPost]
        [Route("getAllBudgetRequestAdjustmentsFiltered")]
        public async Task<ActionResult<BudgetRequestAdjustmentModel>> GetAllBudgetRequestAdjustmentsListFiltered([FromBody] TransactionFilter model)
        {
            try
            {
                var output = await _db.SelectBudgetAdjustmentsListFiltered(model);
                if (output != null)
                {
                    return _response.getResponse(output, "Budget Retirement found");
                }
                return _response.getResponse(output, "Budget Retirement not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        //get
        [HttpGet]
        [Route("getBudgetRequestByReference")]
        public async Task<ActionResult<BudgetRequestModel>> getBudgetRequestByReference(string referenceNumber)
        {
            try
            {
                var output = await _db.SelectBudgetRequestByReference(referenceNumber);
                if (output != null)
                {
                    return _response.getResponse(output, "Budget Request found");
                }
                return _response.getResponse(output, "Budget Request not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("getNextBudgetRequestCode")]
        public async Task<ActionResult<string>> getNextBudgetRequestCode()
        {
            try
            {
                var output = await _db.SelectNextBudgetRequestCode();
                if (output != null)
                {
                    return _response.getResponse(output, "Budget Request Next Request Code found");
                }
                return _response.getResponse(output, "Budget Request Next Request Code not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        //approveBudgetRequest
        [HttpPost]
        [Route("approveBudgetRequest")]
        public async Task<ActionResult<BudgetRequestModel>> approveBudgetRequest([FromBody] ApprovalBudgetRequestModel model)
        {
            try
            {
                var output = await _db.ApproveBudgetRequest(model.budgetRequest, model.approver);
                if (output != null)
                {
                    return _response.getResponse(output, "Successfull approved Budget Request");
                }
                else
                {
                    return _response.getResponse(output, "Error while aproving Budget Request");

                }
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }
        //declineBudgetRequest
        [HttpPost]
        [Route("declineBudgetRequest")]
        public async Task<ActionResult<BudgetRequestModel>> declineBudgetRequest([FromBody] ApprovalBudgetRequestModel model)
        {
            try
            {
                var output = await _db.DeclineBudgetRequest(model.budgetRequest, model.approver);
                if (output != null)
                {
                    return _response.getResponse(output, "Successfull declined Budget Request");
                }
                else
                {
                    return _response.getResponse(output, "Error while declining Budget Request");

                }
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }
        //declineBudgetRequest
        [HttpPost]
        [Route("assignBudgetRequest")]
        public async Task<ActionResult<BudgetRequestModel>> assignBudgetRequest([FromBody] ApprovalBudgetRequestModel model)
        {
            try
            {
                var output = await _db.AssignBudgetRequest(model.budgetRequest);
                if (output != null)
                {
                    return _response.getResponse(output, "Successfull declined Budget Request");
                }
                else
                {
                    return _response.getResponse(output, "Error while declining Budget Request");

                }
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        //getAll
        [HttpGet]
        [Route("BudgetRequestsReconciliationByLocation")]
        public async Task<ActionResult<IEnumerable<BudgetRequestReconciliationModel>>> BudgetRequestsReconciliationGetByLocation(string location, int page = 1, int rowCount = 80, int cashierId = 0)
        {
            try
            {
                var output = await _db.BudgetRequestsReconciliationGetByLocation(location, page, rowCount, cashierId);
                if (output != null)
                {
                    PaginationData paginationData = new PaginationData
                    {
                        tablename = "BudgetRequest",
                        Column = "Cashier",
                        Id = cashierId.ToString(),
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
                        errorMessage = "Budget Request Reconciliation does not exist"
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
        [Route("getAllBudgetRequests")]
        public async Task<ActionResult<IEnumerable<BudgetRequestModel>>> getAllBudgetRequests(string location, string status, int page)
        {
            try
            {
                var output = await _db.SelectAllBudgetRequest(location, status, page);
                if (output != null)
                {
                    return _response.getResponse(output, "All Budget Request found");
                }
                return _response.getResponse(output, "All Budget Request not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpPost]
        [Route("getAllBudgetRequestsFiltered")]
        public async Task<ActionResult<IEnumerable<BudgetRequestModel>>> getAllBudgetRequestsFiltered([FromBody] TransactionFilter model)
        {
            try
            {
                var output = await _db.SelectAllBudgetRequestFiltered(model);
                if (output != null)
                {
                    return _response.getResponse(output, "All Budget Request found");
                }
                return _response.getResponse(output, "All Budget Request not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpPost]
        [Route("getAllBudgetRequestsRegionalFiltered")]
        public async Task<ActionResult<IEnumerable<BudgetRequestModel>>> getAllBudgetRequestsRegionalFiltered([FromBody] TransactionFilter model)
        {
            try
            {
                var output = await _db.SelectAllBudgetRequestRegionalFiltered(model);
                if (output != null)
                {
                    return _response.getResponse(output, "All Budget Request found");
                }
                return _response.getResponse(output, "All Budget Request not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpPost]
        [Route("getAllBudgetRequestsGlobalFiltered")]
        public async Task<ActionResult<IEnumerable<BudgetRequestModel>>> getAllBudgetRequestsGlobalFiltered([FromBody] TransactionFilter model)
        {
            try
            {
                var output = await _db.SelectAllBudgetRequestGlobalFiltered(model);
                if (output != null)
                {
                    return _response.getResponse(output, "All Budget Request found");
                }
                return _response.getResponse(output, "All Budget Request not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("getAllBudgetRequestsRegional")]
        public async Task<ActionResult<IEnumerable<BudgetRequestModel>>> getAllBudgetRequestsRegional(string location, string status, int page)
        {
            try
            {
                var output = await _db.SelectAllBudgetRequestRegional(location, status, page);
                if (output != null)
                {
                    return _response.getResponse(output, "All Budget Request found");
                }
                return _response.getResponse(output, "All Budget Request not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("getAllBudgetRequestsGlobal")]
        public async Task<ActionResult<IEnumerable<BudgetRequestModel>>> getAllBudgetRequestsGlobal()
        {
            try
            {
                var output = await _db.SelectAllBudgetRequestGlobal();
                if (output != null)
                {
                    return _response.getResponse(output, "All Budget Request found");
                }
                return _response.getResponse(output, "All Budget Request not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("getPendingBudgetRequests")]
        public async Task<ActionResult<IEnumerable<BudgetRequestModel>>> getPendingBudgetRequests(string location, int page = 1)
        {
            try
            {
                var output = await _db.SelectPendingBudgetRequest(location, page);
                if (output != null)
                {
                    return _response.getResponse(output, "Pending Budget Request found");
                }
                return _response.getResponse(output, "Pending Budget Request not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("getBudgetRequestsReconcile")]
        public async Task<ActionResult<IEnumerable<BudgetRequestModel>>> getBudgetRequestsReconcile(string id)
        {
            try
            {
                var output = await _db.SelectBudgetRequestsReconcile(id);
                if (output != null)
                {
                    return _response.getResponse(output, "Pending Budget Request found");
                }
                return _response.getResponse(output, "Pending Budget Request not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("getBudgetRequestsForRetirement")]
        public async Task<ActionResult<IEnumerable<BudgetRequestRetirementModel>>> getBudgetRequestsForRetirement(string code)
        {
            try
            {
                var output = await _db.SelectBudgetRequestsForRetirement(code);
                if (output != null)
                {
                    return _response.getResponse(output, "Pending Budget Request found");
                }
                return _response.getResponse(output, "Pending Budget Request not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        //getAll
        [HttpGet]
        [Route("BudgetRequestsByLocation")]
        public async Task<ActionResult<IEnumerable<BudgetRequestModel>>> GetAllBudgetRequests(string location, int page = 1, int rowCount = 80, int cashierId = 0)
        {
            try
            {
                var output = await _db.GetAllBudgetRequest(location, page, rowCount, cashierId);
                if (output != null)
                {
                    PaginationData paginationData = new PaginationData
                    {
                        tablename = "BudgetRequest",
                        Column = "Cashier",
                        Id = cashierId.ToString(),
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

                    await _db.LogActivity("Mobile", "Success: " + output, location, "Download Budget Requests", cashierId.ToString(), JsonConvert.SerializeObject(output));
                    return Ok(response);
                }
                else
                {
                    ResponseModel response = new ResponseModel
                    {
                        error = true,
                        errorMessage = "Budget Request does not exist"
                    };
                    await _db.LogActivity("Mobile", "Budget Request does not exist: " + output, location, "Download Budget Requests", cashierId.ToString(), JsonConvert.SerializeObject(output));
                    return Ok(response);
                }
            }
            catch (Exception e)
            {
                await _db.LogActivity("Mobile", "Exception: " + e.Message, location, "Download Budget Requests", cashierId.ToString(), "location: " + location + ", cashierId: " + cashierId.ToString());
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("BudgetRequestReconciliationsByLocation")]
        public async Task<ActionResult<IEnumerable<BudgetRequestReconciliationModel>>> GetAllBudgetRequestReconciliations(string location, int page = 1, int rowCount = 80, int cashierId = 0)
        {
            try
            {
                var output = await _db.GetAllBudgetRequestReconciliation(location, page, rowCount, cashierId);
                if (output != null)
                {
                    PaginationData paginationData = new PaginationData
                    {
                        tablename = "BudgetRequest",
                        Column = "Cashier",
                        Id = cashierId.ToString(),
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

                    await _db.LogActivity("Mobile", "Success: " + output, location, "Download Budget Request Reconciliations", cashierId.ToString(), JsonConvert.SerializeObject(output));
                    return Ok(response);
                }
                else
                {
                    ResponseModel response = new ResponseModel
                    {
                        error = true,
                        errorMessage = "Budget Request Reconciliation does not exist"
                    };
                    await _db.LogActivity("Mobile", "Budget Request Reconciliation does not exist: " + output, location, "Download Budget Request Reconciliations", cashierId.ToString(), JsonConvert.SerializeObject(output));
                    return Ok(response);
                }
            }
            catch (Exception e)
            {
                await _db.LogActivity("Mobile", "Exception: " + e.Message, location, "Download Budget Request Reconciliations", cashierId.ToString(), "location: " + location + ", cashierId: " + cashierId.ToString());
                return _response.errorResponse(e.Message);
            }
        }

        //get
        [HttpGet]
        [Route("getBudgetsExcel")]
        public async Task<IActionResult> GetBudgetRequestsExcel(string location, string filterBy)
        {
            try
            {
                List<BudgetRequestModel> invList = await _db.GetAllBudgetRequestReport(location, filterBy);

                var stringBuilder = new StringBuilder();
                stringBuilder.AppendLine("ReferenceNumber,RequestCode,RequestDescription,ProvinceCode,ProvinceName,DistrictCode,DistrictName,SateliteCode,SateliteName,ChiefdomCode,ChiefdomName,FSCCode,FSCName,LocationCode,LocationName,Transporter,ConsumptionRate,Fuel,Distance,TransportCost,CropCode,CropName,Kilograms,PriceType,UnitPrice,CropCost,DSACost1,DSACost2,DSACost3,DSACost4,DSACost5,DSACost1Description,DSACost2Description,DSACost3Description,DSACost4Description,DSACost5Description,LineTotal,LineVat,QtyMoved,QtyAvailable,Username,WorkFlowMasterId,UserId,WorkFlowStatus,CurrentApproverGroup,Status,CreatedBy,CreatedOn,ModifiedBy,ModifiedOn");

                foreach (var product in invList)
                {
                    var row_product = $"\"{product.ReferenceNumber}\",\"{product.RequestCode}\",\"{product.RequestDescription}\",\"{product.ProvinceCode}\",\"{product.ProvinceName}\",\"{product.DistrictCode}\",\"{product.DistrictName}\",\"{product.SateliteCode}\",\"{product.SateliteName}\",\"{product.ChiefdomCode}\",\"{product.ChiefdomName}\",\"{product.FSCCode}\",\"{product.FSCName}\",\"{product.LocationCode}\",\"{product.LocationName}\",\"{product.Transporter}\",\"{product.ConsumptionRate}\",\"{product.Fuel}\",\"{product.Distance}\",\"{product.TransportCost}\",\"{product.CropCode}\",\"{product.CropName}\",\"{product.Kilograms}\",\"{product.PriceType}\",\"{product.UnitPrice}\",\"{product.CropCost}\",\"{product.DSACost1}\",\"{product.DSACost2}\",\"{product.DSACost3}\",\"{product.DSACost4}\",\"{product.DSACost5}\",\"{product.DSACost1Description}\",\"{product.DSACost2Description}\",\"{product.DSACost3Description}\",\"{product.DSACost4Description}\",\"{product.DSACost5Description}\",\"{product.LineTotal}\",\"{product.LineVat}\",\"{product.QtyMoved}\",\"{product.QtyAvailable}\",\"{product.Username}\",\"{product.WorkFlowMasterId}\",\"{product.UserId}\",\"{product.WorkFlowStatus}\",\"{product.CurrentApproverGroup}\",\"{product.Status}\",\"{product.CreatedBy}\",\"{product.CreatedOn}\",\"{product.ModifiedBy}\",\"{product.ModifiedOn}\"";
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

        [HttpPost]
        [Route("getVarianceVsItem")]
        public async Task<ActionResult<List<DashboardStatsVarianceModel>>> DashboardStatsVarianceItem()
        {
            try
            {
                var output = await _db.DashboardStatsVarianceItem();
                return _response.getResponse(output, "DashboardStats found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("getBudgetsVarianceExcel")]
        public async Task<IActionResult> GetBudgetRequestsVarianceExcel()
        {
            try
            {
                List<BudgetRequestModel> invList = await _db.GetAllBudgetRequestVarianceReport();

                var stringBuilder = new StringBuilder();
                stringBuilder.AppendLine("BudgetReq,ChiefdomCode,ChiefdomName,CreatedBy,ItemNo,ItemDescription, BudgetPrice,ItemUnitCost,Status,NumberOfTransactions, QuantityBags,BudgetTonnage,ActualTonnage,PercentTonnageUtilization, BudgetCropAmount,ActualCropAmount, PercentCropAmountUtilization, VarianceZMW,VarianceKGs");

                foreach (var product in invList)
                {
                    var row_product = $"\"{product.BudgetReq}\",\"{product.Chiefdom}\",\"{product.ChiefdomName}\",\"{product.CreatedBy}\",\"{product.ItemNo}\",\"{product.ItemDescription}\",\"{product.BudgetPrice}\",\"{product.ItemUnitCost}\",\"{product.Status}\",\"{product.NumberOfTransactions}\",\"{product.QuantityBags}\",\"{product.BudgetTonnage}\",\"{product.ActualTonnage}\",\"{(product.ActualTonnage / product.BudgetTonnage) * (100)}\",\"{product.BudgetCropAmount}\",\"{product.ActualCropAmount}\",\"{(product.ActualCropAmount / product.BudgetCropAmount) * (100)}\",\"{product.VarianceZMW}\",\"{product.VarianceKGs}\"";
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
