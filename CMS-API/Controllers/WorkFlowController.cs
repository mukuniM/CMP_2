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
  public class WorkFlowController : BaseController
  {
    private readonly IDataService _db;
    public JsonResponse _response = new JsonResponse();

    public WorkFlowController(IDataService db)
    {
      _db = db;
    }

    //create
    [HttpPost]
    [Route("createWorkFlowMaster")]
    public async Task<ActionResult<WorkFlowMasterModel>> createWorkFlowMaster([FromBody] WorkFlowMasterModel model)
    {
      try
      {
        var output = await _db.InsertWorkFlowMaster(model);
        if (output != null)
        {
          return _response.getResponse(output, "Successfull creating WorkFlow Master");
        }
        return _response.getResponse(output, "Error while creating WorkFlow Master");
      }
      catch (Exception e)
      {
        return _response.errorResponse(e.Message);
      }
    }

    //update
    [HttpPost]
    [Route("updateWorkFlowMaster")]
    public async Task<ActionResult<WorkFlowMasterModel>> updateWorkFlowMaster([FromBody] WorkFlowMasterModel model)
    {
      try
      {
        var output = await _db.UpdateWorkFlowMaster(model);
        if (output != null)
        {
          return _response.getResponse(output, "Successfull updated WorkFlow Master");
        }
        return _response.getResponse(output, "Error while updated WorkFlow Master");
      }
      catch (Exception e)
      {
        return _response.errorResponse(e.Message);
      }
    }
    //create
    [HttpPost]
    [Route("createWorkFlowItem")]
    public async Task<ActionResult<WorkFlowItemModel>> createWorkFlowItem([FromBody] WorkFlowItemRequestModel model)
    {
      try
      {
        var output = await _db.InsertWorkFlowItem(model.WorkFlowItem, model.WorkFlowMasterCode);
        if (output != null)
        {
          return _response.getResponse(output, "Successfull creating WorkFlow Item");
        }
        return _response.getResponse(output, "Error while creating Approval Group Item");
      }
      catch (Exception e)
      {
        return _response.errorResponse(e.Message);
      }
    }


    //update
    [HttpPost]
    [Route("updateWorkFlowItem")]
    public async Task<ActionResult<WorkFlowItemModel>> updateWorkFlowItem([FromBody] WorkFlowItemRequestModel model)
    {
      try
      {
        var output = await _db.UpdateWorkFlowItem(model.WorkFlowItem, model.WorkFlowMasterCode);
        if (output != null)
        {
          return _response.getResponse(output, "Successfull updated WorkFlow Item");
        }
        return _response.getResponse(output, "Error while updated WorkFlow Item");
      }
      catch (Exception e)
      {
        return _response.errorResponse(e.Message);
      }
    }

    //get
    [HttpGet]
    [Route("getWorkFlowMasterById")]
    public async Task<ActionResult<CropsModel>> getWorkFlowMasterById(int id)
    {
      try
      {
        var output = await _db.SelectWorkFlowMasterById(id);
        if (output != null)
        {
          return _response.getResponse(output, "WorkFlow Master found");
        }
        return _response.getResponse(output, "WorkFlow Master not found");
      }
      catch (Exception e)
      {
        return _response.errorResponse(e.Message);
      }
    }


    //getAll
    [HttpGet]
    [Route("getAllWorkFlowMasters")]
    public async Task<ActionResult<IEnumerable<BudgetRequestModel>>> getAllWorkFlowMasters()
    {
      try
      {
        var output = await _db.SelectAllWorkFlowMasters();
        if (output != null)
        {
          return _response.getResponse(output, "All WorkFlow Masters found");
        }
        return _response.getResponse(output, "All WorkFlow Masters not found");
      }
      catch (Exception e)
      {
        return _response.errorResponse(e.Message);
      }
    }
  }
}