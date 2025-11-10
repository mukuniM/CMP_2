using Domain_Layer.Models;
using Domain_Layer.Models.v2;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using static Domain_Layer.Models.StatsModel;
using static Domain_Layer.Models.StocksModel;

namespace Application_Layer.Interfaces
{
    public interface IDataService
    {
        //roles
        Task<int> RolesCreate(RolesModel model);
        Task RolesUpdate(RolesModel model);
        Task RolesDelete(int Id);
        Task<RolesModel> RolesGet(int Id);
        Task<List<RolesModel>> RolesGetAll();
        Task<List<RolesModel>> RolesUsersGet();
        Task<List<RolesModel>> RolesAdminGet();

        // Permissions
        Task<List<PermissionsModel>> PermissionsGetAll();
        //Devices
        Task<List<DeviceSettingsModel>> DeviceSettingsGet();
        Task<int> DevicesCreate(DevicesModel model);
        Task<int> DevicesUpdate(DevicesModel model);
        Task DevicesDelete(int Id);
        Task DevicesUpdateLastsync(int Id, DateTime lastSync);
        Task<DevicesModel> DevicesGet(int Id);
        Task<List<DevicesModel>> DevicesGetAllFiltered(TransactionFilter model);
        Task DevicesUpdatePrcn(DevicesModel model);
        Task DevicesUpdateLo(DevicesModel model);
        Task<List<DevicesModel>> DevicesGetByLocation(string Id);
        Task<DevicesModel> DeviceSync(string SerialNumber);
        Task<List<DevicesModel>> DevicesGetBySateliteId(int Id);
        Task<DevicesModel> DevicesGetBySerialNumber(string SerialNumber);
        Task<List<DevicesModel>> DevicesGetAll();
        Task<DeviceStatusModel> DevicesGetStatus(int DeviceId);

        //DeviceStatus Status
        Task<int> DeviceStatusCreate(DeviceStatusModel model);
        Task DeviceStatusUpdate(DeviceStatusModel model);
        Task DeviceStatusDelete(int Id);
        Task<DeviceStatusModel> DeviceStatusGet(int Id);
        Task<List<DeviceStatusModel>> DeviceStatusGetAll();

        //AccountStatus Status
        Task<int> AccountStatusCreate(AccountStatusModel model);
        Task AccountStatusUpdate(AccountStatusModel model);
        Task AccountStatusDelete(int Id);
        Task<AccountStatusModel> AccountStatusGet(int Id);
        Task<List<AccountStatusModel>> AccountStatusGetAll();

        //Users
        Task<List<UsersModel>> UsersGetByLocation(string location, int page = 1, int rowCount = 80);
        Task<int> UsersCreate(UsersModel model);
        Task UsersUpdate(UsersModel model);
        Task UsersDelete(int Id);
        Task<int> UsersResetPassword(ResetPasswordModel model, string key = null);
        Task<UsersModel> UsersDeviceLogin(UsersModel model);
        Task<UsersModel> UsersPortalLogin(UsersModel model);
        Task<UsersModel> UsersGet(int Id);
        Task<List<UsersModel>> CashiersGetByLocation(string location);
        Task<UsersModel> UsersGetByEmail(string email);
        Task<List<UsersModel>> UsersGetAll();
        Task<bool> ActivateAccount(string securityKey);

        //ApprovalGroup Item
        Task<List<ApprovalGroupItemModel>> SelectAllApprovalGroupItems();
        Task<ApprovalGroupItemModel> SelectApprovalGroupItemByCode(string ApprovalGroupMasterCode);
        Task<ApprovalGroupItemModel> SelectApprovalGroupItemByUserId(int UserId);
        Task<int> InsertApprovalGroupItem(ApprovalGroupItemModel model);

        //ApprovalGroup Master
        Task<List<ApprovalGroupMasterModel>> SelectAllApprovalGroupMasters();
        Task<ApprovalGroupMasterModel> SelectApprovalGroupMasterById(int Id);
        Task<ApprovalGroupMasterModel> SelectApprovalGroupMasterByCode(string Code);
        Task<ApprovalGroupMasterModel> InsertApprovalGroupMaster(ApprovalGroupMasterModel model);

