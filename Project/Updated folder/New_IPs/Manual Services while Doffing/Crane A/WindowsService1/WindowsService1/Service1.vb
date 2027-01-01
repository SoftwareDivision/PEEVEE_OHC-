Imports System.Data.Sql
Imports System.Data.SqlClient
Imports ModbusTCP
Imports System.IO
Imports System.Net
Imports System.Net.Sockets
Imports System.Text

Public Class Service1
    Dim con27, con28, con29, con30, con31, con32, con33, con34 As SqlConnection
    Dim con55, con56 As SqlConnection
    Dim com, com1, comi As SqlCommand
    Dim q As String = ""
    Dim tmr_MOper As Timers.Timer
    Private MBmaster As Master
    Private data As Byte()
    Private Cdata As Byte()
    Dim WCdata(5) As Byte

    'L=LEFT
    'R=Right
    'U=Up
    'D=Down
    'FL=FullLeft
    'FR=FullRight
    'S=Stop
    'ES=EmergencyStop
    'BR=Brake
    'GO

    'I=Idle=0
    'B=Busy=1
    'O=Operating=2
    Dim str As StreamWriter
    Dim clientSocket As TcpClient
    Dim serverSocket As New TcpListener(6700)
    Dim thPing As Threading.Thread

    Public Sub OH_LEFT()
LFT1:   Try
            MBmaster.disconnect()
            MBmaster.connect("192.168.40.93", 502)

            Dim ID As UShort = 6
            Dim unit As Byte = Convert.ToByte(0)
            Dim StartAddress As UShort = 0
            'write coil data as bits
            WCdata(0) = 0
            WCdata(1) = 0
            WCdata(2) = 0
            WCdata(3) = 1
            WCdata(4) = 0
            WCdata(5) = 0
            Cdata = GetDataCOILS(5)
            MBmaster.WriteMultipleCoils(ID, unit, StartAddress, Convert.ToByte(5), Cdata)
        Catch ex As Exception
            MBmaster.disconnect()
            'GoTo LFT1
        End Try
    End Sub

    Public Sub OH_RIGHT()
RHT1:
        Try
            MBmaster.disconnect()
            MBmaster.connect("192.168.40.93", 502)

            Dim ID As UShort = 6
            Dim unit As Byte = Convert.ToByte(0)
            Dim StartAddress As UShort = 0
            'write coil data as bits
            WCdata(0) = 0
            WCdata(1) = 0
            WCdata(2) = 0
            WCdata(3) = 0
            WCdata(4) = 1
            WCdata(5) = 0
            Cdata = GetDataCOILS(5)
            MBmaster.WriteMultipleCoils(ID, unit, StartAddress, Convert.ToByte(5), Cdata)
        Catch ex As Exception
            MBmaster.disconnect()
            'GoTo RHT1
        End Try
    End Sub

    Public Sub OH_UP()
UP1:    Try
            MBmaster.disconnect()
            MBmaster.connect("192.168.40.93", 502)

            Dim ID As UShort = 6
            Dim unit As Byte = Convert.ToByte(0)
            Dim StartAddress As UShort = 0
            'write coil data as bits
            WCdata(0) = 0
            WCdata(1) = 1
            WCdata(2) = 0
            WCdata(3) = 0
            WCdata(4) = 0
            WCdata(5) = 0
            Cdata = GetDataCOILS(5)
            MBmaster.WriteMultipleCoils(ID, unit, StartAddress, Convert.ToByte(5), Cdata)
        Catch ex As Exception
            MBmaster.disconnect()
            'GoTo UP1
        End Try
    End Sub

    Public Sub OH_DOWN()
