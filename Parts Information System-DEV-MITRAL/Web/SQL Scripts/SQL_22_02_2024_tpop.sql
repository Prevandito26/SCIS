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
	VALUES (@ParentId,'Dasahboard','InvoiceWarehouse/Home', 1,'fa fa-dashboard', 1, GETDATE(),'system')
END
IF NOT EXISTS(SELECT * FROM Master_Menu WHERE URL = 'InvoiceWarehouse/DashboardFinance' and Name = 'Dashboard')
BEGIN
	INSERT INTO Master_Menu (ParentID, Name, URL, OrderNo, Icon, isActive, EntryDate, EntryBy)
	VALUES (@ParentId,'Dasahboard','InvoiceWarehouse/DashboardFinance', 1,'fa fa-dashboard', 1, GETDATE(),'system')
END
IF NOT EXISTS(SELECT * FROM Master_Menu WHERE URL = 'InvoiceWarehouse/ReportDashboard' and Name = 'Report')
BEGIN
	INSERT INTO Master_Menu (ParentID, Name, URL, OrderNo, Icon, isActive, EntryDate, EntryBy)
	VALUES (@ParentId,'Dasahboard','InvoiceWarehouse/ReportDashboard', 2,'fa fa-bar-chart', 1, GETDATE(),'system')
END
IF NOT EXISTS(SELECT * FROM Master_Menu WHERE URL = 'InvoiceWarehouse/InvoiceRequest' and Name = 'Invoice Request')
BEGIN
	INSERT INTO Master_Menu (ParentID, Name, URL, OrderNo, Icon, isActive, EntryDate, EntryBy)
	VALUES (1,'Invoice Request','InvoiceWarehouse/InvoiceRequest', 2,'fa fa-info', 1, GETDATE(),'system')