        //WorkFlow Item
        Task<List<WorkFlowItemModel>> SelectAllWorkFlowItems();
        Task<List<WorkFlowItemModel>> SelectWorkFlowItemByMasterCode(string WorkFlowMasterCode);
        Task<WorkFlowItemModel> SelectWorkFlowItemById(int Id);
        Task<WorkFlowItemModel> InsertWorkFlowItem(WorkFlowItemModel model, string WorkFlowMasterCode);
        Task<WorkFlowItemModel> UpdateWorkFlowItem(WorkFlowItemModel model, string WorkFlowMasterCode);

        //WorkFlow Master
        Task<List<WorkFlowMasterModel>> SelectAllWorkFlowMasters();
        Task<WorkFlowMasterModel> SelectWorkFlowMasterById(int Id);
        Task<WorkFlowMasterModel> InsertWorkFlowMaster(WorkFlowMasterModel model);
        Task<WorkFlowMasterModel> UpdateWorkFlowMaster(WorkFlowMasterModel model);

        //BudgetRequests

        Task<List<UsersModel>> UsersGetByBudget(int id);
        Task<UsersModel> UserGetByBudget(int id);
        Task<BudgetRequestReconciliationModel> BudgetRequestReconciliationCreate(BudgetRequestReconciliationModel model);
        Task<BudgetRequestModel> InsertBudgetRequest(BudgetRequestModel model);
        Task<int> InsertBudgetRequestReconciliation(BudgetRequestReconciliationModel model);
        Task<BudgetRequestModel> UpdateBudgetRequest(BudgetRequestModel model);
        Task<List<BudgetRequestModel>> GetAutoApprovedBudgetRequestsFromDatabase();
        Task<BudgetRequestModel> AssignBudgetRequest(BudgetRequestModel model);
        Task<BudgetRequestRetirementModel> RetireBudgetRequest(BudgetRequestRetirementModel model);
        Task<BudgetRequestModel> ApproveBudgetRequest(BudgetRequestModel model, ApproverModel approver);
        Task<BudgetRequestModel> DeclineBudgetRequest(BudgetRequestModel model, ApproverModel approver);
        Task<List<BudgetRequestModel>> SelectAllBudgetRequest(string location, string status, int page = 1);
        Task<List<BudgetRequestModel>> SelectAllBudgetRequestFiltered(TransactionFilter model);
        Task<List<BudgetRequestModel>> SelectAllBudgetRequestRegionalFiltered(TransactionFilter model);
        Task<List<BudgetRequestModel>> SelectAllBudgetRequestRegional(string location, string status, int page = 1);
        Task<List<BudgetRequestModel>> SelectAllBudgetRequestGlobal();
        Task<List<BudgetRequestModel>> SelectAllBudgetRequestGlobalFiltered(TransactionFilter model);
        Task<List<BudgetRequestReconciliationModel>> BudgetRequestsReconciliationGetByLocation(string location, int page = 1, int rowCount = 800, int cashierId = 0);
        Task<List<BudgetRequestModel>> SelectPendingBudgetRequest(string location, int page = 1);
        Task<BudgetRequestModel> SelectBudgetRequestsReconcile(string id);
        Task<List<BudgetRequestRetirementModel>> SelectBudgetRequestsForRetirement(string code);
        Task<List<BudgetRequestModel>> GetAllBudgetRequest(string location, int page = 1, int rowCount = 80, int cashierId = 0);
        Task<List<BudgetRequestReconciliationModel>> GetAllBudgetRequestReconciliation(string location, int page = 1, int rowCount = 80, int cashierId = 0);
        Task<List<BudgetRequestModel>> GetAllBudgetRequestReport(string location, string filterBy);
        Task<List<BudgetRequestModel>> GetAllBudgetRequestVarianceReport();
        Task<List<BudgetRequestTypeModel>> BudgetRequestTypeGetAll();
        Task<List<ProcurementIndicator>> GetAllProcurementReport();
        Task<List<FarmerIndicator>> GetAllFarmerIndicatorsReport();
        Task<List<TruckLoadModel>> GetAllTruckLoads(string location, int page = 1, int rowCount = 80);
        Task<BudgetRequestModel> SelectBudgetRequestById(int Id);
        Task<List<BudgetRequestCostDescriptionModel>> GetAllCostDescriptions();
        Task<List<BudgetRequestRetirementModel>> SelectBudgetRetirementList(string code, int user);
        Task<List<BudgetRequestRetirementModel>> SelectBudgetRetirementListFiltered(TransactionFilter model);
        Task<List<BudgetRequestAdjustmentModel>> SelectBudgetAdjustmentsList(string code);
        Task<List<BudgetRequestAdjustmentModel>> SelectBudgetAdjustmentsListFiltered(TransactionFilter model);
        Task<BudgetRequestModel> SelectBudgetRequestByReference(string ReferenceNumber);
        Task<string> SelectNextBudgetRequestCode();
        Task<BudgetRequestAdjustmentModel> InsertBudgetRequestAdjustment(BudgetRequestAdjustmentModel model);

