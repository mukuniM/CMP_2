using System;
using System.Collections.Generic;
using System.Text;

namespace Infrustructure_Layer.Services
{
    public class StoredProcedures
    {
        public static string baseValue = "dbo.";

        //Province
        public string ProvinceCreate = baseValue + "ProvinceCreate";
        public string ProvinceUpdate = baseValue + "ProvinceUpdate";
        public string ProvinceDelete = baseValue + "ProvinceDelete";
        public string ProvinceGet = baseValue + "ProvinceGet";
        public string ProvinceGetAll = baseValue + "ProvinceGetAll";

        //District
        public string DistrictCreate = baseValue + "DistrictCreate";
        public string DistrictUpdate = baseValue + "DistrictUpdate";
        public string DistrictDelete = baseValue + "DistrictDelete";
        public string DistrictGet = baseValue + "DistrictGet";
        public string DistrictGetFromProvince = baseValue + "DistrictGetFromProvince";
        public string DistrictGetAll = baseValue + "DistrictGetAll";

        //Satelite
        public string SateliteCreate = baseValue + "SateliteCreate";
        public string SateliteUpdate = baseValue + "SateliteUpdate";
        public string SateliteDelete = baseValue + "SateliteDelete";
        public string SateliteGet = baseValue + "SateliteGet";
        public string SateliteGetFromDistrict = baseValue + "SateliteGetFromDistrict";
        public string SateliteGetAll = baseValue + "SateliteGetAll";

        //roles
        public string RolesCreate = baseValue + "RolesCreate";
        public string RolesUpdate = baseValue + "RolesUpdate";
        public string RolesDelete = baseValue + "RolesDelete";
        public string RolesGet = baseValue + "RolesGet";
        public string RolesGetAll = baseValue + "RolesGetAll";
        public string RolesUsersGet = baseValue + "RolesUsersGet";
        public string RolesAdminGet = baseValue + "RolesAdminGet";

        // Permissions
        public string PermissionsGetAll = baseValue + "PermissionsGetAll";
        public string RolePermissionsCreate = baseValue + "RolePermissionsCreate";
        public string RolePermissionsDeleteByRoleId = baseValue + "RolePermissionsDeleteByRoleId";

        //Admins
        public string AdminsCreate = baseValue + "AdminsCreate";
        public string AdminsUpdate = baseValue + "AdminsUpdate";
        public string AdminsDelete = baseValue + "AdminsDelete";
        public string AdminsGet = baseValue + "AdminsGet";
        public string AdminsGetByAdminId = baseValue + "AdminsGetByAdminId";
        public string AdminGetByNrc = baseValue + "AdminGetByNrc";
        public string AdminsGetAll = baseValue + "AdminsGetAll";

        //Devices
        public string DevicesCreate = baseValue + "DevicesCreate";
        public string DevicesUpdate = baseValue + "DevicesUpdate";
        public string DevicesDelete = baseValue + "DevicesDelete";
        public string DevicesGet = baseValue + "DevicesGet";
        public string DeviceSettingsGet = baseValue + "DeviceSettingsGet";
        public string DevicesUpdateBrn = baseValue + "DevicesUpdateBrn";
        public string DevicesUpdateLo = baseValue + "DevicesUpdateLo";
        public string DevicesGetByLocation = baseValue + "DevicesGetByLocation";
        public string DeviceSync = baseValue + "DeviceSync";
        public string DevicesGetStatus = baseValue + "DevicesGetStatus";
        public string DevicesGetBySateliteId = baseValue + "DevicesGetBySateliteId";
        public string DevicesUpdateLastsync = baseValue + "DevicesUpdateLastsync";
        public string DevicesGetAll = baseValue + "DevicesGetAll";
        public string DevicesGetAllFiltered = baseValue + "DevicesGetAllFiltered";
        public string DevicesGetBySerialNumber = baseValue + "DevicesGetBySerialNumber";

        //DeviceStatus
        public string DeviceStatusCreate = baseValue + "DeviceStatusCreate";
        public string DeviceStatusUpdate = baseValue + "DeviceStatusUpdate";
        public string DeviceStatusDelete = baseValue + "DeviceStatusDelete";
        public string DeviceStatusGet = baseValue + "DeviceStatusGet";
        public string DeviceStatusGetAll = baseValue + "DeviceStatusGetAll";

