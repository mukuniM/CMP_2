using System;
using System.Threading.Tasks;
using Application_Layer.Interfaces;
using Crop_Management_System.Services;
using Infrustructure_Layer.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;

namespace Crop_Management_System.Pages.Views.Locations
{
    public class NewBulkingPointModel : PageModel
    {
        private EmailHandler _emailHandler = new EmailHandler();
        public Encryption _encryption = new Encryption();
        private readonly IConfiguration _config;
        private readonly IDataService _db;

        [BindProperty(SupportsGet = true)]
        public string refNo { get; set; }
        public bool updateData { get; set; } = false;
        public int id { get; set; }
        public Domain_Layer.Models.netPurLocationModel Data { get; set; }
        public NewBulkingPointModel(IConfiguration _config, IDataService _db)
        {
            this._config = _config;
            this._db = _db;
        }

        public async Task OnGetAsync()
        {
            if (id > 0)
            {
                updateData = true;
            }
            else
            {
                updateData = false;
            }
        }

        public class ResponseModel
        {
            public string errorMessage { get; set; }
            public bool error { get; set; }
        }
    }
}