        //BudgetRequestApproval
        Task<BudgetRequestApprovalModel> SelectBudgetRequestApprovalById(int Id);
        Task<List<BudgetRequestApprovalModel>> SelectBudgetRequestApprovalByBrId(int BudgetRequestId);
        Task<List<BudgetRequestApprovalModel>> SelectAllBudgetRequestApproval();

        //CropCategory
        Task<int> CropCategoryCreate(CropCategoryModel model);
        Task CropCategoryUpdate(CropCategoryModel model);
        Task CropCategoryDelete(int Id);
        Task<CropCategoryModel> CropCategoryGet(int Id);
        Task<List<CropCategoryModel>> CropCategoryGetAll();

        //Crops
        Task<int> CropsCreate(CropsModel model);
        Task CropsUpdate(CropsModel model);
        Task CropsDelete(int Id);
        Task<CropsModel> CropsGet(int Id);
        Task<List<CropClassificationTypeModel>> CropClassificationTypeGet();
        Task<List<MeasurementUnitsModel>> MeasurementUnitsGet();
        Task<CropsModel> CropsGetByName(String Title);
        Task<List<CropsModel>> CropsGetAll();
        Task<List<CropsModel>> GetAllCrops();
        Task<List<CropsModel>> GetOrganicCrops();

        //Farmer
        Task<List<FarmerModel>> GetAllFarmersReport();
        Task<int> FarmerCreate(FarmerModel model);
        Task<int> FarmerUpdate(FarmerModel model);
        Task FarmerDelete(int Id);
        Task<FarmerModel> FarmerGet(int Id);
        Task<List<FarmerModel>> FarmerGetByLocation(string Id, int page = 1, int rowCount = 10000);
        Task<List<FarmerModel>> FarmerGetByLocationV2(string Id, int page = 1, int rowCount = 10000);
        Task<FarmerModel> FarmersGetFromNrc(string nrc);
        Task<List<FarmerModel>> FarmerGetAll(TransactionFilter model);

        //Cooperative
        Task<int> CooperativeCreate(CooperativeModel model);
        Task<int> CooperativeUpdate(CooperativeModel model);
        Task CooperativeDelete(int Id);
        Task<CooperativeModel> CooperativeGet(int Id);
        Task<List<CooperativeModel>> CooperativeGetAll();
        Task<List<CooperativeModel>> CooperativesGetByLocation(string Id, int page = 1);

        // Membership Fee
        Task<int> MembershipFeeCreate(MembershipModel model);
        Task<List<MembershipModel>> MembershipFeesGetAll();
        Task<List<MembershipModel>> MembershipFeesGetByLocation(string Location, int page = 1);