DN1:    Try
            MBmaster.disconnect()
            MBmaster.connect("192.168.40.93", 502)

            Dim ID As UShort = 6
            Dim unit As Byte = Convert.ToByte(0)
            Dim StartAddress As UShort = 0
            'write coil data as bits
            WCdata(0) = 0
            WCdata(1) = 0
            WCdata(2) = 1
            WCdata(3) = 0
            WCdata(4) = 0
            WCdata(5) = 0
            Cdata = GetDataCOILS(5)
            MBmaster.WriteMultipleCoils(ID, unit, StartAddress, Convert.ToByte(5), Cdata)
        Catch ex As Exception
            MBmaster.disconnect()
            'GoTo DN1
        End Try
    End Sub

    Private Function GetDataCOILS(ByVal num As Integer) As Byte()
        Dim bits As Boolean() = New Boolean(num - 1) {}
        Dim data As Byte() = New [Byte](num - 1) {}

        ' ------------------------------------------------------------------------
        ' Convert data from text boxes
        For ctrl As Integer = 0 To 5
            Dim x As Integer = Convert.ToInt16(ctrl)
            If (x <= bits.GetUpperBound(0)) Then
                bits(x) = Convert.ToBoolean(Convert.ToByte(WCdata(ctrl)))
            Else
                Exit For
            End If
        Next
        Dim numBytes As Integer = CByte(num \ 8 + (If(num Mod 8 > 0, 1, 0)))
        data = New [Byte](numBytes - 1) {}
        Dim bitArray As New BitArray(bits)
        bitArray.CopyTo(data, 0)
        Return data
    End Function

    Public Sub OH_BRAKE()
        DEVIP = ""
