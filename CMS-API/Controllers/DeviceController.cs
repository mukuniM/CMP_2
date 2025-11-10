using Application_Layer.Interfaces;
using CMS_API.Models;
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
    public class DeviceController : BaseController
    {
        private readonly IDataService _db;
        public JsonResponse _response = new JsonResponse();

        public DeviceController(IDataService db)
        {
            _db = db;
        }

        //create
        [HttpPost]
        [Route("createDevices")]
        public async Task<ActionResult<DevicesModel>> createDevices([FromBody] DevicesModel model)
        {
            try
            {
                var deviceData = await _db.DevicesGetBySerialNumber(model.SerialNumber);

                if (deviceData == null)
                {
                    var output = await _db.DevicesCreate(model);
                    return _response.getResponse(output, "Error while creating Devices");
                }
                else
                {
                    var device = await _db.DevicesGetBySerialNumber(model.SerialNumber);
                    var output = device.Id;
                    return _response.getResponse(output, "Error while creating Devices");
                }
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        //get
        [HttpGet]
        [Route("getDevices")]
        public async Task<ActionResult<DevicesModel>> getDevicesById(int id)
        {
            try
            {
                var output = await _db.DevicesGet(id);
                return _response.getResponse(output, "Devices not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        //get
        [HttpPost]
        [Route("getAllDevicesFiltered")]
        public async Task<ActionResult<List<DevicesModel>>> getAllDevicesFiltered([FromBody] TransactionFilter model)
        {
            try
            {
                var output = await _db.DevicesGetAllFiltered(model);
                return _response.getResponse(output, "Devices not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("getAllDevices")]
        public async Task<ActionResult<DevicesModel>> getAllDevices()
        {
            try
            {
                var output = await _db.DevicesGetAll();
                return _response.getResponse(output, "Devices not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        //get
        [HttpGet]
        [Route("deviceSync")]
        public async Task<ActionResult<DevicesModel>> DeviceSync(string imei)
        {
            try
            {
                var output = await _db.DeviceSync(imei);
                return _response.getResponse(output, "Device not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("getDeviceBySerialNumber")]
        public async Task<ActionResult<IEnumerable<DevicesModel>>> getDeviceBySerial(string serialNumber)
        {
            try
            {
                var output = await _db.DevicesGetBySerialNumber(serialNumber);
                return _response.getResponse(output, "Devices not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("getDeviceByLocation")]
        public async Task<ActionResult<DevicesModel>> getDeviceByLocation(string location)
        {
            try
            {
                var output = await _db.DevicesGetByLocation(location);
                return _response.getResponse(output, "Devices not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        //getAll
        [HttpGet]
        [Route("DevicesGetBySateliteId")]
        public async Task<ActionResult<IEnumerable<DevicesModel>>> DevicesGetBySateliteId(int id)
        {
            try
            {
                var output = await _db.DevicesGetBySateliteId(id);
                return _response.getResponse(output, "Devices not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        //update
        [HttpPost]
        [Route("updateDevices")]
        public async Task<ActionResult<DevicesModel>> updateDevices([FromBody] DevicesModel model)
        {
            try
            {
                var data = await _db.DevicesGet(model.Id);

                if (data != null)
                {
                    var output = await _db.DevicesUpdate(model);
                    return _response.getResponse(output, "Devices not updated");
                }
                else
                {
                    var device = await _db.DevicesGetBySerialNumber(model.SerialNumber);
                    var output = device.Id;
                    return _response.getResponse(output, "Error while creating Devices");
                }
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpPost]
        [Route("updateDeviceBrnNumber")]
        public async Task<ActionResult<DevicesModel>> updateDevicePcrn([FromBody] DevicesModel model)
        {
            try
            {
                await _db.DevicesUpdatePrcn(model);
                return _response.getResponse("BRN Updated", "Devices not updated");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpPost]
        [Route("updateDeviceLoNumber")]
        public async Task<ActionResult<DevicesModel>> updateDeviceLo([FromBody] DevicesModel model)
        {
            try
            {
                await _db.DevicesUpdateLo(model);
                return _response.getResponse("Loading Order Updated", "Devices not updated");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("getDeviceSettings")]
        public async Task<ActionResult<IEnumerable<DeviceSettingsModel>>> DeviceSettingsGet()
        {
            try
            {
                var output = await _db.DeviceSettingsGet();
                if (output != null)
                {
                    DynamicResponse response = new DynamicResponse
                    {
                        error = false,
                        TotalRows = 1,
                        TotalPage = 1,
                        results = output
                    };
                    return Ok(response);
                }
                else
                {
                    ResponseModel response = new ResponseModel
                    {
                        error = true,
                        errorMessage = "Device Settings do not exist"
                    };
                    return Ok(response);
                }
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        //delete
        [HttpGet]
        [Route("deleteDevices")]
        public async Task<ActionResult<DevicesModel>> deleteUserAsync(int id)
        {
            try
            {
                //check if exist
                var deviceData = await _db.DevicesGet(id);
                if (deviceData != null)
                {
                    await _db.DevicesDelete(id);
                    return _response.getResponse("Device Deleted", "Devices Cold not be deleted");
                }
                else
                {
                    return _response.errorResponse("Device Not Found");
                }
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }
    }
}