END
IF NOT EXISTS(SELECT * FROM Master_Menu WHERE URL = 'InvoiceWarehouse/AuthorizationLimit' and Name = 'T-POP')
BEGIN
	INSERT INTO Master_Menu (ParentID, Name, URL, OrderNo, Icon, isActive, EntryDate, EntryBy)
	VALUES (1,'T-POP','InvoiceWarehouse/AuthorizationLimit', 2,'fa fa-info', 1, GETDATE(),'system')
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

	IF NOT EXISTS(SELECT * FROM RoleAccess WHERE RoleName = 'IW_Warehouse Manager')
	BEGIN
		INSERT INTO RoleAccess (RoleName, Description, EntryDate, EntryBy) VALUES ('IW_Warehouse Manager', 'Warehouse Manager', GETDATE(),'system')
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
		INSERT INTO RoleAccess (RoleName, Description, EntryDate, EntryBy) VALUES ('IW_Finance', 'Finance', GETDATE(),'system')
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
-- Role_Access_Menu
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
--User access
BEGIN
	SET @roleId = (SELECT TOP 1 RoleID FROM RoleAccess Where RoleName = 'IW_Vendor')
	IF NOT EXISTS(SELECT * FROM UserAccess WHERE UserID = '0002004099')
	BEGIN
		INSERT INTO PartsInformationSystem.dbo.UserAccess (UserID, FullName, Email,Password, RoleID, Status, EntryDate, EntryBy) 
		VALUES ('0002004099', 'PT. ASTRA GRAPHIA TBK','v.antigravity02@trakindo.co.id','trakindo',@roleId,1,GETDATE(),'v.antigravity02') 
	END

	IF NOT EXISTS(SELECT * FROM UserAccess WHERE UserID = 'emsada.cipta.lestari')
	BEGIN
		INSERT INTO PartsInformationSystem.dbo.UserAccess (UserID, FullName, Email,Password, RoleID, Status, EntryDate, EntryBy) 
		VALUES ('emsada.cipta.lestari', 'PT Emsada Cipta Lestari','v.antigravity02@trakindo.co.id','trakindo',@roleId,1,GETDATE(),'v.antigravity02') 
	END

	SET @roleId = (SELECT TOP 1 RoleID FROM RoleAccess Where RoleName = 'IW_Warehouse_PIC')
	IF NOT EXISTS(SELECT * FROM UserAccess WHERE UserID = 'xupj21nbp')
	BEGIN
		INSERT INTO PartsInformationSystem.dbo.UserAccess (UserID, FullName, Email,Password, RoleID, Status, EntryDate, EntryBy) 
		VALUES ('xupj21nbp', 'Novizari Putri','v.antigravity02@trakindo.co.id','trakindo',@roleId,1,GETDATE(),'v.antigravity02') 
	END
	IF NOT EXISTS(SELECT * FROM UserAccess WHERE UserID = 'ahmad.d.amalyani')
	BEGIN
		INSERT INTO PartsInformationSystem.dbo.UserAccess (UserID, FullName, Email,Password, RoleID, Status, EntryDate, EntryBy) 
		VALUES ('ahmad.d.amalyani', 'Ahmad D. Amalyani','v.antigravity02@trakindo.co.id','trakindo',@roleId,1,GETDATE(),'v.antigravity02') 
	END

	SET @roleId = (SELECT TOP 1 RoleID FROM RoleAccess Where RoleName = 'IW_Yard_Leader')
	IF NOT EXISTS(SELECT * FROM UserAccess WHERE UserID = 'XUPJ21KSC')
	BEGIN
		INSERT INTO PartsInformationSystem.dbo.UserAccess (UserID, FullName, Email,Password, RoleID, Status, EntryDate, EntryBy) 
		VALUES ('XUPJ21KSC', 'Koirul Aschurin','v.antigravity02@trakindo.co.id','trakindo',@roleId,1,GETDATE(),'v.antigravity02') 
	END
	IF NOT EXISTS(SELECT * FROM UserAccess WHERE UserID = 'XUPJ21EDO')
	BEGIN
		INSERT INTO PartsInformationSystem.dbo.UserAccess (UserID, FullName, Email,Password, RoleID, Status, EntryDate, EntryBy) 
		VALUES ('XUPJ21EDO', 'Edi Purnomo','v.antigravity02@trakindo.co.id','trakindo',@roleId,1,GETDATE(),'v.antigravity02') 
	END

	SET @roleId = (SELECT TOP 1 RoleID FROM RoleAccess Where RoleName = 'IW_Warehouse_Manager')
	IF NOT EXISTS(SELECT * FROM UserAccess WHERE UserID = 'xupj21sji')
	BEGIN
		INSERT INTO PartsInformationSystem.dbo.UserAccess (UserID, FullName, Email,Password, RoleID, Status, EntryDate, EntryBy) 
		VALUES ('xupj21sji', 'Sapto Aji','v.antigravity02@trakindo.co.id','trakindo',@roleId,1,GETDATE(),'v.antigravity02') 
	END

	SET @roleId = (SELECT TOP 1 RoleID FROM RoleAccess Where RoleName = 'IW_Division_Head')
	IF NOT EXISTS(SELECT * FROM UserAccess WHERE UserID = 'XUPJ21APA')
	BEGIN
		INSERT INTO PartsInformationSystem.dbo.UserAccess (UserID, FullName, Email,Password, RoleID, Status, EntryDate, EntryBy) 
		VALUES ('XUPJ21APA', 'Arif Prawira','v.antigravity02@trakindo.co.id','trakindo',@roleId,1,GETDATE(),'v.antigravity02') 
	END

	SET @roleId = (SELECT TOP 1 RoleID FROM RoleAccess Where RoleName = 'IW_Chief_BOD')
	IF NOT EXISTS(SELECT * FROM UserAccess WHERE UserID = 'XUPJ21ARA')
	BEGIN
		INSERT INTO PartsInformationSystem.dbo.UserAccess (UserID, FullName, Email,Password, RoleID, Status, EntryDate, EntryBy) 
		VALUES ('XUPJ21APA', 'Ali Ridho Alhabsyi','v.antigravity02@trakindo.co.id','trakindo',@roleId,1,GETDATE(),'v.antigravity02') 
	END

	IF NOT EXISTS(SELECT * FROM UserAccess WHERE UserID = 'xupj21rhi')
	BEGIN
		INSERT INTO PartsInformationSystem.dbo.UserAccess (UserID, FullName, Email,Password, RoleID, Status, EntryDate, EntryBy) 
		VALUES ('xupj21rhi', 'Bari Hamami','v.antigravity02@trakindo.co.id','trakindo',@roleId,1,GETDATE(),'v.antigravity02') 
	END

	SET @roleId = (SELECT TOP 1 RoleID FROM RoleAccess Where RoleName = 'IW_Finance')
	IF NOT EXISTS(SELECT * FROM UserAccess WHERE UserID = 'XUPJ21LMA')
	BEGIN
		INSERT INTO PartsInformationSystem.dbo.UserAccess (UserID, FullName, Email,Password, RoleID, Status, EntryDate, EntryBy) 
		VALUES ('XUPJ21LMA', 'Lia Muliana','v.antigravity02@trakindo.co.id','trakindo',@roleId,1,GETDATE(),'v.antigravity02') 
	END
	IF NOT EXISTS(SELECT * FROM UserAccess WHERE UserID = 'XUPJ21MML')
	BEGIN
		INSERT INTO PartsInformationSystem.dbo.UserAccess (UserID, FullName, Email,Password, RoleID, Status, EntryDate, EntryBy) 
		VALUES ('XUPJ21MML', 'Mia Amelia','v.antigravity02@trakindo.co.id','trakindo',@roleId,1,GETDATE(),'v.antigravity02') 
	END
	IF NOT EXISTS(SELECT * FROM UserAccess WHERE UserID = 'yusuf.arinanto')
	BEGIN
		INSERT INTO PartsInformationSystem.dbo.UserAccess (UserID, FullName, Email,Password, RoleID, Status, EntryDate, EntryBy) 
		VALUES ('yusuf.arinanto', 'Yusuf Arinanto','v.antigravity02@trakindo.co.id','trakindo',@roleId,1,GETDATE(),'v.antigravity02') 
	END

	SET @roleId = (SELECT TOP 1 RoleID FROM RoleAccess Where RoleName = 'IW_Admin')
	IF NOT EXISTS(SELECT * FROM UserAccess WHERE UserID = 'XUPJ21LMA')
	BEGIN
		INSERT INTO PartsInformationSystem.dbo.UserAccess (UserID, FullName, Email,Password, RoleID, Status, EntryDate, EntryBy) 
		VALUES ('iw.admin', 'Administrator','v.antigravity02@trakindo.co.id','trakindo',@roleId,1,GETDATE(),'v.antigravity02') 
	END
