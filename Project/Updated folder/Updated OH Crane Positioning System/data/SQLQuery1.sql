--update Manual_OHOperation set Oper='BR' where OHCrane='B'
--update OH_ManualOper_Status set manualSt='0' where OHC='B'
--UPDATE OHStatus_Data SET STATUS='0',STATUSCODE='I'
--delete from OHOperate_Request_Data
--delete from OHRequest_Queue_Data
--delete from OHStart_Request_Data

select * from Manual_OHOperation where OHCrane='B'
SELECT * FROM OH_ManualOper_Status WHERE OHC='B'
select * from OHStatus_Data where OHCrane='B'
select * from OHOperation_Command where OHCrane='B'
select * from OHRequest_Queue_Data where OHCrane='B'
select * from OHOperate_Request_Data where OHCrane='B'
SELECT * FROM OHCompleted_Request_Data where OHCrane='B'
