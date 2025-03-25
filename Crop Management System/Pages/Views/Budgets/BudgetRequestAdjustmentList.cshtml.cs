using System;
using System.Linq;
using System.Threading.Tasks;
using Application_Layer.Interfaces;
using Crop_Management_System.Services;
using Infrustructure_Layer.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;

namespace Crop_Management_System.Pages.Views.Budgets
{
    public class BudgetRequestAdjustmentListModel : PageModel
    {
        private EmailHandler _emailHandler = new EmailHandler();
        public Encryption _encryption = new Encryption();
        private readonly IConfiguration _config;
        private readonly IDataService _db;

        [BindProperty(SupportsGet = true)]
        public int budgetRequestId { get; set; }
        public bool updateData { get; set; } = false;

        public BudgetRequestAdjustmentListModel(IConfiguration _config, IDataService _db)
        {
            this._config = _config;
            this._db = _db;
        }

        public void OnGet(int budgetRequestId)
        {
            if (budgetRequestId > 0)
            {
                updateData = true;
            }
            else
            {
                updateData = false;
            }
        }

        public async Task<JsonResult> OnGetSendMailAsync(int id, int uid, string status)
        {
            try
            {
                var budget = await _db.SelectBudgetRequestById(id);
                var accountData = await _db.UsersGet(budget.UserId);
                var approver = await _db.UsersGet(uid);
                if (accountData != null && approver != null)
                {
                    await _emailHandler.sendBudgetRequestCreateEmailAsync(context: HttpContext,
                                                           _config: _config,
                                                           email: accountData.Email,
                                                           budget: budget,
                                                           accountant: accountData.FirstName + " " + accountData.LastName,
                                                           manager: string.Join(", ", budget.Approvers.Where(n => n.RoleId == 4).Select(n => n.ApproverName)),
                                                           coo: string.Join(", ", budget.Approvers.Where(n => n.RoleId == 3).Select(n => n.ApproverName)),
                                                           action: status,
                                                           approver: approver.FirstName + " " + approver.LastName);

                    //var accountDataList = await _db.UsersGetByBudget(id);
                    int i = 0;
                    foreach (var item in budget.Approvers)
                    {
                        await _emailHandler.sendBudgetRequestCreateEmailAsync(context: HttpContext,
                                                           _config: _config,
                                                           email: item.EmailAddress,
                                                           budget: budget,
                                                           accountant: accountData.FirstName + " " + accountData.LastName,
                                                           manager: string.Join(", ", budget.Approvers.Where(n => n.RoleId == 4).Select(n => n.ApproverName)),
                                                           coo: string.Join(", ", budget.Approvers.Where(n => n.RoleId == 3).Select(n => n.ApproverName)),
                                                           action: status,
                                                           approver: approver.FirstName + " " + approver.LastName);
                    }
                    ResponseModel response = new ResponseModel
                    {
                        error = false
                    };
                    return new JsonResult(response);
                }
                else
                {
                    ResponseModel response = new ResponseModel
                    {
                        errorMessage = "Account does not exist",
                        error = true
                    };
                    return new JsonResult(response);
                }
            }
            catch (Exception e)
            {
                ResponseModel response = new ResponseModel
                {
                    errorMessage = e.Message,
                    error = true
                };
                return new JsonResult(response);
            }
        }

        public class ResponseModel
        {
            public string errorMessage { get; set; }
            public bool error { get; set; }
        }
    }
}