        //AccountStatus
        public string AccountStatusCreate = baseValue + "AccountStatusCreate";
        public string AccountStatusUpdate = baseValue + "AccountStatusUpdate";
        public string AccountStatusDelete = baseValue + "AccountStatusDelete";
        public string AccountStatusGet = baseValue + "AccountStatusGet";
        public string AccountStatusGetAll = baseValue + "AccountStatusGetAll";

        //Users
        public string UsersCreate = baseValue + "UsersCreate";
        public string UsersUpdate = baseValue + "UsersUpdate";
        public string UsersDelete = baseValue + "UsersDelete";
        public string UsersGet = baseValue + "UsersGet";
        public string CashiersGetByLocation = baseValue + "CashiersGetByLocation";
        public string UsersGetByLocation = baseValue + "UsersGetByLocation";
        public string UsersGetByEmail = baseValue + "UsersGetByEmail";
        public string UsersGetAll = baseValue + "UsersGetAll";
        public string UsersGetByBudget = baseValue + "UsersGetByBudget";
        public string UserGetByBudget = baseValue + "UserGetByBudget";
        public string UsersResetPassword = baseValue + "UsersResetPassword";
        public string UsersDeviceLogin = baseValue + "UsersDeviceLogin";
        public string UsersPortalLogin = baseValue + "UsersPortalLogin";

        //ApprovalGroupItems
        public string ApprovalGroupItemCreate = baseValue + "ApprovalGroupItemCreate";
        public string ApprovalGroupItemGet = baseValue + "ApprovalGroupItemGet";
        public string ApprovalGroupItemGetAll = baseValue + "ApprovalGroupItemsGetAll";
        public string ApprovalGroupItemGetByMasterCode = baseValue + "ApprovalGroupItemGetByMasterCode";
        public string ApprovalGroupItemGetByUserId = baseValue + "ApprovalGroupItemGetByUserId";

        //ApprovalGroupMaster
        public string ApprovalGroupMasterCreate = baseValue + "ApprovalGroupMasterCreate";
        public string ApprovalGroupMasterGet = baseValue + "ApprovalGroupMasterGet";
        public string ApprovalGroupMasterGetByCode = baseValue + "ApprovalGroupMasterGetByCode";
        public string ApprovalGroupMastersGetAll = baseValue + "ApprovalGroupMastersGetAll";

        //BudgetRequests
        public string BudgetRequestCreate = baseValue + "BudgetRequestCreate";
        public string BudgetRequestReconciliationCreate = baseValue + "BudgetRequestReconciliationCreate";
        public string BudgetRequestReconciliationExpenseCreate = baseValue + "BudgetRequestReconciliationExpenseCreate";
        public string TruckLoadCreate = baseValue + "TruckLoadCreate";
        public string TruckLoadUpdate = baseValue + "TruckLoadUpdate";
        public string BudgetRequestUpdate = baseValue + "BudgetRequestUpdate";
        public string BudgetRequestApprove = baseValue + "BudgetRequestApprove";
        public string BudgetRequestRetire = baseValue + "BudgetRequestRetire";
        public string BudgetRequestsAutoApproval = baseValue + "BudgetRequestsAutoApproval";
        public string BudgetRequestGet = baseValue + "BudgetRequestGet";
        public string BudgetRequestReconciliationGet = baseValue + "BudgetRequestReconciliationGet";
        public string BudgetRequestsGetAll = baseValue + "BudgetRequestsGetAll";
        public string BudgetRequestsGetAllFiltered = baseValue + "BudgetRequestsGetAllFiltered";
        public string BudgetRequestsGetAllRegionalFiltered = baseValue + "BudgetRequestsGetAllRegionalFiltered";
        public string BudgetRequestsGetAllGlobalFiltered = baseValue + "BudgetRequestsGetAllGlobalFiltered";
        public string BudgetRequestsGetAllRegional = baseValue + "BudgetRequestsGetAllRegional";
        public string BudgetRequestsGetAllGlobal = baseValue + "BudgetRequestsGetAllGlobal";
        public string BudgetRequestsGetPending = baseValue + "BudgetRequestsGetPending";
        public string BudgetRequestsGetReconcile = baseValue + "BudgetRequestsGetReconcile";
        public string GetAllBudgetRequests = baseValue + "GetAllBudgetRequests";
        public string BudgetRequestTypeGetAll = baseValue + "BudgetRequestTypeGetAll";
        public string GetAllBudgetRequestRetirements = baseValue + "GetAllBudgetRequestRetirements";
        public string BudgetRequestRetirementList = baseValue + "BudgetRequestRetirementList";
        public string BudgetRequestAdjustmentList = baseValue + "BudgetRequestAdjustmentList";
        public string BudgetRequestRetirementListFiltered = baseValue + "BudgetRequestRetirementListFiltered";
        public string BudgetRequestAdjustmentListFiltered = baseValue + "BudgetRequestAdjustmentListFiltered";
        public string GetAllBudgetRequestReconciliations = baseValue + "GetAllBudgetRequestReconciliations";
        public string GetAllBudgetRequestsReport = baseValue + "GetAllBudgetRequestsReport";
        public string BudgetRequestsReconciliationGetByLocation = baseValue + "BudgetRequestsReconciliationGetByLocation";
        public string GetAllProcurementIndicatorsReport = baseValue + "GetAllProcurementIndicatorsReport";
        public string GetAllFarmerIndicatorsReport = baseValue + "GetAllFarmerIndicatorsReport";
        public string GetAllBudgetRequestsVarianceReport = baseValue + "GetAllBudgetRequestsVarianceReport";
        public string GetAllTruckLoads = baseValue + "GetAllTruckLoads";
        public string BudgetRequestGetByReference = baseValue + "BudgetRequestGetByReference";
        public string BudgetRequestGetLastRequestCode = baseValue + "BudgetRequestGetLastRequestCode";
        public string CentralRegionGetByDistrict = baseValue + "CentralRegionGetByDistrict";

