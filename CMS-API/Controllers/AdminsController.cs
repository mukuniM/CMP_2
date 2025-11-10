using Application_Layer.Interfaces;
using CMS_API.Models;
using CMS_API.Services;
using Crop_Management_System.Services;
using Domain_Layer.Models;
using Infrustructure_Layer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS_API.Controllers
{
    //Admins
    [AllowAnonymous]
    public class AdminsController : BaseController
    {
        private readonly IDataService _db;
        public JsonResponse _response = new JsonResponse();
        public Encryption _encryption = new Encryption();
        private EmailHandler _emailHandler = new EmailHandler();
        private readonly IConfiguration _config;

        public AdminsController(IDataService db)
        {
            _db = db;
        }

        //create
        [HttpPost]
        [Route("createAdmins")]
        public async Task<ActionResult<AdminsModel>> createAdmins([FromBody] AdminsModel model)
        {
            try
            {
                //check if NRC exists
                var userData = await _db.AdminsGetByNrc(model.NrcNumber);
                if (userData == null)
                {
                    var output = await _db.AdminsCreate(model);
                    if (output != null && output != 0)
                    {
                        // Assuming the email handler logic is similar to OnGetSendMailAsync
                        var accountData = await _db.UsersGetByEmail(model.UserData.Email);
                        if (accountData != null)
                        {
                            EmailHandler emailHandler = new EmailHandler();
                            Encryption encryption = new Encryption();

                            await emailHandler.sendRegistrationEmailAsync(
                                context: HttpContext,
                                _config: _config,
                                email: accountData.Email,
                                password: encryption.Decrypt(accountData.Password),
                                key: accountData.SecurityStamp);

                            // Return a successful response after email is sent
                            return _response.getResponse(output, "Admin created and email sent successfully");
                        }
                        else
                        {
                            // Admin created but email account data was not found
                            return _response.getResponse(output, "Admin created, but email account data not found");
                        }
                    }
                    else
                    {
                        return _response.errorResponse("Error while creating Admins");
                    }
                }
                else
                {
                    return _response.errorResponse("Admin with included NRC already exists");
                }
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        //get
        [HttpGet]
        [Route("getAdmins")]
        public async Task<ActionResult<AdminsModel>> getAdminsById(int id)
        {
            try
            {
                var output = await _db.AdminsGet(id);
                output.UserData.Password = _encryption.Decrypt(output.UserData.Password);
                return _response.getResponse(output, "Admins not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        [HttpGet]
        [Route("getAdminsbyNrc")]
        public async Task<ActionResult<AdminsModel>> getAdminsbyNrc(string nrc)
        {
            try
            {
                var output = await _db.AdminsGetByNrc(nrc);
                return _response.getResponse(output, "Admins not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        //getAll
        [HttpGet]
        [Route("getAllAdmins")]
        public async Task<ActionResult<IEnumerable<AdminsModel>>> getAllAdmins()
        {
            try
            {
                var output = await _db.AdminsGetAll();
                return _response.getResponse(output, "Admins not found");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        //update
        [HttpPost]
        [Route("updateAdmins")]
        public async Task<ActionResult<AdminsModel>> updateAdmins([FromBody] AdminsModel model)
        {
            try
            {
                await _db.AdminsUpdate(model);
                return _response.getResponse("Account Updated", "Admins not updated");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }

        //delete
        [HttpGet]
        [Route("deleteAdmins")]
        public async Task<ActionResult<AdminsModel>> deleteUserAsync(int id)
        {
            try
            {
                var userData = await _db.AdminsGet(id);
                await _db.AdminsDelete(id);
                await _db.UsersDelete(userData.AdminId);
                return _response.getResponse("Account Delete", "Admins Cold not be deleted");
            }
            catch (Exception e)
            {
                return _response.errorResponse(e.Message);
            }
        }
    }
}