        //Staff
        Task<int> StaffCreate(StaffModel model);
        Task StaffUpdate(StaffModel model);
        Task StaffDelete(int Id);
        Task<StaffModel> StaffGet(int Id);
        Task<List<StaffModel>> StaffGetByLocation(string Id);
        Task<StaffModel> StaffGetByNrc(string Id);
        Task<List<StaffModel>> StaffGetAll();
        Task<List<StaffModel>> StaffGetAllByLocation(string location);

        //Transactions
        Task<int> TransactionsCreate(TransactionsModel model);
        Task TransactionsUpdate(TransactionsModel model);
        Task TransactionsDelete(int Id);
        Task<TransactionsModel> TransactionsGet(int Id);
        Task<TransactionsModel> TransactionsGetByPRCN(string Id);
        Task<List<TransactionsModel>> TransactionsGetAll(TransactionFilter model);

        //Pricing
        Task<int> PricingCreate(PricingModel model);
        Task<PricingModel> PricingGetByReferenceNo(string referenceNo);
        Task<PricingModel> PricingGet(int id);
        Task<List<PricingModel>> PricingGetAll(TransactionFilter model);
        Task<List<PricingModel>> PricingGetByLocation(string location, int page = 1, int rowCount = 100);

        //PRCN
        Task<int> BRNCreate(BRNModel model);
        Task<BRNModel> BRNGet(string Id);
        Task<List<BRNModel>> BRNGetAll(TransactionFilter model);
        Task<List<BRNModel>> BRNGetById(string Id);
        Task<List<BRNModel>> BRNGetByLocation(string location, int page = 1, int rowCount = 100);
        Task<List<BRNModel>> BRNGetByLocationReport(string location, string filterBy);
        Task<List<BRNModel>> BRNGetByLocationFiltered(TransactionFilter model);
        Task BRNUpdate(BRNModel model);

        //Satelite
        Task<int> SateliteCreate(SateliteModel model);
        Task SateliteUpdate(SateliteModel model);
        Task SateliteDelete(int Id);
        Task<SateliteModel> SateliteGet(int Id);
        Task<List<SateliteModel>> SateliteGetAll();
        Task<List<SateliteModel>> SateliteGetFromDistrict(int Id);

        //District  
        Task<int> DistrictCreate(DistrictModel model);
        Task DistrictUpdate(DistrictModel model);
        Task DistrictDelete(int Id);
        Task<DistrictModel> DistrictGet(int Id);
        Task<List<DistrictModel>> DistrictGetAll();
        Task<List<DistrictModel>> DistrictGetFromProvince(int Id);

        //Province
        Task<int> ProvinceCreate(ProvinceModel model);
        Task ProvinceUpdate(ProvinceModel model);
        Task ProvinceDelete(int Id);
        Task<ProvinceModel> ProvinceGet(int Id);
        Task<List<ProvinceModel>> ProvinceGetAll();

        //Admins
        Task<int> AdminsCreate(AdminsModel model);
        Task AdminsUpdate(AdminsModel model);
        Task AdminsDelete(int Id);
        Task<AdminsModel> AdminsGet(int Id);
        Task<AdminsModel> AdminsGetByNrc(string Nrc);
        Task<List<AdminsModel>> AdminsGetAll();