        //BudgetRequestApproval
        public string BudgetRequestApprovalCreate = baseValue + "BudgetRequestApprovalCreate";
        public string BudgetRequestExpenseCreate = baseValue + "BudgetRequestExpenseCreate";
        public string BudgetRequestRetirementExpenseCreate = baseValue + "BudgetRequestRetirementExpenseCreate";
        public string BudgetRequestApprovalUpdate = baseValue + "BudgetRequestApprovalUpdate";
        public string BudgetRequestApprovalGet = baseValue + "BudgetRequestApprovalGet";
        public string BudgetRequestApprovalGetByBrId = baseValue + "BudgetRequestApprovalGetByBrId";
        public string BudgetRequestApprovalsGetAll = baseValue + "BudgetRequestApprovalsGetAll";

        //WorkFlowItems
        public string WorkFlowItemCreate = baseValue + "WorkFlowItemCreate";
        public string WorkFlowItemUpdate = baseValue + "WorkFlowItemUpdate";
        public string WorkFlowItemGet = baseValue + "WorkFlowItemGet";
        public string WorkFlowItemGetByCode = baseValue + "WorkFlowItemGetByCode";
        public string WorkFlowItemsGetAll = baseValue + "WorkFlowItemsGetAll";

        //WorkFlowMaster
        public string WorkFlowMasterCreate = baseValue + "WorkFlowMasterCreate";
        public string WorkFlowMasterUpdate = baseValue + "WorkFlowMasterUpdate";
        public string WorkFlowMasterGet = baseValue + "WorkFlowMasterGet";
        public string WorkFlowMasterGetByCode = baseValue + "WorkFlowMasterGetByCode";
        public string WorkFlowMasterGetAll = baseValue + "WorkFlowMasterGetAll";

        //CropCategory
        public string CropCategoryCreate = baseValue + "CropCategoryCreate";
        public string CropCategoryUpdate = baseValue + "CropCategoryUpdate";
        public string CropCategoryDelete = baseValue + "CropCategoryDelete";
        public string CropCategoryGet = baseValue + "CropCategoryGet";
        public string CropCategoryGetAll = baseValue + "CropCategoryGetAll";

        //Crops
        public string CropsCreate = baseValue + "CropsCreate";
        public string CropsUpdate = baseValue + "CropsUpdate";
        public string CropsDelete = baseValue + "CropsDelete";
        public string CropsGet = baseValue + "CropsGet";
        public string MeasurementUnitsGet = baseValue + "MeasurementUnitsGet";
        public string CropClassificationTypeGet = baseValue + "CropClassificationTypeGet";
        public string CropsGetAll = baseValue + "CropsGetAll";
        public string GetAllCrops = baseValue + "GetAllCrops";
        public string GetOrganicCrops = baseValue + "GetOrganicCrops";
        public string CropsGetByName = baseValue + "CropsGetByName";

