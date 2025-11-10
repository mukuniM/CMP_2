using Application_Layer.Interfaces;
using Crop_Management_System.Services;
using Dapper;
using Domain_Layer.Models;
using Domain_Layer.Models.v2;
using Hangfire;
using Infrustructure_Layer.Services;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using static Domain_Layer.Models.StatsModel;
using static Domain_Layer.Models.StocksModel;

namespace Infrustructure_Layer.DataAccess
{

    public class DataService : IDataService
    {
        private readonly IDataAccess _db;
        private readonly IConfiguration _configuration;
        private const string connectionStringName = "SqlDb";
        private const string connectionStringNameSrpos = "SqlDbSrpos";
        private const string SYSADMIN = "Admin";
        public StoredProcedures _sp = new StoredProcedures();
        public Encryption _encryption = new Encryption();
        private readonly string[] keywords = { "declined", "decline", "denied", "deny", "reject", "rejected" };
        private readonly string _connectionString;

        public DataService(IDataAccess db, IConfiguration configuration)
        {
            _db = db;
            _configuration = configuration;
            _connectionString = configuration.GetConnectionString("SqlDb");
        }

        public async Task<int> RolesCreate(RolesModel model)
        {
            int output = 0;
            output = await _db.SaveDataAsync(_sp.RolesCreate,
                                             new
                                             {
                                                 Title = model.Title
                                             },
                                             connectionStringName,
                                             true);
            if (output > 0)
            {
                foreach (var item in model.PermissionsModel)
                {
                    await _db.SaveDataAsync(_sp.RolePermissionsCreate,
                                         new
                                         {
                                             RoleId = output,
                                             PermissionId = item.Id,
                                             CreatedBy = model.CreatedBy
                                         }, connectionStringName, true);
                }
            }
            return output;
        }

        public async Task RolesUpdate(RolesModel model)
        {
            var data = await _db.SaveDataAsync(_sp.RolesUpdate,
                                             new
                                             {
                                                 Id = model.Id,
                                                 Title = model.Title
                                             },
                                             connectionStringName,
                                             true);
            if (data > 0)
            {
                // First, delete existing role permissions
                await _db.SaveDataAsync(_sp.RolePermissionsDeleteByRoleId,
                    new { RoleId = model.Id }, connectionStringName, true);

                foreach (var item in model.PermissionsModel)
                {
                    await _db.SaveDataAsync(_sp.RolePermissionsCreate,
                                         new
                                         {
                                             RoleId = model.Id,
                                             PermissionId = item.Id,
                                             CreatedBy = model.CreatedBy
                                         }, connectionStringName, true);

                }
            }
        }

        public async Task RolesDelete(int Id)
        {
            await deleteValue(_sp.RolesDelete, Id);
        }

        private List<PermissionsModel> DeserializePermissionsModelList(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return new List<PermissionsModel>();

            try
            {
                return JsonConvert.DeserializeObject<List<PermissionsModel>>(json);
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"Error deserializing JSON: {ex.Message}");
                return new List<PermissionsModel>();
            }
        }

        public async Task<RolesModel> RolesGet(int id)
        {
            List<RolesModel> output = new List<RolesModel>();
            output = await _db.LoadDataAsync<RolesModel, dynamic>(_sp.RolesGet,
                                                 new
                                                 { Id = id },
                                                 connectionStringName,
                                                 true);

            foreach (var request in output)
            {
                if (!string.IsNullOrEmpty(request.PermissionsModelJson))
                {
                    request.PermissionsModel = DeserializePermissionsModelList(request.PermissionsModelJson);
                }
                else
                {
                    request.PermissionsModel = new List<PermissionsModel>(); // Ensure it's not null
                }
            }
            return output.FirstOrDefault();
        }

        public async Task<List<RolesModel>> RolesGetAll()
        {
            List<RolesModel> output = new List<RolesModel>();
            output = await _db.LoadDataAsync<RolesModel, dynamic>(_sp.RolesGetAll,
                                                 new
                                                 { },
                                                 connectionStringName,
                                                 true);
            return output;
        }

        public async Task<List<PermissionsModel>> PermissionsGetAll()
        {
            List<PermissionsModel> output = new List<PermissionsModel>();
            output = await _db.LoadDataAsync<PermissionsModel, dynamic>(_sp.PermissionsGetAll,
                                                 new
                                                 { },
                                                 connectionStringName,
                                                 true);
            return output;
        }

        public async Task<List<RolesModel>> RolesUsersGet()
        {
            List<RolesModel> output = new List<RolesModel>();
            output = await _db.LoadDataAsync<RolesModel, dynamic>(_sp.RolesUsersGet,
                                                 new
                                                 { },
                                                 connectionStringName,
                                                 true);
            return output;
        }

        public async Task<List<RolesModel>> RolesAdminGet()
        {
            List<RolesModel> output = new List<RolesModel>();
            output = await _db.LoadDataAsync<RolesModel, dynamic>(_sp.RolesAdminGet,
                                                 new
                                                 { },
                                                 connectionStringName,
                                                 true);
            return output;
        }

        public async Task<int> DevicesCreate(DevicesModel model)
        {
            int output = 0;
            output = await _db.SaveDataAsync(_sp.DevicesCreate,
                                             new
                                             {
                                                 SerialNumber = model.SerialNumber,
                                                 LastPrcnNumber = model.LastPrcnNumber,
                                                 Location = model.Location,
                                                 Title = model.Title,
                                                 DeviceId = model.DeviceId,
                                                 DeviceBearerId = model.DeviceBearerId,
                                                 DeviceStatusId = model.DeviceStatusId,
                                                 SateliteId = model.SateliteId,
                                                 DeviceSupervisorId = model.DeviceBearerId,
                                                 Prefix = model.Prefix
                                             },
                                             connectionStringName,
                                             true);
            return output;
        }

        public async Task<int> DevicesUpdate(DevicesModel model)
        {
            int output = 0;
            output = await _db.SaveDataAsync(_sp.DevicesUpdate,
                                             new
                                             {
                                                 SerialNumber = model.SerialNumber,
                                                 Id = model.Id,
                                                 Prefix = model.Prefix,
                                                 LastPrcnNumber = model.LastPrcnNumber,
                                                 Location = model.Location,
                                                 Title = model.Title,
                                                 DeviceId = model.DeviceId,
                                                 DeviceBearerId = model.DeviceBearerId,
                                                 DeviceStatusId = model.DeviceStatusId,
                                                 SateliteId = model.SateliteId,
                                                 DeviceSupervisorId = model.DeviceSupervisorId
                                             },
                                             connectionStringName,
                                             true);
            return output;
        }

        public async Task DevicesUpdatePrcn(DevicesModel model)
        {
            await _db.SaveDataAsync(_sp.DevicesUpdateBrn,
                                             new
                                             {
                                                 SerialNumber = model.SerialNumber,
                                                 LastBrnNumber = model.LastBrnNumber
                                             },
                                             connectionStringName,
                                             true);
        }

        public async Task DevicesUpdateLo(DevicesModel model)
        {
            await _db.SaveDataAsync(_sp.DevicesUpdateLo,
                                             new
                                             {
                                                 SerialNumber = model.SerialNumber,
                                                 LastLoNumber = model.LastLoNumber
                                             },
                                             connectionStringName,
                                             true);
        }

        public async Task DevicesDelete(int Id)
        {
            await deleteValue(_sp.DevicesDelete, Id);
        }

        public async Task DevicesUpdateLastsync(int Id, DateTime lastSync)
        {
            await _db.SaveDataAsync(_sp.DevicesUpdateLastsync,
                                            new
                                            {
                                                Id = Id,
                                                lastSync = lastSync
                                            },
                                            connectionStringName,
                                            true);
        }

        public async Task<List<DeviceSettingsModel>> DeviceSettingsGet()
        {
            List<DeviceSettingsModel> output = new List<DeviceSettingsModel>();
            output = await _db.LoadDataAsync<DeviceSettingsModel, dynamic>(_sp.DeviceSettingsGet,
                                                 new
                                                 { },
                                                 connectionStringName,
                                                 true);
            return output;
        }

        public async Task<DevicesModel> DevicesGet(int Id)
        {
            List<DevicesModel> output = new List<DevicesModel>();
            output = await _db.LoadDataAsync<DevicesModel, dynamic>(_sp.DevicesGet,
                                                 new
                                                 {
                                                     Id = Id
                                                 },
                                                 connectionStringName,
                                                 true);

            foreach (var item in output)
            {
                var status = await DeviceStatusGet(item.DeviceStatusId);
                var location = await NetLocationGet(item.Location);
                var bearer = await UsersGet(item.DeviceBearerId);
                var supervisor = await UsersGet(item.DeviceSupervisorId);

                if (status != null)
                    item.DeviceStatusData = status;
                if (location != null)
                    item.netPurLocationModel = location;
                if (bearer != null)
                    item.DeviceBearerData = bearer;
                if (supervisor != null)
                    item.DeviceSuperevisorData = supervisor;
            }

            return output.FirstOrDefault();
        }

        public async Task<List<DevicesModel>> DevicesGetByLocation(string location)
        {
            List<DevicesModel> output = new List<DevicesModel>();
            output = await _db.LoadDataAsync<DevicesModel, dynamic>(_sp.DevicesGetByLocation,
                                                 new
                                                 { location = location },
                                                 connectionStringName,
                                                 true);

            foreach (var item in output)
            {
                var status = await DeviceStatusGet(item.DeviceStatusId);
                var locations = await NetLocationGet(item.Location);
                var bearer = await UsersGet(item.DeviceBearerId);
                var supervisor = await UsersGet(item.DeviceSupervisorId);

                if (status != null)
                    item.DeviceStatusData = status;
                if (locations != null)
                    item.netPurLocationModel = locations;
                if (bearer != null)
                    item.DeviceBearerData = bearer;
                if (supervisor != null)
                    item.DeviceSuperevisorData = supervisor;
            }

            return output;
        }

        public async Task<DevicesModel> DeviceSync(string SerialNumber)
        {
            List<DevicesModel> output = new List<DevicesModel>();
            output = await _db.LoadDataAsync<DevicesModel, dynamic>(_sp.DeviceSync,
                                                 new
                                                 {
                                                     SerialNumber = SerialNumber
                                                 },
                                                 connectionStringName,
                                                 true);

            foreach (var item in output)
            {
                var status = await DeviceStatusGet(item.DeviceStatusId);
                var location = await NetLocationGet(item.Location);
                var bearer = await UsersGet(item.DeviceBearerId);
                var supervisor = await UsersGet(item.DeviceSupervisorId);

                if (status != null)
                    item.DeviceStatusData = status;
                if (location != null)
                    item.netPurLocationModel = location;
                if (bearer != null)
                    item.DeviceBearerData = bearer;
                if (supervisor != null)
                    item.DeviceSuperevisorData = supervisor;
            }

            return output.FirstOrDefault();
        }

        public async Task<List<DevicesModel>> DevicesGetAll()
        {
            List<DevicesModel> output = new List<DevicesModel>();
            output = await _db.LoadDataAsync<DevicesModel, dynamic>(_sp.DevicesGetAll,
                                                 new
                                                 { },
                                                 connectionStringName,
                                                 true);

            foreach (var item in output)
            {
                var status = await DeviceStatusGet(item.DeviceStatusId);
                var location = await NetLocationGet(item.Location);
                var bearer = await UsersGet(item.DeviceBearerId);
                var supervisor = await UsersGet(item.DeviceSupervisorId);

                if (status != null)
                    item.DeviceStatusData = status;
                if (location != null)
                    item.netPurLocationModel = location;
                if (bearer != null)
                    item.DeviceBearerData = bearer;
                if (supervisor != null)
                    item.DeviceSuperevisorData = supervisor;
            }

            return output;
        }

        public async Task<List<DevicesModel>> DevicesGetAllFiltered(TransactionFilter model)
        {
            List<DevicesModel> output = new List<DevicesModel>();
            output = await _db.LoadDataAsync<DevicesModel, dynamic>(_sp.DevicesGetAllFiltered,
                                                 new
                                                 {
                                                     shouldFilter = model.shouldFilter,
                                                     locationFilter = model.locationFilter,
                                                     serialFilter = model.serialFilter,
                                                     startIndex = model.StartIndex,
                                                     batchSize = model.BatchSize,
                                                     location = model.location,
                                                     serial = model.serial,
                                                     status = model.Status
                                                 },
                                                 connectionStringName,
                                                 true);

            foreach (var item in output)
            {
                var status = await DeviceStatusGet(item.DeviceStatusId);
                var location = await NetLocationGet(item.Location);
                var bearer = await UsersGet(item.DeviceBearerId);
                var supervisor = await UsersGet(item.DeviceSupervisorId);

                if (status != null)
                    item.DeviceStatusData = status;
                if (location != null)
                    item.netPurLocationModel = location;
                if (bearer != null)
                    item.DeviceBearerData = bearer;
                if (supervisor != null)
                    item.DeviceSuperevisorData = supervisor;
            }

            return output;
        }

        public async Task<List<DevicesModel>> DevicesGetBySateliteId(int Id)
        {
            List<DevicesModel> output = new List<DevicesModel>();
            output = await _db.LoadDataAsync<DevicesModel, dynamic>(_sp.DevicesGetBySateliteId,
                                                 new
                                                 { id = Id },
                                                 connectionStringName,
                                                 true);

            foreach (var item in output)
            {
                var status = await DeviceStatusGet(item.DeviceStatusId);
                var location = await NetLocationGet(item.Location);
                var bearer = await UsersGet(item.DeviceBearerId);
                var supervisor = await UsersGet(item.DeviceSupervisorId);

                if (status != null)
                    item.DeviceStatusData = status;
                if (location != null)
                    item.netPurLocationModel = location;
                if (bearer != null)
                    item.DeviceBearerData = bearer;
                if (supervisor != null)
                    item.DeviceSuperevisorData = supervisor;
            }

            return output;
        }

        public async Task<DevicesModel> DevicesGetBySerialNumber(string SerialNumber)
        {
            List<DevicesModel> output = new List<DevicesModel>();
            output = await _db.LoadDataAsync<DevicesModel, dynamic>(_sp.DevicesGetBySerialNumber,
                                                 new
                                                 { SerialNumber = SerialNumber },
                                                 connectionStringName,
                                                 true);

            foreach (var item in output)
            {
                var status = await DeviceStatusGet(item.DeviceStatusId);
                var location = await NetLocationGet(item.Location);
                var bearer = await UsersGet(item.DeviceBearerId);
                var supervisor = await UsersGet(item.DeviceSupervisorId);

                if (status != null)
                    item.DeviceStatusData = status;
                if (location != null)
                    item.netPurLocationModel = location;
                if (bearer != null)
                    item.DeviceBearerData = bearer;
                if (supervisor != null)
                {
                    supervisor.Password = _encryption.Decrypt(supervisor.Password);
                    item.DeviceSuperevisorData = supervisor;
                }
            }

            return output.FirstOrDefault();
        }

        public async Task<DeviceStatusModel> DevicesGetStatus(int DeviceId)
        {
            List<DeviceStatusModel> output = new List<DeviceStatusModel>();
            output = await _db.LoadDataAsync<DeviceStatusModel, dynamic>(_sp.DevicesGetStatus,
                                                 new
                                                 {
                                                     DeviceId = DeviceId
                                                 },
                                                 connectionStringName,
                                                 true);
            return output.FirstOrDefault();
        }

        public async Task<int> DeviceStatusCreate(DeviceStatusModel model)
        {
            int output = 0;
            output = await _db.SaveDataAsync(_sp.DeviceStatusCreate,
                                             new
                                             {
                                                 Title = model.Title
                                             },
                                             connectionStringName,
                                             true);
            return output;
        }

        public async Task DeviceStatusUpdate(DeviceStatusModel model)
        {
            await _db.SaveDataAsync(_sp.DeviceStatusUpdate,
                                              new
                                              {
                                                  Title = model.Title,
                                                  Id = model.Id
                                              },
                                              connectionStringName,
                                              true);
        }

        public async Task DeviceStatusDelete(int Id)
        {
            await deleteValue(_sp.DeviceStatusDelete, Id);
        }

        public async Task<DeviceStatusModel> DeviceStatusGet(int Id)
        {
            List<DeviceStatusModel> output = new List<DeviceStatusModel>();
            output = await _db.LoadDataAsync<DeviceStatusModel, dynamic>(_sp.DeviceStatusGet,
                                                 new
                                                 {
                                                     Id = Id
                                                 },
                                                 connectionStringName,
                                                 true);
            return output.FirstOrDefault();
        }

        public async Task<List<DeviceStatusModel>> DeviceStatusGetAll()
        {
            List<DeviceStatusModel> output = new List<DeviceStatusModel>();
            output = await _db.LoadDataAsync<DeviceStatusModel, dynamic>(_sp.DeviceStatusGetAll,
                                                 new
                                                 { },
                                                 connectionStringName,
                                                 true);
            return output;
        }

        public async Task<int> AccountStatusCreate(AccountStatusModel model)
        {
            int output = 0;
            output = await _db.SaveDataAsync(_sp.AccountStatusCreate,
                                             new
                                             {
                                                 Title = model.Title
                                             },
                                             connectionStringName,
                                             true);
            return output;
        }

        public async Task AccountStatusUpdate(AccountStatusModel model)
        {
            int output = 0;
            output = await _db.SaveDataAsync(_sp.AccountStatusUpdate,
                                             new
                                             {
                                                 Id = model.Id,
                                                 Title = model.Title
                                             },
                                             connectionStringName,
                                             true);
        }

        public async Task AccountStatusDelete(int Id)
        {
            await deleteValue(_sp.AccountStatusDelete, Id);
        }

        public async Task<AccountStatusModel> AccountStatusGet(int Id)
        {
            List<AccountStatusModel> output = new List<AccountStatusModel>();
            output = await _db.LoadDataAsync<AccountStatusModel, dynamic>(_sp.AccountStatusGet,
                                                 new
                                                 {
                                                     Id = Id
                                                 },
                                                 connectionStringName,
                                                 true);
            return output.FirstOrDefault();
        }

        public async Task<List<AccountStatusModel>> AccountStatusGetAll()
        {
            List<AccountStatusModel> output = new List<AccountStatusModel>();
            output = await _db.LoadDataAsync<AccountStatusModel, dynamic>(_sp.AccountStatusGetAll,
                                                 new
                                                 { },
                                                 connectionStringName,
                                                 true);
            return output;
        }

        public async Task<int> UsersCreate(UsersModel model)
        {
            int output = 0;
            String SecurityStamp = Guid.NewGuid().ToString();
            output = await _db.SaveDataAsync(_sp.UsersCreate,
                                             new
                                             {
                                                 SecurityStamp = SecurityStamp,
                                                 FirstName = model.FirstName,
                                                 PhoneNumber = model.PhoneNumber,
                                                 Gender = model.Gender,
                                                 DOB = model.DOB,
                                                 LastName = model.LastName,
                                                 Email = model.Email,
                                                 Password = _encryption.encrypt(model.Password),
                                                 RoleId = model.RoleId,
                                                 AccountStatusId = model.AccountStatusId,
                                             },
                                             connectionStringName,
                                             true);
            return output;
        }
        //55
        //3
        //1

        public async Task UsersUpdate(UsersModel model)
        {
            await _db.SaveDataAsync(_sp.UsersUpdate,
                                              new
                                              {
                                                  Id = model.Id,
                                                  PhoneNumber = model.PhoneNumber,
                                                  Password = model.Password != null ? _encryption.encrypt(model.Password) : null,
                                                  Gender = model.Gender,
                                                  DOB = model.DOB,
                                                  FirstName = model.FirstName,
                                                  LastName = model.LastName,
                                                  Email = model.Email,
                                                  RoleId = model.RoleId,
                                                  AccountStatusId = model.AccountStatusId,
                                              },
                                              connectionStringName,
                                              true);
        }

        public async Task UsersDelete(int Id)
        {
            await deleteValue(_sp.UsersDelete, Id);
        }

        public async Task<int> UsersResetPassword(ResetPasswordModel model, string key = null)
        {
            var output = 0;
            output = await _db.SaveDataAsync(_sp.UsersResetPassword,
                                                new
                                                {
                                                    key = key,
                                                    userId = model.userId,
                                                    newPassword = _encryption.encrypt(model.newPassword),
                                                    defaultPasswoord = _encryption.encrypt(model.defaultPasswoord),
                                                },
                                                connectionStringName,
                                                true);
            return output;
        }

        public async Task<bool> ActivateAccount(string SecurityStamp)
        {

            string Query = @"Select * from Users where SecurityStamp = @SecurityStamp";
            List<UsersModel> output = new List<UsersModel>();
            output = await _db.LoadDataAsync<UsersModel, dynamic>(Query,
                                                 new
                                                 { SecurityStamp = SecurityStamp },
                                                 connectionStringName,
                                                 false);

            if (output.Count() > 0)
            {
                //Update status
                String id = Guid.NewGuid().ToString();
                string Query_Activate = @"Update Users
                Set isDefaultPassword = 1 , EmailAuthorised = 1,SecurityStamp=@netStamp
                where SecurityStamp = @SecurityStamp;";

                await _db.SaveDataAsync(Query_Activate,
                                              new
                                              {
                                                  SecurityStamp = SecurityStamp,
                                                  netStamp = Guid.NewGuid().ToString()
                                              },
                                              connectionStringName,
                                              false);
                return true;
            }
            else
                return false;
        }

        public async Task<UsersModel> UsersDeviceLogin(UsersModel model)
        {
            List<UsersModel> output = new List<UsersModel>();

            try
            {
                // Log login attempt
                //await LogActivity("Device", $"Error occurred during login: {ex.Message}", "Login", model.Email, model.Email);

                // Load data from stored procedure
                output = await _db.LoadDataAsync<UsersModel, dynamic>(_sp.UsersDeviceLogin,
                                                    new
                                                    {
                                                        Email = model.Email,
                                                        Password = _encryption.encrypt(model.Password)
                                                    },
                                                    connectionStringName,
                                                    true);

                // Check if user data is found
                if (output.Count == 0)
                {
                    // Log unsuccessful login attempt
                    await LogActivity("Device", $"Error occurred during login", "Login", model.Email, model.Email, model.Email);
                    return null; // User not found
                }

                foreach (var data in output)
                {
                    // Log successful login
                    //await LogActivity("Device", $"Error occurred during login: {ex.Message}", "Login", model.Email, model.Email);

                    var status = await AccountStatusGet(data.AccountStatusId);
                    var role = await RolesGet(data.RoleId);

                    // Log account status retrieval
                    //await LogActivity("Device", $"Error occurred during login: {ex.Message}", "Login", model.Email, model.Email);

                    // Get user permissions
                    var permissionsModel = await PermissionsGet(data.RoleId);
                    if (permissionsModel != null)
                        data.PermissionsModel = permissionsModel;

                    // Log role retrieval
                    //await LogActivity("Device", $"Error occurred during login: {ex.Message}", "Login", model.Email, model.Email);

                    if (status != null)
                        data.AccountStatus = status;

                    if (role != null)
                        data.RolesModel = role;
                }

                return output.FirstOrDefault();
            }
            catch (Exception ex)
            {
                // Log error in case of exception
                await LogActivity("Device", $"Error occurred during login: {ex.Message}", "Login", model.Email, model.Email, JsonConvert.SerializeObject(model));
                throw; // Re-throw the exception after logging it
            }
        }

        public async Task<int> LogActivity(string source, string description, string referenceNo, string action, string createdBy, string data)
        {
            // Call to the stored procedure to insert the log
            var output = await _db.SaveDataAsync(_sp.LogActivityCreate,
            new
            {
                Source = source,
                Description = description,
                Action = action,
                Reference = referenceNo,
                CreatedBy = createdBy,
                Data = data
            },
                                                connectionStringName,
                                                true);
            return output;
        }


        public async Task<UsersModel> UsersPortalLogin(UsersModel model)
        {
            List<UsersModel> output = new List<UsersModel>();

            output = await _db.LoadDataAsync<UsersModel, dynamic>(_sp.UsersPortalLogin,
                                                 new
                                                 {
                                                     Email = model.Email,
                                                     Password = _encryption.encrypt(model.Password)
                                                 },
                                                 connectionStringName,
                                                 true);

            foreach (var data in output)
            {
                var staff = await AdminsGetByAdminId(data.Id);
                var status = await AccountStatusGet(data.AccountStatusId);
                var role = await RolesGet(data.RoleId);
                var agiModel = await SelectApprovalGroupItemByUserId(data.Id);

                // Get user permissions
                var permissionsModel = await PermissionsGet(data.RoleId);


                if (agiModel != null)
                {
                    var agmModel = await SelectApprovalGroupMasterByCode(agiModel.ApprovalGroupMasterCode);
                    data.ApprovalGroup = agmModel.Id;
                    data.ApprovalGroupName = agmModel.Description;
                }
                if (permissionsModel != null)
                    data.PermissionsModel = permissionsModel;
                if (status != null)
                    data.AccountStatus = status;
                if (role != null)
                    data.RolesModel = role;
                if (staff != null)
                {
                    data.Province = staff.Province;
                    data.District = staff.District;
                }

            }

            return output.FirstOrDefault();
        }

        // New method to get the user permissions
        private async Task<List<PermissionsModel>> PermissionsGet(int roleId)
        {
            // Assuming you have a stored procedure or function to get permissions for the user
            var permissions = await _db.LoadDataAsync<PermissionsModel, dynamic>(_sp.PermissionsGet,
                                                            new { Id = roleId },
                                                            connectionStringName,
                                                            true);
            return permissions;
        }

        public async Task<UsersModel> UsersGet(int Id)
        {
            List<UsersModel> output = new List<UsersModel>();
            output = await _db.LoadDataAsync<UsersModel, dynamic>(_sp.UsersGet,
                                                 new
                                                 { Id = Id },
                                                 connectionStringName,
                                                 true);

            foreach (var data in output)
            {
                var status = await AccountStatusGet(data.AccountStatusId);
                var role = await RolesGet(data.RoleId);

                if (status != null)
                    data.AccountStatus = status;
                if (role != null)
                    data.RolesModel = role;
            }

            return output.FirstOrDefault();
        }

        public async Task<List<UsersModel>> CashiersGetByLocation(string location)
        {
            List<UsersModel> output = new List<UsersModel>();
            output = await _db.LoadDataAsync<UsersModel, dynamic>(_sp.CashiersGetByLocation,
                                                 new
                                                 { location = location },
                                                 connectionStringName,
                                                 true);


            return output;
        }

        public async Task<List<UsersModel>> UsersGetByLocation(string location, int page = 1, int rowCount = 80)
        {
            List<UsersModel> output = new List<UsersModel>();
            output = await _db.LoadDataAsync<UsersModel, dynamic>(_sp.UsersGetByLocation,
                                                 new
                                                 { Location = location },
                                                 connectionStringName,
                                                 true);

            return output;
        }

        public async Task<UsersModel> UsersGetByEmail(string email)
        {
            List<UsersModel> output = new List<UsersModel>();
            output = await _db.LoadDataAsync<UsersModel, dynamic>(_sp.UsersGetByEmail,
                                                 new
                                                 { email = email },
                                                 connectionStringName,
                                                 true);

            foreach (var data in output)
            {
                var status = await AccountStatusGet(data.AccountStatusId);
                var role = await RolesGet(data.RoleId);

                if (status != null)
                    data.AccountStatus = status;
                if (role != null)
                    data.RolesModel = role;
            }

            return output.FirstOrDefault();
        }

        public async Task<UsersModel> UserGetByBudget(int id)
        {
            List<UsersModel> output = new List<UsersModel>();
            output = await _db.LoadDataAsync<UsersModel, dynamic>(_sp.UsersGetByBudget,
                                                 new
                                                 { Id = id },
                                                 connectionStringName,
                                                 true);


            return output.FirstOrDefault();
        }

        public async Task<List<UsersModel>> UsersGetByBudget(int id)
        {
            List<UsersModel> output = new List<UsersModel>();
            output = await _db.LoadDataAsync<UsersModel, dynamic>(_sp.UsersGetByBudget,
                                                 new
                                                 { Id = id },
                                                 connectionStringName,
                                                 true);


            return output;
        }

