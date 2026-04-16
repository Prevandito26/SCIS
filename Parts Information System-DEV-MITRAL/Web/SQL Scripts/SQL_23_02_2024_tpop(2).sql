use PartsInformationSystem
DELETE FROM Role_Access_Menu where roleid >= 73 OR MenuID >= 273 or convert(date,entrydate) = '2024-02-23'
Update master_menu set Name ='Dashboard' Where URL like '%InvoiceWarehouse%' and Name = 'Dasahboard'
DECLARE @ParentId int
DECLARE @roleId int, @menuId int
BEGIN
	-- ----------------------------------------------------------------------------------------------------------------------------------------
	SET @roleId = (SELECT TOP 1 RoleID FROM RoleAccess Where RoleName = 'IW_Vendor')
	SET @menuId = (SELECT TOP 1 ID FROM Master_Menu Where URL = '#' and Name = 'T-POP')
	IF NOT EXISTS(SELECT * FROM Role_Access_Menu WHERE RoleID = @roleId and menuId = @menuId)
	BEGIN
		INSERT INTO Role_Access_Menu (RoleID, MenuID, isRead, isCreate,isUpdated,isDeleted,EntryDate, EntryBy) 
		VALUES (@roleId, @menuId,1,1,1,1, GETDATE(), 'system')
	END
	SET @menuId = (SELECT TOP 1 ID FROM Master_Menu Where URL = 'InvoiceWarehouse/Home' and Name = 'Dashboard')
	IF NOT EXISTS(SELECT * FROM Role_Access_Menu WHERE RoleID = @roleId and menuId = @menuId)
	BEGIN
		INSERT INTO Role_Access_Menu (RoleID, MenuID, isRead, isCreate,isUpdated,isDeleted,EntryDate, EntryBy) 
		VALUES (@roleId, @menuId,1,1,1,1, GETDATE(), 'system')
	END
	-- ----------------------------------------------------------------------------------------------------------------------------------------
	SET @roleId = (SELECT TOP 1 RoleID FROM RoleAccess Where RoleName = 'IW_Warehouse_PIC')
	SET @menuId = (SELECT TOP 1 ID FROM Master_Menu Where URL = 'InvoiceWarehouse/Home' and Name = 'Dashboard')
	IF NOT EXISTS(SELECT * FROM Role_Access_Menu WHERE RoleID = @roleId and menuId = @menuId)
	BEGIN
		INSERT INTO Role_Access_Menu (RoleID, MenuID, isRead, isCreate,isUpdated,isDeleted,EntryDate, EntryBy) 
		VALUES (@roleId, @menuId,1,1,1,1, GETDATE(), 'system')
	END
	SET @menuId = (SELECT TOP 1 ID FROM Master_Menu Where URL = 'InvoiceWarehouse/ReportDashboard' and Name = 'Report')
	IF NOT EXISTS(SELECT * FROM Role_Access_Menu WHERE RoleID = @roleId and menuId = @menuId)
	BEGIN
		INSERT INTO Role_Access_Menu (RoleID, MenuID, isRead, isCreate,isUpdated,isDeleted,EntryDate, EntryBy) 
		VALUES (@roleId, @menuId,1,1,1,1, GETDATE(), 'system')
	END
	SET @menuId = (SELECT TOP 1 ID FROM Master_Menu Where URL = '#' and Name = 'T-POP')
	IF NOT EXISTS(SELECT * FROM Role_Access_Menu WHERE RoleID = @roleId and menuId = @menuId)
	BEGIN
		INSERT INTO Role_Access_Menu (RoleID, MenuID, isRead, isCreate,isUpdated,isDeleted,EntryDate, EntryBy) 
		VALUES (@roleId, @menuId,1,1,1,1, GETDATE(), 'system')
	END
	-- ----------------------------------------------------------------------------------------------------------------------------------------
	SET @roleId = (SELECT TOP 1 RoleID FROM RoleAccess Where RoleName = 'IW_Yard_Leader')
	SET @menuId = (SELECT TOP 1 ID FROM Master_Menu Where URL = 'InvoiceWarehouse/Home' and Name = 'Dashboard')
	IF NOT EXISTS(SELECT * FROM Role_Access_Menu WHERE RoleID = @roleId and menuId = @menuId)
	BEGIN
		INSERT INTO Role_Access_Menu (RoleID, MenuID, isRead, isCreate,isUpdated,isDeleted,EntryDate, EntryBy) 
		VALUES (@roleId, @menuId,1,1,1,1, GETDATE(), 'system')
	END
	SET @menuId = (SELECT TOP 1 ID FROM Master_Menu Where URL = 'InvoiceWarehouse/ReportDashboard' and Name = 'Report')
	IF NOT EXISTS(SELECT * FROM Role_Access_Menu WHERE RoleID = @roleId and menuId = @menuId)
	BEGIN
		INSERT INTO Role_Access_Menu (RoleID, MenuID, isRead, isCreate,isUpdated,isDeleted,EntryDate, EntryBy) 
		VALUES (@roleId, @menuId,1,1,1,1, GETDATE(), 'system')
	END
	SET @menuId = (SELECT TOP 1 ID FROM Master_Menu Where URL = '#' and Name = 'T-POP')
	IF NOT EXISTS(SELECT * FROM Role_Access_Menu WHERE RoleID = @roleId and menuId = @menuId)
	BEGIN
		INSERT INTO Role_Access_Menu (RoleID, MenuID, isRead, isCreate,isUpdated,isDeleted,EntryDate, EntryBy) 
		VALUES (@roleId, @menuId,1,1,1,1, GETDATE(), 'system')
	END
	-- ----------------------------------------------------------------------------------------------------------------------------------------
	SET @roleId = (SELECT TOP 1 RoleID FROM RoleAccess Where RoleName = 'IW_Warehouse_Manager')
	SET @menuId = (SELECT TOP 1 ID FROM Master_Menu Where URL = 'InvoiceWarehouse/Home' and Name = 'Dashboard')
	IF NOT EXISTS(SELECT * FROM Role_Access_Menu WHERE RoleID = @roleId and menuId = @menuId)
	BEGIN
		INSERT INTO Role_Access_Menu (RoleID, MenuID, isRead, isCreate,isUpdated,isDeleted,EntryDate, EntryBy) 
		VALUES (@roleId, @menuId,1,1,1,1, GETDATE(), 'system')
	END
	SET @menuId = (SELECT TOP 1 ID FROM Master_Menu Where URL = 'InvoiceWarehouse/ReportDashboard' and Name = 'Report')
	IF NOT EXISTS(SELECT * FROM Role_Access_Menu WHERE RoleID = @roleId and menuId = @menuId)
	BEGIN
		INSERT INTO Role_Access_Menu (RoleID, MenuID, isRead, isCreate,isUpdated,isDeleted,EntryDate, EntryBy) 
		VALUES (@roleId, @menuId,1,1,1,1, GETDATE(), 'system')
	END
	SET @menuId = (SELECT TOP 1 ID FROM Master_Menu Where URL = '#' and Name = 'T-POP')
	IF NOT EXISTS(SELECT * FROM Role_Access_Menu WHERE RoleID = @roleId and menuId = @menuId)
	BEGIN
		INSERT INTO Role_Access_Menu (RoleID, MenuID, isRead, isCreate,isUpdated,isDeleted,EntryDate, EntryBy) 
		VALUES (@roleId, @menuId,1,1,1,1, GETDATE(), 'system')
	END
	-- ----------------------------------------------------------------------------------------------------------------------------------------
	SET @roleId = (SELECT TOP 1 RoleID FROM RoleAccess Where RoleName = 'IW_Division_Head')
	SET @menuId = (SELECT TOP 1 ID FROM Master_Menu Where URL = 'InvoiceWarehouse/Home' and Name = 'Dashboard')
	IF NOT EXISTS(SELECT * FROM Role_Access_Menu WHERE RoleID = @roleId and menuId = @menuId)
	BEGIN
		INSERT INTO Role_Access_Menu (RoleID, MenuID, isRead, isCreate,isUpdated,isDeleted,EntryDate, EntryBy) 
		VALUES (@roleId, @menuId,1,1,1,1, GETDATE(), 'system')
	END
	SET @menuId = (SELECT TOP 1 ID FROM Master_Menu Where URL = 'InvoiceWarehouse/ReportDashboard' and Name = 'Report')
	IF NOT EXISTS(SELECT * FROM Role_Access_Menu WHERE RoleID = @roleId and menuId = @menuId)
	BEGIN
		INSERT INTO Role_Access_Menu (RoleID, MenuID, isRead, isCreate,isUpdated,isDeleted,EntryDate, EntryBy) 
		VALUES (@roleId, @menuId,1,1,1,1, GETDATE(), 'system')
	END
	SET @menuId = (SELECT TOP 1 ID FROM Master_Menu Where URL = '#' and Name = 'T-POP')
	IF NOT EXISTS(SELECT * FROM Role_Access_Menu WHERE RoleID = @roleId and menuId = @menuId)
	BEGIN
		INSERT INTO Role_Access_Menu (RoleID, MenuID, isRead, isCreate,isUpdated,isDeleted,EntryDate, EntryBy) 
		VALUES (@roleId, @menuId,1,1,1,1, GETDATE(), 'system')
	END
	-- ----------------------------------------------------------------------------------------------------------------------------------------
	SET @roleId = (SELECT TOP 1 RoleID FROM RoleAccess Where RoleName = 'IW_Chief_BOD')
	SET @menuId = (SELECT TOP 1 ID FROM Master_Menu Where URL = 'InvoiceWarehouse/Home' and Name = 'Dashboard')
	IF NOT EXISTS(SELECT * FROM Role_Access_Menu WHERE RoleID = @roleId and menuId = @menuId)
	BEGIN
		INSERT INTO Role_Access_Menu (RoleID, MenuID, isRead, isCreate,isUpdated,isDeleted,EntryDate, EntryBy) 
		VALUES (@roleId, @menuId,1,1,1,1, GETDATE(), 'system')
	END
	SET @menuId = (SELECT TOP 1 ID FROM Master_Menu Where URL = 'InvoiceWarehouse/ReportDashboard' and Name = 'Report')
	IF NOT EXISTS(SELECT * FROM Role_Access_Menu WHERE RoleID = @roleId and menuId = @menuId)
	BEGIN
		INSERT INTO Role_Access_Menu (RoleID, MenuID, isRead, isCreate,isUpdated,isDeleted,EntryDate, EntryBy) 
		VALUES (@roleId, @menuId,1,1,1,1, GETDATE(), 'system')
	END
	SET @menuId = (SELECT TOP 1 ID FROM Master_Menu Where URL = '#' and Name = 'T-POP')
	IF NOT EXISTS(SELECT * FROM Role_Access_Menu WHERE RoleID = @roleId and menuId = @menuId)
	BEGIN
		INSERT INTO Role_Access_Menu (RoleID, MenuID, isRead, isCreate,isUpdated,isDeleted,EntryDate, EntryBy) 
		VALUES (@roleId, @menuId,1,1,1,1, GETDATE(), 'system')
	END
	-- ----------------------------------------------------------------------------------------------------------------------------------------
	SET @roleId = (SELECT TOP 1 RoleID FROM RoleAccess Where RoleName = 'IW_Finance')
	SET @menuId = (SELECT TOP 1 ID FROM Master_Menu Where URL = 'InvoiceWarehouse/DashboardFinance' and Name = 'Dashboard')
	IF NOT EXISTS(SELECT * FROM Role_Access_Menu WHERE RoleID = @roleId and menuId = @menuId)
	BEGIN
		INSERT INTO Role_Access_Menu (RoleID, MenuID, isRead, isCreate,isUpdated,isDeleted,EntryDate, EntryBy) 
		VALUES (@roleId, @menuId,1,1,1,1, GETDATE(), 'system')
	END
	SET @menuId = (SELECT TOP 1 ID FROM Master_Menu Where URL = 'InvoiceWarehouse/ReportDashboard' and Name = 'Report')
	IF NOT EXISTS(SELECT * FROM Role_Access_Menu WHERE RoleID = @roleId and menuId = @menuId)
	BEGIN
		INSERT INTO Role_Access_Menu (RoleID, MenuID, isRead, isCreate,isUpdated,isDeleted,EntryDate, EntryBy) 
		VALUES (@roleId, @menuId,1,1,1,1, GETDATE(), 'system')
	END
	SET @menuId = (SELECT TOP 1 ID FROM Master_Menu Where URL = '#' and Name = 'T-POP')
	IF NOT EXISTS(SELECT * FROM Role_Access_Menu WHERE RoleID = @roleId and menuId = @menuId)
	BEGIN
		INSERT INTO Role_Access_Menu (RoleID, MenuID, isRead, isCreate,isUpdated,isDeleted,EntryDate, EntryBy) 
		VALUES (@roleId, @menuId,1,1,1,1, GETDATE(), 'system')
	END
	-- ----------------------------------------------------------------------------------------------------------------------------------------
	SET @roleId = (SELECT TOP 1 RoleID FROM RoleAccess Where RoleName = 'IW_Admin')
	SET @menuId = (SELECT TOP 1 ID FROM Master_Menu Where URL = 'InvoiceWarehouse/AuthorizationLimit' and Name = 'T-POP')
	IF NOT EXISTS(SELECT * FROM Role_Access_Menu WHERE RoleID = @roleId and menuId = @menuId)
	BEGIN
		INSERT INTO Role_Access_Menu (RoleID, MenuID, isRead, isCreate,isUpdated,isDeleted,EntryDate, EntryBy) 
		VALUES (@roleId, @menuId,1,1,1,1, GETDATE(), 'system')
	END
END