        //Farmer
        public string FarmerCreate = baseValue + "FarmersCreate";
        public string FarmerUpdate = baseValue + "FarmersUpdate";
        public string FarmerDelete = baseValue + "FarmersDelete";
        public string FarmerGet = baseValue + "FarmersGet";
        public string FarmerGetByLocation = baseValue + "FarmerGetByLocation";
        public string FarmerGetByLocationV2 = baseValue + "FarmerGetByLocationV2";
        public string FarmerGetAll = baseValue + "FarmersGetAll";
        public string FarmersGetFromNrc = baseValue + "FarmersGetFromNrc";
        public string GetAllFarmersReport = baseValue + "GetAllFarmersReport";

        //Cooperatives
        public string CooperativeCreate = baseValue + "CooperativeCreate";
        public string CooperativeUpdate = baseValue + "CooperativeUpdate";
        public string CooperativeDelete = baseValue + "CooperativeDelete";
        public string CooperativeGet = baseValue + "CooperativeGet";
        public string CooperativeGetAll = baseValue + "CooperativesGetAll";
        public string CooperativeGetByLocation = baseValue + "CooperativeGetByLocation";

        //Membership
        public string MembershipFeeCreate = baseValue + "MembershipFeeCreate";
        public string MembershipFeesGetAll = baseValue + "MembershipFeesGetAll";
        public string MembershipFeesGetByLocation = baseValue + "MembershipFeesGetByLocation";

        //Staff
        public string StaffCreate = baseValue + "StaffCreate";
        public string StaffUpdate = baseValue + "StaffUpdate";
        public string StaffDelete = baseValue + "StaffDelete";
        public string StaffGet = baseValue + "StaffGet";
        public string StaffGetByLocation = baseValue + "StaffGetByLocation";
        public string StaffGetByNrc = baseValue + "StaffGetByNrc";
        public string StaffGetAll = baseValue + "StaffGetAll";
        public string StaffGetAllByLocation = baseValue + "StaffGetAllByLocation";

        //Transactions
        public string TransactionsCreate = baseValue + "TransactionsCreate";
        public string TransactionsUpdate = baseValue + "TransactionsUpdate";
        public string TransactionsDelete = baseValue + "TransactionsDelete";
        public string TransactionsGet = baseValue + "TransactionsGet";
        public string TransactionsGetByPRCN = baseValue + "TransactionsGetByPRCN";
        public string TransactionsGetAll = baseValue + "TransactionsGetAll";

        //PRICING
        public string PricingCreate = baseValue + "PricingCreate";
        public string PricingGet = baseValue + "PricingGet";
        public string PricingGetAll = baseValue + "PricingGetAll";
        public string PricingGetByLocation = baseValue + "PricingGetByLocation";
        public string PricingGetByReferenceNo = baseValue + "PricingGetByReferenceNo";

        //PRCN
        public string BRNCreate = baseValue + "BRNCreate";
        public string BRNGet = baseValue + "BRNGet";
        public string BRNGetAll = baseValue + "BRNGetAll";
        public string BRNGetByBudgetRequestId = baseValue + "BRNGetByBudgetRequestId";
        public string BRNUpdate = baseValue + "BRNUpdate";
        public string BRNGetByLocation = baseValue + "BRNGetByLocation";
        public string BRNGetByLocationFiltered = baseValue + "BRNGetByLocationFiltered";
        public string BRNGetAllReport = baseValue + "BRNGetAllReport";
        public string BRNGetById = baseValue + "BRNGetById";
        public string GRNGetByBudget = baseValue + "GRNGetByBudget";

