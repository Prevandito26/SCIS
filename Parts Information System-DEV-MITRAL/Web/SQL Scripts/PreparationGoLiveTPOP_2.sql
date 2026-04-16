use PartsInformationSystem

DECLARE @ParentId int
DECLARE @roleId int, @menuId int
-- Master_Menu
BEGIN
	-- create parent
	IF NOT EXISTS(SELECT * FROM Master_Menu WHERE URL = '#' and Name = 'T-POP')
	BEGIN
		INSERT INTO Master_Menu (ParentID, Name, URL, OrderNo, Icon, isActive, EntryDate, EntryBy)
		VALUES (1,'T-POP','#', 1,'fa fa-home', 1, GETDATE(),'system')
	END
	-- set parentid menu
	SET @ParentId = (SELECT TOP 1 ID FROM Master_Menu WHERE URL = '#' and Name = 'T-POP')
	-- create sub menu
	IF NOT EXISTS(SELECT * FROM Master_Menu WHERE URL = 'InvoiceWarehouse/Home' and Name = 'Dashboard')
	BEGIN
		INSERT INTO Master_Menu (ParentID, Name, URL, OrderNo, Icon, isActive, EntryDate, EntryBy)
		VALUES (@ParentId,'Dashboard','InvoiceWarehouse/Home', 1,'fa fa-dashboard', 1, GETDATE(),'system')
	END
	IF NOT EXISTS(SELECT * FROM Master_Menu WHERE URL = 'InvoiceWarehouse/DashboardFinance' and Name = 'Dashboard Finance')
	BEGIN
		INSERT INTO Master_Menu (ParentID, Name, URL, OrderNo, Icon, isActive, EntryDate, EntryBy)
		VALUES (@ParentId,'Dashboard Finance','InvoiceWarehouse/DashboardFinance', 1,'fa fa-dashboard', 1, GETDATE(),'system')
	END
	IF NOT EXISTS(SELECT * FROM Master_Menu WHERE URL = 'InvoiceWarehouse/ReportDashboard' and Name = 'Report')
	BEGIN
		INSERT INTO Master_Menu (ParentID, Name, URL, OrderNo, Icon, isActive, EntryDate, EntryBy)
		VALUES (@ParentId,'Report','InvoiceWarehouse/ReportDashboard', 2,'fa fa-bar-chart', 1, GETDATE(),'system')
	END
	IF NOT EXISTS(SELECT * FROM Master_Menu WHERE URL = 'InvoiceWarehouse/InvoiceRequest' and Name = 'Invoice Request')
	BEGIN
		INSERT INTO Master_Menu (ParentID, Name, URL, OrderNo, Icon, isActive, EntryDate, EntryBy)
		VALUES (1,'Invoice Request','InvoiceWarehouse/InvoiceRequest', 2,'fa fa-info', 1, GETDATE(),'system')
	END
	IF NOT EXISTS(SELECT * FROM Master_Menu WHERE URL = 'InvoiceWarehouse/AuthorizationLimit' and Name = 'T-POP Admin')
	BEGIN
		INSERT INTO Master_Menu (ParentID, Name, URL, OrderNo, Icon, isActive, EntryDate, EntryBy)
		VALUES (1,'T-POP Admin','InvoiceWarehouse/AuthorizationLimit', 2,'fa fa-info', 1, GETDATE(),'system')
	END
