Imports System.Data.Sql
Imports System.Data.SqlClient
Imports ModbusTCP
Imports System.IO

Public Class Service1
    Dim con43, con44, con45 As SqlConnection
    Dim tmr_MAX_ROLLNO As Timers.Timer

    Dim rollIdLM As String = ""
    Dim cmi As SqlCommand
    Dim rmi As SqlDataReader

    Public Sub MAX_ROLL_NO(ByVal obj As Object, ByVal e As EventArgs)
        rollIdLM = ""
        rollIdLM = genLoomRollID()
        If rollIdLM.Trim <> "" And rollIdLM.Trim.Length = 10 Then
            Try
                Dim qud As String = "update LoomRollno set rollno='" & rollIdLM.Trim & "'"
                Dim cud = New SqlCommand(qud, con43) 'con54
                cud.ExecuteNonQuery()
            Catch ex As Exception
                Dim str12 As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\errUno.txt", True)
                str12.WriteLine(ex.Message)
                str12.Flush()
                str12.Close()
            End Try
        Else
            Dim str12 As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\noVal.txt", True)
            str12.WriteLine(rollIdLM + " pppp")
            str12.Flush()
            str12.Close()
        End If
    End Sub


    Public Function genLoomRollID() As String
        Dim rollID As String = ""
        Try
            Dim q = ""
            Dim mm As String = Date.Now.Month
            If Convert.ToInt32(mm) >= 1 And Convert.ToInt32(mm) <= 3 Then
                q = "select 'M'+SUBSTRING(CAST(YEAR(GETDATE()) as varchar),3,2)+''+(SELECT MonthCode from MonthMaster where Month=RIGHT('0' +RTRIM(CAST(MONTH(GETDATE()) as varchar)),2))+''+RIGHT('00000'+RTRIM(CAST(isnull(max(RollNo),1) AS varchar)),6) as rollno from LoomRollBarcodeGeneration where convert(date,edate,104) between convert(date,'01/04/'+CAST(YEAR(GETDATE())-1 as varchar),104) and CONVERT(date,GETDATE(),104)"
            ElseIf Convert.ToInt32(mm) >= 4 And Convert.ToInt32(mm) <= 12 Then
                q = "select 'M'+SUBSTRING(CAST(YEAR(GETDATE()) as varchar),3,2)+''+(SELECT MonthCode from MonthMaster where Month=RIGHT('0' +RTRIM(CAST(MONTH(GETDATE()) as varchar)),2))+''+RIGHT('00000'+RTRIM(CAST(isnull(max(RollNo),1) AS varchar)),6) as rollno from LoomRollBarcodeGeneration where convert(date,edate,104) between convert(date,'01/04/'+CAST(YEAR(GETDATE()) as varchar),104) and CONVERT(date,GETDATE(),104)"
            End If

            cmi = New SqlCommand(q, con44)
            rmi = cmi.ExecuteReader
            If rmi.Read Then
                rollID = rmi.GetValue(0).ToString.Trim
            End If
            rmi.Close()
        Catch ex As Exception
            Dim str12 As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\err1no.txt", True)
            str12.WriteLine(ex.Message)
            str12.Flush()
            str12.Close()
        End Try
        Return rollID
    End Function

    Protected Overrides Sub OnStart(ByVal args() As String)
        ' Add code here to start your service. This method should set things
        ' in motion so your service can do its work.
        con43 = New SqlConnection("Data Source=FUJITSU-PC\SQLEXPRESS;Persist Security Info=True;User ID=sa;Initial Catalog=PeeVeeTex;password=system")
        con44 = New SqlConnection("Data Source=FUJITSU-PC\SQLEXPRESS;Persist Security Info=True;User ID=sa;Initial Catalog=PeeVeeTex;password=system")
        con45 = New SqlConnection("Data Source=FUJITSU-PC\SQLEXPRESS;Persist Security Info=True;User ID=sa;Initial Catalog=PeeVeeTex;password=system")

        con43.Close()
        con43.Open()
        con44.Close()
        con44.Open()

        con45.Close()
        con45.Open()

        tmr_MAX_ROLLNO = New Timers.Timer()
        tmr_MAX_ROLLNO.Interval = 100
        AddHandler tmr_MAX_ROLLNO.Elapsed, AddressOf MAX_ROLL_NO
        tmr_MAX_ROLLNO.Enabled = True
    End Sub

    Protected Overrides Sub OnStop()
        ' Add code here to perform any tear-down necessary to stop your service.
    End Sub

End Class