        public async Task<List<UsersModel>> UsersGetAll()
        {
            List<UsersModel> output = new List<UsersModel>();
            output = await _db.LoadDataAsync<UsersModel, dynamic>(_sp.UsersGetAll,
                                                 new
                                                 { },
                                                 connectionStringName,
                                                 true);

            foreach (var data in output)
            {
                //try
                //{
                //    data.Password = _encryption.Decrypt(data.Password);
                //}
                //catch (Exception)
                //{ 
                //}

                var status = await AccountStatusGet(data.AccountStatusId);
                var role = await RolesGet(data.RoleId);

                if (status != null)
                    data.AccountStatus = status;
                if (role != null)
                    data.RolesModel = role;
            }
            return output;
        }

        public async Task<int> CropCategoryCreate(CropCategoryModel model)
        {
            int output = 0;
            output = await _db.SaveDataAsync(_sp.CropCategoryCreate,
                                             new
                                             {
                                                 Title = model.Title
                                             },
                                             connectionStringName,
                                             true);
            return output;
        }

        public async Task CropCategoryUpdate(CropCategoryModel model)
        {
            await _db.SaveDataAsync(_sp.CropCategoryUpdate,
                                            new
                                            {
                                                Id = model.Id,
                                                Title = model.Title
                                            },
                                            connectionStringName,
                                            true);
        }

        public async Task CropCategoryDelete(int Id)
        {
            await deleteValue(_sp.CropCategoryDelete, Id);
        }

        public async Task<CropCategoryModel> CropCategoryGet(int Id)
        {
            List<CropCategoryModel> output = new List<CropCategoryModel>();
            output = await _db.LoadDataAsync<CropCategoryModel, dynamic>(_sp.CropCategoryGet,
                                                 new
                                                 { Id = Id },
                                                 connectionStringName,
                                                 true);
            return output.FirstOrDefault();
        }

        public async Task<List<CropCategoryModel>> CropCategoryGetAll()
        {
            List<CropCategoryModel> output = new List<CropCategoryModel>();
            output = await _db.LoadDataAsync<CropCategoryModel, dynamic>(_sp.CropCategoryGetAll,
                                                 new
                                                 { },
                                                 connectionStringName,
                                                 true);

            return output;
        }

        public async Task<int> CropsCreate(CropsModel model)
        {
            int output = 0;
            output = await _db.SaveDataAsync(_sp.CropsCreate,
                                             new
                                             {
                                                 FMTITEMNO = model.ItemNo,
                                                 StockUnit = model.StockUnit,
                                                 ItemNo = model.ItemNo,
                                                 Title = model.Title,
                                                 Description = model.Description,
                                                 Price = 0,
                                                 CropTypeClassificationId = model.CropTypeClassificationId,
                                                 FixedWeightStatus = model.FixedWeightStatus,
                                                 FixedWeightValue = model.FixedWeightValue
                                             },
                                             connectionStringName,
                                             true);
            return output;
        }

        public async Task CropsUpdate(CropsModel model)
        {
            await _db.SaveDataAsync(_sp.CropsUpdate,
                                              new
                                              {
                                                  FMTITEMNO = model.ItemNo,
                                                  StockUnit = model.StockUnit,
                                                  ItemNo = model.ItemNo,
                                                  Id = model.Id,
                                                  Title = model.Title,
                                                  Description = model.Description,
                                                  Price = 0,
                                                  CropTypeClassificationId = model.CropTypeClassificationId,
                                                  FixedWeightStatus = model.FixedWeightStatus,
                                                  FixedWeightValue = model.FixedWeightValue
                                              },
                                              connectionStringName,
                                              true);
        }

        public async Task CropsDelete(int Id)
        {
            await deleteValue(_sp.CropsDelete, Id);
        }

        public async Task<CropsModel> CropsGet(int Id)
        {
            List<CropsModel> output = new List<CropsModel>();
            output = await _db.LoadDataAsync<CropsModel, dynamic>(_sp.CropsGet,
                                                 new
                                                 { Id = Id },
                                                 connectionStringName,
                                                 true);

            return output.FirstOrDefault();
        }

        public async Task<List<CropClassificationTypeModel>> CropClassificationTypeGet()
        {
            List<CropClassificationTypeModel> output = new List<CropClassificationTypeModel>();
            output = await _db.LoadDataAsync<CropClassificationTypeModel, dynamic>(_sp.CropClassificationTypeGet,
                                                 new
                                                 { },
                                                 connectionStringName,
                                                 true);

            return output;
        }

        public async Task<List<MeasurementUnitsModel>> MeasurementUnitsGet()
        {
            List<MeasurementUnitsModel> output = new List<MeasurementUnitsModel>();
            output = await _db.LoadDataAsync<MeasurementUnitsModel, dynamic>(_sp.MeasurementUnitsGet,
                                                 new
                                                 { },
                                                 connectionStringName,
                                                 true);

            return output;
        }

        public async Task<CropsModel> CropsGetByName(String Title)
        {
            List<CropsModel> output = new List<CropsModel>();
            output = await _db.LoadDataAsync<CropsModel, dynamic>(_sp.CropsGetByName,
                                                 new
                                                 { Title = Title },
                                                 connectionStringName,
                                                 true);

            return output.FirstOrDefault();
        }

        public async Task<List<CropsModel>> CropsGetAll()
        {
            List<CropsModel> output = new List<CropsModel>();
            output = await _db.LoadDataAsync<CropsModel, dynamic>(_sp.CropsGetAll,
                                                 new
                                                 { },
                                                 connectionStringName,
                                                 true);

            return output;
        }

        public async Task<List<CropsModel>> GetAllCrops()
        {
            List<CropsModel> output = new List<CropsModel>();
            output = await _db.LoadDataAsync<CropsModel, dynamic>(_sp.GetAllCrops,
                                                 new
                                                 { },
                                                 connectionStringName,
                                                 true);

            return output;
        }

        public async Task<List<CropsModel>> GetOrganicCrops()
        {
            List<CropsModel> output = new List<CropsModel>();
            output = await _db.LoadDataAsync<CropsModel, dynamic>(_sp.GetOrganicCrops,
                                                 new
                                                 { },
                                                 connectionStringName,
                                                 true);

            return output;
        }

        public async Task<List<FarmerModel>> GetAllFarmersReport()
        {
            List<FarmerModel> results = await _db.LoadDataAsync<FarmerModel, dynamic>(_sp.GetAllFarmersReport,
                              new
                              { },
                              connectionStringName, true);
            return results;
        }

        private DataTable ConvertOrganicCropsToDataTable(List<OrganicCropInput> crops)
        {
            var table = new DataTable();
            table.Columns.Add("CropId", typeof(int));
            table.Columns.Add("FixedWeight", typeof(double));

            foreach (var crop in crops)
            {
                table.Rows.Add(crop.CropId, crop.FixedWeight);
            }

            return table;
        }

        public async Task<int> FarmerCreate(FarmerModel model)
        {
            int output = 0;
            try
            {
                if (model.ValidatedBy != null)
                {
                    model.Validated = 1;
                }
                else
                {
                    model.Validated = 0;
                }
                
                string guid = Guid.NewGuid().ToString();
                string truncatedGuid = Convert.ToBase64String(Guid.NewGuid().ToByteArray())
                        .Replace("=", "")
                        .Replace("+", "")
                        .Replace("/", "")
                        .Substring(0, 8).ToUpper();

                var organicCropTable = ConvertOrganicCropsToDataTable(model.OrganicCrops);

                output = await _db.SaveDataAsync(_sp.FarmerCreate,
                                                 new
                                                 {
                                                     FirstName = model.FirstName,
                                                     LastName = model.LastName,
                                                     Names = model.FirstName + " " + model.LastName,
                                                     UniqueId = model.UniqueId == null ? truncatedGuid : model.UniqueId,
                                                     NRCNumber = model.NRCNumber,
                                                     Province = model.Province,
                                                     District = model.District,
                                                     Chiefdom = model.Chiefdom,
                                                     PhoneNumber = model.PhoneNumber,
                                                     Gender = model.Gender,
                                                     DOB = model.DOB,
                                                     CooperativeGroup = model.CooperativeGroup,
                                                     CooperativeGroupId = model.CooperativeGroupId,
                                                     ProducerGroup = model.ProducerGroup,
                                                     Village = model.Village,
                                                     MembershipStatus = model.MembershipStatus,
                                                     MembershipFrom = model.MembershipFrom,
                                                     MembershipTo = model.MembershipTo,
                                                     ModifiedBy = model.ModifiedBy,
                                                     ModifiedOn = model.ModifiedOn,
                                                     CreatedBy = model.CreatedBy,
                                                     CreatedOn = model.CreatedOn,
                                                     Validated = model.Validated,
                                                     ValidatedBy = model.ValidatedBy,
                                                     ValidatedOn = model.ValidatedOn,
                                                     OrganicStatus = "0",
                                                     Synced = 1,
                                                     FarmerType = model.FarmerType,
                                                     OrganicCrops = organicCropTable.AsTableValuedParameter("dbo.OrganicCropType")
                                                 },
                                                 connectionStringName,
                                                 true);
                return output;
            } catch (Exception e)
            {
                await LogActivity("Mobile", "Insert Farmer: " + e.Message, model.Id.ToString(), "Create Farmer Exception", model.CreatedBy, JsonConvert.SerializeObject(model));
                return output;
            }
        }

        public async Task<int> FarmerUpdate(FarmerModel model)
        {
            int output = 0;
            try
            {
                if (model.ValidatedBy != null)
                {
                    model.Validated = 1;
                }
                else
                {
                    model.Validated = 0;
                }

                output = await _db.SaveDataAsync(_sp.FarmerUpdate,
                                                  new
                                                  {
                                                      Id = model.Id,
                                                      FirstName = model.FirstName,
                                                      LastName = model.LastName,
                                                      Names = model.FirstName + " " + model.LastName,
                                                      UniqueId = model.UniqueId,
                                                      NRCNumber = model.NRCNumber,
                                                      Province = model.Province,
                                                      District = model.District,
                                                      Chiefdom = model.Chiefdom,
                                                      PhoneNumber = model.PhoneNumber,
                                                      Gender = model.Gender,
                                                      DOB = model.DOB,
                                                      CooperativeGroup = model.CooperativeGroup,
                                                      CooperativeGroupId = model.CooperativeGroupId,
                                                      ProducerGroup = model.ProducerGroup,
                                                      Village = model.Village,
                                                      MembershipStatus = model.MembershipStatus,
                                                      MembershipFrom = model.MembershipFrom,
                                                      MembershipTo = model.MembershipTo,
                                                      ModifiedBy = model.ModifiedBy,
                                                      ModifiedOn = model.ModifiedOn,
                                                      CreatedBy = model.CreatedBy,
                                                      CreatedOn = model.CreatedOn,
                                                      Validated = model.Validated,
                                                      ValidatedBy = model.ValidatedBy,
                                                      ValidatedOn = model.ValidatedOn,
                                                      OrganicStatus = "0",
                                                      Synced = model.Synced,
                                                      FarmerType = model.FarmerType
                                                  },
                                                  connectionStringName,
                                                  true);
                return output;
            }
            catch (Exception e)
            {
                await LogActivity("Mobile", "Update Farmer: " + e.Message, model.Id.ToString(), "Update Farmer Exception", model.CreatedBy, JsonConvert.SerializeObject(model));
                return output;
            }
            
        }

        public async Task FarmerDelete(int Id)
        {
            await deleteValue(_sp.FarmerDelete, Id);
        }

        public async Task<FarmerModel> FarmerGet(int Id)
        {
            List<FarmerModel> output = new List<FarmerModel>();
            output = await _db.LoadDataAsync<FarmerModel, dynamic>(_sp.FarmerGet,
                                                 new
                                                 { Id = Id },
                                                 connectionStringName,
                                                 true);
            return output.FirstOrDefault();
        }

        public async Task<List<FarmerModel>> FarmerGetByLocation(string Location, int Page = 1, int RowCount = 10000)
        {
            List<FarmerModel> output = new List<FarmerModel>();
            output = await _db.LoadDataAsync<FarmerModel, dynamic>(_sp.FarmerGetByLocation,
                                                 new
                                                 {
                                                     Location = Location,
                                                     Page = Page,
                                                     rowCount = RowCount
                                                 },
                                                 connectionStringName,
                                                 true);

            foreach (var request in output)
            {
                if (!string.IsNullOrEmpty(request.FarmerCropTypeJson))
                {
                    request.FarmerCropTypeModel = DeserializeFarmerCropTypeModelList(request.FarmerCropTypeJson);
                }
                else
                {
                    request.FarmerCropTypeModel = new List<FarmerCropType>(); // Ensure it's not null
                }
            }
            return output;
        }

        public async Task<List<FarmerModel>> FarmerGetByLocationV2(string Location, int Page = 1, int RowCount = 10000)
        {
            List<FarmerModel> output = new List<FarmerModel>();
            output = await _db.LoadDataAsync<FarmerModel, dynamic>(_sp.FarmerGetByLocationV2,
                                                 new
                                                 {
                                                     Location = Location,
                                                     Page = Page,
                                                     rowCount = RowCount
                                                 },
                                                 connectionStringName,
                                                 true);

            foreach (var request in output)
            {
                if (!string.IsNullOrEmpty(request.FarmerCropTypeJson))
                {
                    request.FarmerCropTypeModel = DeserializeFarmerCropTypeModelList(request.FarmerCropTypeJson);
                }
                else
                {
                    request.FarmerCropTypeModel = new List<FarmerCropType>(); // Ensure it's not null
                }
            }
            return output;
        }

