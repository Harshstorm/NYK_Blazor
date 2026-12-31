select * from Organisations
select * from Units
select * from Users
select * from UserRoles
select * from Modules order by SortOrder ASC
select * from Roles_Modules
select * from Customers
select * from Modules order by SortOrder ASC
select * from Colors order by CreatedAt DESC
select * from ShippingLines
select * from Vessels
select * from Destinations
select * from Transporters
select * from Models
select * from Variants
select * from Drivers
select * from Cities
select * from States
select * from Countries
select * from Roles_Modules
select * from Stages order by StageOrder asc
select * from ParkingZones
select * from ParkingBays
select * from ParkingSlots

select * from LoginRecord

delete from LoginRecord

exec sp_rename 'dbo.Users.Session',	 'SessionId', 'COLUMN';

ALTER TABLE dbo.Users
ADD SessionId UNIQUEIDENTIFIER NULL;

ALTER TABLE dbo.Users
DROP CONSTRAINT DF__Users__Session__5DEAEAF5;

update Users set SessionId = NULL

select * from Organisations where Id = 'c4fd622d-a775-4b32-9c12-b23b093a7d05'