END
-- RoleAccess
BEGIN
	-- create role access
	IF NOT EXISTS(SELECT * FROM RoleAccess WHERE RoleName = 'IW_Vendor')
	BEGIN
		INSERT INTO RoleAccess (RoleName, Description, EntryDate, EntryBy) VALUES ('IW_Vendor', 'Vendor Warehouse', GETDATE(),'system')
	END

	IF NOT EXISTS(SELECT * FROM RoleAccess WHERE RoleName = 'IW_Warehouse_PIC')
	BEGIN
		INSERT INTO RoleAccess (RoleName, Description, EntryDate, EntryBy) VALUES ('IW_Warehouse_PIC', 'Warehouse PIC', GETDATE(),'system')
	END

	IF NOT EXISTS(SELECT * FROM RoleAccess WHERE RoleName = 'IW_Yard_Leader')
	BEGIN
		INSERT INTO RoleAccess (RoleName, Description, EntryDate, EntryBy) VALUES ('IW_Yard_Leader', 'Yard Leader', GETDATE(),'system')
	END

	IF NOT EXISTS(SELECT * FROM RoleAccess WHERE RoleName = 'IW_Warehouse_Manager')
	BEGIN
		INSERT INTO RoleAccess (RoleName, Description, EntryDate, EntryBy) VALUES ('IW_Warehouse_Manager', 'Warehouse Manager', GETDATE(),'system')
	END

	IF NOT EXISTS(SELECT * FROM RoleAccess WHERE RoleName = 'IW_Division_Head')
	BEGIN
		INSERT INTO RoleAccess (RoleName, Description, EntryDate, EntryBy) VALUES ('IW_Division_Head', 'Division Head', GETDATE(),'system')
	END

	IF NOT EXISTS(SELECT * FROM RoleAccess WHERE RoleName = 'IW_Chief_BOD')
	BEGIN
		INSERT INTO RoleAccess (RoleName, Description, EntryDate, EntryBy) VALUES ('IW_Chief_BOD', 'Chief/BOD', GETDATE(),'system')
	END

	IF NOT EXISTS(SELECT * FROM RoleAccess WHERE RoleName = 'IW_Finance')
	BEGIN
		INSERT INTO RoleAccess (RoleName, Description, EntryDate, EntryBy) VALUES ('IW_Finance', 'Finance Warehouse', GETDATE(),'system')
	END

	IF NOT EXISTS(SELECT * FROM RoleAccess WHERE RoleName = 'IW_Admin')
	BEGIN
		INSERT INTO RoleAccess (RoleName, Description, EntryDate, EntryBy) VALUES ('IW_Admin', 'Administrator', GETDATE(),'system')
	END

	IF NOT EXISTS(SELECT * FROM RoleAccess WHERE RoleName = 'IW_BOD')
	BEGIN
		INSERT INTO RoleAccess (RoleName, Description, EntryDate, EntryBy) VALUES ('IW_BOD', 'BOD', GETDATE(),'system')
	END
END
BEGIN
	SET @roleId = (SELECT TOP 1 RoleID FROM RoleAccess Where RoleName = 'IW_Vendor')
	IF NOT EXISTS(SELECT * FROM UserAccess WHERE UserID = '0002004099')
	BEGIN
		INSERT INTO PartsInformationSystem.dbo.UserAccess (UserID, FullName, Email,Password, RoleID, Status, EntryDate, EntryBy) 
		VALUES ('0002004099', 'PT. ASTRA GRAPHIA TBK','v.antigravity02@trakindo.co.id','000677',@roleId,1,GETDATE(),'v.antigravity02') 
	END

	IF NOT EXISTS(SELECT * FROM UserAccess WHERE UserID = '0002008091')
	BEGIN
		INSERT INTO PartsInformationSystem.dbo.UserAccess (UserID, FullName, Email,Password, RoleID, Status, EntryDate, EntryBy) 
		VALUES ('0002008091', 'PT. EMSADA CIPTA LESTARI','emsadaho@gmail.com','000746',@roleId,1,GETDATE(),'v.antigravity02') 
	END
END
-- UserAccess_Role
BEGIN
	SET @roleId = (SELECT TOP 1 RoleID FROM RoleAccess Where RoleName = 'IW_Vendor')
	IF NOT EXISTS(SELECT * FROM UserAccess_Role WHERE UserID = '0002004099' AND RoleID = @roleId)
	BEGIN
		INSERT INTO UserAccess_Role (UserID, RoleID, RoleMode) VALUES ('0002004099', @roleId, 'Read')
	END
	IF NOT EXISTS(SELECT * FROM UserAccess_Role WHERE UserID = '0002008091' AND RoleID = @roleId)
	BEGIN
		INSERT INTO UserAccess_Role (UserID, RoleID, RoleMode) VALUES ('0002008091', @roleId, 'Read')
	END
END