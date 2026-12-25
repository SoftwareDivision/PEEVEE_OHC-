Imports System.Data.Sql
Imports System.Data.SqlClient
Imports ModbusTCP
Imports System.IO
Imports System.Configuration

Public Class Service1
    Dim con43, con44, con45 As SqlConnection
    Dim tmr_MAX_ROLLNO As Timers.Timer
    Dim connStr As String = ""
    Dim rollIdLM As String = ""

    Public Sub MAX_ROLL_NO(ByVal obj As Object, ByVal e As EventArgs)
        Try
            rollIdLM = ""
            rollIdLM = genLoomRollID()
            If rollIdLM.Trim <> "" And rollIdLM.Trim.Length = 10 Then
                Try
                    Using c As New SqlConnection(connStr)
                        c.Open()
                        Dim qud As String = "update LoomRollno set rollno='" & rollIdLM.Trim & "'"
                        Using cud As New SqlCommand(qud, c)
                            cud.CommandTimeout = 60
                            cud.ExecuteNonQuery()
                        End Using
                    End Using
                Catch ex As Exception
                    Dim str12 As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\errUno.txt", True)
                    str12.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") & " - " & ex.Message)
                    str12.Flush()
                    str12.Close()
                End Try
            Else
                Dim str12 As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\noVal.txt", True)
                str12.WriteLine(rollIdLM + " pppp")
                str12.Flush()
                str12.Close()
            End If
        Finally
            If tmr_MAX_ROLLNO IsNot Nothing Then tmr_MAX_ROLLNO.Enabled = True
        End Try
    End Sub


    Public Function genLoomRollID() As String
        Dim rollID As String = ""
        Try
            Dim q As String = ""
            Dim mm As Integer = Date.Now.Month
            If mm >= 1 And mm <= 3 Then
                q = "select 'M'+SUBSTRING(CAST(YEAR(GETDATE()) as varchar),3,2)+''+(SELECT MonthCode from MonthMaster where Month=RIGHT('0' +RTRIM(CAST(MONTH(GETDATE()) as varchar)),2))+''+RIGHT('00000'+RTRIM(CAST(isnull(max(case when len(mrollno)=10 and isnumeric(right(mrollno,6))=1 then cast(right(mrollno,6) as int) else RollNo end),0) + 1 AS varchar)),6) as rollno from LoomRollBarcodeGeneration where convert(date,edate,104) between convert(date,'01/04/'+CAST(YEAR(GETDATE())-1 as varchar),104) and CONVERT(date,GETDATE(),104)"
            ElseIf mm >= 4 And mm <= 12 Then
                q = "select 'M'+SUBSTRING(CAST(YEAR(GETDATE()) as varchar),3,2)+''+(SELECT MonthCode from MonthMaster where Month=RIGHT('0' +RTRIM(CAST(MONTH(GETDATE()) as varchar)),2))+''+RIGHT('00000'+RTRIM(CAST(isnull(max(case when len(mrollno)=10 and isnumeric(right(mrollno,6))=1 then cast(right(mrollno,6) as int) else RollNo end),0) + 1 AS varchar)),6) as rollno from LoomRollBarcodeGeneration where convert(date,edate,104) between convert(date,'01/04/'+CAST(YEAR(GETDATE()) as varchar),104) and CONVERT(date,GETDATE(),104)"
            End If

            Using c As New SqlConnection(connStr)
                c.Open()
                Using cmd As New SqlCommand(q, c)
                    cmd.CommandTimeout = 60
                    Dim res As Object = cmd.ExecuteScalar()
                    If res IsNot Nothing AndAlso res IsNot DBNull.Value Then
                        rollID = res.ToString().Trim()
                    End If
                End Using
            End Using
        Catch ex As Exception
            Dim str12 As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\err1no.txt", True)
            str12.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") & " - " & ex.Message)
            str12.Flush()
            str12.Close()
        End Try
        Return rollID
    End Function

    Protected Overrides Sub OnStart(ByVal args() As String)
        Dim app As New AppSettingsReader()
        connStr = CStr(app.GetValue("con", GetType(String)))

        tmr_MAX_ROLLNO = New Timers.Timer()
        tmr_MAX_ROLLNO.Interval = 1000
        tmr_MAX_ROLLNO.AutoReset = False
        AddHandler tmr_MAX_ROLLNO.Elapsed, AddressOf MAX_ROLL_NO
        tmr_MAX_ROLLNO.Enabled = True
    End Sub

    Protected Overrides Sub OnStop()
        If tmr_MAX_ROLLNO IsNot Nothing Then
            tmr_MAX_ROLLNO.Enabled = False
            tmr_MAX_ROLLNO.Dispose()
        End If
    End Sub

End Class
