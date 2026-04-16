use [Invoice_Warehouse]

DELETE FROM [dbo].[Batches]
DBCC CHECKIDENT ('[Batches]', RESEED, 0);
DELETE FROM [dbo].[FileAssignee]
DBCC CHECKIDENT ('[FileAssignee]', RESEED, 0);
DELETE FROM [dbo].[FilesStatusHistory]
DBCC CHECKIDENT ('[FilesStatusHistory]', RESEED, 0);
DELETE FROM [dbo].[Files]
DBCC CHECKIDENT ('[Files]', RESEED, 0);
DELETE FROM [dbo].[PricingDetail]
DBCC CHECKIDENT ('[PricingDetail]', RESEED, 0);
DELETE FROM [dbo].[DocumentStatusHistory]
DBCC CHECKIDENT ('[DocumentStatusHistory]', RESEED, 0);
DELETE FROM [dbo].[Document]
DBCC CHECKIDENT ('[Document]', RESEED, 0);
DELETE FROM [dbo].[Db_Migrations]