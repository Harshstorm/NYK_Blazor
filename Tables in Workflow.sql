select * from tblPreGateIn         --------- Truck Reporting
select * from tblTrailerIN         --------- Trailer GateIn 
select * from tblGateIN            --------- VIN's Unloading
select * from tblReceivingArea
select * from ReceivingMaster 
select * from tblTrailerOUT
select * from tblPrePDIMovement
select * from tblPDIINRework
select * from tblPDIINRework_Report

select * from tblCheckSheetCategory
select * from tblQuestionMaster
select * from tblPDIIN       
select * from tblPDIINReport

update tblQuestionMaster set UpdatedBy = NULL, UpdatedDate = NULL

TRUNCATE TABLE tblTrailerOUT

delete from tblPreGateIn where AUTOID = '35188'
update ReceivingMaster set GateInDate = NULL, LastStageCode = NULL, LastStatusDate = NULL, GATEID = NULL

select * from tblStages order by Serial asc
select * from tblParkingRules   
select * from tblParkingClusters 

select count(*) from tblPDIIN where INSPECTION='Y'
             and PDIID='272569' and VIN='MA3JJC74W00362450' and UNITCODE='UT00004' and STAGECODE='PDIIN'


select * from tblPickupVINs    
select * from tblParkingZones
select * from tblParkingBays   
select * from tblParkingSlots  
select * from tblMomentTrans   
select * from tblMoveOrders   

select * from tblDealer 
select * from tblVINHistory    
select * from tblCountry
select * from tblState
select * from tblDestination



select * from tblVariant

select * from UserMaster



		--IF @Mode='AUTHENTICATELOGIN' BEGIN
		--	IF EXISTS (SELECT 1 FROM Sft_Settings ss WHERE ss.ParamValue=@UserId AND ss.Status=@Pass)BEGIN
  --              SELECT 'SUPER' UserId, ss.CreatedBy UserName,'SUPER' as UserType,(select  concat(CONVERT(VARCHAR,(select  top 1 LoginTime from LoginRecord where UserName=@UserId order by LoginTime desc), 106),' ',CONVERT(VARCHAR(5), (select  top 1 LoginTime from LoginRecord where UserName=@UserId order by LoginTime desc), 108)) LoginTime ) AS LastLogin
  --              FROM Sft_Settings ss
  --              WHERE ss.ParamValue=@UserId AND ss.Status=@Pass;

		--		INSERT Into LoginRecord(UserName,UserType) VALUES(@UserId,'SUPER');
  --          END
    --        ELSE IF EXISTS (SELECT 1 FROM dbo.UserMaster um WHERE (um.UserName=@UserId OR um.UserId=@UserId) AND um.Password=@Pass )BEGIN
    --            SELECT TOP 1 um.AutoId, um.UserId, um.UserName, um.OrgCode, um.UnitCode,rl.[Role],IsActive,IsSuper,um.[Role] as UserType,
				--(select  concat(CONVERT(VARCHAR,(select  top 1 LoginTime from LoginRecord where UserName=um.UserName order by LoginTime desc), 106),' ',CONVERT(VARCHAR(5), (select  top 1 LoginTime from LoginRecord where UserName=um.UserName order by LoginTime desc), 108)) LoginTime ) AS LastLogin
    --            FROM UserMaster um
				--LEFT JOIN RoleMaster rl on rl.AutoId=um.[Role]
    --            WHERE (um.UserName=@UserId OR um.UserId=@UserId) AND um.Password=@Pass
				--ORDER BY CASE WHEN um.UserId=@UserId THEN 0 ELSE 1 END;

				--INSERT Into LoginRecord(UserName,UserType) VALUES(@UserId,'USER');
    --        END
			--ELSE BEGIN
			--	SELECT @UserId+' USER DOES NOT EXISTS!';
			--END
		--END
		--ELSE IF @Mode='APPUSER' BEGIN
		--	IF EXISTS (SELECT 1 FROM dbo.UserMaster um WHERE (um.UserName=@UserId OR um.UserId=@UserId) )BEGIN
		--		IF EXISTS (SELECT 1 FROM dbo.UserMaster um WHERE (um.UserName=@UserId OR um.UserId=@UserId) AND um.Password=@Pass )BEGIN
		--			SELECT TOP 1 um.AutoId, um.UserId, um.UserName, um.OrgCode, um.UnitCode,rl.[Role],IsActive,IsSuper,um.[Role] as UserType,um.Stages,
		--			(SELECT TOP 1 dbo.ConvertUTCToLocal('In',LoginTime) AS LoginTime FROM LoginRecord where UserName=um.UserName ORDER By LoginTime DESC) AS LastLogin
		--			FROM UserMaster um
		--			LEFT JOIN RoleMaster rl on rl.AutoId=um.[Role]
		--			WHERE (um.UserName=@UserId OR um.UserId=@UserId) AND um.Password=@Pass
		--			ORDER BY CASE WHEN um.UserId=@UserId THEN 0 ELSE 1 END;

		--			INSERT Into LoginRecord(UserName,UserType) VALUES(@UserId,'APP USER');
		--		END
		--		ELSE BEGIN
		--			SELECT  'PASSWORD INCORRECT!' as Error;
		--		END
  --          END
		--	ELSE BEGIN
		--		SELECT @UserId+' USER DOES NOT EXISTS!' as Error;
		--	END
		--END
		--ELSE IF @Mode='GETHASHPASS' BEGIN
		--	IF EXISTS(SELECT 1 FROM Sft_Settings WHERE ParamValue=@UserId)
		--		SELECT STATUS FROM Sft_Settings WHERE ParamValue=@UserId;
		--	ELSE IF EXISTS(SELECT 1 FROM UserMaster WHERE UserName=@UserId OR UserId=@UserId)
		--		SELECT TOP 1 PASSWORD FROM UserMaster
		--		WHERE UserName=@UserId OR UserId=@UserId
		--		ORDER BY CASE WHEN UserId=@UserId THEN 0 ELSE 1 END;
		--	ELSE
		--		SELECT 'ERROR : INVALID USER!'
		--END

		UPDATE UserMaster SET Password = '$2b$10$jknpTr2m2E8g1n2KssQKtOqqasDTGcrZsHPwvtXVaGLtbz1QPkMIq' WHERE UserName = 'super'