        //stats
        Task<List<LogsModel>> LogsGetAll(string source, string action);
        Task<DashboardStatsModel> DashboardStats(StatsFilterModel model);
        Task<DashboardDataDto> DashboardStatsVersion2();
        Task<List<DashboardWeeklyStatsModel>> DashboardStatsWeeklyOverview();
        Task<List<FarmerDistribution>> GenderDistribution();
        Task<List<FarmerDistribution>> GroupDistribution();
        Task<List<FarmerDistribution>> AgeDistribution();
        Task<List<FarmerDistribution>> RegionDistribution();
        Task<List<FarmerDistribution>> GenderDistributionByTransaction();
        Task<List<FarmerDistribution>> AgeDistributionByTransaction();
        Task<List<FarmerDistribution>> RegionDistributionByTransaction();
        Task<List<DashboardStatsTonnageModel>> DashboardStatsTonnage();
        Task<List<DashboardStatsVarianceModel>> DashboardStatsVarianceItem();
        Task<List<DashboardFarmerSalesCropModel>> DashboardFarmerSalesCrop();
        Task<List<DashboardWeeklyStatsModel>> DashboardStatsTonnagePurchased();
        Task<DeviceStatsModel> DeviceStats();
        Task<TransactionStatsModel> TransactionStats();
        Task<TransactionStatsModel> TransactionStatsByDistrict(string DistrictCode);
        Task<TransactionStatsModel> TransactionStatsByChiefdom(string ChiefdomCode);
        Task<TransactionStatsModel> LoadingStatsByChiefdom(string ChiefdomCode);
        Task<TransactionStatsModel> GoodsReceivedStatsByChiefdom(string ChiefdomCode);
        Task<List<StatsByYear>> TransactionStatsByYear(StatsFilterModel model);
        Task<List<StatsByWeek>> TransactionStatsByWeek(StatsFilterModel model);
        Task<List<StatsBySatelietSales>> TransactionStatsBySatelietSales(StatsFilterModel model);
        Task<List<StatsByByCropsSold>> TransactionStatsByCropsSold(StatsFilterModel model);
        Task<TransactionStatsModel> SalesStats();
        Task<TransactionStatsModel> FarmerStats();
        Task<TransactionStatsModel> SalesStatsByDistrict(string DistrictCode);

        //stats 
        Task<int> NetProvinceCreate(netPurLocationModel model);
        Task<int> NetProvinceUpdate(netPurLocationModel model);
        Task<List<netPurLocationModel>> LocationGetAll();
        Task<List<netPurLocationModel>> NetProvinceGet();
        Task<List<RegionModel>> NetRegionGet();
        Task<List<netPurLocationModel>> NetProvinceGetByCode(string ProvinceCode);
        Task<List<netPurLocationModel>> NetDistrictGetByCode(string DistrictCode);
        Task<List<netPurLocationModel>> NetChiefdomGetByCode(string ChiefdomCode);
        Task<List<netPurLocationModel>> NetBulkingGetByCode(string BulkingCode);
        Task<int> NetDistrictCreate(netPurLocationModel model);
        Task<int> NetDistrictUpdate(netPurLocationModel model);
        Task<int> NetChiefdomCreate(netPurLocationModel model);
        Task<int> NetChiefdomUpdate(netPurLocationModel model);
        Task<int> NetBulkingPointCreate(netPurLocationModel model);
        Task<int> NetBulkingPointUpdate(netPurLocationModel model);
        Task<List<netPurLocationModel>> NetSateliteGet(string DistrictCode);
        Task<List<netPurLocationModel>> NetWarehouseGet(string DistrictCode);
        Task<List<netPurLocationModel>> NetLocationSiteGet(string SateliteCode);
        Task<List<netPurLocationModel>> NetDistrictGet(string ProvinceCode);
        Task<List<netPurLocationModel>> NetDistrictGetByName(string ProvinceCode, string District);
        Task<netPurLocationModel> NetLocationGet(string location);
        Task<List<netPurLocationModel>> NetBulkingPointGet(string location);

