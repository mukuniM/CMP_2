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
    public class FarmerController : BaseController
    {
        private readonly IDataService _db;
        public JsonResponse _response = new JsonResponse();
        public ResponseModel responseBody = new ResponseModel();
        public DynamicResponse _farmerResponse;
        List<ResponseModel> jsonResponseArray = new List<ResponseModel>();

        public FarmerController(IDataService db)
        {
            _db = db;
        }

        [HttpPost]
        [Route("getFarmerGenderStats")]
        public async Task<ActionResult<List<FarmerDistribution>>> GenderDistribution()
        {
            try
            {
                var output = await _db.GenderDistribution();
                return _response.getResponse(output, "Gender Distribution Found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpPost]
        [Route("getFarmerGroupStats")]
        public async Task<ActionResult<List<FarmerDistribution>>> GroupDistribution()
        {
            try
            {
                var output = await _db.GroupDistribution();
                return _response.getResponse(output, "Group Distribution Found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpPost]
        [Route("getFarmerAgeStats")]
        public async Task<ActionResult<List<FarmerDistribution>>> AgeDistribution()
        {
            try
            {
                var output = await _db.AgeDistribution();
                return _response.getResponse(output, "Gender Distribution Found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpPost]
        [Route("getFarmerRegionStats")]
        public async Task<ActionResult<List<FarmerDistribution>>> RegionDistribution()
        {
            try
            {
                var output = await _db.RegionDistribution();
                return _response.getResponse(output, "Region Distribution Found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        //--create
        [HttpPost]
        [Route("createFarmer")]
        public async Task<ActionResult<FarmerModel>> createFarmer([FromBody] FarmersRequestModel model)
        {
            EmailHandlerApi email = new EmailHandlerApi();
            int attempt = 1;

            try
            {
                foreach (var modelData in model.Results)
                {
                    try
                    {
                        var farmerData = await _db.FarmersGetFromNrc(modelData.UniqueId);
                        if (farmerData == null)
                        {
                            var output = await _db.FarmerCreate(modelData);
                            jsonResponseArray.Add(new ResponseModel
                            {
                                error = false,
                                results = output
                            });

                        }
                        else
                        {

                            var output = await _db.FarmerUpdate(modelData);

                            jsonResponseArray.Add(new ResponseModel
                            {
                                error = false,
                                results = output
                            });
                        }
                    }
                    catch (Exception e)
                    {

                        await email.emailLogger("jomaranna1@gmail.com", e.Message, "API Exception");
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
                await email.emailLogger("jomaranna1@gmail.com", e.Message, "API Exception");
                return _response.errorResponse(e.Message);
            }
        }

        //get
        [HttpGet]
        [Route("getFarmer")]
        public async Task<ActionResult<FarmerModel>> getFarmerById(int id)
        {
            try
            {
                var output = await _db.FarmerGet(id);
                return _response.getResponse(output, "Farmer not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("getFarmerByNrc")]
        public async Task<ActionResult<FarmerModel>> getFarmerByNrc(string nrc)
        {
            try
            {
                var output = await _db.FarmersGetFromNrc(nrc);
                return _response.getResponse(output, "Farmer not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("getFarmerByLocation")]
        public async Task<ActionResult<IEnumerable<FarmerModel>>> getFarmerByLocation(string location, int page = 1, int rowCount = 10000)
        {
            try
            {
                var output = await _db.FarmerGetByLocation(location, page, rowCount);
                if (output != null)
                {
                    PaginationData paginationData = new PaginationData
                    {
                        tablename = "Farmers",
                        Column = "Chiefdom",
                        Id = location,
                        rowCount = rowCount // Important to use rowCount here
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
                    return Ok(new ResponseModel { error = true, errorMessage = "Farmer does not exist" });
                }
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("v2/getFarmerByLocation")]
        public async Task<ActionResult<IEnumerable<FarmerModel>>> getFarmerByLocationV2(string location, int page = 1, int rowCount = 10000)
        {
            try
            {
                var output = await _db.FarmerGetByLocationV2(location, page, rowCount);
                if (output != null)
                {
                    PaginationData paginationData = new PaginationData
                    {
                        tablename = "Farmers",
                        Column = "Chiefdom",
                        Id = location,
                        rowCount = rowCount // Important to use rowCount here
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
                    return Ok(new ResponseModel { error = true, errorMessage = "Farmer does not exist" });
                }
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        //getAll
        [HttpPost]
        [Route("getAllFarmer")]
        public async Task<ActionResult<IEnumerable<FarmerModel>>> getAllFarmer([FromBody] TransactionFilter data)
        {
            try
            {
                var output = await _db.FarmerGetAll(data);
                return _response.getResponse(output, "Farmer not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        //update
        [HttpPost]
        [Route("updateFarmer")]
        public async Task<ActionResult<FarmerModel>> updateFarmer([FromBody] FarmerModel model)
        {
            try
            {
                await _db.FarmerUpdate(model);
                return _response.getResponse("", "Farmer not updated");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        //delete
        [HttpGet]
        [Route("deleteFarmer")]
        public async Task<ActionResult<FarmerModel>> deleteUserAsync(int id)
        {
            try
            {
                var userData = await _db.FarmerGet(id);
                await _db.FarmerDelete(id);
                return _response.getResponse("", "Farmer Cold not be deleted");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("getFarmersExcel")]
        public async Task<IActionResult> GetFarmersExcel()
        {
            try
            {
                List<FarmerModel> invList = await _db.GetAllFarmersReport();

                var stringBuilder = new StringBuilder();
                stringBuilder.AppendLine("NRCNumber, Names, Province, District, Phone, Gender, DOB, CooperativeGroup, ProducerGroup, MembershipStatus, MembershipFrom, MembershipTo");

                foreach (var product in invList)
                {
                    var row_product = $"\"{product.NRCNumber}\",\"{product.Names}\",\"{product.Province}\",\"{product.District}\",\"{product.PhoneNumber}\",\"{product.Gender}\",\"{product.DOB}\",\"{product.CooperativeGroup}\",\"{product.ProducerGroup}\",\"{product.MembershipStatus}\",\"{product.MembershipFrom}\",\"{product.MembershipTo}\"";
                    stringBuilder.AppendLine(row_product);
                }

                byte[] byteArray = Encoding.UTF8.GetBytes(stringBuilder.ToString());
                string fileName = $"{Guid.NewGuid()}.csv";

                return File(byteArray, "application/vnd.ms-excel", fileName);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Farmer Request Report Failed");
            }
        }

        [HttpGet]
        [Route("getFarmerIndicatorsExcel")]
        public async Task<IActionResult> GetFarmerIndicatorsExcel()
        {
            try
            {
                List<FarmerIndicator> invList = await _db.GetAllFarmerIndicatorsReport();

                var stringBuilder = new StringBuilder();
                stringBuilder.AppendLine("ReferenceNumber,ChiefdomCode,ChiefdomName,NumberOfFarmersSelling,CropCode,CropName,ActualTonnage,NumberOfTransactions,AvgPricePerKg,PremiumReceiptCount, MaleCount, FemaleCount, ComacoFarmersCount, NonComacoFarmersCount");

                foreach (var product in invList)
                {
                    var row_product = $"\"{product.ReferenceNumber}\",\"{product.ChiefdomCode}\",\"{product.ChiefdomName}\",\"{product.NumberOfFarmersSelling}\",\"{product.CropCode}\",\"{product.CropName}\",\"{product.ActualTonnage}\",\"{product.NumberOfTransactions}\",\"{product.AvgPricePerKg}\",\"{product.PremiumReceiptCount}\",\"{product.MaleFarmersSelling}\",\"{product.FemaleFarmersSelling}\",\"{product.ComacoFarmersSelling}\",\"{product.NonComacoFarmersSelling}\"";
                    stringBuilder.AppendLine(row_product);
                }

                byte[] byteArray = Encoding.UTF8.GetBytes(stringBuilder.ToString());
                string fileName = $"{Guid.NewGuid()}.csv";

                return File(byteArray, "application/vnd.ms-excel", fileName);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Farmer Indicators Report Failed");
            }
        }

    }
}