        //
        public string NetProvinceCreate = baseValue + "NetProvinceCreate";
        public string NetProvinceUpdate = baseValue + "NetProvinceUpdate";
        public string NetDistrictCreate = baseValue + "NetDistrictCreate";
        public string NetDistrictUpdate = baseValue + "NetDistrictUpdate";
        public string NetChiefdomCreate = baseValue + "NetChiefdomCreate";
        public string NetChiefdomUpdate = baseValue + "NetChiefdomUpdate";
        public string NetBulkingCreate = baseValue + "NetBulkingCreate";
        public string NetBulkingUpdate = baseValue + "NetBulkingUpdate";
        public string NetProvinceGet = baseValue + "NetProvinceGet";
        public string NetRegionGet = baseValue + "NetRegionGet";
        public string NetProvinceGetByCode = baseValue + "NetProvinceGetByCode";
        public string NetProvinceGetByName = baseValue + "NetProvinceGetByName";
        public string NetDistrictGetByCode = baseValue + "NetDistrictGetByCode";
        public string NetChiefdomGetByCode = baseValue + "NetChiefdomGetByCode";
        public string NetBulkingGetByCode = baseValue + "NetBulkingGetByCode";
        public string NetSateliteGet = baseValue + "NetSateliteGet";
        public string NetWarehouseGet = baseValue + "NetWarehouseGet";
        public string NetLocationSiteGet = baseValue + "NetLocationSiteGet";
        public string NetDistrictGet = baseValue + "NetDistrictGet";
        public string NetDistrictGetByName = baseValue + "NetDistrictGetByName";
        public string NetLocationGet = baseValue + "NetLocationGet";
        public string NetLocationBulkingGet = baseValue + "NetLocationBulkingGet";
        public string LocationGetAll = baseValue + "LocationGetAll";


        //stats 
        public string DeviceStats = baseValue + "DeviceStats";
        public string DashboardStats = baseValue + "DashboardStats";
        public string DashboardStatsVersion2 = baseValue + "GetDashboardData";
        public string DashboardWeeklyStats = baseValue + "DashboardStatsWeeklyOverview";
        public string DashboardStatsTonnage = baseValue + "DashboardStatsTonnage";
        public string BudgetVarianceByItem = baseValue + "BudgetVarianceByItem";
        public string DashboardFarmerSalesCrop = baseValue + "DashboardFarmerSalesCrop";
        public string DashboardStatsTonnagePurchased = baseValue + "DashboardStatsTonnagePurchased";
        public string GenderDistribution = baseValue + "GenderDistribution";
        public string GroupDistribution = baseValue + "GroupDistribution";
        public string AgeDistribution = baseValue + "AgeDistribution";
        public string RegionDistribution = baseValue + "RegionDistribution";
        public string GenderDistributionByTransaction = baseValue + "GenderDistributionByTransaction";
        public string AgeDistributionByTransaction = baseValue + "AgeDistributionByTransaction";
        public string RegionDistributionByTransaction = baseValue + "RegionDistributionByTransaction";
        public string TransactionStats = baseValue + "TransactionStats";
        public string FarmerStats = baseValue + "FarmerStats";
        public string TransactionStatsByDistrict = baseValue + "TransactionStatsByDistrict";
        public string TransactionStatsByChiefdom = baseValue + "TransactionStatsByChiefdom";
        public string LoadingStatsByChiefdom = baseValue + "LoadingStatsByChiefdom";
        public string GoodsReceivedStatsByChiefdom = baseValue + "GoodsReceivedStatsByChiefdom";
        public string GoodsReceivedStatsGetFiltered = baseValue + "GoodsReceivedStatsGetFiltered";
        public string TransactionStatsByYear = baseValue + "TransactionStatsByYear";
        public string TransactionStatsByWeek = baseValue + "TransactionStatsByWeek";
        public string TransactionStatsBySatelietSales = baseValue + "TransactionStatsBySatelietSales";
        public string TransactionStatsByCropsSold = baseValue + "TransactionStatsByCropsSold";
        public string SalesStats = baseValue + "SalesStats";
        public string SalesStatsByDistrict = baseValue + "SalesStatsByDistrict";


