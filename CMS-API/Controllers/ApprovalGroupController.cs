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
  public class ApprovalGroupController : BaseController
  {
    private readonly IDataService _db;
    public JsonResponse _response = new JsonResponse();

    public ApprovalGroupController(IDataService db)
    {
      _db = db;
    }

    //create
    [HttpPost]
    [Route("createApprovalGroupMaster")]
    public async Task<ActionResult<CropsModel>> createApprovalGroupMaster([FromBody] ApprovalGroupMasterModel model)
    {
      try
      {
        var output = await _db.InsertApprovalGroupMaster(model);
        if (output != null)
        {
          return _response.getResponse(output, "Successfull creating Approval Group Master");
        }
        return _response.getResponse(output, "Error while creating Approval Group Master");
      }
      catch (Exception e)
      {
        return _response.errorResponse(e.Message);
      }
    }

    //create
    [HttpPost]
    [Route("createApprovalGroupItem")]
    public async Task<ActionResult<CropsModel>> createApprovalGroupItem([FromBody] ApprovalGroupItemModel model)
    {
      try
      {
        var output = await _db.InsertApprovalGroupItem(model);
        if (output != null)
        {
          return _response.getResponse(output, "Successfull creating Approval Group Item");
        }
        return _response.getResponse(output, "Error while creating Approval Group Item");
      }
      catch (Exception e)
      {
        return _response.errorResponse(e.Message);
      }
    }

    //get
    [HttpGet]
    [Route("getApprovalGroupMasterById")]
    public async Task<ActionResult<CropsModel>> getApprovalGroupMasterById(int id)
    {
      try
      {
        var output = await _db.SelectApprovalGroupMasterById(id);
        if (output != null)
        {
          return _response.getResponse(output, "Approval Group Master found");
        }
        return _response.getResponse(output, "Approval Group Master not found");
      }
      catch (Exception e)
      {
        return _response.errorResponse(e.Message);
      }
    }


    //getAll
    [HttpGet]
    [Route("getAllApprovalGroupMasters")]
    public async Task<ActionResult<IEnumerable<BudgetRequestModel>>> getAllApprovalGroupMasters()
    {
      try
      {
        var output = await _db.SelectAllApprovalGroupMasters();
        if (output != null)
        {
          return _response.getResponse(output, "All Approval Group Masters found");
        }
        return _response.getResponse(output, "All Approval Group Masters not found");
      }
      catch (Exception e)
      {
        return _response.errorResponse(e.Message);
      }
    }
  }
}