        //IDT's
        Task<int> LOCreate(LOModel model);
        Task<int> CreateLoadingOrder(LOModel model);
        Task<LOModel> LoadingOrderGetByDocNo(string docNo);
        Task<LOModel> LoadingOrderSearchByDocNo(string docNo);
        Task LOUpdate(LOModel model);
        Task LOUpdateStatus(LOModel model);
        Task<List<LOModel>> LOGetByLocation(string location, int page = 1, int rowCount = 250);
        Task<LOModel> LOGetById(int id);
        Task<List<LOModel>> LOGetByLocationFiltered(TransactionFilter model);
        Task<LoadingOrderDashboardStats> LoadingStatsGetFiltered(TransactionFilter model);
        Task<List<LOModel>> LOGetByLocationReport(string location, string filterBy);
        Task<int> GRNCreate(GRNModel model);
        Task<string> CreateGoodsReceivedNote(GRNModel model);
        Task GRNUpdate(GRNModel model);
        Task GRNUpdateStatus(GRNModel model);
        Task<List<GRNModel>> GRNGetByLocation(string location, int page = 1, int rowCount = 250);
        Task<List<GRNModel>> GRNGetByLocationFiltered(TransactionFilter model);
        Task<TransactionStatsModel> GoodsReceivedStatsGetFiltered(TransactionFilter model);
        Task<List<GRNModel>> GRNGetByLocationReport(string location, string filterBy);
        Task<GRNModel> GRNGetByDocNo(string grnNo);
        Task<GRNModel> GRNGet(int id);
        Task<GRNModel> GRNSearchByDocNo(string grnNo);
        Task<List<LoadingOrdersModel>> LoadingOrdersGetByLocation(string location, int page = 1, int rowCount = 250);

        //GIN's
        Task<int> GINCreate(GINModel model);
        Task<int> GINDetailsCreate(GINDetailsModel iDTModel);
        Task GINUpdate(GINModel model);
        Task GINDetailsUpdate(GINDetailsModel model);
        Task GINUpdateStatus(GINModel model);
        Task<List<GINModel>> GINGetByLocation(string location, int page = 1, int rowCount = 250);
        Task<List<GINDetailsModel>> GINDetailsGetByLocation(string location, int page = 1, int rowCount = 250);
        Task<List<GINModel>> GINGetById(string Id);
        Task<List<GINModel>> GINGetAll(TransactionFilter model);

        //Delivery Orders
        Task<List<DeliveryOrdersModel>> DeliveryOrdersGetByLocation(string location, int page = 1, int rowCount = 250);
        Task<List<DeliveryOrdersDetailsModel>> DeliveryOrdersDetailsGetByLocation(string location, int page = 1, int rowCount = 250);

        //Pagination
        Task<PaginationData> PaginationData(PaginationData data);
        Task<TransporterPaginationData> TransporterPaginationData(TransporterPaginationData data);
        Task<PaginationData> PaginationDataSrpos(PaginationData data);

        //App Data
        Task<int> AppDataCreate(AppDataModel model);
        Task AppDataUpdate(AppDataModel model);
        Task AppDataDelete(int Id);
        Task<AppDataModel> AppDataGet(int Id);
        Task<AppDataModel> AppDataGetAll();

        //Transporters
        Task<List<TransporterModel>> TransporterGetByLocation(string satelite, string location, int page = 1, int rowCount = 250);
        Task<List<TransporterModel>> TransporterGetByRegion(string location);
        Task<List<TransporterModel>> TransporterGetLocation(string location);
        Task<int> TransporterCreate(TransporterModel model);

        // Budget Requests
        //Task<List<BudgetRequestModel>> getBudgetRequest(string code, int page = 1, int rowCount = 250);
        //Task<int> BudgetRequestCreate(BudgetRequestModel iDTModel);

        //Loading Orders
        Task<int> LoadingOrdersCreate(LoadingOrdersModel model);

        //Access
        Task<RolesModel> GetUserRoles(int userId);
        Task<List<PermissionsModel>> GetRolePermissions(int roleIds);

        //Logs
        Task<int> LogActivity(string source, string description, string referenceNo, string action, string createdBy, string data);

        // STOCKS
        Task<List<StockModel>> StockMovementGet(TransactionFilter model);
        Task<List<StockModel>> StockTakeGet(TransactionFilter model);


        Task<BudgetRequestModel> SelectBudgetRequestToAdjust(int Id);
        Task<int> NetWarehouseCreate(netPurLocationModel model);
        Task<int> NetWarehouseUpdate(netPurLocationModel model);

    }
}