        //IDT
        public string LOCreate = baseValue + "LOCreate";
        public string LOCreatePortal = baseValue + "LOCreatePortal";
        public string LOUpdate = baseValue + "LOUpdate";
        public string LOUpdateStatus = baseValue + "LOUpdateStatus";
        public string LOGetByLocation = baseValue + "LOGetByLocation";
        public string LOGetById = baseValue + "LOGetById";
        public string LOGetByLocationFiltered = baseValue + "LOGetByLocationFiltered";
        public string LoadingStatsGetFiltered = baseValue + "LoadingStatsGetFiltered";
        public string LOGetAllReport = baseValue + "LOGetAllReport";
        public string LOGetByDocNo = baseValue + "LOGetByDocNo";
        public string LOSearchByDocNo = baseValue + "LOSearchByDocNo";
        public string LOGetLastDocNo = baseValue + "LOGetLastDocNo";
        public string GRNCreate = baseValue + "GRNCreate";
        public string GRNUpdate = baseValue + "GRNUpdate";
        public string GRNUpdateStatus = baseValue + "GRNUpdateStatus";
        public string GRNGetByLocation = baseValue + "GRNGetByLocation";
        public string GRNGet = baseValue + "GRNGet";
        public string GRNGetByLocationFiltered = baseValue + "GRNGetByLocationFiltered";
        public string GRNGetAllReport = baseValue + "GRNGetAllReport";
        public string GRNGetByDocNo = baseValue + "GRNGetByDocNo";
        public string GRNSearchByDocNo = baseValue + "GRNSearchByDocNo";
        public string GRNGetLastDocNo = baseValue + "GRNGetLastDocNo";


        //GIN
        public string GINCreate = baseValue + "GINCreate";
        public string GINDetailsCreate = baseValue + "GINDetailsCreate";
        public string GINUpdate = baseValue + "GINUpdate";
        public string GINDetailsUpdate = baseValue + "GINDetailsUpdate";
        public string GINUpdateStatus = baseValue + "GINUpdateStatus";
        public string GINGetByLocation = baseValue + "GINGetByLocation";
        public string GINDetailsGetByLocation = baseValue + "GINDetailsGetByLocation";
        public string GINGetById = baseValue + "GINGetById";
        public string GINGetAll = baseValue + "GINGetAll";


        //Delivery Orders
        public string DeliveryOrdersGetByLocation = baseValue + "DeliveryOrdersGetByLocation";
        public string DeliveryOrdersDetailsGetByLocation = baseValue + "DeliveryOrdersDetailsGetByLocation";

        //Pagination
        public string PaginationData = baseValue + "PaginationData";
        public string TransporterPaginationData = baseValue + "TransporterPaginationData";

        //App Data
        public string AppDataCreate = baseValue + "AppDataCreate";
        public string AppDataUpdate = baseValue + "AppDataUpdate";
        public string AppDataGet = baseValue + "AppDataGet";
        public string AppDataGetAll = baseValue + "AppDataGetAll";
        public string AppDataDelete = baseValue + "AppDataDelete";

        // Transporters
        public string TransporterGetByLocation = baseValue + "TransporterGetByLocation";
        public string TransporterGetByRegion = baseValue + "TransporterGetByRegion";
        public string TransporterGetLocation = baseValue + "TransporterGetLocation";
        public string TransporterCreate = baseValue + "TransporterCreate";

        //Access
        public string GetUserRoles = baseValue + "GetUserRoles";
        public string GetRolePermissions = baseValue + "GetRolePermissions";
        public string PermissionsGet = baseValue + "PermissionsGet";

        //Logs
        public string LogActivityCreate = baseValue + "LogActivityCreate";
        public string LogsGetAll = baseValue + "LogsGetAll";

        //Stocks
        public string StockMovementGet = baseValue + "StockMovementGet";
        public string StockTakeGet = baseValue + "StockTakeGet";

        public string GetAllCostDescriptions = baseValue + "GetAllCostDescriptions";

        public string NetWarehouseCreate = baseValue + "NetWarehouseCreate";
        public string NetWarehouseUpdate = baseValue + "NetWarehouseUpdate";
        public string BudgetRequestAdjustmentGetLastRequestCode = baseValue + "BudgetRequestAdjustmentGetLastRequestCode";
        public string BudgetRequestAdjustmentGet = baseValue + "BudgetRequestAdjustmentGet";
        public string BudgetRequestAdjustmentItemGet = baseValue + "BudgetRequestAdjustmentItemGet";
        public string BudgetRequestProcurementGet = baseValue + "BudgetRequestProcurementGet";
        public string BudgetRequestAdjustmentCreate = baseValue + "BudgetRequestAdjustmentCreate";
        public string BudgetRequestAdjustmentItemCreate = baseValue + "BudgetRequestAdjustmentItemCreate";
    }
}
