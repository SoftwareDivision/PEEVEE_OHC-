update Manual_OHOperation set Oper='BR' where OHCrane='A'
update OH_ManualOper_Status set manualSt='0' where OHC='A'
UPDATE OHStatus_Data SET STATUS='0',STATUSCODE='I' WHERE OHCrane='A'
update OHOperation_Command set Oper='BR' where OHCrane='A'

delete from OHOperate_Request_Data
delete from OHRequest_Queue_Data
delete from OHStart_Request_Data

select * from Manual_OHOperation where OHCrane='A'
SELECT * FROM OH_ManualOper_Status where OHC='A'
select * from OHStatus_Data where OHCrane='A'
select * from OHOperation_Command where OHCrane='A'
select * from OHRequest_Queue_Data where OHCrane='A'
select * from OHOperate_Request_Data where OHCrane='A'
SELECT * FROM OHCompleted_Request_Data where OHCrane='A'