        private List<FarmerCropType> DeserializeFarmerCropTypeModelList(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return new List<FarmerCropType>();

            try
            {
                return JsonConvert.DeserializeObject<List<FarmerCropType>>(json);
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"Error deserializing JSON: {ex.Message}");
                return new List<FarmerCropType>();
            }
        }

        public async Task<FarmerModel> FarmersGetFromNrc(string Nrc)
        {
            List<FarmerModel> output = new List<FarmerModel>();
            output = await _db.LoadDataAsync<FarmerModel, dynamic>(_sp.FarmersGetFromNrc,
                                                 new
                                                 { nrc = Nrc },
                                                 connectionStringName,
                                                 true);
            return output.FirstOrDefault();
        }

        public async Task<List<FarmerModel>> FarmerGetAll(TransactionFilter model)
        {
            List<FarmerModel> output = new List<FarmerModel>();
            output = await _db.LoadDataAsync<FarmerModel, dynamic>(_sp.FarmerGetAll,
                                                 new
                                                 {
                                                     shouldFilter = model.shouldFilter,
                                                     nrcFilter = model.nrcFilter,
                                                     locationFilter = model.locationFilter,
                                                     startIndex = model.StartIndex,
                                                     batchSize = model.BatchSize,
                                                     location = model.location,
                                                     nrc = model.nrc
                                                 },
                                                 connectionStringName,
                                                 true);
            return output;
        }

        public async Task<int> CooperativeCreate(CooperativeModel model)
        {
            int output = 0;
            output = await _db.SaveDataAsync(_sp.CooperativeCreate,
                                             new
                                             {
                                                 RefNo = model.RefNo,
                                                 Description = model.Description,
                                                 ProvinceCode = model.ProvinceCode,
                                                 ProvinceName = model.ProvinceName,
                                                 DistrictCode = model.DistrictCode,
                                                 DistrictName = model.DistrictName,
                                                 ChiefdomCode = model.ChiefdomCode,
                                                 ChiefdomName = model.ChiefdomName,
                                                 MembershipFee = model.MembershipFee,
                                                 CreatedBy = model.CreatedBy,
                                                 Status = model.Status
                                             },
                                             connectionStringName,
                                             true);
            return output;
        }

        public async Task<int> MembershipFeeCreate(MembershipModel model)
        {
            int output = 0;
            output = await _db.SaveDataAsync(_sp.MembershipFeeCreate,
                                             new
                                             {
                                                 RefNo = model.RefNo,
                                                 EntryDate = model.EntryDate,
                                                 Description = model.Description,
                                                 ProvinceCode = model.ProvinceCode,
                                                 ProvinceName = model.ProvinceName,
                                                 DistrictCode = model.DistrictCode,
                                                 DistrictName = model.DistrictName,
                                                 FscCode = model.FscCode,
                                                 FscName = model.FscName,
                                                 ChiefdomCode = model.ChiefdomCode,
                                                 ChiefdomName = model.ChiefdomName,
                                                 FarmerName = model.FarmerName,
                                                 FarmerId = model.FarmerId,
                                                 FarmerPhone = model.FarmerPhone,
                                                 CooperativeName = model.CooperativeName,
                                                 Amount = model.Amount,
                                                 Debit = model.Debit,
                                                 Credit = model.Credit,
                                                 CreatedBy = model.CreatedBy,
                                                 CreatedOn = model.CreatedOn,
                                                 Status = model.Status,
                                                 Complete = model.Complete
                                             },
                                             connectionStringName,
                                             true);
            return output;
        }

        public async Task<int> CooperativeUpdate(CooperativeModel model)
        {
            int output = 0;
            output = await _db.SaveDataAsync(_sp.CooperativeUpdate,
                                              new
                                              {
                                                  Id = model.Id,
                                                  RefNo = model.RefNo,
                                                  Description = model.Description,
                                                  ProvinceCode = model.ProvinceCode,
                                                  ProvinceName = model.ProvinceName,
                                                  DistrictCode = model.DistrictCode,
                                                  DistrictName = model.DistrictName,
                                                  ChiefdomCode = model.ChiefdomCode,
                                                  ChiefdomName = model.ChiefdomName,
                                                  MembershipFee = model.MembershipFee,
                                                  ModifyBy = model.ModifyBy,
                                                  Status = model.Status
                                              },
                                              connectionStringName,
                                              true);
            return output;
        }

        public async Task CooperativeDelete(int Id)
        {
            await deleteValue(_sp.CooperativeDelete, Id);
        }

        public async Task<CooperativeModel> CooperativeGet(int Id)
        {
            List<CooperativeModel> output = new List<CooperativeModel>();
            output = await _db.LoadDataAsync<CooperativeModel, dynamic>(_sp.CooperativeGet,
                                                 new
                                                 { Id = Id },
                                                 connectionStringName,
                                                 true);
            return output.FirstOrDefault();
        }

        public async Task<List<CooperativeModel>> CooperativeGetAll()
        {
            List<CooperativeModel> output = new List<CooperativeModel>();
            output = await _db.LoadDataAsync<CooperativeModel, dynamic>(_sp.CooperativeGetAll,
                                                 new
                                                 { },
                                                 connectionStringName,
                                                 true);
            return output;
        }

        public async Task<List<CooperativeModel>> CooperativesGetByLocation(string Location, int Page = 1)
        {
            List<CooperativeModel> output = new List<CooperativeModel>();
            output = await _db.LoadDataAsync<CooperativeModel, dynamic>(_sp.CooperativeGetByLocation,
                                                 new
                                                 {
                                                     Location = Location,
                                                     Page = Page
                                                 },
                                                 connectionStringName,
                                                 true);
            return output;
        }

        public async Task<List<MembershipModel>> MembershipFeesGetAll()
        {
            List<MembershipModel> output = new List<MembershipModel>();
            output = await _db.LoadDataAsync<MembershipModel, dynamic>(_sp.MembershipFeesGetAll,
                                                 new
                                                 { },
                                                 connectionStringName,
                                                 true);
            return output;
        }

        public async Task<List<MembershipModel>> MembershipFeesGetByLocation(string Location, int Page = 1)
        {
            List<MembershipModel> output = new List<MembershipModel>();
            output = await _db.LoadDataAsync<MembershipModel, dynamic>(_sp.MembershipFeesGetByLocation,
                                                 new
                                                 {
                                                     Location = Location,
                                                     Page = Page
                                                 },
                                                 connectionStringName,
                                                 true);
            return output;
        }

        public async Task<int> StaffCreate(StaffModel model)
        {
            int output = 0;
            output = await _db.SaveDataAsync(_sp.StaffCreate,
                                             new
                                             {
                                                 StaffId = model.StaffId,
                                                 NRCNumber = model.NRCNumber,
                                                 Location = model.Location
                                             },
                                             connectionStringName,
                                             true);
            return output;
        }

        public async Task StaffUpdate(StaffModel model)
        {
            await _db.SaveDataAsync(_sp.StaffUpdate,
                                             new
                                             {
                                                 Id = model.Id,
                                                 StaffId = model.StaffId,
                                                 NRCNumber = model.NRCNumber,
                                                 Location = model.Location
                                             },
                                             connectionStringName,
                                             true);
        }

        public async Task StaffDelete(int Id)
        {
            await deleteValue(_sp.StaffDelete, Id);
        }

        public async Task<StaffModel> StaffGet(int Id)
        {
            List<StaffModel> output = new List<StaffModel>();
            output = await _db.LoadDataAsync<StaffModel, dynamic>(_sp.StaffGet,
                                                 new
                                                 { Id = Id },
                                                 connectionStringName,
                                                 true);
            foreach (var data in output)
            {
                var userData = await UsersGet(data.StaffId);
                var locationData = await NetLocationGet(data.Location);
                if (userData != null)
                    data.StaffData = userData;
                data.StaffData.Password = _encryption.Decrypt(data.StaffData.Password);
                if (locationData != null)
                    data.LocationData = locationData;
            }
            return output.FirstOrDefault();
        }

        public async Task<List<StaffModel>> StaffGetByLocation(string Location)
        {
            List<StaffModel> output = new List<StaffModel>();
            output = await _db.LoadDataAsync<StaffModel, dynamic>(_sp.StaffGetByLocation,
                                                 new
                                                 { Location = Location },
                                                 connectionStringName,
                                                 true);
            foreach (var data in output)
            {
                var userData = await UsersGet(data.StaffId);
                var locationData = await NetLocationGet(data.Location);
                if (userData != null)
                    data.StaffData = userData;
                if (locationData != null)
                    data.LocationData = locationData;
            }
            return output;
        }

        public async Task<StaffModel> StaffGetByNrc(string nrc)
        {
            List<StaffModel> output = new List<StaffModel>();
            output = await _db.LoadDataAsync<StaffModel, dynamic>(_sp.StaffGetByNrc,
                                                 new
                                                 { nrc = nrc },
                                                 connectionStringName,
                                                 true);
            foreach (var data in output)
            {
                var userData = await UsersGet(data.StaffId);
                var locationData = await NetLocationGet(data.Location);
                if (userData != null)
                    data.StaffData = userData;
                if (locationData != null)
                    data.LocationData = locationData;
            }
            return output.FirstOrDefault();
        }

        public async Task<List<StaffModel>> StaffGetAll()
        {
            List<StaffModel> output = new List<StaffModel>();
            output = await _db.LoadDataAsync<StaffModel, dynamic>(_sp.StaffGetAll,
                                                 new
                                                 { },
                                                 connectionStringName,
                                                 true);
            foreach (var data in output)
            {
                var userData = await UsersGet(data.StaffId);
                var locationData = await NetLocationGet(data.Location);
                if (userData != null)
                    data.StaffData = userData;
                if (locationData != null)
                    data.LocationData = locationData;
            }
            return output;
        }

        public async Task<List<StaffModel>> StaffGetAllByLocation(string location)
        {
            List<StaffModel> output = new List<StaffModel>();
            output = await _db.LoadDataAsync<StaffModel, dynamic>(_sp.StaffGetByLocation,
                                                 new
                                                 { 
                                                    Location = location
                                                 },
                                                 connectionStringName,
                                                 true);
            foreach (var data in output)
            {
                var userData = await UsersGet(data.StaffId);
                var locationData = await NetLocationGet(data.Location);
                if (userData != null)
                    data.StaffData = userData;
                if (locationData != null)
                    data.LocationData = locationData;
            }
            return output;
        }

        public async Task<int> AdminsCreate(AdminsModel model)
        {
            int output = 0;
            output = await _db.SaveDataAsync(_sp.AdminsCreate,
                                             new
                                             {
                                                 AdminId = model.AdminId,
                                                 NRCNumber = model.NrcNumber,
                                                 Province = model.Province,
                                                 District = model.District
                                             },
                                             connectionStringName,
                                             true);
            return output;
        }

        public async Task AdminsUpdate(AdminsModel model)
        {
            await _db.SaveDataAsync(_sp.AdminsUpdate,
                                             new
                                             {
                                                 Id = model.Id,
                                                 NRCNumber = model.NrcNumber,
                                                 Province = model.Province,
                                                 District = model.District
                                             },
                                             connectionStringName,
                                             true);
        }

        public async Task AdminsDelete(int Id)
        {
            await deleteValue(_sp.AdminsDelete, Id);
        }

        public async Task<AdminsModel> AdminsGet(int Id)
        {
            List<AdminsModel> output = new List<AdminsModel>();
            output = await _db.LoadDataAsync<AdminsModel, dynamic>(_sp.AdminsGet,
                                                 new
                                                 { Id = Id },
                                                 connectionStringName,
                                                 true);
            foreach (var data in output)
            {
                var userData = await UsersGet(data.AdminId);
                if (userData != null)
                {
                    data.UserData = userData;
                }
                var districtData = await NetDistrictGetByName(data.Province, data.District);
                if (districtData != null)
                {
                    data.DistrictName = districtData.FirstOrDefault().NAME;
                }
                var provinceData = await NetProvinceGetByName(data.Province);
                if (provinceData != null)
                {
                    data.ProvinceName = provinceData.FirstOrDefault().NAME;
                }
            }
            return output.FirstOrDefault();
        }

        public async Task<AdminsModel> AdminsGetByAdminId(int Id)
        {
            List<AdminsModel> output = new List<AdminsModel>();
            output = await _db.LoadDataAsync<AdminsModel, dynamic>(_sp.AdminsGetByAdminId,
                                                 new
                                                 { Id = Id },
                                                 connectionStringName,
                                                 true);
            foreach (var data in output)
            {
                var userData = await UsersGet(data.AdminId);
                if (userData != null)
                {
                    data.UserData = userData;
                }
            }
            return output.FirstOrDefault();
        }

        public async Task<AdminsModel> AdminsGetByNrc(string nrc)
        {
            List<AdminsModel> output = new List<AdminsModel>();
            output = await _db.LoadDataAsync<AdminsModel, dynamic>(_sp.AdminGetByNrc,
                                                 new
                                                 { nrc = nrc },
                                                 connectionStringName,
                                                 true);
            foreach (var data in output)
            {
                var userData = await UsersGet(data.AdminId);
                if (userData != null)
                {
                    data.UserData = userData;
                }
            }
            return output.FirstOrDefault();
        }

        public async Task<List<AdminsModel>> AdminsGetAll()
        {
            List<AdminsModel> output = new List<AdminsModel>();
            output = await _db.LoadDataAsync<AdminsModel, dynamic>(_sp.AdminsGetAll,
                                                 new
                                                 { },
                                                 connectionStringName,
                                                 true);
            foreach (var data in output)
            {
                var userData = await UsersGet(data.AdminId);
                if (userData != null)
                {
                    data.UserData = userData;
                }
            }
            return output;
        }

        /// <summary>
        /// PRICING HANDLER
        /// </summary>
        public async Task<int> PricingCreate(PricingModel model)
        {
            int output = 0;
            try
            {
                output = await _db.SaveDataAsync(_sp.PricingCreate,
                                             new
                                             {
                                                 Id = model.Id,
                                                 ReferenceNo = model.ReferenceNo,
                                                 EntryDate = model.EntryDate,
                                                 Province = model.Province,
                                                 District = model.District,
                                                 Fsc = model.Fsc,
                                                 Chiefdom = model.Chiefdom,
                                                 ProvinceId = model.ProvinceId,
                                                 DistrictId = model.DistrictId,
                                                 FscId = model.FscId,
                                                 ChiefdomId = model.ChiefdomId,
                                                 ProvinceCode = model.ProvinceCode,
                                                 DistrictCode = model.DistrictCode,
                                                 FscCode = model.FscCode,
                                                 ChiefdomCode = model.ChiefdomCode,
                                                 BulkingPointCode = model.BulkingPointCode,
                                                 Coordinates = model.Coordinates,
                                                 BulkingPoint = model.BulkingPoint,
                                                 BulkingPointId = model.BulkingPointId,
                                                 ItemNo = model.ItemNo,
                                                 ItemDesc = model.ItemDesc,
                                                 ItemId = model.ItemId,
                                                 ItemCurrentPrice = model.ItemCurrentPrice,
                                                 ItemNewPrice = model.ItemNewPrice,
                                                 Synced = model.Synced,
                                                 CreatedBy = model.CreatedBy,
                                                 CreatedOn = model.CreatedOn,
                                                 ModifiedBy = model.ModifiedBy,
                                                 ModifiedOn = model.ModifiedOn,
                                                 DeletedBy = model.DeletedBy,
                                                 DeletedOn = model.DeletedOn,
                                                 Status = model.Status
                                             },
                                             connectionStringName,
                                             true);
                if(output > 0)
                {
                    await LogActivity("Mobile", "Success: " + output, model.ReferenceNo, "Create Pricing Tranmsaction", model.CreatedBy.ToString(), JsonConvert.SerializeObject(model));
                }

                if (output == -1)
                {
                    await LogActivity("Mobile", "Success: " + output, model.ReferenceNo, "Updated Pricing Tranmsaction", model.CreatedBy.ToString(), JsonConvert.SerializeObject(model));
                }
            }
            catch (Exception ex) {
                output = -2;
                await LogActivity("Mobile", "Exception: " + ex.Message, model.ReferenceNo, "Create Pricing Tranmsaction", model.CreatedBy.ToString(), JsonConvert.SerializeObject(model));
                throw new ArgumentException(ex.Message);
            }
            
            return output;
        }

        public async Task<PricingModel> PricingGet(int id)
        {
            List<PricingModel> output = new List<PricingModel>();
            try
            {
                output = await _db.LoadDataAsync<PricingModel, dynamic>(_sp.PricingGet,
                                                 new
                                                 { Id = id },
                                                 connectionStringName,
                                                 true);
                if (output.Count > 0) {
                    await LogActivity("Device", "Pricing Data Retrieved Successfully. Data Count is: " + output.Count, "Id: " + id.ToString(), "PricingGet", "Id: " + id.ToString(), "");
                } else
                {
                    await LogActivity("Device", "Pricing Data Retrieved Successfully. Data Count is 0!", "Id: " + id.ToString(), "PricingGet", "Id: " + id.ToString(), "");
                }    
            }
            catch (Exception ex) {
                await LogActivity("Device", "Exception: " + ex.Message, "Id: " + id.ToString(), "PricingGet", "Id: " + id.ToString(), "");
            }

            return output.FirstOrDefault();
        }

        public async Task<List<PricingModel>> PricingGetAll(TransactionFilter model)
        {
            List<PricingModel> output = new List<PricingModel>();
            try
            {
                output = await _db.LoadDataAsync<PricingModel, dynamic>(_sp.PricingGetAll,
                                                 new
                                                 {
                                                     shouldFilter = model.shouldFilter,
                                                     dateFilter = model.dateFilter,
                                                     locationFilter = model.locationFilter,
                                                     cropFilter = model.cropFilter,
                                                     cropId = model.cropId,
                                                     startIndex = model.StartIndex,
                                                     batchSize = model.BatchSize,
                                                     startDate = model.StartDate,
                                                     endDate = model.EndDate,
                                                     location = model.location,
                                                     status = model.Status
                                                 },
                                                 connectionStringName,
                                                 true);
                if (output.Count > 0)
                {
                    await LogActivity("Device", "Pricing Data Retrieved Successfully. Data Count is: " + output.Count, "", "PricingGetAll", "", JsonConvert.SerializeObject(model));
                }
                else
                {
                    await LogActivity("Device", "Pricing Data Retrieved Successfully. Data Count is 0!", "", "PricingGetAll", "", JsonConvert.SerializeObject(model));
                }
            }
            catch (Exception ex)
            {
                await LogActivity("Device", "Exception: " + ex.Message, "", "PricingGetAll", "", JsonConvert.SerializeObject(model));
            }

            return output;
        }

        public async Task<PricingModel> PricingGetByReferenceNo(string referenceNo)
        {
            List<PricingModel> output = new List<PricingModel>();
            try
            {
                output = await _db.LoadDataAsync<PricingModel, dynamic>(_sp.PricingGetByReferenceNo,
                                                 new
                                                 { ReferenceNo = referenceNo },
                                                 connectionStringName,
                                                 true);
                if (output.Count > 0)
                {
                    await LogActivity("Device", "Pricing Data Retrieved Successfully. Data Count is: " + output.Count, referenceNo, "PricingGetByReferenceNo", referenceNo, JsonConvert.SerializeObject(output));
                }
                else
                {
                    await LogActivity("Device", "Pricing Data Retrieved Successfully. Data Count is 0!", referenceNo, "PricingGetByReferenceNo", referenceNo, JsonConvert.SerializeObject(output));
                }
            }
            catch (Exception ex)
            {
                await LogActivity("Device", "Exception: " + ex.Message, referenceNo, "PricingGetByReferenceNo", referenceNo, "");
            }

            return output.FirstOrDefault();
        }

        public async Task<List<PricingModel>> PricingGetByLocation(string location, int page = 1, int rowCount = 100)
        {
            List<PricingModel> output = new List<PricingModel>();
            try
            {
                output = await _db.LoadDataAsync<PricingModel, dynamic>(_sp.PricingGetByLocation,
                                                 new
                                                 {
                                                     location = location,
                                                     Page = page,
                                                     rowCount = rowCount
                                                 },
                                                 connectionStringName,
                                                 true);
                if (output.Count > 0)
                {
                    await LogActivity("Device", "Pricing Data Retrieved Successfully. Data Count is: " + output.Count, "", "PricingGetByLocation", "", "location: " + location);
                }
                else
                {
                    await LogActivity("Device", "Pricing Data Retrieved Successfully. Data Count is 0!", "", "PricingGetByLocation", "", "location: " + location);
                }
            }
            catch (Exception ex)
            {
                await LogActivity("Device", "Exception: " + ex.Message, "", "PricingGetByLocation", "", "location: " + location);
            }

            return output;
        }

        /// <summary>
        /// PRCN HANDLER
        /// </summary>
        public async Task<BRNModel> BRNGet(string DocNo)
        {
            List<BRNModel> output = new List<BRNModel>();
            output = await _db.LoadDataAsync<BRNModel, dynamic>(_sp.BRNGet,
                                                 new
                                                 { DocNo = DocNo },
                                                 connectionStringName,
                                                 true);
            return output.FirstOrDefault();
        }

        public async Task<List<BRNModel>> BRNGetAll(TransactionFilter model)
        {
            List<BRNModel> output = new List<BRNModel>();
            output = await _db.LoadDataAsync<BRNModel, dynamic>(_sp.BRNGetAll,
                                                 new
                                                 {
                                                     shouldFilter = model.shouldFilter,
                                                     dateFilter = model.dateFilter,
                                                     budgetFilter = model.budgetFilter,
                                                     locationFilter = model.locationFilter,
                                                     cropFilter = model.cropFilter,
                                                     crop = model.crop,
                                                     startIndex = model.StartIndex,
                                                     batchSize = model.BatchSize,
                                                     startDate = model.StartDate,
                                                     endDate = model.EndDate,
                                                     location = model.location,
                                                     budget = model.budget,
                                                     status = model.Status
                                                 },
                                                 connectionStringName,
                                                 true);
            return output;
        }

        public async Task<List<BRNModel>> BRNGetById(string DocNo)
        {
            List<BRNModel> output = new List<BRNModel>();
            output = await _db.LoadDataAsync<BRNModel, dynamic>(_sp.BRNGetById,
                                                 new
                                                 {
                                                     DocNo = DocNo,
                                                 },
                                                 connectionStringName,
                                                 true);
            return output;
        }

        public async Task<List<BudgetRequestReconcileModel>> GRNGetByBudget(string requestCode)
        {
            List<BudgetRequestReconcileModel> output = new List<BudgetRequestReconcileModel>();
            output = await _db.LoadDataAsync<BudgetRequestReconcileModel, dynamic>(_sp.GRNGetByBudget,
                                                 new
                                                 {
                                                     RequestCode = requestCode,
                                                 },
                                                 connectionStringName,
                                                 true);
            return output;
        }

        public async Task<List<BRNModel>> BRNGetByLocation(string location, int page = 1, int rowCount = 100)
        {
            List<BRNModel> output = new List<BRNModel>();
            output = await _db.LoadDataAsync<BRNModel, dynamic>(_sp.BRNGetByLocation,
                                                 new
                                                 {
                                                     location = location,
                                                     Page = page,
                                                     rowCount = rowCount
                                                 },
                                                 connectionStringName,
                                                 true);
            return output;
        }

        public async Task<List<BRNModel>> BRNGetByLocationFiltered(TransactionFilter model)
        {
            List<BRNModel> output = new List<BRNModel>();
            output = await _db.LoadDataAsync<BRNModel, dynamic>(_sp.BRNGetByLocationFiltered,
                                                 new
                                                 {
                                                     shouldFilter = model.shouldFilter,
                                                     dateFilter = model.dateFilter,
                                                     budgetFilter = model.budgetFilter,
                                                     locationFilter = model.locationFilter,
                                                     cropFilter = model.cropFilter,
                                                     crop = model.crop,
                                                     startIndex = model.StartIndex,
                                                     batchSize = model.BatchSize,
                                                     startDate = model.StartDate,
                                                     endDate = model.EndDate,
                                                     location = model.location,
                                                     budget = model.budget,
                                                     status = model.Status
                                                 },
                                                 connectionStringName,
                                                 true);
            return output;
        }

        public async Task<List<BRNModel>> BRNGetByLocationReport(string location, string filterBy)
        {
            List<BRNModel> output = new List<BRNModel>();
            output = await _db.LoadDataAsync<BRNModel, dynamic>(_sp.BRNGetAllReport,
                                                 new
                                                 {
                                                     Location = location,
                                                     FilterBy = filterBy
                                                 },
                                                 connectionStringName,
                                                 true);
            return output;
        }

        public async Task BRNUpdate(BRNModel model)
        {
            await _db.SaveDataAsync(_sp.BRNUpdate,
                                           new
                                           {
                                               Id = model.DocNo,
                                               Status = model.Status
                                           },
                                           connectionStringName,
                                           true);
        }

        public async Task<int> BRNCreate(BRNModel model)
        {
            int output = 0;
            var farmerID = await FarmersGetFromNrc(model.FarmerId);
            var prcn = await BRNGet(model.DocNo);
            var locationData = await NetLocationGet(model.ChiefdomCode);
            var districtData = await NetLocationGet(model.DistrictCode);
            var provinceData = await NetLocationGet(model.ProvinceCode);
            if (farmerID == null)
            {
                /*await _db.SaveDataAsync(_sp.FarmerCreate,
                                             new
                                             {
                                                 NRCNumber = model.sVendorID,
                                                 Names = model.sVendorName,
                                                 Province = locationData.PROVINCE,
                                                 District = locationData.DISTRICT,
                                                 Verified = false,
                                                 CreatedBy = "CROP",
                                                 DOB = DateTime.Now,
                                                 PhoneNumber = "260977101010",
                                                 Gender = "Male",
                                                 PaymentMode = "Cash",
                                                 BankName = "",
                                                 BranchName = "",
                                                 BranchCode = "",
                                                 AccountName = "",
                                                 AccountNumber = "",
                                                 ModifyBy = "CROP",
                                                 ModifyOn = DateTime.Now
                                             },
                                             connectionStringName,
                                             true);*/
            }

            farmerID = await FarmersGetFromNrc(model.FarmerId);

            if (prcn == null)
            {
                if (farmerID != null && locationData != null)
                {
                    output = await _db.SaveDataAsync(_sp.BRNCreate,
                                                 new
                                                 {
                                                     DocNo = model.DocNo,
                                                     BudgetReq = model.BudgetReq,
                                                     EntryDate = model.EntryDate,
                                                     FarmerId = model.FarmerId,
                                                     FarmerUniqueId = model.FarmerUniqueId,
                                                     FarmerName = model.FarmerName,
                                                     FarmerPhone = model.FarmerPhone,
                                                     Province = model.Province,
                                                     District = model.District,
                                                     Chiefdom = model.Chiefdom,
                                                     ProvinceCode = model.ProvinceCode,
                                                     DistrictCode = model.DistrictCode,
                                                     ChiefdomCode = model.ChiefdomCode,
                                                     Satelite = model.Satelite,
                                                     Coordinates = model.Coordinates,
                                                     BulkingPoint = model.BulkingPoint,
                                                     ItemNo = model.ItemNo,
                                                     ItemDescription = model.ItemDescription,
                                                     ItemUnit = model.ItemUnit,
                                                     QuantityBags = model.QuantityBags,
                                                     QuantityWeight = model.QuantityWeight,
                                                     ItemUnitCost = model.ItemUnitCost,
                                                     Total = model.Total,
                                                     Validated = model.Validated,
                                                     ValidatedBy = model.ValidatedBy,
                                                     ValidatedOn = model.ValidatedOn,
                                                     CreatedBy = model.CreatedBy,
                                                     CreatedOn = model.CreatedOn,
                                                     Status = model.Status,
                                                     ModifiedBy = model.ModifiedBy,
                                                     ModifiedOn = model.ModifiedOn,
                                                     DeletedOn = model.DeletedOn,
                                                     QualityStatus = model.QualityStatus,
                                                     QualityChecker = model.QualityChecker,
                                                     QualityCheckerId = model.QualityCheckerId,
                                                     QualityCommissionRate = model.QualityCommissionRate,
                                                     QualityCommissionAmount = model.QualityCommissionAmount,
                                                     OrganicStatus = model.OrganicStatus,
                                                     CommodityType = model.CommodityType
                                                 },
                                                 connectionStringName,
                                                 true);
                    return output;
                }
                else
                {
                    string error = "ERROR: ";
                    if (farmerID == null)
                    {
                        error += "Farmer NRC does not exist\n";
                    }
                    else if (locationData == null)
                    {
                        error += "Location does not exist\n";
                    }
                    throw new ArgumentException(error);
                }
            }
            else
            {
                //return 0;
                throw new ArgumentException($"BRN '{model.DocNo}' already exists");
            }
        }

        /// <summary>
        /// TRANSACTION hANDLER
        /// </summary>
        public async Task<int> TransactionsCreate(TransactionsModel model)
        {
            int output = 0;
            var farmerID = await FarmersGetFromNrc(model.FarmerNrc);
            var deviceId = await DevicesGetBySerialNumber(model.DeviceSerialNumber);
            var prcn = await TransactionsGetByPRCN(model.PRCN);
            if (prcn == null)
            {
                if (farmerID != null && deviceId != null)
                {
                    model.FarmerId = farmerID.Id;
                    model.DeviceId = deviceId.Id;
                    output = await _db.SaveDataAsync(_sp.TransactionsCreate,
                                                 new
                                                 {
                                                     PRCN = model.PRCN,
                                                     CropId = model.CropId,
                                                     FarmerId = model.FarmerId,
                                                     Quantity = model.Quantity,
                                                     Total = model.Total,
                                                     Location = model.Location,
                                                     DeviceId = model.DeviceId,
                                                     Status = model.Status
                                                 },
                                                 connectionStringName,
                                                 true);
                    return output;
                }
                else
                {
                    string error = "ERROR";
                    if (farmerID == null)
                    {
                        error = "Farmer NRC does not exist";
                    }
                    else if (deviceId == null)
                    {
                        error = "Device ID does not exist";
                    }
                    throw new ArgumentException(error);
                }
            }
            else
            {
                throw new ArgumentException($"PRCN '{model.PRCN}' already exists");
            }
        }

        public async Task TransactionsUpdate(TransactionsModel model)
        {
            var farmerID = await FarmersGetFromNrc(model.FarmerNrc);
            if (farmerID != null)
            {
                model.FarmerId = farmerID.Id;
            }

            await _db.SaveDataAsync(_sp.TransactionsUpdate,
                                           new
                                           {
                                               Id = model.Id,
                                               Status = model.Status
                                           },
                                           connectionStringName,
                                           true);
        }

        public async Task TransactionsDelete(int Id)
        {
            await deleteValue(_sp.TransactionsDelete, Id);
        }

        public async Task<TransactionsModel> TransactionsGetByPRCN(string PRCN)
        {
            List<TransactionsModel> output = new List<TransactionsModel>();
            output = await _db.LoadDataAsync<TransactionsModel, dynamic>(_sp.TransactionsGetByPRCN,
                                                 new
                                                 { PRCN = PRCN },
                                                 connectionStringName,
                                                 true);
            foreach (var data in output)
            {
                var farmerdata = await FarmerGet(data.FarmerId);
                var cropData = await CropsGet(data.CropId);
                var deviceData = await DevicesGet(data.DeviceId);
                if (farmerdata != null)
                    data.FarmerData = farmerdata;
                if (cropData != null)
                    data.CropData = cropData;
                if (deviceData != null)
                    data.DeviceData = deviceData;
            }
            return output.FirstOrDefault();
        }

        public async Task<TransactionsModel> TransactionsGet(int Id)
        {
            List<TransactionsModel> output = new List<TransactionsModel>();
            output = await _db.LoadDataAsync<TransactionsModel, dynamic>(_sp.TransactionsGet,
                                                 new
                                                 { Id = Id },
                                                 connectionStringName,
                                                 true);
            foreach (var data in output)
            {
                var farmerdata = await FarmerGet(data.FarmerId);
                var cropData = await CropsGet(data.CropId);
                var deviceData = await DevicesGet(data.DeviceId);
                if (farmerdata != null)
                    data.FarmerData = farmerdata;
                if (cropData != null)
                    data.CropData = cropData;
                if (deviceData != null)
                    data.DeviceData = deviceData;
            }
            return output.FirstOrDefault();
        }

        public async Task<List<TransactionsModel>> TransactionsGetAll(TransactionFilter model)
        {
            List<TransactionsModel> output = new List<TransactionsModel>();
            output = await _db.LoadDataAsync<TransactionsModel, dynamic>(_sp.TransactionsGetAll,
                                                 new
                                                 {
                                                     shouldFilter = model.shouldFilter,
                                                     dateFilter = model.dateFilter,
                                                     locationFilter = model.locationFilter,
                                                     StartDate = model.StartDate,
                                                     EndDate = model.EndDate,
                                                     location = model.location
                                                 },
                                                 connectionStringName,
                                                 true);
            foreach (var data in output)
            {
                var farmerdata = await FarmerGet(data.FarmerId);
                var cropData = await CropsGet(data.CropId);
                var deviceData = await DevicesGet(data.DeviceId);
                if (farmerdata != null)
                    data.FarmerData = farmerdata;
                if (cropData != null)
                    data.CropData = cropData;
                if (deviceData != null)
                    data.DeviceData = deviceData;
            }
            return output;
        }

        public async Task<int> SateliteCreate(SateliteModel model)
        {
            int output = 0;
            output = await _db.SaveDataAsync(_sp.SateliteCreate,
                                             new
                                             {
                                                 Title = model.Title,
                                                 Prefix = model.Prefix,
                                                 DistrictId = model.DistrictId
                                             },
                                             connectionStringName,
                                             true);
            return output;
        }

        public async Task SateliteUpdate(SateliteModel model)
        {
            await _db.SaveDataAsync(_sp.SateliteUpdate,
                                             new
                                             {
                                                 Id = model.Id,
                                                 Title = model.Title,
                                                 Prefix = model.Prefix,
                                                 DistrictId = model.DistrictId
                                             },
                                             connectionStringName,
                                             true);
        }

        public async Task SateliteDelete(int Id)
        {
            await deleteValue(_sp.SateliteDelete, Id);
        }

        public async Task<SateliteModel> SateliteGet(int Id)
        {
            List<SateliteModel> output = new List<SateliteModel>();
            output = await _db.LoadDataAsync<SateliteModel, dynamic>(_sp.SateliteGet,
                                                 new
                                                 { Id = Id },
                                                 connectionStringName,
                                                 true);
            foreach (var data in output)
            {
                var DistrictModel = await DistrictGet(data.DistrictId);
                if (DistrictModel != null)
                {
                    data.DistrictData = DistrictModel;
                }
            }
            return output.FirstOrDefault();
        }

        public async Task<List<SateliteModel>> SateliteGetFromDistrict(int Id)
        {
            List<SateliteModel> output = new List<SateliteModel>();
            output = await _db.LoadDataAsync<SateliteModel, dynamic>(_sp.SateliteGetFromDistrict,
                                                 new
                                                 { Id = Id },
                                                 connectionStringName,
                                                 true);
            foreach (var data in output)
            {
                var DistrictModel = await DistrictGet(data.DistrictId);
                if (DistrictModel != null)
                {
                    data.DistrictData = DistrictModel;
                }
            }
            return output;
        }

        public async Task<List<SateliteModel>> SateliteGetAll()
        {
            List<SateliteModel> output = new List<SateliteModel>();
            output = await _db.LoadDataAsync<SateliteModel, dynamic>(_sp.SateliteGetAll,
                                                 new
                                                 { },
                                                 connectionStringName,
                                                 true);
            foreach (var data in output)
            {
                var DistrictModel = await DistrictGet(data.DistrictId);
                if (DistrictModel != null)
                {
                    data.DistrictData = DistrictModel;
                }
            }
            return output;
        }



        public async Task<int> DistrictCreate(DistrictModel model)
        {
            int output = 0;
            output = await _db.SaveDataAsync(_sp.DistrictCreate,
                                             new
                                             {
                                                 Title = model.Title,
                                                 Prefix = model.Prefix,
                                                 ProvinceId = model.ProvinceId
                                             },
                                             connectionStringName,
                                             true);
            return output;
        }

        public async Task DistrictUpdate(DistrictModel model)
        {
            await _db.SaveDataAsync(_sp.DistrictUpdate,
                                              new
                                              {
                                                  Id = model.Id,
                                                  Title = model.Title,
                                                  Prefix = model.Prefix,
                                                  ProvinceId = model.ProvinceId
                                              },
                                              connectionStringName,
                                              true);
        }

        public async Task DistrictDelete(int Id)
        {
            await deleteValue(_sp.DistrictDelete, Id);
        }

        public async Task<DistrictModel> DistrictGet(int Id)
        {
            List<DistrictModel> output = new List<DistrictModel>();
            output = await _db.LoadDataAsync<DistrictModel, dynamic>(_sp.DistrictGet,
                                                 new
                                                 { Id = Id },
                                                 connectionStringName,
                                                 true);
            foreach (var data in output)
            {
                var ProvinceModel = await ProvinceGet(data.ProvinceId);
                if (ProvinceModel != null)
                {
                    data.ProvinceData = ProvinceModel;
                }
            }
            return output.FirstOrDefault();
        }

        public async Task<List<DistrictModel>> DistrictGetFromProvince(int Id)
        {
            List<DistrictModel> output = new List<DistrictModel>();
            output = await _db.LoadDataAsync<DistrictModel, dynamic>(_sp.DistrictGetFromProvince,
                                                 new
                                                 { Id = Id },
                                                 connectionStringName,
                                                 true);
            foreach (var data in output)
            {
                var ProvinceModel = await ProvinceGet(data.ProvinceId);
                if (ProvinceModel != null)
                {
                    data.ProvinceData = ProvinceModel;
                }
            }
            return output;
        }

        public async Task<List<DistrictModel>> DistrictGetAll()
        {
            List<DistrictModel> output = new List<DistrictModel>();
            output = await _db.LoadDataAsync<DistrictModel, dynamic>(_sp.DistrictGetAll,
                                                 new
                                                 { },
                                                 connectionStringName,
                                                 true);
            foreach (var data in output)
            {
                var ProvinceModel = await ProvinceGet(data.ProvinceId);
                if (ProvinceModel != null)
                {
                    data.ProvinceData = ProvinceModel;
                }
            }
            return output;
        }

        public async Task<int> ProvinceCreate(ProvinceModel model)
        {
            int output = 0;
            output = await _db.SaveDataAsync(_sp.ProvinceCreate,
                                             new
                                             {
                                                 Title = model.Title,
                                                 Prefix = model.Prefix
                                             },
                                             connectionStringName,
                                             true);
            return output;
        }

        public async Task ProvinceUpdate(ProvinceModel model)
        {
            await _db.SaveDataAsync(_sp.ProvinceUpdate,
                                             new
                                             {
                                                 Id = model.Id,
                                                 Title = model.Title,
                                                 Prefix = model.Prefix
                                             },
                                             connectionStringName,
                                             true);
        }

        public async Task ProvinceDelete(int Id)
        {
            await deleteValue(_sp.ProvinceDelete, Id);
        }

        public async Task<ProvinceModel> ProvinceGet(int Id)
        {
            List<ProvinceModel> output = new List<ProvinceModel>();
            output = await _db.LoadDataAsync<ProvinceModel, dynamic>(_sp.ProvinceGet,
                                                 new
                                                 { Id = Id },
                                                 connectionStringName,
                                                 true);
            return output.FirstOrDefault();
        }

        public async Task<List<ProvinceModel>> ProvinceGetAll()
        {
            List<ProvinceModel> output = new List<ProvinceModel>();
            output = await _db.LoadDataAsync<ProvinceModel, dynamic>(_sp.ProvinceGetAll,
                                                 new
                                                 { },
                                                 connectionStringName,
                                                 true);
            return output;
        }

        public async Task<DashboardStatsModel> DashboardStats(StatsFilterModel model)
        {
            List<DashboardStatsModel> output = new List<DashboardStatsModel>();
            output = await _db.LoadDataAsync<DashboardStatsModel, dynamic>(_sp.DashboardStats,
                                                 new
                                                 {
                                                     provinceId = model.provinceId,
                                                     shouldFilter = model.shouldFilter,
                                                     cropId = model.cropId,
                                                     startDateFilter = model.startDateFilter,
                                                     endDateFilter = model.endDateFilter,
                                                     districtId = model.districtId,
                                                     satelliteId = model.satelliteId,
                                                 },
                                                 connectionStringName,
                                                 true);
            return output.FirstOrDefault();

        }

        public async Task<DashboardDataDto> DashboardStatsVersion2()
        {
            return await _db.LoadMultipleAsync(
                _sp.DashboardStatsVersion2,
                _connectionString,
                async multi =>
                {
                    // Read BulkingReceiptData once
                    var bulkingData = (await multi.ReadAsync<BulkingData>()).ToList();
                    var bulkingReceipts = (await multi.ReadAsync<BulkingReceiptData>()).ToList();
                    var cropReceivedRows = (await multi.ReadAsync()).ToList(); // dynamic rows from Dapper

                    var monthlyReceivedTonnage = cropReceivedRows.Select(row =>
                    {
                        var dict = (IDictionary<string, object>)row;

                        return new MonthlyTonnage
                        {
                            Month = dict["month"].ToString(),
                            CropTonnage = dict
                                .Where(kv => kv.Key != "month")
                                .ToDictionary(
                                    kv => kv.Key,
                                    kv => kv.Value != null ? Convert.ToSingle(kv.Value) : 0f
                                )
                        };
                    }).ToList();

                    var cropPurchasedRows = (await multi.ReadAsync()).ToList(); // dynamic rows from Dapper

                    var monthlyPurchasedTonnage = cropPurchasedRows.Select(row =>
                    {
                        var dict = (IDictionary<string, object>)row;

                        return new MonthlyTonnage
                        {
                            Month = dict["month"].ToString(),
                            CropTonnage = dict
                                .Where(kv => kv.Key != "month")
                                .ToDictionary(
                                    kv => kv.Key,
                                    kv => kv.Value != null ? Convert.ToSingle(kv.Value) : 0f
                                )
                        };
                    }).ToList();

                    //// Project to DistrictSummary from bulkingReceipts
                    var districtSummaries = bulkingReceipts
                        .GroupBy(x => x.District)
                        .Select(g => new DistrictSummary
                        {
                            District = g.Key,
                            TotalBags = g.Sum(x => x.Bags),
                            TotalWeight = g.Sum(x => x.Weight),
                            TotalValue = g.Sum(x => x.Total)
                        })
                        .ToList();

                    var varianceAnalysis = bulkingData
                        .GroupBy(x => x.ItemDescription)
                        .Select(g => new VarianceAnalysis
                        {
                            Category = g.Key,
                            BudgetWeight = g.Sum(x => x.TotalQtyBudget),
                            BulkingWeight = g.Sum(x => x.TotalBulkingWeight),
                            LoadedWeight = g.Sum(x => x.TotalQtyLoaded),
                            ReceivedWeight = g.Sum(x => x.TotalQtyReceived),
                            LoadingVariance = g.Sum(x => x.WeightVariance),
                            ReceivingVariance = g.Sum(x => x.WeightReceivedVariance)
                        })
                        .ToList();

                    // Construct the final dashboard DTO
                    var dashboard = new DashboardDataDto
                    {
                        BulkingData = bulkingData,
                        BulkingReceiptData = bulkingReceipts,
                        MonthlyReceived = monthlyReceivedTonnage,
                        MonthlyPurchased = monthlyPurchasedTonnage,
                        VarianceAnalysis = varianceAnalysis,
                        DistrictSummary = districtSummaries,
                        Summary = (await multi.ReadAsync<KpiSummary>()).FirstOrDefault(),
                        MonthlyBudgetVsActual = (await multi.ReadAsync<MonthlyBudgetVsActual>()).ToList(),
                        CropDistribution = (await multi.ReadAsync<CropDistribution>()).ToList(),
                        DistrictBreakdown = (await multi.ReadAsync<LocationBreakdown>()).ToList(),
                        ProvinceBreakdown = (await multi.ReadAsync<LocationBreakdown>()).ToList(),
                        ChiefdomBreakdown = (await multi.ReadAsync<LocationBreakdown>()).ToList(),
                        QualityTrends = (await multi.ReadAsync<QualityTrend>()).ToList(),
                        AveragePricingTrends = (await multi.ReadAsync<AveragePricingTrend>()).ToList(),
                        RegionalCostData = (await multi.ReadAsync<RegionalCostData>()).ToList(),
                        RegionalSavingData = (await multi.ReadAsync<RegionalSavingData>()).ToList(),
                        
                        // Cooperative Performance Data
                        CooperativeCropPurchaseSummary = (await multi.ReadAsync<CooperativeCropPurchaseSummary>()).ToList(),
                        CashiersPerCooperative = (await multi.ReadAsync<CashiersPerCooperative>()).ToList(),
                        TotalCooperativesParticipating = (await multi.ReadAsync<TotalCooperativesParticipating>()).FirstOrDefault(),
                        CooperativePerformanceRanking = (await multi.ReadAsync<CooperativePerformanceRanking>()).ToList(),
                        CooperativeQualityAssessment = (await multi.ReadAsync<CooperativeQualityAssessment>()).ToList(),
                        CooperativeDashboard = (await multi.ReadAsync<CooperativeDashboard>()).ToList(),
                        
                        // Corrected Budget Summary
                        BudgetSummaryCorrected = (await multi.ReadAsync<BudgetSummaryCorrected>()).FirstOrDefault()
                    };

                    return dashboard;
                },
                true
            );
        }

        public async Task<List<DashboardWeeklyStatsModel>> DashboardStatsWeeklyOverview()
        {
            List<DashboardWeeklyStatsModel> output = new List<DashboardWeeklyStatsModel>();
            output = await _db.LoadDataAsync<DashboardWeeklyStatsModel, dynamic>(_sp.DashboardWeeklyStats,
                                                 new
                                                 { },
                                                 connectionStringName,
                                                 true);
            return output;

        }

        public async Task<List<DashboardStatsTonnageModel>> DashboardStatsTonnage()
        {
            List<DashboardStatsTonnageModel> output = new List<DashboardStatsTonnageModel>();
            output = await _db.LoadDataAsync<DashboardStatsTonnageModel, dynamic>(_sp.DashboardStatsTonnage,
                                                 new
                                                 { },
                                                 connectionStringName,
                                                 true);
            return output;

        }

        public async Task<List<DashboardStatsVarianceModel>> DashboardStatsVarianceItem()
        {
            List<DashboardStatsVarianceModel> output = new List<DashboardStatsVarianceModel>();
            output = await _db.LoadDataAsync<DashboardStatsVarianceModel, dynamic>(_sp.BudgetVarianceByItem,
                                                 new
                                                 { },
                                                 connectionStringName,
                                                 true);
            return output;

        }

        public async Task<List<DashboardFarmerSalesCropModel>> DashboardFarmerSalesCrop()
        {
            List<DashboardFarmerSalesCropModel> output = new List<DashboardFarmerSalesCropModel>();
            output = await _db.LoadDataAsync<DashboardFarmerSalesCropModel, dynamic>(_sp.DashboardFarmerSalesCrop,
                                                 new
                                                 { },
                                                 connectionStringName,
                                                 true);
            return output;

        }

        public async Task<List<DashboardWeeklyStatsModel>> DashboardStatsTonnagePurchased()
        {
            List<DashboardWeeklyStatsModel> output = new List<DashboardWeeklyStatsModel>();
            output = await _db.LoadDataAsync<DashboardWeeklyStatsModel, dynamic>(_sp.DashboardStatsTonnagePurchased,
                                                 new
                                                 { },
                                                 connectionStringName,
                                                 true);
            return output;

        }

        public async Task<List<FarmerDistribution>> GenderDistribution()
        {
            List<FarmerDistribution> output = new List<FarmerDistribution>();
            output = await _db.LoadDataAsync<FarmerDistribution, dynamic>(_sp.GenderDistribution,
                                                 new
                                                 { },
                                                 connectionStringName,
                                                 true);
            return output;

        }

        public async Task<List<FarmerDistribution>> GroupDistribution()
        {
            List<FarmerDistribution> output = new List<FarmerDistribution>();
            output = await _db.LoadDataAsync<FarmerDistribution, dynamic>(_sp.GroupDistribution,
                                                 new
                                                 { },
                                                 connectionStringName,
                                                 true);
            return output;

        }

        public async Task<List<FarmerDistribution>> AgeDistribution()
        {
            List<FarmerDistribution> output = new List<FarmerDistribution>();
            output = await _db.LoadDataAsync<FarmerDistribution, dynamic>(_sp.AgeDistribution,
                                                 new
                                                 { },
                                                 connectionStringName,
                                                 true);
            return output;

        }

        public async Task<List<FarmerDistribution>> RegionDistribution()
        {
            List<FarmerDistribution> output = new List<FarmerDistribution>();
            output = await _db.LoadDataAsync<FarmerDistribution, dynamic>(_sp.RegionDistribution,
                                                 new
                                                 { },
                                                 connectionStringName,
                                                 true);
            return output;

        }

        public async Task<List<FarmerDistribution>> GenderDistributionByTransaction()
        {
            List<FarmerDistribution> output = new List<FarmerDistribution>();
            output = await _db.LoadDataAsync<FarmerDistribution, dynamic>(_sp.GenderDistributionByTransaction,
                                                 new
                                                 { },
                                                 connectionStringName,
                                                 true);
            return output;

        }

        public async Task<List<FarmerDistribution>> AgeDistributionByTransaction()
        {
            List<FarmerDistribution> output = new List<FarmerDistribution>();
            output = await _db.LoadDataAsync<FarmerDistribution, dynamic>(_sp.AgeDistributionByTransaction,
                                                 new
                                                 { },
                                                 connectionStringName,
                                                 true);
            return output;

        }

        public async Task<List<FarmerDistribution>> RegionDistributionByTransaction()
        {
            List<FarmerDistribution> output = new List<FarmerDistribution>();
            output = await _db.LoadDataAsync<FarmerDistribution, dynamic>(_sp.RegionDistributionByTransaction,
                                                 new
                                                 { },
                                                 connectionStringName,
                                                 true);
            return output;

        }

        public async Task<DeviceStatsModel> DeviceStats()
        {
            List<DeviceStatsModel> output = new List<DeviceStatsModel>();
            output = await _db.LoadDataAsync<DeviceStatsModel, dynamic>(_sp.DeviceStats,
                                                 new
                                                 {

                                                 },
                                                 connectionStringName,
                                                 true);

            return output.FirstOrDefault();
        }

        public async Task<TransactionStatsModel> TransactionStats()
        {
            List<TransactionStatsModel> output = new List<TransactionStatsModel>();
            output = await _db.LoadDataAsync<TransactionStatsModel, dynamic>(_sp.TransactionStats,
                                                 new
                                                 { },
                                                 connectionStringName,
                                                 true);
            return output.FirstOrDefault();
        }

        public async Task<TransactionStatsModel> FarmerStats()
        {
            List<TransactionStatsModel> output = new List<TransactionStatsModel>();
            output = await _db.LoadDataAsync<TransactionStatsModel, dynamic>(_sp.FarmerStats,
                                                 new
                                                 { },
                                                 connectionStringName,
                                                 true);
            return output.FirstOrDefault();
        }

        public async Task<TransactionStatsModel> SalesStats()
        {
            List<TransactionStatsModel> output = new List<TransactionStatsModel>();
            output = await _db.LoadDataAsync<TransactionStatsModel, dynamic>(_sp.SalesStats,
                                                 new
                                                 { },
                                                 connectionStringName,
                                                 true);
            return output.FirstOrDefault();
        }

        public async Task<TransactionStatsModel> TransactionStatsByDistrict(string DistrictCode)
        {
            List<TransactionStatsModel> output = new List<TransactionStatsModel>();
            output = await _db.LoadDataAsync<TransactionStatsModel, dynamic>(_sp.TransactionStatsByDistrict,
                                                 new
                                                 { DistrictCode = DistrictCode },
                                                 connectionStringName,
                                                 true);
            return output.FirstOrDefault();
        }

        public async Task<TransactionStatsModel> TransactionStatsByChiefdom(string ChiefdomCode)
        {
            List<TransactionStatsModel> output = new List<TransactionStatsModel>();
            output = await _db.LoadDataAsync<TransactionStatsModel, dynamic>(_sp.TransactionStatsByChiefdom,
                                                 new
                                                 { ChiefdomCode = ChiefdomCode },
                                                 connectionStringName,
                                                 true);
            return output.FirstOrDefault();
        }

        public async Task<TransactionStatsModel> LoadingStatsByChiefdom(string ChiefdomCode)
        {
            List<TransactionStatsModel> output = new List<TransactionStatsModel>();
            output = await _db.LoadDataAsync<TransactionStatsModel, dynamic>(_sp.LoadingStatsByChiefdom,
                                                 new
                                                 { ChiefdomCode = ChiefdomCode },
                                                 connectionStringName,
                                                 true);
            return output.FirstOrDefault();
        }

        public async Task<TransactionStatsModel> GoodsReceivedStatsByChiefdom(string ChiefdomCode)
        {
            List<TransactionStatsModel> output = new List<TransactionStatsModel>();
            output = await _db.LoadDataAsync<TransactionStatsModel, dynamic>(_sp.GoodsReceivedStatsByChiefdom,
                                                 new
                                                 { ChiefdomCode = ChiefdomCode },
                                                 connectionStringName,
                                                 true);
            return output.FirstOrDefault();
        }

        public async Task<TransactionStatsModel> GoodsReceivedStatsGetFiltered(TransactionFilter model)
        {
            List<TransactionStatsModel> output = new List<TransactionStatsModel>();
            output = await _db.LoadDataAsync<TransactionStatsModel, dynamic>(_sp.GoodsReceivedStatsGetFiltered,
                                                new
                                                {
                                                    shouldFilter = model.shouldFilter,
                                                    dateFilter = model.dateFilter,
                                                    budgetFilter = model.budgetFilter,
                                                    locationFilter = model.locationFilter,
                                                    cropFilter = model.cropFilter,
                                                    crop = model.crop,
                                                    startIndex = model.StartIndex,
                                                    batchSize = model.BatchSize,
                                                    startDate = model.StartDate,
                                                    endDate = model.EndDate,
                                                    location = model.location,
                                                    budget = model.budget,
                                                    status = model.Status
                                                },
                                                connectionStringName,
                                                true);

            return output.FirstOrDefault();
        }

        public async Task<TransactionStatsModel> SalesStatsByDistrict(string DistrictCode)
        {
            List<TransactionStatsModel> output = new List<TransactionStatsModel>();
            output = await _db.LoadDataAsync<TransactionStatsModel, dynamic>(_sp.SalesStatsByDistrict,
                                                 new
                                                 { DistrictCode = DistrictCode },
                                                 connectionStringName,
                                                 true);
            return output.FirstOrDefault();
        }

        public async Task<List<StatsByYear>> TransactionStatsByYear(StatsFilterModel model)
        {
            List<StatsByYear> output = new List<StatsByYear>();
            output = await _db.LoadDataAsync<StatsByYear, dynamic>(_sp.TransactionStatsByYear,
                                                 new
                                                 {
                                                     provinceId = model.provinceId,
                                                     shouldFilter = model.shouldFilter,
                                                     cropId = model.cropId,
                                                     startDateFilter = model.startDateFilter,
                                                     endDateFilter = model.endDateFilter,
                                                     districtId = model.districtId,
                                                     satelliteId = model.satelliteId,
                                                 },
                                                 connectionStringName,
                                                 true);
            return output;
        }

        public async Task<List<StatsByWeek>> TransactionStatsByWeek(StatsFilterModel model)
        {
            List<StatsByWeek> output = new List<StatsByWeek>();
            output = await _db.LoadDataAsync<StatsByWeek, dynamic>(_sp.TransactionStatsByWeek,
                                                 new
                                                 {
                                                     provinceId = model.provinceId,
                                                     shouldFilter = model.shouldFilter,
                                                     cropId = model.cropId,
                                                     startDateFilter = model.startDateFilter,
                                                     endDateFilter = model.endDateFilter,
                                                     districtId = model.districtId,
                                                     satelliteId = model.satelliteId,
                                                 },
                                                 connectionStringName,
                                                 true);
            return output;
        }

        public async Task<List<StatsBySatelietSales>> TransactionStatsBySatelietSales(StatsFilterModel model)
        {
            List<StatsBySatelietSales> output = new List<StatsBySatelietSales>();
            output = await _db.LoadDataAsync<StatsBySatelietSales, dynamic>(_sp.TransactionStatsBySatelietSales,
                                                 new
                                                 {
                                                     provinceId = model.provinceId,
                                                     shouldFilter = model.shouldFilter,
                                                     cropId = model.cropId,
                                                     startDateFilter = model.startDateFilter,
                                                     endDateFilter = model.endDateFilter,
                                                     districtId = model.districtId,
                                                     satelliteId = model.satelliteId,
                                                 },
                                                 connectionStringName,
                                                 true);
            return output;
        }

        public async Task<List<StatsByByCropsSold>> TransactionStatsByCropsSold(StatsFilterModel model)
        {
            List<StatsByByCropsSold> output = new List<StatsByByCropsSold>();
            output = await _db.LoadDataAsync<StatsByByCropsSold, dynamic>(_sp.TransactionStatsByCropsSold,
                                                 new
                                                 {
                                                     provinceId = model.provinceId,
                                                     shouldFilter = model.shouldFilter,
                                                     cropId = model.cropId,
                                                     startDateFilter = model.startDateFilter,
                                                     endDateFilter = model.endDateFilter,
                                                     districtId = model.districtId,
                                                     satelliteId = model.satelliteId,
                                                 },
                                                 connectionStringName,
                                                 true);
            return output;
        }

        public async Task<List<netPurLocationModel>> NetProvinceGet()
        {
            List<netPurLocationModel> output = new List<netPurLocationModel>();
            output = await _db.LoadDataAsync<netPurLocationModel, dynamic>(_sp.NetProvinceGet,
                                                 new
                                                 { },
                                                 connectionStringName,
                                                 true);

            return output;
        }

        public async Task<List<RegionModel>> NetRegionGet()
        {
            List<RegionModel> output = new List<RegionModel>();
            output = await _db.LoadDataAsync<RegionModel, dynamic>(_sp.NetRegionGet,
                                                 new
                                                 { },
                                                 connectionStringName,
                                                 true);

            return output;
        }

        public async Task<List<netPurLocationModel>> NetProvinceGetByCode(string ProvinceCode)
        {
            List<netPurLocationModel> output = new List<netPurLocationModel>();
            output = await _db.LoadDataAsync<netPurLocationModel, dynamic>(_sp.NetProvinceGetByCode,
                                                 new
                                                 { ProvinceCode = ProvinceCode },
                                                 connectionStringName,
                                                 true);

            return output;
        }

        public async Task<List<netPurLocationModel>> NetProvinceGetByName(string ProvinceCode)
        {
            List<netPurLocationModel> output = new List<netPurLocationModel>();
            output = await _db.LoadDataAsync<netPurLocationModel, dynamic>(_sp.NetProvinceGetByName,
                                                 new
                                                 { ProvinceCode = ProvinceCode },
                                                 connectionStringName,
                                                 true);

            return output;
        }

        public async Task<List<netPurLocationModel>> NetDistrictGetByCode(string DistrictCode)
        {
            List<netPurLocationModel> output = new List<netPurLocationModel>();
            output = await _db.LoadDataAsync<netPurLocationModel, dynamic>(_sp.NetDistrictGetByCode,
                                                 new
                                                 { DistrictCode = DistrictCode },
                                                 connectionStringName,
                                                 true);

            return output;
        }

        public async Task<List<netPurLocationModel>> NetChiefdomGetByCode(string ChiefdomCode)
        {
            List<netPurLocationModel> output = new List<netPurLocationModel>();
            output = await _db.LoadDataAsync<netPurLocationModel, dynamic>(_sp.NetChiefdomGetByCode,
                                                 new
                                                 { ChiefdomCode = ChiefdomCode },
                                                 connectionStringName,
                                                 true);

            return output;
        }

        public async Task<List<netPurLocationModel>> NetBulkingGetByCode(string BulkingCode)
        {
            List<netPurLocationModel> output = new List<netPurLocationModel>();
            output = await _db.LoadDataAsync<netPurLocationModel, dynamic>(_sp.NetBulkingGetByCode,
                                                 new
                                                 { BulkingCode = BulkingCode },
                                                 connectionStringName,
                                                 true);

            return output;
        }

        public async Task<List<netPurLocationModel>> NetSateliteGet(string DistrictCode)
        {
            List<netPurLocationModel> output = new List<netPurLocationModel>();
            output = await _db.LoadDataAsync<netPurLocationModel, dynamic>(_sp.NetSateliteGet,
                                                 new
                                                 { DistrictCode = DistrictCode },
                                                 connectionStringName,
                                                 true);

            return output;
        }

        public async Task<List<netPurLocationModel>> NetWarehouseGet(string DistrictCode)
        {
            List<netPurLocationModel> output = new List<netPurLocationModel>();
            output = await _db.LoadDataAsync<netPurLocationModel, dynamic>(_sp.NetWarehouseGet,
                                                 new
                                                 { DistrictCode = DistrictCode },
                                                 connectionStringName,
                                                 true);

            return output;
        }

        public async Task<List<netPurLocationModel>> NetLocationSiteGet(string SateliteCode)
        {
            List<netPurLocationModel> output = new List<netPurLocationModel>();
            output = await _db.LoadDataAsync<netPurLocationModel, dynamic>(_sp.NetLocationSiteGet,
                                                 new
                                                 { SateliteCode = SateliteCode },
                                                 connectionStringName,
                                                 true);

            return output;
        }

        public async Task<List<netPurLocationModel>> NetDistrictGet(string ProvinceCode)
        {
            List<netPurLocationModel> output = new List<netPurLocationModel>();
            output = await _db.LoadDataAsync<netPurLocationModel, dynamic>(_sp.NetDistrictGet,
                                                new
                                                { ProvinceCode = ProvinceCode },
                                                connectionStringName,
                                                true);

            return output;
        }

        public async Task<List<netPurLocationModel>> NetDistrictGetByName(string ProvinceCode, string District)
        {
            List<netPurLocationModel> output = new List<netPurLocationModel>();
            output = await _db.LoadDataAsync<netPurLocationModel, dynamic>(_sp.NetDistrictGetByName,
                                                new
                                                { ProvinceCode = ProvinceCode, District = District },
                                                connectionStringName,
                                                true);

            return output;
        }

        public async Task<netPurLocationModel> NetLocationGet(string Location)
        {
            List<netPurLocationModel> output = new List<netPurLocationModel>();
            output = await _db.LoadDataAsync<netPurLocationModel, dynamic>(_sp.NetLocationGet,
                                                new
                                                { Location = Location },
                                                connectionStringName,
                                                true);

            return output.FirstOrDefault();
        }

        public async Task<List<netPurLocationModel>> LocationGetAll()
        {
            List<netPurLocationModel> output = new List<netPurLocationModel>();
            output = await _db.LoadDataAsync<netPurLocationModel, dynamic>(_sp.LocationGetAll,
                                                new
                                                { },
                                                connectionStringName,
                                                true);

            return output;
        }

        public async Task<List<netPurLocationModel>> NetBulkingPointGet(string Location)
        {
            List<netPurLocationModel> output = new List<netPurLocationModel>();
            output = await _db.LoadDataAsync<netPurLocationModel, dynamic>(_sp.NetLocationBulkingGet,
                                                new
                                                { Location = Location },
                                                connectionStringName,
                                                true);

            return output;
        }

        public async Task<int> NetProvinceCreate(netPurLocationModel model)
        {
            int output = 0;
            output = await _db.SaveDataAsync(_sp.NetProvinceCreate,
                                             new
                                             {
                                                 LOCATION = model.LOCATION,
                                                 TYPE = "P",
                                                 NAME = model.NAME,
                                                 PROVINCE = model.LOCATION,
                                                 GITLOC = model.LOCATION + "GT"
                                             },
                                             connectionStringName,
                                             true);
            return output;
        }

        public async Task<int> NetProvinceUpdate(netPurLocationModel model)
        {
            int output = 0;
            output = await _db.SaveDataAsync(_sp.NetProvinceUpdate,
                                             new
                                             {
                                                 Id = model.Id,
                                                 LOCATION = model.LOCATION,
                                                 TYPE = "P",
                                                 NAME = model.NAME,
                                                 PROVINCE = model.LOCATION,
                                                 GITLOC = model.LOCATION + "GT"
                                             },
                                             connectionStringName,
                                             true);
            return output;
        }

        public async Task<int> NetDistrictCreate(netPurLocationModel model)
        {
            int output = 0;
            output = await _db.SaveDataAsync(_sp.NetDistrictCreate,
                                             new
                                             {
                                                 LOCATION = model.LOCATION,
                                                 TYPE = "D",
                                                 NAME = model.NAME,
                                                 PROVINCE = model.PROVINCE,
                                                 DISTRICT = model.LOCATION,
                                                 FSC = model.LOCATION,
                                                 GITLOC = model.LOCATION + "GT"
                                             },
                                             connectionStringName,
                                             true);
            return output;
        }

        public async Task<int> NetDistrictUpdate(netPurLocationModel model)
        {
            int output = 0;
            output = await _db.SaveDataAsync(_sp.NetDistrictUpdate,
                                             new
                                             {
                                                 Id = model.Id,
                                                 LOCATION = model.LOCATION,
                                                 TYPE = "D",
                                                 NAME = model.NAME,
                                                 PROVINCE = model.PROVINCE,
                                                 DISTRICT = model.LOCATION,
                                                 FSC = model.LOCATION,
                                                 GITLOC = model.LOCATION + "GT"
                                             },
                                             connectionStringName,
                                             true);
            return output;
        }

        public async Task<int> NetChiefdomCreate(netPurLocationModel model)
        {
            int output = 0;
            output = await _db.SaveDataAsync(_sp.NetChiefdomCreate,
                                             new
                                             {
                                                 LOCATION = model.LOCATION,
                                                 TYPE = "S",
                                                 NAME = model.NAME,
                                                 PROVINCE = model.PROVINCE,
                                                 DISTRICT = model.DISTRICT,
                                                 FSC = model.DISTRICT,
                                                 CHIEFDOM = model.LOCATION,
                                                 GITLOC = model.LOCATION + "GT"
                                             },
                                             connectionStringName,
                                             true);
            return output;
        }

        public async Task<int> NetChiefdomUpdate(netPurLocationModel model)
        {
            int output = 0;
            output = await _db.SaveDataAsync(_sp.NetChiefdomUpdate,
                                             new
                                             {
                                                 Id = model.Id,
                                                 LOCATION = model.LOCATION,
                                                 TYPE = "S",
                                                 NAME = model.NAME,
                                                 PROVINCE = model.PROVINCE,
                                                 DISTRICT = model.DISTRICT,
                                                 FSC = model.DISTRICT,
                                                 CHIEFDOM = model.LOCATION,
                                                 GITLOC = model.LOCATION + "GT"
                                             },
                                             connectionStringName,
                                             true);
            return output;
        }

        public async Task<int> NetBulkingPointCreate(netPurLocationModel model)
        {
            int output = 0;
            output = await _db.SaveDataAsync(_sp.NetBulkingCreate,
                                             new
                                             {
                                                 LOCATION = model.LOCATION,
                                                 TYPE = "B",
                                                 NAME = model.NAME,
                                                 PROVINCE = model.PROVINCE,
                                                 DISTRICT = model.DISTRICT,
                                                 FSC = model.DISTRICT,
                                                 CHIEFDOM = model.CHIEFDOM,
                                                 BulkingPoint = model.NAME,
                                                 Coordinates = model.COORDINATES,
                                                 GITLOC = model.LOCATION + "GT"
                                             },
                                             connectionStringName,
                                             true);
            return output;
        }

        public async Task<int> NetBulkingPointUpdate(netPurLocationModel model)
        {
            int output = 0;
            output = await _db.SaveDataAsync(_sp.NetBulkingUpdate,
                                             new
                                             {
                                                 Id = model.Id,
                                                 LOCATION = model.LOCATION,
                                                 TYPE = "B",
                                                 NAME = model.NAME,
                                                 PROVINCE = model.PROVINCE,
                                                 DISTRICT = model.DISTRICT,
                                                 FSC = model.DISTRICT,
                                                 CHIEFDOM = model.CHIEFDOM,
                                                 BulkingPoint = model.NAME,
                                                 Coordinates = model.COORDINATES,
                                                 GITLOC = model.LOCATION + "GT"
                                             },
                                             connectionStringName,
                                             true);
            return output;
        }

        public async Task<int> CreateLoadingOrder(LOModel model)
        {
            int output = 0;
            BudgetRequestModel budgetModel = await SelectBudgetRequestByReferences(model.BudgetReq);

            string BRPrefix = $"LO/{model.WarehouseCode}/";
            var results = await _db.LoadDataAsync<string, dynamic>(_sp.LOGetLastDocNo,
                             new { DocNo = BRPrefix }, connectionStringName, true);
            string lastReferenceNumber = results.Count == 0 ? $"{BRPrefix}00000" : results.FirstOrDefault();
            string[] parts = lastReferenceNumber.Split('/');
            string numericPart = parts[2];
            int numericValue = int.Parse(numericPart);
            numericValue++;
            string nextNumericPart = numericValue.ToString("D5");
            string nextReferenceNumber = BRPrefix + nextNumericPart;

            output = await _db.SaveDataAsync(_sp.LOCreatePortal,
                                             new
                                             {
                                                 DocNo = nextReferenceNumber,
                                                 EntryDate = DateTime.Now,
                                                 BudgetReq = budgetModel.RequestCode,
                                                 GRNRefNo = model.GRNRefNo,
                                                 LORefNo = model.LORefNo,
                                                 WarehouseCode = model.WarehouseCode,
                                                 WarehouseName = model.WarehouseName,
                                                 FromLoc = model.FromLoc,
                                                 FromLocName = model.FromLocName,
                                                 ToLoc = model.ToLoc,
                                                 ToLocName = model.ToLocName,
                                                 ItemNo = budgetModel.CropCode,
                                                 ItemDesc = budgetModel.CropName,
                                                 ItemUnit = model.ItemUnit,
                                                 ItemUnitWeight = model.ItemUnitWeight,
                                                 BagsLoaded = model.BagsLoaded,
                                                 QtyLoaded = model.QtyLoaded,
                                                 UnitPrice = budgetModel.UnitPrice,
                                                 TransporterCode = model.TransporterCode,
                                                 TransporterName = model.TransporterName,
                                                 Driver = model.Driver,
                                                 Id = model.Id,
                                                 Vehicle = model.Vehicle,
                                                 Notes = model.Notes,
                                                 TransporterCost = budgetModel.TransportCost,
                                                 DSACost1 = budgetModel.DSACost1,
                                                 DSACost1Description = budgetModel.DSACost1Description,
                                                 DSACost2 = budgetModel.DSACost2,
                                                 DSACost2Description = budgetModel.DSACost2Description,
                                                 DSACost3 = budgetModel.DSACost3,
                                                 DSACost3Description = budgetModel.DSACost3Description,
                                                 DSACost4 = budgetModel.DSACost4,
                                                 DSACost4Description = budgetModel.DSACost4Description,
                                                 DSACost5 = budgetModel.DSACost5,
                                                 DSACost5Description = budgetModel.DSACost5Description,
                                                 Printed = "Y",
                                                 PaidBy = model.CreatedBy,
                                                 CreatedBy = model.CreatedBy,
                                                 CreatedOn = DateTime.Now,
                                                 ModifiedBy = model.ModifiedBy,
                                                 ModifiedOn = model.ModifiedOn

                                             },
                                             connectionStringName,
                                             true);
            return output;
        }


        public async Task<int> LOCreate(LOModel model)
        {
            int output = 0;
            output = await _db.SaveDataAsync(_sp.LOCreate,
                                             new
                                             {
                                                 DocNo = model.DocNo,
                                                 EntryDate = model.EntryDate,
                                                 BudgetReq = model.BudgetReq,
                                                 BulkingPoint = model.BulkingPoint,
                                                 FromLoc = model.FromLoc,
                                                 FromLocName = model.FromLocName,
                                                 ToLoc = model.ToLoc,
                                                 ToLocName = model.ToLocName,
                                                 ItemNo = model.ItemNo,
                                                 ItemDesc = model.ItemDesc,
                                                 ItemUnit = model.ItemUnit,
                                                 ItemUnitWeight = model.ItemUnitWeight,
                                                 BagsLoaded = model.BagsLoaded,
                                                 QtyLoaded = model.QtyLoaded,
                                                 UnitPrice = model.UnitPrice,
                                                 TransporterCode = model.TransporterCode,
                                                 TransporterName = model.TransporterName,
                                                 Driver = model.Driver,
                                                 Id = model.Id,
                                                 Vehicle = model.Vehicle,
                                                 Notes = model.Notes,
                                                 TransporterCost = model.TransporterCost,
                                                 Printed = model.Printed,
                                                 PaidBy = model.PaidBy,
                                                 CreatedBy = model.CreatedBy,
                                                 ModifiedBy = model.ModifiedBy,
                                                 ModifiedOn = model.ModifiedOn,
                                                 ActualBagsLoaded = model.ActualBagsLoaded,
                                                 ActualQtyLoaded = model.ActualQtyLoaded,
                                                 VarianceBagsLoaded = model.VarianceBagsLoaded,
                                                 VarianceQtyLoaded = model.VarianceQtyLoaded,
                                                 DeletedOn = model.DeletedOn

                                             },
                                             connectionStringName,
                                             true);
            return output;
        }

        public async Task LOUpdate(LOModel model)
        {
            await _db.SaveDataAsync(_sp.LOUpdate,
                                              new
                                              {
                                                  DocNo = model.DocNo,
                                                  EntryDate = model.EntryDate,
                                                  BudgetReq = model.BudgetReq,
                                                  FromLoc = model.FromLoc,
                                                  FromLocName = model.FromLocName,
                                                  ToLoc = model.ToLoc,
                                                  ToLocName = model.ToLocName,
                                                  ItemNo = model.ItemNo,
                                                  ItemDesc = model.ItemDesc,
                                                  ItemUnit = model.ItemUnit,
                                                  ItemUnitWeight = model.ItemUnitWeight,
                                                  BagsLoaded = model.BagsLoaded,
                                                  QtyLoaded = model.QtyLoaded,
                                                  UnitPrice = model.UnitPrice,
                                                  TransporterCode = model.TransporterCode,
                                                  TransporterName = model.TransporterName,
                                                  Driver = model.Driver,
                                                  Id = model.Id,
                                                  Vehicle = model.Vehicle,
                                                  Notes = model.Notes,
                                                  TransporterCost = model.TransporterCost,
                                                  DSACost1 = model.DSACost1,
                                                  DSACost1Description = model.DSACost1Description,
                                                  DSACost2 = model.DSACost2,
                                                  DSACost2Description = model.DSACost2Description,
                                                  DSACost3 = model.DSACost3,
                                                  DSACost3Description = model.DSACost3Description,
                                                  DSACost4 = model.DSACost4,
                                                  DSACost4Description = model.DSACost4Description,
                                                  DSACost5 = model.DSACost5,
                                                  DSACost5Description = model.DSACost5Description,
                                                  Printed = model.Printed,
                                                  PaidBy = model.PaidBy,
                                                  CreatedBy = model.CreatedBy,
                                                  CreatedOn = model.CreatedOn,
                                                  ModifiedBy = model.ModifiedBy,
                                                  ModifiedOn = model.ModifiedOn

                                              },
                                              connectionStringName,
                                              true);
        }

        public async Task LOUpdateStatus(LOModel model)
        {
            await _db.SaveDataAsync(_sp.LOUpdateStatus,
                                           new
                                           {
                                               Id = model.DocNo,
                                               Status = model.Status
                                           },
                                           connectionStringName,
                                           true);
        }

        public async Task<List<LOModel>> LOGetByLocation(string location, int page = 1, int rowCount = 250)
        {
            List<LOModel> output = new List<LOModel>();
            output = await _db.LoadDataAsync<LOModel, dynamic>(_sp.LOGetByLocation,
                                                new
                                                {
                                                    Location = location,
                                                    Page = page,
                                                    rowCount = rowCount
                                                },
                                                connectionStringName,
                                                true);

            return output;
        }

        public async Task<LOModel> LOGetById(int id)
        {
            List<LOModel> output = new List<LOModel>();
            output = await _db.LoadDataAsync<LOModel, dynamic>(_sp.LOGetById,
                                                new
                                                {
                                                    Id = id
                                                },
                                                connectionStringName,
                                                true);

            return output.FirstOrDefault();
        }

        public async Task<List<LOModel>> LOGetByLocationReport(string location, string filterBy)
        {
            List<LOModel> output = new List<LOModel>();
            output = await _db.LoadDataAsync<LOModel, dynamic>(_sp.LOGetAllReport,
                                                new
                                                {
                                                    Location = location,
                                                    FilterBy = filterBy
                                                },
                                                connectionStringName,
                                                true);

            return output;
        }

        public async Task<string> CreateGoodsReceivedNote(GRNModel model)
        {
            int output = 0;

            string BRPrefix = $"GRN/{model.WarehouseCode}/";
            var results = await _db.LoadDataAsync<string, dynamic>(_sp.GRNGetLastDocNo,
                             new { DocNo = BRPrefix }, connectionStringName, true);
            string lastReferenceNumber = results.Count == 0 ? $"{BRPrefix}00000" : results.FirstOrDefault();
            string[] parts = lastReferenceNumber.Split('/');
            string numericPart = parts[2];
            int numericValue = int.Parse(numericPart);
            numericValue++;
            string nextNumericPart = numericValue.ToString("D5");
            string nextReferenceNumber = BRPrefix + nextNumericPart;

            output = await _db.SaveDataAsync(_sp.GRNCreate,
                                             new
                                             {
                                                 DocNo = nextReferenceNumber,
                                                 EntryDate = model.EntryDate,
                                                 LONo = model.LONo,
                                                 LORefNo = model.LORefNo,
                                                 PONo = model.PONo,
                                                 BudgetReq = model.BudgetReq,
                                                 WarehouseCode = model.WarehouseCode,
                                                 WarehouseName = model.WarehouseName,
                                                 FromLoc = model.FromLoc,
                                                 FromLocName = model.FromLocName,
                                                 ToLoc = model.ToLoc,
                                                 ToLocName = model.ToLocName,
                                                 ItemNo = model.ItemNo,
                                                 ItemDesc = model.ItemDesc,
                                                 ItemUnit = model.ItemUnit,
                                                 ItemUnitWeight = model.ItemUnitWeight,
                                                 BagsReceived = model.BagsReceived,
                                                 QtyReceived = model.QtyReceived,
                                                 QtyVariance = model.QtyVariance,
                                                 BagsVariance = model.BagsVariance,
                                                 UnitPrice = model.UnitPrice,
                                                 TransporterCode = model.TransporterCode,
                                                 TransporterName = model.TransporterName,
                                                 Driver = model.Driver,
                                                 Id = model.Id,
                                                 Vehicle = model.Vehicle,
                                                 Notes = model.Notes,
                                                 TransporterCost = model.TransporterCost,
                                                 DSACost1 = model.DSACost1,
                                                 DSACost1Description = model.DSACost1Description,
                                                 DSACost2 = model.DSACost2,
                                                 DSACost2Description = model.DSACost2Description,
                                                 DSACost3 = model.DSACost3,
                                                 DSACost3Description = model.DSACost3Description,
                                                 DSACost4 = model.DSACost4,
                                                 DSACost4Description = model.DSACost4Description,
                                                 DSACost5 = model.DSACost5,
                                                 DSACost5Description = model.DSACost5Description,
                                                 Printed = "Y",
                                                 CreatedBy = model.CreatedBy,
                                                 CreatedOn = model.CreatedOn,
                                                 ModifiedBy = model.ModifiedBy,
                                                 ModifiedOn = model.ModifiedOn,
                                                 Status = model.Status,
                                                 CropQualityStatus = model.CropQualityStatus
                                             },
                                             connectionStringName,
                                             true);
            return nextReferenceNumber;
        }

        public async Task<int> GRNCreate(GRNModel model)
        {
            int output = 0;
            output = await _db.SaveDataAsync(_sp.GRNCreate,
                                             new
                                             {
                                                 DocNo = model.DocNo,
                                                 EntryDate = model.EntryDate,
                                                 BudgetReq = model.BudgetReq,
                                                 FromLoc = model.FromLoc,
                                                 FromLocName = model.FromLocName,
                                                 ToLoc = model.ToLoc,
                                                 ToLocName = model.ToLocName,
                                                 ItemNo = model.ItemNo,
                                                 ItemDesc = model.ItemDesc,
                                                 ItemUnit = model.ItemUnit,
                                                 ItemUnitWeight = model.ItemUnitWeight,
                                                 BagsReceived = model.BagsReceived,
                                                 QtyReceived = model.QtyReceived,
                                                 QtyVariance = model.QtyVariance,
                                                 UnitPrice = model.UnitPrice,
                                                 TransporterCode = model.TransporterCode,
                                                 TransporterName = model.TransporterName,
                                                 Driver = model.Driver,
                                                 Id = model.Id,
                                                 Vehicle = model.Vehicle,
                                                 Notes = model.Notes,
                                                 TransporterCost = model.TransporterCost,
                                                 DSACost1 = model.DSACost1,
                                                 DSACost1Description = model.DSACost1Description,
                                                 DSACost2 = model.DSACost2,
                                                 DSACost2Description = model.DSACost2Description,
                                                 DSACost3 = model.DSACost3,
                                                 DSACost3Description = model.DSACost3Description,
                                                 DSACost4 = model.DSACost4,
                                                 DSACost4Description = model.DSACost4Description,
                                                 DSACost5 = model.DSACost5,
                                                 DSACost5Description = model.DSACost5Description,
                                                 Printed = model.Printed,
                                                 CreatedBy = model.CreatedBy,
                                                 CreatedOn = model.CreatedOn,
                                                 ModifiedBy = model.ModifiedBy,
                                                 ModifiedOn = model.ModifiedOn
                                             },
                                             connectionStringName,
                                             true);
            return output;
        }

        public async Task GRNUpdate(GRNModel model)
        {
            await _db.SaveDataAsync(_sp.GRNUpdate,
                                             new
                                             {
                                                 DocNo = model.DocNo,
                                                 EntryDate = model.EntryDate,
                                                 BudgetReq = model.BudgetReq,
                                                 FromLoc = model.FromLoc,
                                                 FromLocName = model.FromLocName,
                                                 ToLoc = model.ToLoc,
                                                 ToLocName = model.ToLocName,
                                                 ItemNo = model.ItemNo,
                                                 ItemDesc = model.ItemDesc,
                                                 ItemUnit = model.ItemUnit,
                                                 ItemUnitWeight = model.ItemUnitWeight,
                                                 BagsReceived = model.BagsReceived,
                                                 QtyReceived = model.QtyReceived,
                                                 QtyVariance = model.QtyVariance,
                                                 UnitPrice = model.UnitPrice,
                                                 TransporterCode = model.TransporterCode,
                                                 TransporterName = model.TransporterName,
                                                 Driver = model.Driver,
                                                 Id = model.Id,
                                                 Vehicle = model.Vehicle,
                                                 Notes = model.Notes,
                                                 TransporterCost = model.TransporterCost,
                                                 DSACost1 = model.DSACost1,
                                                 DSACost1Description = model.DSACost1Description,
                                                 DSACost2 = model.DSACost2,
                                                 DSACost2Description = model.DSACost2Description,
                                                 DSACost3 = model.DSACost3,
                                                 DSACost3Description = model.DSACost3Description,
                                                 DSACost4 = model.DSACost4,
                                                 DSACost4Description = model.DSACost4Description,
                                                 DSACost5 = model.DSACost5,
                                                 DSACost5Description = model.DSACost5Description,
                                                 Printed = model.Printed,
                                                 CreatedBy = model.CreatedBy,
                                                 CreatedOn = model.CreatedOn,
                                                 ModifiedBy = model.ModifiedBy,
                                                 ModifiedOn = model.ModifiedOn
                                             },
                                             connectionStringName,
                                             true);
        }

        public async Task GRNUpdateStatus(GRNModel model)
        {
            await _db.SaveDataAsync(_sp.GRNUpdateStatus,
                                           new
                                           {
                                               Id = model.LONo,
                                               //Status = model.Status
                                           },
                                           connectionStringName,
                                           true);
        }

        public async Task<List<GRNModel>> GRNGetByLocation(string location, int page = 1, int rowCount = 250)
        {
            List<GRNModel> output = new List<GRNModel>();
            output = await _db.LoadDataAsync<GRNModel, dynamic>(_sp.GRNGetByLocation,
                                                new
                                                {
                                                    Location = location,
                                                    Page = page,
                                                    rowCount = rowCount,
                                                },
                                                connectionStringName,
                                                true);

            return output;
        }

        public async Task<GRNModel> GRNGet(int id)
        {
            List<GRNModel> output = new List<GRNModel>();
            output = await _db.LoadDataAsync<GRNModel, dynamic>(_sp.GRNGet,
                                                new
                                                {
                                                    Id = id
                                                },
                                                connectionStringName,
                                                true);

            return output.FirstOrDefault();
        }

        public async Task<List<GRNModel>> GRNGetByLocationFiltered(TransactionFilter model)
        {
            List<GRNModel> output = new List<GRNModel>();
            output = await _db.LoadDataAsync<GRNModel, dynamic>(_sp.GRNGetByLocationFiltered,
                                                new
                                                {
                                                    shouldFilter = model.shouldFilter,
                                                    dateFilter = model.dateFilter,
                                                    budgetFilter = model.budgetFilter,
                                                    locationFilter = model.locationFilter,
                                                    cropFilter = model.cropFilter,
                                                    crop = model.crop,
                                                    startIndex = model.StartIndex,
                                                    batchSize = model.BatchSize,
                                                    startDate = model.StartDate,
                                                    endDate = model.EndDate,
                                                    location = model.location,
                                                    budget = model.budget,
                                                    status = model.Status
                                                },
                                                connectionStringName,
                                                true);

            return output;
        }

        public async Task<List<LOModel>> LOGetByLocationFiltered(TransactionFilter model)
        {
            List<LOModel> output = new List<LOModel>();
            output = await _db.LoadDataAsync<LOModel, dynamic>(_sp.LOGetByLocationFiltered,
                                                new
                                                {
                                                    shouldFilter = model.shouldFilter,
                                                    dateFilter = model.dateFilter,
                                                    budgetFilter = model.budgetFilter,
                                                    locationFilter = model.locationFilter,
                                                    cropFilter = model.cropFilter,
                                                    crop = model.crop,
                                                    startIndex = model.StartIndex,
                                                    batchSize = model.BatchSize,
                                                    startDate = model.StartDate,
                                                    endDate = model.EndDate,
                                                    location = model.location,
                                                    budget = model.budget,
                                                    status = model.Status
                                                },
                                                connectionStringName,
                                                true);

            return output;
        }

        public async Task<List<GRNModel>> GRNGetByLocationReport(string location, string filterBy)
        {
            List<GRNModel> output = new List<GRNModel>();
            output = await _db.LoadDataAsync<GRNModel, dynamic>(_sp.GRNGetAllReport,
                                                new
                                                {
                                                    Location = location,
                                                    FilterBy = filterBy
                                                },
                                                connectionStringName,
                                                true);

            return output;
        }

        public async Task<GRNModel> GRNGetByDocNo(string docNo)
        {
            List<GRNModel> output = new List<GRNModel>();
            output = await _db.LoadDataAsync<GRNModel, dynamic>(_sp.GRNGetByDocNo,
                                                 new
                                                 { DocNo = docNo },
                                                 connectionStringName,
                                                 true);
            return output.FirstOrDefault();
        }

        public async Task<GRNModel> GRNSearchByDocNo(string docNo)
        {
            List<GRNModel> output = new List<GRNModel>();
            output = await _db.LoadDataAsync<GRNModel, dynamic>(_sp.GRNSearchByDocNo,
                                                 new
                                                 { DocNo = docNo },
                                                 connectionStringName,
                                                 true);
            return output.FirstOrDefault();
        }

        public async Task<LoadingOrderDashboardStats> LoadingStatsGetFiltered(TransactionFilter model)
        {
            List<LoadingOrderDashboardStats> output = new List<LoadingOrderDashboardStats>();
            output = await _db.LoadDataAsync<LoadingOrderDashboardStats, dynamic>(_sp.LoadingStatsGetFiltered,
                                                new
                                                {
                                                    shouldFilter = model.shouldFilter,
                                                    dateFilter = model.dateFilter,
                                                    budgetFilter = model.budgetFilter,
                                                    locationFilter = model.locationFilter,
                                                    cropFilter = model.cropFilter,
                                                    crop = model.crop,
                                                    startIndex = model.StartIndex,
                                                    batchSize = model.BatchSize,
                                                    startDate = model.StartDate,
                                                    endDate = model.EndDate,
                                                    location = model.location,
                                                    budget = model.budget,
                                                    status = model.Status
                                                },
                                                connectionStringName,
                                                true);

            return output.FirstOrDefault();
        }

        public async Task<LOModel> LoadingOrderGetByDocNo(string docNo)
        {
            List<LOModel> output = new List<LOModel>();
            output = await _db.LoadDataAsync<LOModel, dynamic>(_sp.LOGetByDocNo,
                                                 new
                                                 { DocNo = docNo },
                                                 connectionStringName,
                                                 true);
            return output.FirstOrDefault();
        }

        public async Task<LOModel> LoadingOrderSearchByDocNo(string docNo)
        {
            List<LOModel> output = new List<LOModel>();
            output = await _db.LoadDataAsync<LOModel, dynamic>(_sp.LOSearchByDocNo,
                                                 new
                                                 { DocNo = docNo },
                                                 connectionStringName,
                                                 true);
            return output.FirstOrDefault();
        }

        public async Task<List<LoadingOrdersModel>> LoadingOrdersGetByLocation(string location, int page = 1, int rowCount = 250)
        {
            List<LoadingOrdersModel> output = new List<LoadingOrdersModel>();
            output = await _db.LoadDataAsync<LoadingOrdersModel, dynamic>(_sp.LOGetByLocation,
                                                new
                                                {
                                                    Location = location,
                                                    Page = page,
                                                    rowCount = rowCount,
                                                },
                                                connectionStringName,
                                                true);

            return output;
        }

        public async Task<List<LoadingOrdersModel>> LoadingOrdersGetByLocationFiltered(TransactionFilter model)
        {
            List<LoadingOrdersModel> output = new List<LoadingOrdersModel>();
            output = await _db.LoadDataAsync<LoadingOrdersModel, dynamic>(_sp.LOGetByLocationFiltered,
                                                new
                                                {
                                                    shouldFilter = model.shouldFilter,
                                                    dateFilter = model.dateFilter,
                                                    budgetFilter = model.budgetFilter,
                                                    locationFilter = model.locationFilter,
                                                    cropFilter = model.cropFilter,
                                                    crop = model.crop,
                                                    startIndex = model.StartIndex,
                                                    batchSize = model.BatchSize,
                                                    startDate = model.StartDate,
                                                    endDate = model.EndDate,
                                                    location = model.location,
                                                    budget = model.budget,
                                                    status = model.Status
                                                },
                                                connectionStringName,
                                                true);

            return output;
        }

        public async Task<int> LoadingOrdersCreate(LoadingOrdersModel model)
        {
            int output = 0;
            output = await _db.SaveDataAsync(_sp.LOCreate,
                                             new
                                             {
                                                 LONumber = model.LONumber,
                                                 LODate = model.LODate,
                                                 ReqNum = model.ReqNum,
                                                 FromLoc = model.FromLoc,
                                                 FromLocName = model.FromLocName,
                                                 ToLoc = model.ToLoc,
                                                 ToLocName = model.ToLocName,
                                                 sContrLoc = model.sContrLoc,
                                                 sItemNo = model.sItemNo,
                                                 sDesc = model.sDesc,
                                                 sUnit = model.sUnit,
                                                 SQtyBags = model.SQtyBags,
                                                 SQtyBagsMoved = model.SQtyBagsMoved,
                                                 SQtyMT = model.SQtyMT,
                                                 sVendor = model.sVendor,
                                                 sVendorName = model.sVendorName,
                                                 SVenAdr1 = model.SVenAdr1,
                                                 Distance = model.Distance,
                                                 Rate = model.Rate,
                                                 RateType = model.RateType,
                                                 AmtBfrVAT = model.AmtBfrVAT,
                                                 AmtVAT = model.AmtVAT,
                                                 TOTAL = model.TOTAL,
                                                 Vatable = model.Vatable,
                                                 LOPreparedBy = model.LOPreparedBy,
                                                 LOComplete = model.LOComplete,
                                                 LOonhold = model.LOonhold,
                                                 Printed = model.Printed,
                                                 ManualLO = model.ManualLO
                                             },
                                             connectionStringName,
                                             true);
            return output;
        }


        /* GINs */

        public async Task<int> GINCreate(GINModel model)
        {
            int output = 0;
            output = await _db.SaveDataAsync(_sp.GINCreate,
                                             new
                                             {
                                                 OrderID = model.OrderID,
                                                 OrderType = model.OrderType,
                                                 CustomerID = model.CustomerID,
                                                 EntryDate = model.EntryDate,
                                                 PurchaseOrderNumber = model.PurchaseOrderNumber,
                                                 ShipName = model.ShipName,
                                                 ShipAddress = model.ShipAddress,
                                                 ShipCity = model.ShipCity,
                                                 ShipStateOrProvince = model.ShipStateOrProvince,
                                                 ShipCountry = model.ShipCountry,
                                                 ShipPhoneNumber = model.ShipPhoneNumber,
                                                 ShipContact = model.ShipContact,
                                                 Printed = model.Printed,
                                                 Notes = model.Notes,
                                                 SShipEmail = model.SShipEmail,
                                                 NPosted = model.NPosted,
                                                 SLocationID = model.SLocationID,
                                                 STranNo = model.STranNo,
                                                 DTranNo = model.DTranNo,
                                                 NComplete = model.NComplete,
                                                 SLinkedTranNo = model.SLinkedTranNo,
                                                 STerminal = model.STerminal,
                                                 SBillAddr = model.SBillAddr,
                                                 SBillCity = model.SBillCity,
                                                 SBillProvince = model.SBillProvince,
                                                 SBillCountry = model.SBillCountry,
                                                 SBillPhoneNo = model.SBillPhoneNo,
                                                 SBillEmail = model.SBillEmail,
                                                 SBillContact = model.SBillContact,
                                                 NOnHold = model.NOnHold,
                                                 DCustOpenBalance = model.DCustOpenBalance,
                                                 SIDNo = model.SIDNo,
                                                 STransporter = model.STransporter,
                                                 SVehicleNumber = model.SVehicleNumber,
                                                 Depot = model.Depot,
                                                 DOPreparedBy = model.DOPreparedBy,
                                                 GINStatus = model.GINStatus,
                                                 GINSource = model.GINSource,
                                                 GINModifyBy = model.GINModifyBy,
                                                 GINModifyDate = model.GINModifyDate,
                                                 ItemNum = model.ItemNum,
                                                 ItemDescr = model.ItemDescr,
                                                 Quantity = model.Quantity,
                                                 UnitPrice = model.UnitPrice,
                                                 UnitType = model.UnitType,
                                                 LineTotal = model.LineTotal,
                                                 LineVat = model.LineVat,
                                                 SQTYOrdered = model.SQtyOrdered,
                                                 DQtyBO = model.DQtyBO,
                                                 LAdditionalNumber01 = model.LAdditionalNumber01,
                                                 GINType = model.GINType,
                                                 GINTransactionType = model.GINTransactionType,
                                                 GINWeightSource = model.GINWeightSource
                                             },
                                             connectionStringName,
                                             true);
            return output;
        }

        public async Task<int> GINDetailsCreate(GINDetailsModel model)
        {
            int output = 0;
            output = await _db.SaveDataAsync(_sp.GINDetailsCreate,
                                             new
                                             {
                                                 OrderID = model.OrderID,
                                                 OrderType = model.OrderType,
                                                 OrderDetailID = model.OrderDetailID,
                                                 ItemNum = model.ItemNum,
                                                 ItemDescr = model.ItemDescr,
                                                 Quantity = model.Quantity,
                                                 UnitPrice = model.UnitPrice,
                                                 UnitType = model.UnitType,
                                                 Discount = model.Discount,
                                                 TaxRate = model.TaxRate,
                                                 AltItem = model.AltItem,
                                                 LineTotal = model.LineTotal,
                                                 LineVat = model.LineVat,
                                                 SFMTItemNo = model.SFMTItemNo,
                                                 SQTYOrdered = model.SQtyOrdered,
                                                 NDiscType = model.NDiscType,
                                                 SCatCode = model.SCatCode,
                                                 DQtyBO = model.DQtyBO,
                                                 LCNReasonID = model.LCNReasonID,
                                                 LCNComment = model.LCNComment,
                                                 LType = model.LType,
                                                 SSerialNo = model.SSerialNo,
                                                 SComment = model.SComment,
                                                 SSalesmanNo = model.SSalesmanNo,
                                                 SComboNo = model.SComboNo,
                                                 LCompID = model.LCompID,
                                                 SLocationID = model.SLocationID,
                                                 SPricelist = model.SPricelist,
                                                 LCostType = model.LCostType,
                                                 DUnitCost = model.DUnitCost,
                                                 LDecimals = model.LDecimals,
                                                 DUnitWeight = model.DUnitWeight,
                                                 NTaxIncl = model.NTaxIncl,
                                                 DQtyIBT = model.DQtyIBT,
                                                 SPriceUnit = model.SPriceUnit,
                                                 DPriceUnitConv = model.DPriceUnitConv,
                                                 SShipUnit = model.SShipUnit,
                                                 DShipUnitConv = model.DShipUnitConv,
                                                 DNonStockCost = model.DNonStockCost,
                                                 LLineParent = model.LLineParent,
                                                 LLineChild = model.LLineChild,
                                                 DQtySupplied = model.DQtySupplied,
                                                 LSupplyAction = model.LSupplyAction,
                                                 DPriceUnitPrice = model.DPriceUnitPrice,
                                                 NDeleted = model.NDeleted,
                                                 DQtySuppliedInv = model.DQtySuppliedInv,
                                                 DValueA = model.DValueA,
                                                 DValueB = model.DValueB,
                                                 DValueC = model.DValueC,
                                                 DValueD = model.DValueD,
                                                 STaxCode = model.STaxCode,
                                                 SPromoID = model.SPromoID,
                                                 SPromoDescr = model.SPromoDescr,
                                                 LAdditionalNumber01 = model.LAdditionalNumber01,
                                                 NPriceByWeight = model.NPriceByWeight,
                                                 DTotalWeight = model.DTotalWeight,
                                                 GINStatus = model.GINStatus,
                                                 GINSource = model.GINSource
                                             },
                                             connectionStringName,
                                             true);
            return output;
        }

        public async Task GINUpdate(GINModel model)
        {
            await _db.SaveDataAsync(_sp.GINUpdate,
                                           new
                                           {
                                               Id = model.STranNo,
                                               Status = model.GINStatus
                                           },
                                           connectionStringName,
                                           true);
        }

        public async Task GINDetailsUpdate(GINDetailsModel model)
        {
            await _db.SaveDataAsync(_sp.GINUpdate,
                                              new
                                              {
                                                  OrderID = model.OrderID,
                                                  OrderType = model.OrderType,
                                                  OrderDetailID = model.OrderDetailID,
                                                  ItemNum = model.ItemNum,
                                                  ItemDescr = model.ItemDescr,
                                                  Quantity = model.Quantity,
                                                  UnitPrice = model.UnitPrice,
                                                  UnitType = model.UnitType,
                                                  Discount = model.Discount,
                                                  TaxRate = model.TaxRate,
                                                  AltItem = model.AltItem,
                                                  LineTotal = model.LineTotal,
                                                  LineVat = model.LineVat,
                                                  SFMTItemNo = model.SFMTItemNo,
                                                  SQTYOrdered = model.SQtyOrdered,
                                                  NDiscType = model.NDiscType,
                                                  SCatCode = model.SCatCode,
                                                  DQtyBO = model.DQtyBO,
                                                  LCNReasonID = model.LCNReasonID,
                                                  LCNComment = model.LCNComment,
                                                  LType = model.LType,
                                                  SSerialNo = model.SSerialNo,
                                                  SComment = model.SComment,
                                                  SSalesmanNo = model.SSalesmanNo,
                                                  SComboNo = model.SComboNo,
                                                  LCompID = model.LCompID,
                                                  SLocationID = model.SLocationID,
                                                  SPricelist = model.SPricelist,
                                                  LCostType = model.LCostType,
                                                  DUnitCost = model.DUnitCost,
                                                  LDecimals = model.LDecimals,
                                                  DUnitWeight = model.DUnitWeight,
                                                  NTaxIncl = model.NTaxIncl,
                                                  DQtyIBT = model.DQtyIBT,
                                                  SPriceUnit = model.SPriceUnit,
                                                  DPriceUnitConv = model.DPriceUnitConv,
                                                  SShipUnit = model.SShipUnit,
                                                  DShipUnitConv = model.DShipUnitConv,
                                                  DNonStockCost = model.DNonStockCost,
                                                  LLineParent = model.LLineParent,
                                                  LLineChild = model.LLineChild,
                                                  DQtySupplied = model.DQtySupplied,
                                                  LSupplyAction = model.LSupplyAction,
                                                  DPriceUnitPrice = model.DPriceUnitPrice,
                                                  NDeleted = model.NDeleted,
                                                  DQtySuppliedInv = model.DQtySuppliedInv,
                                                  DValueA = model.DValueA,
                                                  DValueB = model.DValueB,
                                                  DValueC = model.DValueC,
                                                  DValueD = model.DValueD,
                                                  STaxCode = model.STaxCode,
                                                  SPromoID = model.SPromoID,
                                                  SPromoDescr = model.SPromoDescr,
                                                  LAdditionalNumber01 = model.LAdditionalNumber01,
                                                  NPriceByWeight = model.NPriceByWeight,
                                                  DTotalWeight = model.DTotalWeight,
                                                  GINStatus = model.GINStatus,
                                                  GINSource = model.GINSource
                                              },
                                              connectionStringName,
                                              true);
        }

        public async Task GINUpdateStatus(GINModel model)
        {
            await _db.SaveDataAsync(_sp.GINUpdateStatus,
                                           new
                                           {
                                               Id = model.STranNo,
                                               Status = model.NComplete
                                           },
                                           connectionStringName,
                                           true);
        }

        public async Task<List<GINModel>> GINGetAll(TransactionFilter model)
        {
            List<GINModel> output = new List<GINModel>();
            output = await _db.LoadDataAsync<GINModel, dynamic>(_sp.GINGetAll,
                                                 new
                                                 {
                                                     shouldFilter = model.shouldFilter,
                                                     dateFilter = model.dateFilter,
                                                     locationFilter = model.locationFilter,
                                                     startIndex = model.StartIndex,
                                                     batchSize = model.BatchSize,
                                                     StartDate = model.StartDate,
                                                     EndDate = model.EndDate,
                                                     location = model.location
                                                 },
                                                 connectionStringName,
                                                 true);
            return output;
        }

        public async Task<List<GINModel>> GINGetByLocation(string location, int page = 1, int rowCount = 250)
        {
            List<GINModel> output = new List<GINModel>();
            output = await _db.LoadDataAsync<GINModel, dynamic>(_sp.GINGetByLocation,
                                                new
                                                {
                                                    Location = location,
                                                    Page = page,
                                                    rowCount = rowCount
                                                },
                                                connectionStringName,
                                                true);

            return output;
        }

        public async Task<List<GINModel>> GINGetById(string sTranNo)
        {
            List<GINModel> output = new List<GINModel>();
            output = await _db.LoadDataAsync<GINModel, dynamic>(_sp.GINGetById,
                                                 new
                                                 {
                                                     GINNo = sTranNo,
                                                 },
                                                 connectionStringName,
                                                 true);
            return output;
        }

        public async Task<List<GINDetailsModel>> GINDetailsGetByLocation(string location, int page = 1, int rowCount = 250)
        {
            List<GINDetailsModel> output = new List<GINDetailsModel>();
            output = await _db.LoadDataAsync<GINDetailsModel, dynamic>(_sp.GINDetailsGetByLocation,
                                                new
                                                {
                                                    Location = location,
                                                    Page = page,
                                                    rowCount = rowCount
                                                },
                                                connectionStringName,
                                                true);

            return output;
        }


        /* Delivery Orders */

        public async Task<List<DeliveryOrdersModel>> DeliveryOrdersGetByLocation(string location, int page = 1, int rowCount = 250)
        {
            List<DeliveryOrdersModel> output = new List<DeliveryOrdersModel>();
            output = await _db.LoadDataAsync<DeliveryOrdersModel, dynamic>(_sp.DeliveryOrdersGetByLocation,
                                                new
                                                {
                                                    Location = location,
                                                    Page = page,
                                                    rowCount = rowCount,
                                                },
                                                connectionStringName,
                                                true);

            return output;
        }

        public async Task<List<DeliveryOrdersDetailsModel>> DeliveryOrdersDetailsGetByLocation(string location, int page = 1, int rowCount = 250)
        {
            List<DeliveryOrdersDetailsModel> output = new List<DeliveryOrdersDetailsModel>();
            output = await _db.LoadDataAsync<DeliveryOrdersDetailsModel, dynamic>(_sp.DeliveryOrdersDetailsGetByLocation,
                                                new
                                                {
                                                    Location = location,
                                                    Page = page,
                                                    rowCount = rowCount,
                                                },
                                                connectionStringName,
                                                true);

            return output;
        }

        /*App Data*/
        public async Task<int> AppDataCreate(AppDataModel model)
        {
            int output = 0;
            output = await _db.SaveDataAsync(_sp.AppDataCreate,
                                             new
                                             {
                                                 Link = model.Link,
                                                 AppVersion = model.AppVersion,
                                                 ChangeLog = model.ChangeLog
                                             },
                                             connectionStringName,
                                             true);
            return output;
        }

        public async Task AppDataUpdate(AppDataModel model)
        {
            await _db.SaveDataAsync(_sp.AppDataUpdate,
                                             new
                                             {
                                                 Id = model.Id,
                                                 AppVersion = model.AppVersion,
                                                 Link = model.Link,
                                                 ChangeLog = model.ChangeLog
                                             },
                                             connectionStringName,
                                             true);
        }

        public async Task AppDataDelete(int Id)
        {
            await deleteValue(_sp.AppDataDelete, Id);
        }

        public async Task<AppDataModel> AppDataGet(int Id)
        {
            List<AppDataModel> output = new List<AppDataModel>();
            output = await _db.LoadDataAsync<AppDataModel, dynamic>(_sp.AppDataGet,
                                                 new
                                                 { Id = Id },
                                                 connectionStringName,
                                                 true);
            return output.FirstOrDefault();
        }

        public async Task<AppDataModel> AppDataGetAll()
        {
            List<AppDataModel> output = new List<AppDataModel>();
            output = await _db.LoadDataAsync<AppDataModel, dynamic>(_sp.AppDataGetAll,
                                                 new
                                                 { },
                                                 connectionStringName,
                                                 true);
            return output.FirstOrDefault();
        }

        /* PAGINATION DATA */
        public async Task<PaginationData> PaginationData(PaginationData model)
        {
            List<PaginationData> output = new List<PaginationData>();
            output = await _db.LoadDataAsync<PaginationData, dynamic>(_sp.PaginationData,
                                                 new
                                                 {
                                                     tablename = model.tablename,
                                                     Column = model.Column,
                                                     Id = model.Id,
                                                     rowCount = model.rowCount
                                                 },
                                                 connectionStringName,
                                                 true);
            return output.FirstOrDefault();
        }

        public async Task<TransporterPaginationData> TransporterPaginationData(TransporterPaginationData model)
        {
            List<TransporterPaginationData> output = new List<TransporterPaginationData>();
            output = await _db.LoadDataAsync<TransporterPaginationData, dynamic>(_sp.TransporterPaginationData,
                                                 new
                                                 {
                                                     tablename = model.tablename,
                                                     Column = model.Column,
                                                     Id = model.Id,
                                                     Column2 = model.Column2,
                                                     Id2 = model.Id2,
                                                     rowCount = model.rowCount
                                                 },
                                                 connectionStringName,
                                                 true);
            return output.FirstOrDefault();
        }

        public async Task<PaginationData> PaginationDataSrpos(PaginationData model)
        {
            List<PaginationData> output = new List<PaginationData>();
            output = await _db.LoadDataAsync<PaginationData, dynamic>(_sp.PaginationData,
                                                 new
                                                 {
                                                     tablename = model.tablename,
                                                     Column = model.Column,
                                                     Id = model.Id,
                                                     rowCount = model.rowCount
                                                 },
                                                 connectionStringNameSrpos,
                                                 true);
            return output.FirstOrDefault();
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////// 
        private async Task deleteValue(string sp, int Id)
        {
            await _db.SaveDataAsync(sp,
                                             new
                                             {
                                                 Id = Id
                                             },
                                             connectionStringName,
                                             true);
        }

        // TRANSPORTERS

        public async Task<int> TransporterCreate(TransporterModel model)
        {
            int output = 0;
            output = await _db.SaveDataAsync(_sp.TransporterCreate,
                                             new
                                             {
                                                 Id = model.Id,
                                                 TransporterName = model.Transporter,
                                                 VehicleNumber = model.VehicleNumber,
                                                 TransporterType = model.TransporterType,
                                                 PhoneNumber = model.PhoneNumber,
                                                 Notes = model.Notes,
                                                 Email = model.Email,
                                                 Consumption = model.Consumption,
                                                 Distance = model.Distance,
                                                 Rate = model.Rate,
                                                 TaxValue = model.TaxValue,
                                                 CreatedBy = model.CreatedBy,
                                                 ModifyBy = model.ModifyBy,
                                                 Status = model.Status,
                                                 LocationGroup = model.Region,
                                                 Tonnage = model.Tonnage
                                             },
                                             connectionStringName,
                                             true);
            return output;
        }

        public async Task<List<TransporterModel>> TransporterGetByLocation(string satelite, string location, int page = 1, int rowCount = 250)
        {
            List<TransporterModel> output = new List<TransporterModel>();
            output = await _db.LoadDataAsync<TransporterModel, dynamic>(_sp.TransporterGetByLocation,
                                                new
                                                {
                                                    Satelite = satelite,
                                                    Location = location,
                                                    Page = page,
                                                    rowCount = rowCount
                                                },
                                                connectionStringName,
                                                true);

            return output;
        }

        public async Task<List<TransporterModel>> TransporterGetByRegion(string location)
        {
            List<TransporterModel> output = new List<TransporterModel>();
            output = await _db.LoadDataAsync<TransporterModel, dynamic>(_sp.TransporterGetByRegion,
                                                new
                                                {
                                                    LocationGroup = location
                                                },
                                                connectionStringName,
                                                true);

            return output;
        }

        public async Task<List<TransporterModel>> TransporterGetLocation(string location)
        {
            List<TransporterModel> output = new List<TransporterModel>();
            output = await _db.LoadDataAsync<TransporterModel, dynamic>(_sp.TransporterGetLocation,
                                                new
                                                {
                                                    Location = location
                                                },
                                                connectionStringName,
                                                true);

            return output;
        }

        public async Task<List<ApprovalGroupItemModel>> SelectAllApprovalGroupItems()
        {
            List<ApprovalGroupItemModel> response = await _db.LoadDataAsync<ApprovalGroupItemModel, dynamic>(_sp.ApprovalGroupItemGetAll,
                                                 null, connectionStringName, true);
            return await AssignUserToApprovalGroupItem(response);
        }

        public async Task<ApprovalGroupItemModel> SelectApprovalGroupItemByCode(string ApprovalGroupMasterCode)
        {
            List<ApprovalGroupItemModel> results = await _db.LoadDataAsync<ApprovalGroupItemModel, dynamic>(_sp.ApprovalGroupItemGet,
                                                new { ApprovalGroupMasterCode }, connectionStringName, true);
            var response = await AssignUserToApprovalGroupItem(results);
            return response.FirstOrDefault();
        }
        public async Task<ApprovalGroupItemModel> SelectApprovalGroupItemByUserId(int UserId)
        {
            List<ApprovalGroupItemModel> results = await _db.LoadDataAsync<ApprovalGroupItemModel, dynamic>(_sp.ApprovalGroupItemGetByUserId,
                                                new { UserId }, connectionStringName, true);
            return results.FirstOrDefault();
        }
        public async Task<int> InsertApprovalGroupItem(ApprovalGroupItemModel model)
        {
            int output = await _db.SaveDataAsync(_sp.ApprovalGroupItemCreate,
                                             new
                                             {
                                                 model.ApprovalGroupMasterCode,
                                                 model.UserId,
                                                 model.Region,
                                                 Status = 1,
                                                 CreatedOn = DateTime.Now,
                                                 CreatedBy = SYSADMIN
                                             }, connectionStringName, true);
            return output;
        }

        public async Task<List<ApprovalGroupMasterModel>> SelectAllApprovalGroupMasters()
        {
            List<ApprovalGroupMasterModel> response = await _db.LoadDataAsync<ApprovalGroupMasterModel, dynamic>(_sp.ApprovalGroupMastersGetAll,
                                                 null, connectionStringName, true);
            return await AssignApprovalGroupItemsToMaster(response);
        }

        public async Task<ApprovalGroupMasterModel> SelectApprovalGroupMasterById(int Id)
        {
            List<ApprovalGroupMasterModel> results = await _db.LoadDataAsync<ApprovalGroupMasterModel, dynamic>(_sp.ApprovalGroupMasterGet,
                                                new { Id }, connectionStringName, true);
            var response = await AssignApprovalGroupItemsToMaster(results);
            return response.FirstOrDefault();
        }

        public async Task<ApprovalGroupMasterModel> SelectApprovalGroupMasterByCode(string Code)
        {
            List<ApprovalGroupMasterModel> results = await _db.LoadDataAsync<ApprovalGroupMasterModel, dynamic>(_sp.ApprovalGroupMasterGetByCode,
                                                new { Code }, connectionStringName, true);
            var response = await AssignApprovalGroupItemsToMaster(results);
            return response.FirstOrDefault();
        }
        public async Task<ApprovalGroupMasterModel> InsertApprovalGroupMaster(ApprovalGroupMasterModel model)
        {
            int output = await _db.SaveDataAsync(_sp.ApprovalGroupMasterCreate,
                                             new
                                             {
                                                 model.Description,
                                                 model.Code,
                                                 Status = 1,
                                                 CreatedOn = DateTime.Now,
                                                 CreatedBy = SYSADMIN
                                             }, connectionStringName, true);

            if (output > 0 && model.ApprovalGroupItems != null)
            {
                foreach (var item in model.ApprovalGroupItems)
                {
                    item.ApprovalGroupMasterCode = model.Code;
                    await InsertApprovalGroupItem(item);
                }
            }
            return await SelectApprovalGroupMasterById(output);
        }

        public async Task<List<WorkFlowItemModel>> SelectAllWorkFlowItems()
        {
            List<WorkFlowItemModel> response = await _db.LoadDataAsync<WorkFlowItemModel, dynamic>(_sp.WorkFlowItemsGetAll,
                                                 null, connectionStringName, true);
            return await AssignApprovalGroupMasterToWorkFlowItem(response);
        }
        public async Task<WorkFlowItemModel> SelectWorkFlowItemById(int Id)
        {
            List<WorkFlowItemModel> output = await _db.LoadDataAsync<WorkFlowItemModel, dynamic>(_sp.WorkFlowItemGet,
              new { Id }, connectionStringName, true);
            var response = await AssignApprovalGroupMasterToWorkFlowItem(output);
            return response.FirstOrDefault();
        }

        public async Task<List<WorkFlowItemModel>> SelectWorkFlowItemByMasterCode(string WorkFlowMasterCode)
        {
            List<WorkFlowItemModel> response = await _db.LoadDataAsync<WorkFlowItemModel, dynamic>(_sp.WorkFlowItemGetByCode,
                                                new { WorkFlowMasterCode }, connectionStringName, true);
            return await AssignApprovalGroupMasterToWorkFlowItem(response);
        }

        public async Task<WorkFlowItemModel> InsertWorkFlowItem(WorkFlowItemModel model, string WorkFlowMasterCode)
        {
            int output = await _db.SaveDataAsync(_sp.WorkFlowItemCreate,
                                             new
                                             {
                                                 model.Description,
                                                 model.Code,
                                                 WorkFlowMasterCode,
                                                 model.ApprovalGroupMasterCode,
                                                 model.CurrentStep,
                                                 model.NextStepSuccess,
                                                 model.NextStepFailure,
                                                 model.ApprovalText,
                                                 Status = 1,
                                                 CreatedOn = DateTime.Now,
                                                 CreatedBy = SYSADMIN
                                             }, connectionStringName, true);
            var response = await SelectWorkFlowItemById(output);
            return response;
        }
        public async Task<WorkFlowItemModel> UpdateWorkFlowItem(WorkFlowItemModel model, string WorkFlowMasterCode)
        {
            int output = await _db.SaveDataAsync(_sp.WorkFlowItemUpdate,
              new
              {
                  model.Description,
                  model.Code,
                  WorkFlowMasterCode,
                  model.ApprovalGroupMasterCode,
                  model.CurrentStep,
                  model.NextStepSuccess,
                  model.NextStepFailure,
                  model.ApprovalText,
                  model.Status,
                  ModifiedOn = DateTime.Now,
                  ModifiedBy = SYSADMIN
              }, connectionStringName, true);
            var response = await SelectWorkFlowItemById(output);
            return response;
        }

        public async Task<List<WorkFlowMasterModel>> SelectAllWorkFlowMasters()
        {
            List<WorkFlowMasterModel> response = await _db.LoadDataAsync<WorkFlowMasterModel, dynamic>(_sp.WorkFlowMasterGetAll,
                                                 null, connectionStringName, true);

            return await AssignWorkFlowItemToMaster(response);
        }
        public async Task<WorkFlowMasterModel> SelectWorkFlowMasterById(int Id)
        {
            List<WorkFlowMasterModel> results = await _db.LoadDataAsync<WorkFlowMasterModel, dynamic>(_sp.WorkFlowMasterGet,
                                                new { Id }, connectionStringName, true);
            var response = await AssignWorkFlowItemToMaster(results);
            return response.FirstOrDefault();
        }

        public async Task<WorkFlowMasterModel> InsertWorkFlowMaster(WorkFlowMasterModel model)
        {
            int output = await _db.SaveDataAsync(_sp.WorkFlowMasterCreate,
                                             new
                                             {
                                                 model.Description,
                                                 model.Code,
                                                 Status = 1,
                                                 CreatedOn = DateTime.Now,
                                                 CreatedBy = SYSADMIN
                                             }, connectionStringName, true);
            if (output > 0)
            {
                foreach (var item in model.WorkFlowItems)
                {
                    await InsertWorkFlowItem(item, model.Code);
                }
                return await SelectWorkFlowMasterById(output);
            }
            return null;
        }
        public async Task<WorkFlowMasterModel> UpdateWorkFlowMaster(WorkFlowMasterModel model)
        {
            int output = await _db.SaveDataAsync(_sp.WorkFlowItemUpdate,
              new
              {
                  model.Description,
                  model.Status,
                  ModifiedOn = DateTime.Now,
                  ModifiedBy = SYSADMIN
              }, connectionStringName, true);
            if (output > 0)
            {
                foreach (var item in model.WorkFlowItems)
                {
                    await UpdateWorkFlowItem(item, model.Code);
                }
                return await SelectWorkFlowMasterById(output);
            }
            return null;
        }
        private async Task<List<ApprovalGroupMasterModel>> AssignApprovalGroupItemsToMaster(List<ApprovalGroupMasterModel> response)
        {
            foreach (ApprovalGroupMasterModel res in response)
            {
                List<ApprovalGroupItemModel> results = await _db.LoadDataAsync<ApprovalGroupItemModel,
                                        dynamic>(_sp.ApprovalGroupItemGetByMasterCode, new { ApprovalGroupMasterCode = res.Code }, connectionStringName, true);
                List<ApprovalGroupItemModel> approvalGroupItems = await AssignUserToApprovalGroupItem(results);
                res.ApprovalGroupItems = approvalGroupItems;
            }
            return response;
        }
        private async Task<List<ApprovalGroupItemModel>> AssignUserToApprovalGroupItem(List<ApprovalGroupItemModel> response)
        {
            foreach (ApprovalGroupItemModel res in response)
            {
                List<UsersModel> users = await _db.LoadDataAsync<UsersModel, dynamic>(_sp.UsersGet,
                                     new { Id = res.UserId }, connectionStringName, true);
                res.UserDetails = users.FirstOrDefault();
            }
            return response;
        }
        private async Task<List<WorkFlowItemModel>> AssignApprovalGroupMasterToWorkFlowItem(List<WorkFlowItemModel> response)
        {
            foreach (WorkFlowItemModel res in response)
            {
                List<ApprovalGroupMasterModel> _results = await _db.LoadDataAsync<ApprovalGroupMasterModel, dynamic>(_sp.ApprovalGroupMasterGetByCode,
                                     new { Code = res.ApprovalGroupMasterCode }, connectionStringName, true);

                List<ApprovalGroupMasterModel> results = await AssignApprovalGroupItemsToMaster(_results);

                res.ApprovalGroupMaster = results.FirstOrDefault();
            }
            return response;
        }
        private async Task<List<WorkFlowMasterModel>> AssignWorkFlowItemToMaster(List<WorkFlowMasterModel> response)
        {
            foreach (WorkFlowMasterModel res in response)
            {
                List<WorkFlowItemModel> _results = await _db.LoadDataAsync<WorkFlowItemModel, dynamic>(_sp.WorkFlowItemGetByCode,
                                     new { WorkFlowMasterCode = res.Code }, connectionStringName, true);

                List<WorkFlowItemModel> results = await AssignApprovalGroupMasterToWorkFlowItem(_results);
                res.WorkFlowItems = results;
            }
            return response;
        }

        public async Task<BudgetRequestModel> InsertBudgetRequest(BudgetRequestModel model)
        {
            var workFlowId = model.WorkFlowMasterId > 0 ? model.WorkFlowMasterId : 1;
            WorkFlowMasterModel workFlowMasterModel = await SelectWorkFlowMasterById(workFlowId);
            WorkFlowItemModel workFlowItemModel = workFlowMasterModel.WorkFlowItems.FirstOrDefault();
            ApprovalGroupMasterModel approvalGroupsMasterModel = workFlowItemModel.ApprovalGroupMaster;
            int CurrentApproverGroup = approvalGroupsMasterModel.Id;
            var provinceData = await NetLocationGet(model.ProvinceCode);
            var districtData = await NetLocationGet(model.DistrictCode);
            var sateliteData = await NetLocationGet(model.SateliteCode);
            var wareHouseData = await NetLocationGet(model.WarehouseCode);

            model.ProvinceName = provinceData.NAME;
            model.DistrictName = districtData.NAME;
            model.SateliteName = sateliteData.NAME;
            model.WarehouseName = wareHouseData.NAME;

            var user = await UsersGet(model.UserId);
            model.Username = user != null ? $"{user.FirstName} {user.LastName}" : SYSADMIN;

            string BRPrefix = $"{model.DistrictName.ToUpper()[0]}/{model.SateliteName.ToUpper()[0]}/{model.CropName.ToUpper()[0]}/";
            var results = await _db.LoadDataAsync<string, dynamic>(_sp.BudgetRequestGetLastRequestCode,
                             new { BRPrefix }, connectionStringName, true);
            string lastReferenceNumber = results.Count == 0 ? $"{BRPrefix}000" : results.FirstOrDefault();
            string numericPart = lastReferenceNumber.Replace(BRPrefix, "");
            int numericValue = int.Parse(numericPart);
            numericValue++;
            string nextNumericPart = numericValue.ToString("D3");
            string nextReferenceNumber = BRPrefix + nextNumericPart;

            model.ReferenceNumber = nextReferenceNumber;
            model.RequestCode = nextReferenceNumber;

            int brId = await _db.SaveDataAsync(_sp.BudgetRequestCreate,
                                       new
                                       {
                                           model.ReferenceNumber,
                                           model.RequestCode,
                                           model.RequestDescription,
                                           model.ProvinceCode,
                                           model.ProvinceName,
                                           model.DistrictCode,
                                           model.DistrictName,
                                           model.SateliteCode,
                                           model.SateliteName,
                                           model.WarehouseCode,
                                           model.WarehouseName,
                                           model.Transporter,
                                           model.ConsumptionRate,
                                           model.Fuel,
                                           model.Distance,
                                           model.TransportCost,
                                           model.CropCode,
                                           model.CropName,
                                           model.Kilograms,
                                           model.PriceType,
                                           model.UnitPrice,
                                           model.CropCost,
                                           model.LineTotal,
                                           model.LineVat,
                                           model.Username,
                                           model.WorkFlowMasterId,
                                           model.UserId,
                                           model.Cashier,
                                           CurrentApproverGroup,
                                           CreatedBy = model.Username,
                                       }, connectionStringName, true);
            if (brId > 0)
            {
                await _db.SaveDataAsync(_sp.BudgetRequestApprovalCreate,
                                         new
                                         {
                                             model.UserId,
                                             model.WorkFlowMasterId,
                                             WorkflowItemId = workFlowItemModel.Id,
                                             WorkFlowStatus = "Awaiting Approval",
                                             BudgetRequestId = brId,
                                             ApprovalGroupId = CurrentApproverGroup,
                                             ApproverName = string.Empty,
                                             DeclinerName = string.Empty,
                                             Reason = string.Empty,
                                             workFlowItemModel.NextStepSuccess,
                                             workFlowItemModel.NextStepFailure,
                                             workFlowItemModel.CurrentStep,
                                             CreatedBy = model.Username,
                                         }, connectionStringName, true);

                /*await _db.SaveDataAsync(_sp.TruckLoadCreate,
                                       new
                                       {
                                           ReferenceNumber = model.ReferenceNumber,
                                           RequestCode = model.RequestCode,
                                           Description = model.RequestDescription,
                                           ProvinceCode = model.ProvinceCode,
                                           ProvinceName = model.ProvinceName,
                                           DistrictCode = model.DistrictCode,
                                           DistrictName = model.DistrictName,
                                           SateliteCode = model.SateliteCode,
                                           SateliteName = model.SateliteName,
                                           LocationCode = model.LocationCode,
                                           LocationName = model.LocationName,
                                           ChiefdomCode = model.ChiefdomCode,
                                           ChiefdomName = model.ChiefdomName,
                                           FSCCode = model.FSCCode,
                                           FSCName = model.FSCName,
                                           Transporter = model.Transporter,
                                           QtyBudget = model.Kilograms,
                                           QtyPurchased = 0,
                                           QtyLoaded = 0,
                                           QtyBalance = 0,
                                           QtyPurchasedBalance = model.Kilograms,
                                           QtyLoadedBalance = model.Kilograms,
                                           CreatedBy = model.Username,
                                           Status = "Pending"
                                       }, connectionStringName, true); */

            }

            if (brId > 0)
            {
                foreach (var item in model.BudgetRequestExpenseModel)
                {
                    await _db.SaveDataAsync(_sp.BudgetRequestExpenseCreate,
                                         new
                                         {
                                             BudgetRequestId = brId,
                                             DSADescription = item.DSADescription,
                                             DSACost = item.DSACost,
                                             CreatedBy = model.Username
                                         }, connectionStringName, true);

                }
            }

            return await SelectBudgetRequestById(brId);

        }

        public async Task<int> InsertBudgetRequestReconciliation(BudgetRequestReconciliationModel model)
        {
            int brId = await _db.SaveDataAsync(_sp.BudgetRequestReconciliationCreate,
                                       new
                                       {
                                           model.ReferenceId,
                                           model.ReferenceNumber,
                                           model.RequestCode,
                                           model.BulkingBags,
                                           model.BulkingQuantity,
                                           model.BulkingVarianceBags,
                                           model.BulkingVarianceQuantity,
                                           model.LoadingBags,
                                           model.LoadingQuantity,
                                           model.LoadingVarianceBags,
                                           model.LoadingVarianceQuantity,
                                           model.CreatedBy,
                                           model.ModifiedBy,
                                           model.CreatedOn,
                                           DateTime.Now,
                                           model.Status
                                       }, connectionStringName, true);

            if (brId > 0)
            {
                // Insert Budget Request Expenses
                if (model.ExpenseModel != null && model.ExpenseModel.Any())
                {
                    foreach (var item in model.ExpenseModel)
                    {
                        await LogActivity("Mobile", "Insert Reconciliation Expense: ", brId.ToString(), "Create Budget Request Reconciliation Expense", item.CreatedBy, JsonConvert.SerializeObject(item));
                        await _db.SaveDataAsync(_sp.BudgetRequestReconciliationExpenseCreate,
                                             new
                                             {
                                                 ReferenceId = brId,
                                                 BudgetRequestCode = model?.RequestCode ?? model?.ReferenceNumber,
                                                 DSADescription = item?.DSADescription ?? "Description",
                                                 DSACost = item?.DSACost ?? 0,
                                                 CreatedBy = item?.CreatedBy ?? model.CreatedBy,
                                                 CreatedOn = item?.CreatedOn ?? model.CreatedOn,
                                                 ModifiedBy = item?.ModifiedBy ?? model.ModifiedBy,
                                                 ModifiedOn = DateTime.Now,
                                                 Status = item.Status
                                             }, connectionStringName, true);

                    }
                } else
                {
                    await _db.SaveDataAsync(_sp.BudgetRequestReconciliationExpenseCreate,
                                         new
                                         {
                                             ReferenceId = brId,
                                             BudgetRequestCode = model.RequestCode,
                                             DSADescription = "Description",
                                             DSACost = 0,
                                             CreatedBy = model.CreatedBy,
                                             CreatedOn = model.CreatedOn,
                                             ModifiedBy = model.ModifiedBy,
                                             ModifiedOn = DateTime.Now,
                                             Status = model.Status
                                         }, connectionStringName, true);
                }
                
            }

            return brId;

        }

        public async Task<BudgetRequestReconciliationModel> SelectBudgetRequestReconciliationById(int Id)
        {
            List<BudgetRequestReconciliationModel> results = await _db.LoadDataAsync<BudgetRequestReconciliationModel, dynamic>(_sp.BudgetRequestReconciliationGet,
                                    new { Id }, connectionStringName, true);
            return results.FirstOrDefault();
        }

        public async Task<BudgetRequestReconciliationModel> BudgetRequestReconciliationCreate(BudgetRequestReconciliationModel model)
        {
            int brId = await _db.SaveDataAsync(_sp.BudgetRequestReconciliationCreate,
                                       new
                                       {
                                           model.ReferenceNumber,
                                           model.RequestCode,
                                           model.ReferenceId,
                                           model.BulkingBags,
                                           model.BulkingQuantity,
                                           model.BulkingVarianceBags,
                                           model.BulkingVarianceQuantity,
                                           model.LoadingBags,
                                           model.LoadingQuantity,
                                           model.LoadingVarianceBags,
                                           model.LoadingVarianceQuantity,
                                           model.CreatedBy,
                                           model.CreatedOn,
                                           model.Status
                                       }, connectionStringName, true);
            if (brId > 0)
            {
                foreach (var item in model.ExpenseModel)
                {
                    await _db.SaveDataAsync(_sp.BudgetRequestReconciliationExpenseCreate,
                                         new
                                         {
                                             ReferenceId = brId,
                                             BudgetRequestCode = model.RequestCode,
                                             DSADescription = item.DSADescription,
                                             DSACost = item.DSACost,
                                             CreatedBy = model.CreatedBy,
                                             CreatedOn = item.CreatedOn
                                         }, connectionStringName, true);

                }
            }

            return await SelectBudgetRequestReconciliationById(brId);

        }

        public async Task<BudgetRequestModel> UpdateBudgetRequest(BudgetRequestModel model)
        {
            var workFlowId = model.WorkFlowMasterId > 0 ? model.WorkFlowMasterId : 1;
            WorkFlowMasterModel workFlowMasterModel = await SelectWorkFlowMasterById(workFlowId);
            WorkFlowItemModel workFlowItemModel = workFlowMasterModel.WorkFlowItems.FirstOrDefault();
            ApprovalGroupMasterModel approvalGroupsMasterModel = workFlowItemModel.ApprovalGroupMaster;
            int CurrentApproverGroup = approvalGroupsMasterModel.Id;
            var provinceData = await NetLocationGet(model.ProvinceCode);
            var districtData = await NetLocationGet(model.DistrictCode);
            var sateliteData = await NetLocationGet(model.SateliteCode);

            model.ProvinceName = provinceData.NAME;
            model.DistrictName = districtData.NAME;
            model.SateliteName = sateliteData.NAME;

            var user = await UsersGet(model.UserId);
            model.Username = user != null ? $"{user.FirstName} {user.LastName}" : SYSADMIN;
            model.RequestCode = model.ReferenceNumber;
            int brId = await _db.SaveDataAsync(_sp.BudgetRequestUpdate,
                                       new
                                       {
                                           model.Id,
                                           model.ReferenceNumber,
                                           model.RequestCode,
                                           model.RequestDescription,
                                           model.ProvinceCode,
                                           model.ProvinceName,
                                           model.DistrictCode,
                                           model.DistrictName,
                                           model.SateliteCode,
                                           model.SateliteName,
                                           model.LocationCode,
                                           model.LocationName,
                                           model.Transporter,
                                           model.ConsumptionRate,
                                           model.Fuel,
                                           model.Distance,
                                           model.TransportCost,
                                           model.CropCode,
                                           model.CropName,
                                           model.Kilograms,
                                           model.PriceType,
                                           model.UnitPrice,
                                           model.CropCost,
                                           model.DSACost1,
                                           model.DSACost2,
                                           model.DSACost3,
                                           model.DSACost4,
                                           model.DSACost5,
                                           model.DSACost1Description,
                                           model.DSACost2Description,
                                           model.DSACost3Description,
                                           model.DSACost4Description,
                                           model.DSACost5Description,
                                           model.LineTotal,
                                           model.LineVat,
                                           model.Username,
                                           model.WorkFlowMasterId,
                                           model.UserId,
                                           CurrentApproverGroup,
                                           ModifiedBy = model.Username,
                                       }, connectionStringName, true);

            await _db.SaveDataAsync(_sp.TruckLoadUpdate,
                                       new
                                       {
                                           ReferenceNumber = model.ReferenceNumber,
                                           RequestCode = model.RequestCode,
                                           Description = model.RequestDescription,
                                           ProvinceCode = model.ProvinceCode,
                                           ProvinceName = model.ProvinceName,
                                           DistrictCode = model.DistrictCode,
                                           DistrictName = model.DistrictName,
                                           SateliteCode = model.SateliteCode,
                                           SateliteName = model.SateliteName,
                                           LocationCode = model.LocationCode,
                                           LocationName = model.LocationName,
                                           ChiefdomCode = model.ChiefdomCode,
                                           ChiefdomName = model.ChiefdomName,
                                           FSCCode = model.FSCCode,
                                           FSCName = model.FSCName,
                                           Transporter = model.Transporter,
                                           QtyBudget = model.Kilograms,
                                           QtyPurchasedBalance = model.Kilograms,
                                           QtyLoadedBalance = model.Kilograms,
                                           CreatedBy = model.Username,
                                           Status = "Pending"
                                       }, connectionStringName, true);

            return await SelectBudgetRequestById(brId);
        }

        public async Task<BudgetRequestRetirementModel> RetireBudgetRequest(BudgetRequestRetirementModel model)
        {
            int brId = await _db.SaveDataAsync(_sp.BudgetRequestRetire,
                                       new
                                       {
                                           BudgetRequestId = model.BudgetRequestId,
                                           RequestCode = model.RequestCode,
                                           ReferenceNumber = model.RequestCode,
                                           Comment = model.Comment,
                                           CreatedBy = model.CreatedBy,
                                           CreatedId = model.UserId,
                                           BudgetTotal = model.BudgetTotal,
                                           RetiredTotal = model.RetiredTotal,
                                           VarianceTotal = model.VarianceTotal,
                                           CropCost = model.CropCost,
                                           TransportCost = model.TransportCost,
                                       }, connectionStringName, true);
            if (brId > 0)
            {
                await _db.SaveDataAsync(_sp.BudgetRequestApprovalCreate,
                                         new
                                         {
                                             model.UserId,
                                             model.WorkFlowMasterId,
                                             WorkflowItemId = 0,
                                             WorkFlowStatus = "Retired",
                                             BudgetRequestId = model.BudgetRequestId,
                                             ApprovalGroupId = 0,
                                             ApproverName = string.Empty,
                                             DeclinerName = string.Empty,
                                             Reason = string.Empty,
                                             NextStepSuccess = 0,
                                             NextStepFailure = 0,
                                             CurrentStep = 0,
                                             CreatedBy = model.CreatedBy,
                                         }, connectionStringName, true);

                foreach (var item in model.BudgetRequestRetirementExpenseModel)
                {
                    await _db.SaveDataAsync(_sp.BudgetRequestRetirementExpenseCreate,
                                         new
                                         {
                                             BudgetRequestId = brId,
                                             DSADescription = item.DSADescription,
                                             DSACost = item.DSACost,
                                             CreatedBy = model.CreatedBy
                                         }, connectionStringName, true);

                }
            }

            return model;

        }

        public async Task<BudgetRequestModel> AssignBudgetRequest(BudgetRequestModel model)
        {
            var brtList = await SelectBudgetRequestApprovalByBrId(model.Id);
            BudgetRequestApprovalModel brtModel = brtList.LastOrDefault(brt => brt.Status = true);

            return await SelectBudgetRequestById(model.Id);
        }

        public async Task<BudgetRequestModel> ApproveBudgetRequest(BudgetRequestModel model, ApproverModel approver)
        {
            var brtList = await SelectBudgetRequestApprovalByBrId(model.Id);
            BudgetRequestApprovalModel brtModel = brtList.LastOrDefault(brt => brt.Status = true);

            var currentStep = brtModel.CurrentStep;
            var nextStepSuccess = brtModel.NextStepSuccess;

            WorkFlowMasterModel wfmModel = await SelectWorkFlowMasterById(model.WorkFlowMasterId);

            WorkFlowItemModel currentWfiModel = wfmModel.WorkFlowItems
              .FirstOrDefault(wfi => wfi.WorkFlowMasterCode == wfmModel.Code &&
                                     wfi.CurrentStep == currentStep);

            WorkFlowItemModel nextWfiModel = wfmModel.WorkFlowItems
              .FirstOrDefault(wfi => wfi.WorkFlowMasterCode == wfmModel.Code &&
                                     wfi.CurrentStep == nextStepSuccess);

            bool completed = nextWfiModel == null || nextWfiModel.CurrentStep == 0;

            var currentApproverGroup = nextWfiModel == null ? 0 : nextWfiModel.ApprovalGroupMaster?.Id;

            await _db.SaveDataAsync(_sp.BudgetRequestApprove,
                                           new
                                           {
                                               model.Id,
                                               WorkFlowStatus = currentWfiModel.ApprovalText,
                                               CurrentApproverGroup = currentApproverGroup,
                                               ModifiedBy = approver.ApproverName
                                           }, connectionStringName, true);

            await _db.SaveDataAsync(_sp.BudgetRequestApprovalUpdate,
                                             new
                                             {
                                                 brtModel.Id,
                                                 approver.ApproverName,
                                                 DeclinerName = string.Empty,
                                                 brtModel.Reason,
                                                 Status = false,
                                                 ModifiedBy = approver.ApproverName
                                             }, connectionStringName, true);

            var insertBrtId = await _db.SaveDataAsync(_sp.BudgetRequestApprovalCreate,
                                             new
                                             {
                                                 model.UserId,
                                                 BudgetRequestId = model.Id,
                                                 model.WorkFlowMasterId,
                                                 WorkFlowStatus = currentWfiModel.ApprovalText,
                                                 WorkflowItemId = completed ? 0 : nextWfiModel.Id,
                                                 ApprovalGroupId = currentApproverGroup,
                                                 NextStepSuccess = completed ? 0 : nextWfiModel.NextStepSuccess,
                                                 NextStepFailure = completed ? 0 : nextWfiModel.NextStepFailure,
                                                 CurrentStep = completed ? 0 : nextWfiModel.CurrentStep,
                                                 approver.ApproverName,
                                                 Reason = approver.Comment,
                                                 DeclinerName = string.Empty,
                                                 CreatedBy = approver.ApproverName,
                                             }, connectionStringName, true);

            model = await SelectBudgetRequestById(model.Id);
            //send message to the approver
            var message = "Thank you for approving the Budget Request " +
                          $"with Reference Number {model.ReferenceNumber}, see details below:";

            var name = approver.ApproverName;
            var email = approver.EmailAddress;
            string subject = "Budget Request Approval";
            //await EmailProcessor.SendPurchaseRequisitionEmailAsync(email, name, message, subject, model, _es);

            UsersModel creator = await UsersGet(model.UserId);
            message = "Your Budget Request with Reference Number " +
                      $"{model.ReferenceNumber} has been approved by {name}, see details below:";

            name = $"{creator.FirstName} {creator.LastName}";
            email = creator.Email;
            //await EmailProcessor.SendPurchaseRequisitionEmailAsync(email, name, message, subject, model, _es);

            return await SelectBudgetRequestById(model.Id);
        }
        public async Task<BudgetRequestModel> DeclineBudgetRequest(BudgetRequestModel model, ApproverModel approver)
        {
            var brtList = await SelectBudgetRequestApprovalByBrId(model.Id);
            BudgetRequestApprovalModel brtModel = brtList.LastOrDefault(brt => brt.Status = true);

            var currentStep = brtModel.CurrentStep;


            WorkFlowMasterModel wfmModel = await SelectWorkFlowMasterById(model.WorkFlowMasterId);

            WorkFlowItemModel currentWfiModel = wfmModel.WorkFlowItems
              .FirstOrDefault(wfi => wfi.WorkFlowMasterCode == wfmModel.Code &&
                                     wfi.CurrentStep == currentStep);

            await _db.SaveDataAsync(_sp.BudgetRequestApprove,
                                           new
                                           {
                                               model.Id,
                                               WorkFlowStatus = currentWfiModel.RejectedText,
                                               CurrentApproverGroup = 0,
                                               ModifiedBy = approver.ApproverName
                                           }, connectionStringName, true);

            await _db.SaveDataAsync(_sp.BudgetRequestApprovalUpdate,
                                             new
                                             {
                                                 brtModel.Id,
                                                 ApproverName = string.Empty,
                                                 DeclinerName = approver.ApproverName,
                                                 reason = approver.Comment,
                                                 Status = false,
                                                 ModifiedBy = approver.ApproverName,
                                             }, connectionStringName, true);

            var insertBrtId = await _db.SaveDataAsync(_sp.BudgetRequestApprovalCreate,
                                             new
                                             {
                                                 model.UserId,
                                                 BudgetRequestId = model.Id,
                                                 model.WorkFlowMasterId,
                                                 WorkFlowStatus = currentWfiModel.RejectedText,
                                                 WorkflowItemId = 0,
                                                 ApprovalGroupId = 0,
                                                 NextStepSuccess = 0,
                                                 NextStepFailure = 0,
                                                 CurrentStep = 0,
                                                 ApproverName = string.Empty,
                                                 DeclinerName = approver.ApproverName,
                                                 reason = approver.Comment,
                                                 CreatedBy = approver.ApproverName,
                                             }, connectionStringName, true);

            model = await SelectBudgetRequestById(model.Id);
            var message = "Thank you for your response towards Budget Request " +
                          $"with Reference Number {model.ReferenceNumber}, see details below:";

            var name = approver.ApproverName;
            var email = approver.EmailAddress;
            string subject = "Budget Request Approval";
            //await EmailProcessor.SendPurchaseRequisitionEmailAsync(email, name, message, subject, model, _es);

            UsersModel creator = await UsersGet(model.UserId);
            message = "Your Budget Request with Reference Number " +
                      $"{model.ReferenceNumber} has been rejected by {name}, see details below:";

            name = $"{creator.FirstName} {creator.LastName}";
            email = creator.Email;
            //await EmailProcessor.SendPurchaseRequisitionEmailAsync(email, name, message, subject, model, _es);

            return await SelectBudgetRequestById(model.Id);
        }
        public async Task<List<BudgetRequestModel>> SelectAllBudgetRequest(string location, string status, int page)
        {
            List<BudgetRequestModel> results = await _db.LoadDataAsync<BudgetRequestModel, dynamic>(_sp.BudgetRequestsGetAll,
                              new
                              {
                                  Location = location,
                                  Status = status,
                                  Page = page
                              }, connectionStringName, true);
            // Deserialize each BudgetRequestExpenseModelJson into a list of BudgetRequestExpenseModel
            foreach (var request in results)
            {
                if (!string.IsNullOrEmpty(request.BudgetRequestExpenseModelJson))
                {
                    request.BudgetRequestExpenseModel = DeserializeBudgetRequestExpenseModelList(request.BudgetRequestExpenseModelJson);
                }
                else
                {
                    request.BudgetRequestExpenseModel = new List<BudgetRequestExpenseModel>(); // Ensure it's not null
                }
            }
            var response = await AssignBudgetRequestChildElements(results);
            return response;
        }

        public async Task<List<BudgetRequestModel>> SelectAllBudgetRequestFiltered(TransactionFilter model)
        {
            List<BudgetRequestModel> results = await _db.LoadDataAsync<BudgetRequestModel, dynamic>(_sp.BudgetRequestsGetAllFiltered,
                              new
                              {
                                shouldFilter = model.shouldFilter,
                                dateFilter = model.dateFilter,
                                budgetFilter = model.budgetFilter,
                                locationFilter = model.locationFilter,
                                cropFilter = model.cropFilter,
                                crop = model.crop,
                                startIndex = model.StartIndex,
                                batchSize = model.BatchSize,
                                startDate = model.StartDate,
                                endDate = model.EndDate,
                                location = model.location,
                                budget = model.budget,
                                status = model.Status
                              }, connectionStringName, true);
            // Deserialize each BudgetRequestExpenseModelJson into a list of BudgetRequestExpenseModel
            foreach (var request in results)
            {
                if (!string.IsNullOrEmpty(request.BudgetRequestExpenseModelJson))
                {
                    request.BudgetRequestExpenseModel = DeserializeBudgetRequestExpenseModelList(request.BudgetRequestExpenseModelJson);
                }
                else
                {
                    request.BudgetRequestExpenseModel = new List<BudgetRequestExpenseModel>(); // Ensure it's not null
                }
            }
            var response = await AssignBudgetRequestChildElements(results);

            return response;
        }

        public async Task<List<BudgetRequestModel>> SelectAllBudgetRequestRegionalFiltered(TransactionFilter model)
        {
            List<BudgetRequestModel> results = await _db.LoadDataAsync<BudgetRequestModel, dynamic>(_sp.BudgetRequestsGetAllRegionalFiltered,
                              new
                              {
                                  shouldFilter = model.shouldFilter,
                                dateFilter = model.dateFilter,
                                budgetFilter = model.budgetFilter,
                                locationFilter = model.locationFilter,
                                cropFilter = model.cropFilter,
                                crop = model.crop,
                                startIndex = model.StartIndex,
                                batchSize = model.BatchSize,
                                startDate = model.StartDate,
                                endDate = model.EndDate,
                                location = model.location,
                                budget = model.budget,
                                status = model.Status
                              }, connectionStringName, true);
            // Deserialize each BudgetRequestExpenseModelJson into a list of BudgetRequestExpenseModel
            foreach (var request in results)
            {
                if (!string.IsNullOrEmpty(request.BudgetRequestExpenseModelJson))
                {
                    request.BudgetRequestExpenseModel = DeserializeBudgetRequestExpenseModelList(request.BudgetRequestExpenseModelJson);
                }
                else
                {
                    request.BudgetRequestExpenseModel = new List<BudgetRequestExpenseModel>(); // Ensure it's not null
                }
            }
            var response = await AssignBudgetRequestChildElements(results);
            return response;
        }

        public async Task<List<BudgetRequestModel>> SelectAllBudgetRequestRegional(string location, string status, int page)
        {
            List<BudgetRequestModel> results = await _db.LoadDataAsync<BudgetRequestModel, dynamic>(_sp.BudgetRequestsGetAllRegional,
                              new
                              {
                                  Location = location,
                                  Status = status,
                                  Page = page
                              }, connectionStringName, true);
            // Deserialize each BudgetRequestExpenseModelJson into a list of BudgetRequestExpenseModel
            foreach (var request in results)
            {
                if (!string.IsNullOrEmpty(request.BudgetRequestExpenseModelJson))
                {
                    request.BudgetRequestExpenseModel = DeserializeBudgetRequestExpenseModelList(request.BudgetRequestExpenseModelJson);
                }
                else
                {
                    request.BudgetRequestExpenseModel = new List<BudgetRequestExpenseModel>(); // Ensure it's not null
                }
            }
            var response = await AssignBudgetRequestChildElements(results);
            return response;
        }

        public async Task<List<BudgetRequestModel>> SelectAllBudgetRequestGlobalFiltered(TransactionFilter model)
        {
            List<BudgetRequestModel> results = await _db.LoadDataAsync<BudgetRequestModel, dynamic>(_sp.BudgetRequestsGetAllGlobalFiltered,
                              new
                              {
                                shouldFilter = model.shouldFilter,
                                dateFilter = model.dateFilter,
                                budgetFilter = model.budgetFilter,
                                locationFilter = model.locationFilter,
                                cropFilter = model.cropFilter,
                                crop = model.crop,
                                startIndex = model.StartIndex,
                                batchSize = model.BatchSize,
                                startDate = model.StartDate,
                                endDate = model.EndDate,
                                location = model.location,
                                budget = model.budget,
                                status = model.Status
                              }, connectionStringName, true);
            // Deserialize each BudgetRequestExpenseModelJson into a list of BudgetRequestExpenseModel
            foreach (var request in results)
            {
                if (!string.IsNullOrEmpty(request.BudgetRequestExpenseModelJson))
                {
                    request.BudgetRequestExpenseModel = DeserializeBudgetRequestExpenseModelList(request.BudgetRequestExpenseModelJson);
                }
                else
                {
                    request.BudgetRequestExpenseModel = new List<BudgetRequestExpenseModel>(); // Ensure it's not null
                }
            }
            var response = await AssignBudgetRequestChildElements(results);
            return response;
        }

        public async Task<List<BudgetRequestModel>> SelectAllBudgetRequestGlobal()
        {
            List<BudgetRequestModel> results = await _db.LoadDataAsync<BudgetRequestModel, dynamic>(_sp.BudgetRequestsGetAllGlobal,
                              new
                              {

                              }, connectionStringName, true);
            // Deserialize each BudgetRequestExpenseModelJson into a list of BudgetRequestExpenseModel
            foreach (var request in results)
            {
                if (!string.IsNullOrEmpty(request.BudgetRequestExpenseModelJson))
                {
                    request.BudgetRequestExpenseModel = DeserializeBudgetRequestExpenseModelList(request.BudgetRequestExpenseModelJson);
                }
                else
                {
                    request.BudgetRequestExpenseModel = new List<BudgetRequestExpenseModel>(); // Ensure it's not null
                }
            }
            var response = await AssignBudgetRequestChildElements(results);
            return response;
        }

        public async Task<List<BudgetRequestModel>> SelectPendingBudgetRequest(string location, int page)
        {
            List<BudgetRequestModel> results = await _db.LoadDataAsync<BudgetRequestModel, dynamic>(_sp.BudgetRequestsGetPending,
                              new
                              {
                                  Location = location,
                                  Page = page
                              }, connectionStringName, true);
            var response = await AssignBudgetRequestChildElements(results);
            return response;
        }

        public async Task<BudgetRequestModel> SelectBudgetRequestsReconcile(string id)
        {
            List<BudgetRequestModel> results = await _db.LoadDataAsync<BudgetRequestModel, dynamic>(_sp.BudgetRequestsGetReconcile,
                              new
                              {
                                  Id = id
                              }, connectionStringName, true);
            results.FirstOrDefault().BRNList = await GRNGetByBudget(id);

            return results.FirstOrDefault();
        }

        public async Task<List<BudgetRequestModel>> GetAllBudgetRequest(String location, int page = 1, int rowCount = 250, int cashierId = 0)
        {
            List<BudgetRequestModel> results = await _db.LoadDataAsync<BudgetRequestModel, dynamic>(_sp.GetAllBudgetRequests,
                              new
                              {
                                  Location = location,
                                  Page = page,
                                  rowCount = rowCount,
                                  CashierId = cashierId
                              },
                              connectionStringName, true);

            // Deserialize each BudgetRequestExpenseModelJson into a list of BudgetRequestExpenseModel
            foreach (var request in results)
            {
                if (!string.IsNullOrEmpty(request.BudgetRequestExpenseModelJson))
                {
                    request.BudgetRequestExpenseModel = DeserializeBudgetRequestExpenseModelList(request.BudgetRequestExpenseModelJson);
                }
                else
                {
                    request.BudgetRequestExpenseModel = new List<BudgetRequestExpenseModel>(); // Ensure it's not null
                }
            }

            return results;
        }

        public async Task<List<BudgetRequestTypeModel>> BudgetRequestTypeGetAll()
        {
            List<BudgetRequestTypeModel> results = await _db.LoadDataAsync<BudgetRequestTypeModel, dynamic>(_sp.BudgetRequestTypeGetAll,
                              new
                              {
                                  
                              },
                              connectionStringName, true);

            return results;
        }

        public async Task<List<BudgetRequestRetirementModel>> SelectBudgetRequestsForRetirement(string code)
        {
            List<BudgetRequestRetirementModel> results = await _db.LoadDataAsync<BudgetRequestRetirementModel, dynamic>(_sp.GetAllBudgetRequestRetirements,
                              new
                              {
                                  Code = code
                              },
                              connectionStringName, true);

            // Deserialize each BudgetRequestExpenseModelJson into a list of BudgetRequestExpenseModel
            foreach (var request in results)
            {
                if (!string.IsNullOrEmpty(request.BudgetRequestExpenseModelJson))
                {
                    request.BudgetRequestExpenseModel = DeserializeBudgetRequestExpenseModelList(request.BudgetRequestExpenseModelJson);
                }
                else
                {
                    request.BudgetRequestExpenseModel = new List<BudgetRequestExpenseModel>(); // Ensure it's not null
                }
            }

            foreach (var request in results)
            {
                if (!string.IsNullOrEmpty(request.GoodsReceivedNoteModelJson))
                {
                    request.GoodsReceivedNoteModel = DeserializeGoodsReceivedNoteModelList(request.GoodsReceivedNoteModelJson);
                }
                else
                {
                    request.GoodsReceivedNoteModel = new List<GRNModel>(); // Ensure it's not null
                }
            }

            foreach (var request in results)
            {
                if (!string.IsNullOrEmpty(request.BudgetRequestAdjustmentModelJson))
                {
                    request.BudgetRequestAdjustmentModel = DeserializeBudgetRequestAdjustmentModelList(request.BudgetRequestAdjustmentModelJson);
                }
                else
                {
                    request.BudgetRequestAdjustmentModel = new List<BudgetRequestRetirementAdjustmentModel>(); // Ensure it's not null
                }
            }

            foreach (var request in results)
            {
                if (!string.IsNullOrEmpty(request.BudgetRequestReconciliationModelJson))
                {
                    request.BudgetRequestReconciliationModel = DeserializeBudgetRequestReconciliationModelList(request.BudgetRequestReconciliationModelJson);
                }
                else
                {
                    request.BudgetRequestReconciliationModel = new List<BudgetRequestRetirementReconciliationModel>(); // Ensure it's not null
                }
            }

            return results;
        }

        public async Task<List<BudgetRequestReconciliationModel>> BudgetRequestsReconciliationGetByLocation(string location, int page = 1, int rowCount = 250, int cashierId = 0)
        {
            List<BudgetRequestReconciliationModel> results = await _db.LoadDataAsync<BudgetRequestReconciliationModel, dynamic>(_sp.BudgetRequestsReconciliationGetByLocation,
                              new
                              {
                                  Location = location,
                                  Page = page,
                                  rowCount = rowCount,
                                  CashierId = cashierId
                              },
                              connectionStringName, true);

            // Deserialize each BudgetRequestExpenseModelJson into a list of BudgetRequestExpenseModel
            foreach (var request in results)
            {
                if (!string.IsNullOrEmpty(request.ExpenseModelJson))
                {
                    request.ExpenseModel = DeserializeExpenseModelList(request.ExpenseModelJson);
                }
                else
                {
                    request.ExpenseModel = new List<ExpenseModel>(); // Ensure it's not null
                }
            }

            return results;
        }

        // Helper method to deserialize JSON list
        private List<BudgetRequestExpenseModel> DeserializeBudgetRequestExpenseModelList(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return new List<BudgetRequestExpenseModel>();

            try
            {
                return JsonConvert.DeserializeObject<List<BudgetRequestExpenseModel>>(json);
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"Error deserializing JSON: {ex.Message}");
                return new List<BudgetRequestExpenseModel>();
            }
        }

        private List<BudgetRequestProcurementModel> DeserializeBudgetRequestProcurementModelList(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return new List<BudgetRequestProcurementModel>();

            try
            {
                return JsonConvert.DeserializeObject<List<BudgetRequestProcurementModel>>(json);
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"Error deserializing JSON: {ex.Message}");
                return new List<BudgetRequestProcurementModel>();
            }
        }

        private List<GRNModel> DeserializeGoodsReceivedNoteModelList(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return new List<GRNModel>();

            try
            {
                return JsonConvert.DeserializeObject<List<GRNModel>>(json);
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"Error deserializing JSON: {ex.Message}");
                return new List<GRNModel>();
            }
        }

        private List<BudgetRequestRetirementAdjustmentModel> DeserializeBudgetRequestAdjustmentModelList(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return new List<BudgetRequestRetirementAdjustmentModel>();

            try
            {
                return JsonConvert.DeserializeObject<List<BudgetRequestRetirementAdjustmentModel>>(json);
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"Error deserializing JSON: {ex.Message}");
                return new List<BudgetRequestRetirementAdjustmentModel>();
            }
        }

        private List<BudgetRequestRetirementReconciliationModel> DeserializeBudgetRequestReconciliationModelList(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return new List<BudgetRequestRetirementReconciliationModel>();

            try
            {
                return JsonConvert.DeserializeObject<List<BudgetRequestRetirementReconciliationModel>>(json);
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"Error deserializing JSON: {ex.Message}");
                return new List<BudgetRequestRetirementReconciliationModel>();
            }
        }

        //private List<ExpenseModel> DeserializeExpenseModelList(string json)
        //{
        //    if (string.IsNullOrWhiteSpace(json))
        //        return new List<ExpenseModel>();

        //    try
        //    {
        //        return JsonConvert.DeserializeObject<List<ExpenseModel>>(json);
        //    }
        //    catch (JsonException ex)
        //    {
        //        Console.WriteLine($"Error deserializing JSON: {ex.Message}");
        //        return new List<ExpenseModel>();
        //    }
        //}

        public async Task<List<BudgetRequestReconciliationModel>> GetAllBudgetRequestReconciliation(string location, int page = 1, int rowCount = 250, int cashierId = 0)
        {
            List<BudgetRequestReconciliationModel> results = await _db.LoadDataAsync<BudgetRequestReconciliationModel, dynamic>(_sp.GetAllBudgetRequestReconciliations,
                              new
                              {
                                  Location = location,
                                  Page = page,
                                  rowCount = rowCount,
                                  CashierId = cashierId
                              },
                              connectionStringName, true);
            // Deserialize each BudgetRequestExpenseModelJson into a list of BudgetRequestExpenseModel
            foreach (var request in results)
            {
                if (!string.IsNullOrEmpty(request.ExpenseModelJson))
                {
                    request.ExpenseModel = DeserializeExpenseModelList(request.ExpenseModelJson);
                }
                else
                {
                    request.ExpenseModel = new List<ExpenseModel>(); // Ensure it's not null
                }
            }

            return results;
        }

        // Helper method to deserialize JSON list
        private List<ExpenseModel> DeserializeExpenseModelList(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return new List<ExpenseModel>();

            try
            {
                return JsonConvert.DeserializeObject<List<ExpenseModel>>(json);
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"Error deserializing JSON: {ex.Message}");
                return new List<ExpenseModel>();
            }
        }

        public async Task<List<BudgetRequestModel>> GetAllBudgetRequestReport(String location, String filterBy)
        {
            List<BudgetRequestModel> results = await _db.LoadDataAsync<BudgetRequestModel, dynamic>(_sp.GetAllBudgetRequestsReport,
                              new
                              {
                                  Location = location,
                                  FilterBy = filterBy
                              },
                              connectionStringName, true);
            return results;
        }

        public async Task<List<ProcurementIndicator>> GetAllProcurementReport()
        {
            List<ProcurementIndicator> results = await _db.LoadDataAsync<ProcurementIndicator, dynamic>(_sp.GetAllProcurementIndicatorsReport,
                              new
                              { },
                              connectionStringName, true);
            return results;
        }

        public async Task<List<FarmerIndicator>> GetAllFarmerIndicatorsReport()
        {
            List<FarmerIndicator> results = await _db.LoadDataAsync<FarmerIndicator, dynamic>(_sp.GetAllFarmerIndicatorsReport,
                              new
                              { },
                              connectionStringName, true);
            return results;
        }

        public async Task<List<BudgetRequestModel>> GetAllBudgetRequestVarianceReport()
        {
            List<BudgetRequestModel> results = await _db.LoadDataAsync<BudgetRequestModel, dynamic>(_sp.GetAllBudgetRequestsVarianceReport,
                              new
                              { },
                              connectionStringName, true);
            return results;
        }

        public async Task<List<TruckLoadModel>> GetAllTruckLoads(String location, int page = 1, int rowCount = 250)
        {
            List<TruckLoadModel> results = await _db.LoadDataAsync<TruckLoadModel, dynamic>(_sp.GetAllTruckLoads,
                              new
                              {
                                  Location = location,
                                  Page = page,
                                  rowCount = rowCount
                              },
                              connectionStringName, true);
            return results;
        }

        public async Task<List<BudgetRequestRetirementModel>> SelectBudgetRetirementList(string code, int userId)
        {
            List<BudgetRequestRetirementModel> results = await _db.LoadDataAsync<BudgetRequestRetirementModel, dynamic>(_sp.BudgetRequestRetirementList,
                              new
                              {
                                  Code = code,
                                  UserId = userId
                              },
                              connectionStringName, true);

            // Deserialize each BudgetRequestExpenseModelJson into a list of BudgetRequestExpenseModel
            foreach (var request in results)
            {
                if (!string.IsNullOrEmpty(request.BudgetRequestRetirementExpenseModelJson))
                {
                    request.BudgetRequestRetirementExpenseModel = DeserializeBudgetRequestExpenseModelList(request.BudgetRequestRetirementExpenseModelJson);
                }
                else
                {
                    request.BudgetRequestRetirementExpenseModel = new List<BudgetRequestExpenseModel>(); // Ensure it's not null
                }
            }

            return results;
        }

        public async Task<List<BudgetRequestRetirementModel>> SelectBudgetRetirementListFiltered(TransactionFilter model)
        {
            List<BudgetRequestRetirementModel> results = await _db.LoadDataAsync<BudgetRequestRetirementModel, dynamic>(_sp.BudgetRequestRetirementListFiltered,
                              new
                              {
                                    shouldFilter = model.shouldFilter,
                                    dateFilter = model.dateFilter,
                                    budgetFilter = model.budgetFilter,
                                    startIndex = model.StartIndex,
                                    batchSize = model.BatchSize,
                                    startDate = model.StartDate,
                                    endDate = model.EndDate,
                                    budget = model.budget,
                                    status = model.Status
                              },
                              connectionStringName, true);

            // Deserialize each BudgetRequestExpenseModelJson into a list of BudgetRequestExpenseModel
            foreach (var request in results)
            {
                if (!string.IsNullOrEmpty(request.BudgetRequestRetirementExpenseModelJson))
                {
                    request.BudgetRequestRetirementExpenseModel = DeserializeBudgetRequestExpenseModelList(request.BudgetRequestRetirementExpenseModelJson);
                }
                else
                {
                    request.BudgetRequestRetirementExpenseModel = new List<BudgetRequestExpenseModel>(); // Ensure it's not null
                }
            }

            return results;
        }

        public async Task<List<BudgetRequestAdjustmentModel>> SelectBudgetAdjustmentsList(string code)
        {
            List<BudgetRequestAdjustmentModel> results = await _db.LoadDataAsync<BudgetRequestAdjustmentModel, dynamic>(_sp.BudgetRequestAdjustmentList,
                              new
                              {
                                  Code = code
                              },
                              connectionStringName, true);

            // Deserialize each BudgetRequestExpenseModelJson into a list of BudgetRequestExpenseModel
            foreach (var request in results)
            {
                if (!string.IsNullOrEmpty(request.BudgetRequestAdjustmentItemJson))
                {
                    request.BudgetRequestAdjustmentItemModel = DeserializeBudgetRequestAdjustmentExpenseModelList(request.BudgetRequestAdjustmentItemJson);
                }
                else
                {
                    request.BudgetRequestAdjustmentItemModel = new List<BudgetRequestAdjustmentItemModel>(); // Ensure it's not null
                }
            }

            return results;
        }

        public async Task<List<BudgetRequestAdjustmentModel>> SelectBudgetAdjustmentsListFiltered(TransactionFilter model)
        {
            List<BudgetRequestAdjustmentModel> results = await _db.LoadDataAsync<BudgetRequestAdjustmentModel, dynamic>(_sp.BudgetRequestAdjustmentListFiltered,
                              new
                              {
                                  shouldFilter = model.shouldFilter,
                                dateFilter = model.dateFilter,
                                budgetFilter = model.budgetFilter,
                                startIndex = model.StartIndex,
                                batchSize = model.BatchSize,
                                startDate = model.StartDate,
                                endDate = model.EndDate,
                                budget = model.budget,
                                status = model.Status
                              },
                              connectionStringName, true);

            // Deserialize each BudgetRequestExpenseModelJson into a list of BudgetRequestExpenseModel
            foreach (var request in results)
            {
                if (!string.IsNullOrEmpty(request.BudgetRequestAdjustmentItemJson))
                {
                    request.BudgetRequestAdjustmentItemModel = DeserializeBudgetRequestAdjustmentExpenseModelList(request.BudgetRequestAdjustmentItemJson);
                }
                else
                {
                    request.BudgetRequestAdjustmentItemModel = new List<BudgetRequestAdjustmentItemModel>(); // Ensure it's not null
                }
            }

            return results;
        }

        private List<BudgetRequestAdjustmentItemModel> DeserializeBudgetRequestAdjustmentExpenseModelList(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return new List<BudgetRequestAdjustmentItemModel>();

            try
            {
                return JsonConvert.DeserializeObject<List<BudgetRequestAdjustmentItemModel>>(json);
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"Error deserializing JSON: {ex.Message}");
                return new List<BudgetRequestAdjustmentItemModel>();
            }
        }

        public async Task<BudgetRequestModel> SelectBudgetRequestById(int Id)
        {
            List<BudgetRequestModel> results = await _db.LoadDataAsync<BudgetRequestModel, dynamic>(_sp.BudgetRequestGet,
                                    new { Id }, connectionStringName, true);
            // Deserialize each BudgetRequestExpenseModelJson into a list of BudgetRequestExpenseModel
            foreach (var request in results)
            {
                if (!string.IsNullOrEmpty(request.BudgetRequestExpenseModelJson))
                {
                    request.BudgetRequestExpenseModel = DeserializeBudgetRequestExpenseModelList(request.BudgetRequestExpenseModelJson);
                }
                else
                {
                    request.BudgetRequestExpenseModel = new List<BudgetRequestExpenseModel>(); // Ensure it's not null
                }

                if (!string.IsNullOrEmpty(request.BudgetRequestProcurementModelJson))
                {
                    request.BudgetRequestProcurementModel = DeserializeBudgetRequestProcurementModelList(request.BudgetRequestProcurementModelJson);
                }
                else
                {
                    request.BudgetRequestProcurementModel = new List<BudgetRequestProcurementModel>(); // Ensure it's not null
                }
            }
            var response = await AssignBudgetRequestChildElements(results);
            return response.FirstOrDefault();
        }

        public async Task<BudgetRequestModel> SelectBudgetRequestByReference(string ReferenceNumber)
        {
            List<BudgetRequestModel> results = await _db.LoadDataAsync<BudgetRequestModel, dynamic>(_sp.BudgetRequestGetByReference,
                new { ReferenceNumber }, connectionStringName, true);
            var response = await AssignBudgetRequestChildElements(results);
            return response.FirstOrDefault();
        }

        public async Task<BudgetRequestModel> SelectBudgetRequestByReferences(string ReferenceNumber)
        {
            List<BudgetRequestModel> results = await _db.LoadDataAsync<BudgetRequestModel, dynamic>(_sp.BudgetRequestGetByReference,
                new { ReferenceNumber }, connectionStringName, true);
            //var response = await AssignBudgetRequestChildElements(results);
            return results.FirstOrDefault();
        }

        public async Task<string> SelectNextBudgetRequestCode()
        {
            List<string> response = await _db.LoadDataAsync<string, dynamic>(_sp.BudgetRequestGetLastRequestCode,
                                    null, connectionStringName, true);
            string refPrefix = "BRQ";
            string lastReferenceNumber = response.Count == 0 ? $"{refPrefix}-00000" : response.FirstOrDefault();
            string numericPart = lastReferenceNumber.Replace(refPrefix, "");
            int numericValue = int.Parse(numericPart);
            numericValue++;
            string nextNumericPart = numericValue.ToString("D5");
            return refPrefix + nextNumericPart;
        }
        public async Task<BudgetRequestApprovalModel> SelectBudgetRequestApprovalById(int Id)
        {
            List<BudgetRequestApprovalModel> response = await _db.LoadDataAsync<BudgetRequestApprovalModel, dynamic>(_sp.BudgetRequestApprovalGet,
                                          new { Id }, connectionStringName, true);
            return response.FirstOrDefault();
        }
        public async Task<List<BudgetRequestApprovalModel>> SelectBudgetRequestApprovalByBrId(int BudgetRequestId)
        {
            List<BudgetRequestApprovalModel> response = await _db.LoadDataAsync<BudgetRequestApprovalModel, dynamic>(_sp.BudgetRequestApprovalGetByBrId,
                                          new { BudgetRequestId }, connectionStringName, true);
            return response;
        }

        public async Task<List<BudgetRequestApprovalModel>> SelectAllBudgetRequestApproval()
        {
            List<BudgetRequestApprovalModel> response = await _db.LoadDataAsync<BudgetRequestApprovalModel, dynamic>(_sp.BudgetRequestApprovalsGetAll,
                                           null, connectionStringName, true);
            return response;
        }
        public async Task BudgetRequestsAutoApproval()
        {
            var autoApprovedBudgetRequests = await GetAutoApprovedBudgetRequestsFromDatabase();
            foreach (var budgetRequest in autoApprovedBudgetRequests)
            {
                BackgroundJob.Enqueue(() => LogAutoApprovedBudgetRequest(budgetRequest));
            }
        }

        public async Task<List<BudgetRequestModel>> GetAutoApprovedBudgetRequestsFromDatabase()
        {
            var response = await _db.LoadDataAsync<BudgetRequestModel, dynamic>(_sp.BudgetRequestsAutoApproval,
                                          null, connectionStringName, true);
            return response;
        }
        public void LogAutoApprovedBudgetRequest(BudgetRequestModel budgetRequest)
        {
            Console.WriteLine($"Auto-approved Budget Request - Id: {budgetRequest.Id}, RequestCode: {budgetRequest.RequestCode}, CreatedBy: {budgetRequest.CreatedBy}, CreatedOn: {budgetRequest.CreatedOn}, WorkFlowStatus: {budgetRequest.WorkFlowStatus}");
        }
        private async Task<List<BudgetRequestModel>> AssignBudgetRequestChildElements(
          List<BudgetRequestModel> budgetRequests)
        {
            foreach (var res in budgetRequests)
            {
                var workFlowMaster = await SelectWorkFlowMasterById(res.WorkFlowMasterId);
                res.Approvers = new List<ApproverModel>();
                var approvers = new List<ApproverModel>();
                var skippedFirst = false;
                foreach (var workFlowItem in workFlowMaster.WorkFlowItems)
                {
                    var user = workFlowItem.ApprovalGroupMaster.ApprovalGroupItems.FirstOrDefault(agi => agi.Status == true)
                      .UserDetails;
                    if (workFlowItem.ApprovalGroupMasterCode != "CMC-AGM00002")
                    {
                        var region = res.ProvinceCode;
                        if (res.ProvinceCode == "C" || res.ProvinceCode == "M")
                        {
                            var results = await _db.LoadDataAsync<string, dynamic>(_sp.CentralRegionGetByDistrict,
                                                new { res.DistrictCode }, connectionStringName, true);
                            if (results != null)
                            {
                                region = results.FirstOrDefault();
                            }
                        }

                        var agi = workFlowItem.ApprovalGroupMaster.ApprovalGroupItems.FirstOrDefault(_agi => _agi.Region == region);
                        if (agi != null)
                        {
                            user = await UsersGet(agi.UserId);
                        }
                    }

                    approvers.Add(new ApproverModel()
                    {
                        ApproverName = $"{user.FirstName} {user.LastName}",
                        EmailAddress = user.Email,
                        ApproverDate = res.CreatedOn,
                        Status = "Awaiting Approval",
                        RoleId = user.RoleId
                    });
                }

                var tiTransactions = await SelectBudgetRequestApprovalByBrId(res.Id);
                foreach (var tiTrans in tiTransactions)
                {
                    if (!skippedFirst)
                    {
                        //cause this is the created budget request transaction
                        skippedFirst = true;
                        continue;
                    }

                    for (var i = 0; i < approvers.Count; i++)
                    {
                        if (tiTrans.ApproverName == "System Approved" && approvers[i].Status == "Awaiting Approval")
                        {
                            approvers[i].ApproverDate = tiTrans.CreatedOn;
                            approvers[i].Status = tiTrans.WorkFlowStatus;
                            approvers[i].Comment = tiTrans.Reason;
                            approvers[i].ApproverName = tiTrans.ApproverName;
                        }
                        else if (approvers[i].ApproverName == tiTrans.CreatedBy)
                        {
                            approvers[i].ApproverDate = tiTrans.CreatedOn;
                            approvers[i].Status = tiTrans.WorkFlowStatus;
                            approvers[i].Comment = tiTrans.Reason;
                            if (keywords.Any(keyword => approvers[i].Status.ToLower().Contains(keyword)))
                            {
                                approvers.RemoveRange(i + 1, approvers.Count - i - 1);
                            }
                        }
                    }
                }

                res.Approvers = approvers;
                if (res.WorkFlowStatus == "Approved")
                {
                    res.BRNs = await _db.LoadDataAsync<BRNModel, dynamic>(_sp.BRNGetByBudgetRequestId,
                                                         new
                                                         {
                                                             BudgetReq = res.RequestCode
                                                         },
                                                         connectionStringName,
                                                         true);
                }
            }

            return budgetRequests;
        }

        public async Task<RolesModel> GetUserRoles(int userId)
        {
            List<RolesModel> output = new List<RolesModel>();
            output = await _db.LoadDataAsync<RolesModel, dynamic>(_sp.GetUserRoles,
                                                 new
                                                 { UserId = userId },
                                                 connectionStringName,
                                                 true);

            return output.FirstOrDefault();
        }

        public async Task<List<PermissionsModel>> GetRolePermissions(int roleIds)
        {
            List<PermissionsModel> output = new List<PermissionsModel>();
            output = await _db.LoadDataAsync<PermissionsModel, dynamic>(_sp.GetRolePermissions,
                                                 new
                                                 { RoleIds = roleIds },
                                                 connectionStringName,
                                                 true);

            return output;
        }

        // LOGS
        public async Task<List<LogsModel>> LogsGetAll(string source, string action)
        {
            List<LogsModel> output = new List<LogsModel>();
            output = await _db.LoadDataAsync<LogsModel, dynamic>(_sp.LogsGetAll,
                                                 new
                                                 {
                                                     source = source,
                                                     action = action
                                                 },
                                                 connectionStringName,
                                                 true);
            return output;
        }

        // STOCKS
        public async Task<List<StockModel>> StockMovementGet(TransactionFilter model)
        {
            List<StockModel> output = new List<StockModel>();
            output = await _db.LoadDataAsync<StockModel, dynamic>(_sp.StockMovementGet,
                                                 new
                                                 {
                                                     shouldFilter = model.shouldFilter,
                                                     dateFilter = model.dateFilter,
                                                     budgetFilter = model.budgetFilter,
                                                     locationFilter = model.locationFilter,
                                                     startIndex = model.StartIndex,
                                                     batchSize = model.BatchSize,
                                                     startDate = model.StartDate,
                                                     endDate = model.EndDate,
                                                     location = model.location,
                                                     budget = model.budget
                                                 },
                                                 connectionStringName,
                                                 true);
            return output;
        }

        public async Task<List<StockModel>> StockTakeGet(TransactionFilter model)
        {
            List<StockModel> output = new List<StockModel>();
            output = await _db.LoadDataAsync<StockModel, dynamic>(_sp.StockTakeGet,
                                                 new
                                                 {
                                                     shouldFilter = model.shouldFilter,
                                                     dateFilter = model.dateFilter,
                                                     budgetFilter = model.budgetFilter,
                                                     locationFilter = model.locationFilter,
                                                     startIndex = model.StartIndex,
                                                     batchSize = model.BatchSize,
                                                     startDate = model.StartDate,
                                                     endDate = model.EndDate,
                                                     location = model.location,
                                                     budget = model.budget
                                                 },
                                                 connectionStringName,
                                                 true);
            return output;
        }

        public async Task<List<BudgetRequestCostDescriptionModel>> GetAllCostDescriptions()
        {
            List<BudgetRequestCostDescriptionModel> output = new List<BudgetRequestCostDescriptionModel>();
            output = await _db.LoadDataAsync<BudgetRequestCostDescriptionModel, dynamic>(_sp.GetAllCostDescriptions,
                                                 new { },
                                                 connectionStringName,
                                                 true);
            return output;
        }


        public async Task<BudgetRequestModel> SelectBudgetRequestToAdjust(int Id)
        {
            List<BudgetRequestModel> results = await _db.LoadDataAsync<BudgetRequestModel, dynamic>(_sp.BudgetRequestGet,
                                    new { Id }, connectionStringName, true);
            results.FirstOrDefault().BudgetRequestProcurementModel = await _db.LoadDataAsync<BudgetRequestProcurementModel, dynamic>(_sp.BudgetRequestProcurementGet,
                                    new { Id }, connectionStringName, true);
            return results.FirstOrDefault();
        }

        public async Task<BudgetRequestAdjustmentModel> SelectBudgetRequestAdjustmentById(int Id)
        {
            List<BudgetRequestAdjustmentModel> results = await _db.LoadDataAsync<BudgetRequestAdjustmentModel, dynamic>(_sp.BudgetRequestAdjustmentGet,
                                    new { Id }, connectionStringName, true);
            results.FirstOrDefault().BudgetRequestProcurementModel = await _db.LoadDataAsync<BudgetRequestProcurementModel, dynamic>(_sp.BudgetRequestAdjustmentItemGet,
                                                new { Id }, connectionStringName, true);
            return results.FirstOrDefault();
        }


        public async Task<BudgetRequestAdjustmentModel> InsertBudgetRequestAdjustment(BudgetRequestAdjustmentModel model)
        {
            var connectionString = _configuration.GetConnectionString("SqlDb");

            using (var connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string BRPrefix = $"{model.BudgetRequestCode}/{model.CropName.ToUpper()[0]}/ADJ/";
                        var results = await _db.LoadDataAsync<string, dynamic>(_sp.BudgetRequestAdjustmentGetLastRequestCode,
                                            new { BRPrefix }, connectionStringName, true);
                        string lastReferenceNumber = results.Count == 0 ? $"{BRPrefix}000" : results.FirstOrDefault();
                        string numericPart = lastReferenceNumber.Replace(BRPrefix, "");
                        int numericValue = int.Parse(numericPart);
                        numericValue++;
                        string nextNumericPart = numericValue.ToString("D3");
                        string nextReferenceNumber = BRPrefix + nextNumericPart;

                        model.ReferenceNumber = nextReferenceNumber;

                        // Insert Budget Request
                        int brId = await _db.SaveDataAsync(_sp.BudgetRequestAdjustmentCreate,
                                            new
                                            {
                                                model.ReferenceNumber,
                                                model.BudgetRequestId,
                                                model.BudgetRequestCode,
                                                model.CropName,
                                                model.CropCode,
                                                model.CurrentUnitPrice,
                                                model.NewUnitPrice,
                                                model.ProvinceCode,
                                                model.ProvinceName,
                                                model.DistrictCode,
                                                model.DistrictName,
                                                model.SateliteCode,
                                                model.SateliteName,
                                                model.PriceType,
                                                model.Description,
                                                model.CreatedBy
                                            }, connectionStringName, true);

                        if (brId <= 0)
                        {
                            throw new Exception("Failed to insert Budget Request Adjustment.");
                        }

                        // Insert Budget Request Expenses
                        if (model.BudgetRequestProcurementModel != null && model.BudgetRequestProcurementModel.Any())
                        {
                            foreach (var expense in model.BudgetRequestProcurementModel)
                            {
                                await _db.SaveDataAsync(_sp.BudgetRequestAdjustmentItemCreate,
                                                new
                                                {
                                                    BudgetRequestAdjustmentId = brId,
                                                    UnitPrice = model.CurrentUnitPrice,
                                                    QuantityProcured = expense.QuantityProcured,
                                                    CreatedBy = model.CreatedBy
                                                }, connectionStringName, true);
                            }
                        } else
                        {
                            await _db.SaveDataAsync(_sp.BudgetRequestAdjustmentItemCreate,
                                                new
                                                {
                                                    BudgetRequestAdjustmentId = brId,
                                                    UnitPrice = model.CurrentUnitPrice,
                                                    QuantityProcured = 0,
                                                    CreatedBy = model.CreatedBy
                                                }, connectionStringName, true);
                        }
                            // Commit transaction if everything succeeds
                            transaction.Commit();

                        return await SelectBudgetRequestAdjustmentById(brId);
                    }
                    catch (Exception ex)
                    {
                        // Rollback in case of failure
                        transaction.Rollback();
                        throw new Exception("Transaction failed: " + ex.Message);
                    }
                }
            }

        }

        public async Task<int> NetWarehouseCreate(netPurLocationModel model)
        {
            int output = 0;
            output = await _db.SaveDataAsync(_sp.NetWarehouseCreate,
                                             new
                                             {
                                                 LOCATION = model.LOCATION,
                                                 TYPE = "W",
                                                 NAME = model.NAME,
                                                 PROVINCE = model.PROVINCE,
                                                 DISTRICT = model.DISTRICT,
                                                 FSC = model.DISTRICT,
                                                 CHIEFDOM = model.LOCATION,
                                                 GITLOC = model.LOCATION + "GT"
                                             },
                                             connectionStringName,
                                             true);
            return output;
        }

        public async Task<int> NetWarehouseUpdate(netPurLocationModel model)
        {
            int output = 0;
            output = await _db.SaveDataAsync(_sp.NetWarehouseUpdate,
                                             new
                                             {
                                                 Id = model.Id,
                                                 LOCATION = model.LOCATION,
                                                 TYPE = "W",
                                                 NAME = model.NAME,
                                                 PROVINCE = model.PROVINCE,
                                                 DISTRICT = model.DISTRICT,
                                                 FSC = model.DISTRICT,
                                                 CHIEFDOM = model.LOCATION,
                                                 GITLOC = model.LOCATION + "GT"
                                             },
                                             connectionStringName,
                                             true);
            return output;
        }

    }
}