END
-- UserAccess_Role
BEGIN
	SET @roleId = (SELECT TOP 1 RoleID FROM RoleAccess Where RoleName = 'IW_Vendor')
	IF NOT EXISTS(SELECT * FROM UserAccess_Role WHERE UserID = '0002004099' AND RoleID = @roleId)
	BEGIN
		INSERT INTO UserAccess_Role (UserID, RoleID, RoleMode) VALUES ('0002004099', @roleId, 'Read')
	END
	IF NOT EXISTS(SELECT * FROM UserAccess_Role WHERE UserID = 'emsada.cipta.lestari' AND RoleID = @roleId)
	BEGIN
		INSERT INTO UserAccess_Role (UserID, RoleID, RoleMode) VALUES ('emsada.cipta.lestari', @roleId, 'Read')
	END

	SET @roleId = (SELECT TOP 1 RoleID FROM RoleAccess Where RoleName = 'IW_Warehouse_PIC')
	IF NOT EXISTS(SELECT * FROM UserAccess WHERE UserID = 'xupj21nbp')
	BEGIN
		INSERT INTO UserAccess_Role (UserID, RoleID, RoleMode) 
		VALUES ('xupj21nbp', @roleId, 'Read')
	END
	IF NOT EXISTS(SELECT * FROM UserAccess WHERE UserID = 'ahmad.d.amalyani')
	BEGIN
		INSERT INTO UserAccess_Role (UserID, RoleID, RoleMode) 
		VALUES ('ahmad.d.amalyani', @roleId, 'Read')
	END

	SET @roleId = (SELECT TOP 1 RoleID FROM RoleAccess Where RoleName = 'IW_Yard_Leader')
	IF NOT EXISTS(SELECT * FROM UserAccess WHERE UserID = 'XUPJ21KSC')
	BEGIN
		INSERT INTO UserAccess_Role (UserID, RoleID, RoleMode) 
		VALUES ('XUPJ21KSC', @roleId, 'Read')
	END
	IF NOT EXISTS(SELECT * FROM UserAccess WHERE UserID = 'XUPJ21EDO')
	BEGIN
		INSERT INTO UserAccess_Role (UserID, RoleID, RoleMode) 
		VALUES ('XUPJ21EDO', @roleId, 'Read')
	END

	SET @roleId = (SELECT TOP 1 RoleID FROM RoleAccess Where RoleName = 'IW_Warehouse_Manager')
	IF NOT EXISTS(SELECT * FROM UserAccess WHERE UserID = 'xupj21sji')
	BEGIN
		INSERT INTO UserAccess_Role (UserID, RoleID, RoleMode) 
		VALUES ('xupj21sji', @roleId, 'Read')
	END

	SET @roleId = (SELECT TOP 1 RoleID FROM RoleAccess Where RoleName = 'IW_Division_Head')
	IF NOT EXISTS(SELECT * FROM UserAccess WHERE UserID = 'XUPJ21APA')
	BEGIN
		INSERT INTO UserAccess_Role (UserID, RoleID, RoleMode) 
		VALUES ('XUPJ21APA', @roleId, 'Read')
	END

	SET @roleId = (SELECT TOP 1 RoleID FROM RoleAccess Where RoleName = 'IW_Chief_BOD')
	IF NOT EXISTS(SELECT * FROM UserAccess WHERE UserID = 'XUPJ21ARA')
	BEGIN
		INSERT INTO UserAccess_Role (UserID, RoleID, RoleMode) 
		VALUES ('XUPJ21APA', @roleId, 'Read')
	END

	IF NOT EXISTS(SELECT * FROM UserAccess WHERE UserID = 'xupj21rhi')
	BEGIN
		INSERT INTO UserAccess_Role (UserID, RoleID, RoleMode) 
		VALUES ('xupj21rhi', @roleId, 'Read')
	END

	SET @roleId = (SELECT TOP 1 RoleID FROM RoleAccess Where RoleName = 'IW_Finance')
	IF NOT EXISTS(SELECT * FROM UserAccess WHERE UserID = 'XUPJ21LMA')
	BEGIN
		INSERT INTO UserAccess_Role (UserID, RoleID, RoleMode) 
		VALUES ('XUPJ21LMA', @roleId, 'Read')
	END
	IF NOT EXISTS(SELECT * FROM UserAccess WHERE UserID = 'XUPJ21MML')
	BEGIN
		INSERT INTO UserAccess_Role (UserID, RoleID, RoleMode) 
		VALUES ('XUPJ21MML', @roleId, 'Read')
	END
	IF NOT EXISTS(SELECT * FROM UserAccess WHERE UserID = 'yusuf.arinanto')
	BEGIN
		INSERT INTO UserAccess_Role (UserID, RoleID, RoleMode) 
		VALUES ('yusuf.arinanto', @roleId, 'Read')
	END

	SET @roleId = (SELECT TOP 1 RoleID FROM RoleAccess Where RoleName = 'IW_Admin')
	IF NOT EXISTS(SELECT * FROM UserAccess WHERE UserID = 'XUPJ21LMA')
	BEGIN
		INSERT INTO UserAccess_Role (UserID, RoleID, RoleMode) 
		VALUES ('iw.admin', @roleId, 'Read')
	END
END