USE [FRA_CMS]
GO

/****** Object:  StoredProcedure [dbo].[BudgetRequests24HrsAutoApproval]    Script Date: 13/02/2024 12:51:52 pm ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[BudgetRequests24HrsAutoApproval]
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @AutoApprovedBudgetRequests TABLE (
        ID INT,
		RequestCode NVARCHAR(50),
        CreatedBy NVARCHAR(100),
        CreatedOn DATETIME,
        WorkflowStatus NVARCHAR(50)
    );

    -- Update BudgetRequests with CreatedBy within the last 24 hours and workflow status not 'Approved' or 'Declined' to 'Approved'
    UPDATE BudgetRequest
    SET WorkflowStatus = 'Approved'
    OUTPUT inserted.Id, inserted.RequestCode, inserted.CreatedBy, inserted.CreatedOn, inserted.WorkflowStatus INTO @AutoApprovedBudgetRequests
    WHERE CreatedBy IN (
            SELECT CreatedBy
            FROM BudgetRequest
            WHERE CreatedOn >= DATEADD(day, -1, GETDATE()) -- Created within the last 24 hours
            )
        AND WorkflowStatus NOT IN ('Approved', 'Declined');

    -- Update BudgetRequestApprovals status to 0 for records associated with BudgetRequests updated above
    UPDATE BudgetRequestApprovals
    SET Status = 0
    WHERE BudgetRequestID IN (
            SELECT Id
            FROM BudgetRequest
            WHERE CreatedOn >= DATEADD(day, -1, GETDATE()) -- Created within the last 24 hours
            );

   -- Insert new records into BudgetRequestApprovals for BudgetRequests updated above, only if they were not previously approved
   INSERT INTO [dbo].[BudgetRequestApprovals] (
        [UserId], [WorkflowMasterId], [WorkflowStatus], [WorkflowItemId], [BudgetRequestId],
        [ApprovalGroupId], [Reason], [NextStepSuccess], [NextStepFailure], [CurrentStep],
		[Status], [CreatedBy], [CreatedOn])
   SELECT UserId, WorkFlowMasterId, 'Approved', 0, Id, 0, 'Auto Approval After 24 Hours',
   0,0,0,1, CreatedBy, GETDATE() -- Status 1 indicates Approved
   FROM BudgetRequest
    WHERE CreatedOn >= DATEADD(day, -1, GETDATE()) -- Created within the last 24 hours
        AND WorkflowStatus = 'Approved'
        AND Id NOT IN (
            SELECT BudgetRequestId
            FROM BudgetRequestApprovals
            WHERE Status = 1 -- Approved
            );

    -- Return list of auto-approved BudgetRequests
    SELECT ID, RequestCode, CreatedBy, CreatedOn, WorkflowStatus FROM @AutoApprovedBudgetRequests;
END;
GO


