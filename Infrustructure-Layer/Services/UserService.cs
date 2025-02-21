using Application_Layer.Interfaces;
using Domain_Layer.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Crop_Management_System.Services
{
    public class UserService
    {
        private readonly IDataService _db;

        public UserService(IDataService db)
        {
            _db = db;
        }

        public async Task<RolesModel> GetUserRoles(int userId)
        {
            var output = await _db.GetUserRoles(userId);
            return output;
        }

        public async Task<List<PermissionsModel>> GetUserPermissions(int userId)
        {
            var roles = GetUserRoles(userId);
            //var roleIds = roles.Result.Select(r => r.Id).First();
            var output = await _db.GetRolePermissions(roles.Result.Id);
            return output.ToList();
            /*return _context.RolePermissions
                           .Where(rp => roleIds.Contains(rp.RoleId))
                           .Select(rp => rp.Permission)
                           .Distinct()
                           .ToList();*/
        }
    }
}
