using Application_Layer.Interfaces;
using CMS_API.Services;
using Domain_Layer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS_API.Controllers
{
    [AllowAnonymous]
    public class CropsController : BaseController
    {
        private readonly IDataService _db;
        public JsonResponse _response = new JsonResponse();

        public CropsController(IDataService db)
        {
            _db = db;
        }

        //create
        [HttpPost]
        [Route("createCrops")]
        public async Task<ActionResult<CropsModel>> createCrops([FromBody] CropsModel model)
        {
            try
            {
                var output = await _db.CropsCreate(model);
                return _response.getResponse(output, "Error while creating Crops");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        //get
        [HttpGet]
        [Route("getCrops")]
        public async Task<ActionResult<CropsModel>> getCropsById(int id)
        {
            try
            {
                var output = await _db.CropsGet(id);
                return _response.getResponse(output, "Crops not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        //get
        [HttpGet]
        [Route("getMeasurementUnits")]
        public async Task<ActionResult<MeasurementUnitsModel>> getMeasurementUnits()
        {
            try
            {
                var output = await _db.MeasurementUnitsGet();
                return _response.getResponse(output, "Measurement Units not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        //get
        [HttpGet]
        [Route("getCropClassificationType")]
        public async Task<ActionResult<CropClassificationTypeModel>> getCropClassificationType()
        {
            try
            {
                var output = await _db.CropClassificationTypeGet();
                return _response.getResponse(output, "Crop Classification Units not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        //getAll
        [HttpGet]
        [Route("getAllCrops")]
        public async Task<ActionResult<IEnumerable<CropsModel>>> getAllCrops()
        {
            try
            {
                var output = await _db.CropsGetAll();
                return _response.getResponse(output, "Crops not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        //getAll
        [HttpGet]
        [Route("getCropsAll")]
        public async Task<ActionResult<IEnumerable<CropsModel>>> getCropsAll()
        {
            try
            {
                var output = await _db.GetAllCrops();
                return _response.getResponse(output, "Crops not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("getOrganicCrops")]
        public async Task<ActionResult<IEnumerable<CropsModel>>> getOrganicCrops()
        {
            try
            {
                var output = await _db.GetOrganicCrops();
                return _response.getResponse(output, "Organic Crops not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        //update
        [HttpPost]
        [Route("updateCrops")]
        public async Task<ActionResult<CropsModel>> updateCrops([FromBody] CropsModel model)
        {
            try
            {
                await _db.CropsUpdate(model);
                return _response.getResponse("", "Crops not updated");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        //delete
        [HttpGet]
        [Route("deleteCrops")]
        public async Task<ActionResult<CropsModel>> deleteUserAsync(int id)
        {
            try
            {
                await _db.CropsDelete(id);
                return _response.getResponse("", "Crops Cold not be deleted");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }
    }
}