BRK1:   Try
            MBmaster.disconnect()
            MBmaster.connect("192.168.40.93", 502)

            Dim ID As UShort = 6
            Dim unit As Byte = Convert.ToByte(0)
            Dim StartAddress As UShort = 0
            'write coil data as bits
            WCdata(0) = 0
            WCdata(1) = 0
            WCdata(2) = 0
            WCdata(3) = 0
            WCdata(4) = 0
            WCdata(5) = 0
            Cdata = GetDataCOILS(5)
            MBmaster.WriteMultipleCoils(ID, unit, StartAddress, Convert.ToByte(5), Cdata)
        Catch ex As Exception
            MBmaster.disconnect()
            'GoTo BRK1
        End Try
    End Sub

    Private Sub EnsureOpen(ByVal conn As SqlConnection)
        If conn IsNot Nothing AndAlso conn.State <> ConnectionState.Open Then
            conn.Open()
        End If
    End Sub

    Public Sub OH_STOP()
        DEVIP = ""
        Try
            'send stop command
            'update database
            Dim rf As SqlDataReader = Nothing
            Try
                EnsureOpen(con29)
                Dim reqID As Integer = 0
                Dim qf As String = "select OHCrane,OHTrack,LPS_From,LPS_From_No,L_UL_From,LPS_To,LPS_To_No,L_UL_To,ipaddress,port,reqdt,reqtime,deviceID,Operator,requestid from OHRequest_Queue_Data where OHCrane='A' and OHTrack='1'"
                Dim cf = New SqlCommand(qf, con29)
                rf = cf.ExecuteReader
                If rf.Read Then
                    reqID = rf.GetValue(14)
                    Dim qq = "insert into OHCompleted_Request_Data(OHCrane,OHTrack,LPS_From,LPS_From_No,L_UL_From,LPS_To,LPS_To_No,L_UL_To,ipaddress,port,reqdt,reqtime,deviceID,Operator,cdate,ctime) values('" & rf.GetValue(0).ToString.Trim & "','" & rf.GetValue(1).ToString.Trim & "','" & rf.GetValue(2).ToString.Trim & "','" & rf.GetValue(3).ToString.Trim & "','" & rf.GetValue(4).ToString.Trim & "','" & rf.GetValue(5).ToString.Trim & "','" & rf.GetValue(6).ToString.Trim & "','" & rf.GetValue(7).ToString.Trim & "','" & rf.GetValue(8).ToString.Trim & "'," & rf.GetValue(9) & ",'" & rf.GetValue(10).ToString.Trim & "','" & rf.GetValue(11).ToString.Trim & "','" & rf.GetValue(12).ToString.Trim & "','" & rf.GetValue(13).ToString.Trim & "','" & Date.Now.Date & "','" & Date.Now.TimeOfDay.ToString.Substring(0, 8) & "')"
                    EnsureOpen(con30)
                    com = New SqlCommand(qq, con30)
                    com.ExecuteNonQuery()

                    Try
                        EnsureOpen(con31)
                        Dim qk = "delete from OHRequest_Queue_Data where requestid=" & reqID & " and OHCrane='A'"
                        Dim comk = New SqlCommand(qk, con31)
                        comk.ExecuteNonQuery()

                        EnsureOpen(con32)
                        Dim qrk = "delete from OHOperate_Request_Data where OHCrane='A'"
                        Dim cck = New SqlCommand(qrk, con32)
                        cck.ExecuteNonQuery()
                    Catch ex As Exception
                        WriteStopError("OH_STOP delete error: " & ex.Message)
                    End Try

                    Try
                        EnsureOpen(con55)
                        Dim qy = "update OHStatus_Data set status='0',statusCode='I' where OHCrane='A' and OHTrack='1'"
                        Dim comy = New SqlCommand(qy, con55)
                        comy.ExecuteNonQuery()
                    Catch ex As Exception
                        WriteStopError("OH_STOP status error: " & ex.Message)
                    End Try
                End If
            Catch ex As Exception
                WriteStopError("OH_STOP error: " & ex.Message)
            Finally
                If rf IsNot Nothing AndAlso Not rf.IsClosed Then rf.Close()
            End Try
        Catch ex As Exception
            WriteStopError("OH_STOP outer error: " & ex.Message)
        End Try
    End Sub

    Private Sub WriteStopError(ByVal msg As String)
        Try
            Dim str22 As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\ERROR_SS.txt", True)
            str22.WriteLine(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") & " - " & msg)
            str22.Flush()
            str22.Close()
        Catch
        End Try
    End Sub

    Public Sub OH_EMERGENCY_STOP()
        DEVIP = ""
EMGS1:  Try
            MBmaster.disconnect()
            MBmaster.connect("192.168.40.93", 502)
            Dim ID As UShort = 6
            Dim unit As Byte = Convert.ToByte(0)
            Dim StartAddress As UShort = 0
            'write coil data as bits
            WCdata(0) = 1
            WCdata(1) = 0
            WCdata(2) = 0
            WCdata(3) = 0
            WCdata(4) = 0
            WCdata(5) = 0
            Cdata = GetDataCOILS(5)
            MBmaster.WriteMultipleCoils(ID, unit, StartAddress, Convert.ToByte(5), Cdata)
        Catch ex As Exception
            MBmaster.disconnect()
            'GoTo EMGS1
        End Try
    End Sub

    Protected Overrides Sub OnStop()
        ' Add code here to perform any tear-down necessary to stop your service.
        'WriteToFile("stop services " & Date.Now.Date.ToShortDateString().Replace("/", "_"))
        'Using serviceController As System.ServiceProcess.ServiceController = New System.ServiceProcess.ServiceController("SimpleService")
        '    serviceController.Stop()
        'End Using
        Try
            con27 = New SqlConnection("Data Source=WINOHCSRV;Persist Security Info=True;User ID=sa;Initial Catalog=PeeveeOHCPosSystem1;password=admin@123")
            Dim Q As String = "update Man_Service_Status set Status = '0' where Crane = 'A'"
            Dim cmd As SqlCommand = New SqlCommand(Q, con27)
            con27.Open()
            cmd.ExecuteNonQuery()

            con27.Close()

        Catch ex As Exception
            con27.Close()
        End Try

        tmr_MOper.Enabled = False
        tmr_MOper.Stop()
        thPing.Abort()
        serverSocket.Stop()
        con28.Close()
        con29.Close()
        con30.Close()
        con31.Close()
        con32.Close()
        con33.Close()
        con34.Close()
        con55.Close()
        con56.Close()

    End Sub

    Protected Overrides Sub OnStart(ByVal args() As String)
        ' Add code here to start your service. This method should set things
        ' in motion so your service can do its work.
        con27 = New SqlConnection("Data Source=WINOHCSRV;Persist Security Info=True;User ID=sa;Initial Catalog=PeeveeOHCPosSystem1;password=admin@123")
        con28 = New SqlConnection("Data Source=WINOHCSRV;Persist Security Info=True;User ID=sa;Initial Catalog=PeeveeOHCPosSystem1;password=admin@123")
        con29 = New SqlConnection("Data Source=WINOHCSRV;Persist Security Info=True;User ID=sa;Initial Catalog=PeeveeOHCPosSystem1;password=admin@123")
        con30 = New SqlConnection("Data Source=WINOHCSRV;Persist Security Info=True;User ID=sa;Initial Catalog=PeeveeOHCPosSystem1;password=admin@123")
        con31 = New SqlConnection("Data Source=WINOHCSRV;Persist Security Info=True;User ID=sa;Initial Catalog=PeeveeOHCPosSystem1;password=admin@123")
        con32 = New SqlConnection("Data Source=WINOHCSRV;Persist Security Info=True;User ID=sa;Initial Catalog=PeeveeOHCPosSystem1;password=admin@123")
        con33 = New SqlConnection("Data Source=WINOHCSRV;Persist Security Info=True;User ID=sa;Initial Catalog=PeeveeOHCPosSystem1;password=admin@123")
        con34 = New SqlConnection("Data Source=WINOHCSRV;Persist Security Info=True;User ID=sa;Initial Catalog=PeeveeOHCPosSystem1;password=admin@123")

        con55 = New SqlConnection("Data Source=WINOHCSRV;Persist Security Info=True;User ID=sa;Initial Catalog=PeeveeOHCPosSystem1;password=admin@123") 'PeeVeeTex
        con56 = New SqlConnection("Data Source=WINOHCSRV;Persist Security Info=True;User ID=sa;Initial Catalog=PeeveeOHCPosSystem1;password=admin@123") 'PeeVeeTex


        con27.Close()
        con27.Open()
        con28.Close()
        con28.Open()
        con29.Close()
        con29.Open()
        con30.Close()
        con30.Open()
        con31.Close()
        con31.Open()
        con32.Close()
        con32.Open()
        con33.Close()
        con33.Open()
        con34.Close()
        con34.Open()

        con55.Close()
        con55.Open()
        con56.Close()
        con56.Open()

        Try
            con27 = New SqlConnection("Data Source=WINOHCSRV;Persist Security Info=True;User ID=sa;Initial Catalog=PeeveeOHCPosSystem1;password=admin@123")
            Dim Q As String = "update Man_Service_Status set Status = '1' where Crane = 'A'"
            Dim cmd As SqlCommand = New SqlCommand(Q, con27)
            con27.Open()
            cmd.ExecuteNonQuery()

            con27.Close()

        Catch ex As Exception
            con27.Close()
        End Try

        'connect plc m200
        Try
            ' Create new modbus master and add event functions
            MBmaster = New Master("192.168.40.93", 502) '10.10.48.227
            AddHandler MBmaster.OnResponseData, New Master.ResponseData(AddressOf MBmaster_OnResponseData)
            AddHandler MBmaster.OnException, New Master.ExceptionData(AddressOf MBmaster_OnException)

            Dim str As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\PLC_CONNECT.txt", True)
            str.WriteLine("1")
            str.Flush()
            str.Close()

            ' Show additional fields, enable watchdog
        Catch EX As SystemException
            Dim str As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\ERROR_PLC_CON.txt", True)
            str.WriteLine(EX.Message)
            str.Flush()
            str.Close()

        End Try

        tmr_MOper = New Timers.Timer()
        tmr_MOper.Interval = 1
        AddHandler tmr_MOper.Elapsed, AddressOf MANUAL_OPERATE
        serverSocket.Start()
        tmr_MOper.Enabled = True

        thPing = New Threading.Thread(AddressOf DEV_PING)
        thPing.IsBackground = True
        thPing.Start()
    End Sub

    ' ------------------------------------------------------------------------
    ' Event for response data
    ' ------------------------------------------------------------------------
    Private Sub MBmaster_OnResponseData(ByVal ID As UShort, ByVal unit As Byte, ByVal [function] As Byte, ByVal values As Byte())
        ' Identify requested data
        Select Case ID
            Case 1
                'grpData.Text = "Read coils"
                data = values
                'ShowAs(Nothing, Nothing)
                Exit Select
            Case 2
                'grpData.Text = "Read discrete inputs"
                data = values
                'ShowAs(Nothing, Nothing)
                Exit Select
            Case 3
                'grpData.Text = "Read holding register"
                data = values
                'ShowAs(Nothing, Nothing)
                Exit Select
            Case 4
                'grpData.Text = "Read input register"
                data = values
                'ShowAs(Nothing, Nothing)
                Exit Select
            Case 5
                'grpData.Text = "Write single coil"
                Exit Select
            Case 6
                'grpData.Text = "Write multiple coils"
                Exit Select
            Case 7
                'grpData.Text = "Write single register"
                Exit Select
            Case 8
                'grpData.Text = "Write multiple register"
                Exit Select
        End Select
    End Sub

    Private Sub MBmaster_OnException(ByVal id As UShort, ByVal unit As Byte, ByVal [function] As Byte, ByVal exception As Byte)
    End Sub

    Dim DEVIP As String = ""
    Dim check As String = "0"

    Public Sub DEV_PING()
        Dim failCount As Integer = 0
        While True
            Threading.Thread.Sleep(1000)
            Dim ip As String = DEVIP.Trim().TrimEnd(Chr(0))
            If ip <> "" Then
                Try
                    If My.Computer.Network.Ping(ip, 500) Then
                        failCount = 0
                        check = "0"
                    Else
                        failCount += 1
                        If failCount >= 5 Then
                            failCount = 0
                            check = "1"
                            OH_BRAKE()
                        End If
                    End If
                Catch ex As Exception
                    failCount += 1
                    If failCount >= 5 Then
                        failCount = 0
                        check = "1"
                        OH_BRAKE()
                    End If
                End Try
            Else
                failCount = 0
            End If
        End While
    End Sub

    Public Sub MANUAL_OPERATE(ByVal obj As Object, ByVal e As EventArgs)
        Try
            clientSocket = serverSocket.AcceptTcpClient()
            Dim networkStream As NetworkStream = _
                                    clientSocket.GetStream()
            Dim bytesFrom(20) As Byte
            Dim bytesRead As Integer = networkStream.Read(bytesFrom, 0, bytesFrom.Length)
            If bytesRead <= 0 Then Return
            Dim dataFromClient As String = _
                    System.Text.Encoding.ASCII.GetString(bytesFrom, 0, bytesRead)
            Dim b As String = dataFromClient
            DEVIP = ""
            If b.Contains(":") Then
                Dim arr() = b.Split(":")
                DEVIP = arr(1).ToString.Trim().TrimEnd(Chr(0))
                check = ""
                b = arr(0).Substring(0, 1)
            End If
            dataFromClient = ""
            If check = "0" Or check = "" Then
                If b.Equals("U") Then
                    Call OH_UP()
                ElseIf b.Equals("D") Then
                    Call OH_DOWN()
                ElseIf b.Equals("L") Then
                    Call OH_LEFT()
                ElseIf b.Equals("R") Then
                    Call OH_RIGHT()
                ElseIf b.Equals("B") Then
                    Call OH_BRAKE()
                ElseIf b.Equals("S") Then
                    Call OH_STOP()
                ElseIf b.Equals("E") Then
                    Call OH_EMERGENCY_STOP()
                End If
            ElseIf check = "1" Then
                OH_BRAKE()
            End If
        Catch ex As Exception
            Dim str As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\ERROR_SS.txt", True)
            str.WriteLine(ex.Message)
            str.Flush()
            str.Close()
        End Try
    End Sub


    Public Sub WriteToFile(ByVal Message As String)
        Dim path = AppDomain.CurrentDomain.BaseDirectory & "\Logs"
        If Not Directory.Exists(path) Then
            Directory.CreateDirectory(path)
        End If
        Dim filepath As String = AppDomain.CurrentDomain.BaseDirectory & "\Logs\ServiceLog_" & Date.Now.Date.ToShortDateString().Replace("/", "_") & ".txt"
        If Not File.Exists(filepath) Then
            ' Create a file to write to.   
            Using sw = File.CreateText(filepath)
                sw.WriteLine(Message)
            End Using
        Else
            Using sw = File.AppendText(filepath)
                sw.WriteLine(Message)
            End Using
        End If
    End Sub

End Class
