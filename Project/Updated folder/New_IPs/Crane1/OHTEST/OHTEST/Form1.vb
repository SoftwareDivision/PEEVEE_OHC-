Imports System.Data.Sql
Imports System.Data.SqlClient
Imports ModbusTCP
Imports System.IO
Imports System.Net
Imports System.Net.Sockets
Imports System.Text
Imports System.ServiceProcess

Public Class Form1
    Dim tmr_FLFR, tmr_L, tmr_R, tmr_E As Timers.Timer
    Private MBmaster As Master
    Private data As Byte() = {}
    Private Cdata As Byte()
    Dim LWCdata(5), RWCdata(5), BWCdata(5), UWCdata(5), DWCdata(5), EWCdata(5) As Byte
    Dim con1, con2, CON3 As SqlConnection
    Dim str As StreamWriter
    Dim clientSocket, csLT, csRT, csBR, csEG As TcpClient
    Dim serverSocket As New TcpListener(6000)
    Dim serverSocketE As New TcpListener(6001)
    Dim FPOS As Integer = 0
    Dim CPOS As Integer = 0
    Dim thL, thE, thping As Threading.Thread
    Dim MM As String = "0"
    Dim plcStr As String
    Dim bStr As String
    Dim hxStr As String
    Dim hexStr As String

    'CRANE A
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            ' Create new modbus master and add event functions
            MBmaster = New Master("192.168.40.93", 502) '10.10.48.227
            AddHandler MBmaster.OnResponseData, New Master.ResponseData(AddressOf MBmaster_OnResponseData)
            AddHandler MBmaster.OnException, New Master.ExceptionData(AddressOf MBmaster_OnException)

            Dim str As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\PLC_CONNECT.txt", True)
            str.WriteLine("1")
            str.Flush()
            str.Close()

            con1 = New SqlConnection("Data Source=WINOHCSRV;Persist Security Info=True;User ID=sa;Initial Catalog=PeeveeOHCPosSystem1;password=admin@123")
            con2 = New SqlConnection("Data Source=WINOHCSRV;Persist Security Info=True;User ID=sa;Initial Catalog=PeeveeOHCPosSystem1;password=admin@123")
            CON3 = New SqlConnection("Data Source=WINOHCSRV;Persist Security Info=True;User ID=sa;Initial Catalog=PeeveeOHCPosSystem1;password=admin@123")

            con1.Close()
            con1.Open()
            con2.Close()
            con2.Open()
            CON3.Close()
            CON3.Open()

            Dim cmdInit As New SqlCommand("update Man_Service_Status set Status = '1' where Crane = 'A'", con1)
            cmdInit.ExecuteNonQuery()

            serverSocket.Start()

            thL = New Threading.Thread(AddressOf OH_DEST_POS)
            thL.IsBackground = True
            thL.Start()

            serverSocketE.Start()
            thE = New Threading.Thread(AddressOf OH_EMG_OPER)
            thE.IsBackground = True
            thE.Start()

            thping = New Threading.Thread(AddressOf DEV_PING)
            thping.IsBackground = True
            thping.Start()
        Catch EX As SystemException
            Dim str As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\ERROR_PLC_CON.txt", True)
            str.WriteLine(EX.Message)
            str.Flush()
            str.Close()
        End Try
    End Sub

    Dim ii As Integer = 0
    Public Sub DEV_PING()
        While True
            Threading.Thread.Sleep(300)
            If DEVIP <> "" Then
                Try
                    If My.Computer.Network.Ping(DEVIP) Then
                        EMG = "0"
                        ii = 0
                    Else
                        ii += 1
                        If ii >= 100 Then
                            EMG = "1"
                            ii = 0
                            OH_EMERGENCY_STOP()
                            DEVIP = ""
                            Dim str As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\func_log.txt", True)
                            str.WriteLine("emergency called from DEV_PING" & Date.Now.ToString("dd/MM/yyyy HH:mm:ss"))
                            str.Flush()
                            str.Close()
                        End If
                    End If
                Catch ex As Exception

                End Try
            End If
        End While
    End Sub

    Private Sub Form1_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Try

            thL.Abort()
            thE.Abort()
            thping.Abort()
            serverSocketE.Stop()
            con1.Close()
            con2.Close()
            CON3.Close()

            'Dim serviceName As String = "MANUAL_DOFF_A"
            'Dim sc As New ServiceController(serviceName)

            Dim processes() As Process = Process.GetProcessesByName("WindowsServiceA")
            Dim processId As Integer
            If processes.Length > 0 Then
                processId = processes(0).Id
            End If
            'MsgBox(processId)
            Call OH_EMERGENCY_STOP()
            Dim str As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\func_log.txt", True)
            str.WriteLine("emergency called from form closing" & Date.Now.ToString("dd/MM/yyyy HH:mm:ss"))
            str.Flush()
            str.Close()
            Dim process1 As Process = Process.GetProcessById(processId)

            Try
                process1.Kill()
            Catch ex As Exception
                ' Handle any exception that may occur
            End Try

            Try
                con2 = New SqlConnection("Data Source=WINOHCSRV;Persist Security Info=True;User ID=sa;Initial Catalog=PeeveeOHCPosSystem1;password=admin@123")
                Dim Q As String = "update Man_Service_Status set Status = '0' where Crane = 'A'"
                Dim cmd As SqlCommand = New SqlCommand(Q, con2)
                con2.Open()
                cmd.ExecuteNonQuery()

                con2.Close()

            Catch ex As Exception
                con2.Close()
            End Try

            'If sc.Status = ServiceControllerStatus.Running Then
            '    sc.Stop()

            '    sc.WaitForStatus(ServiceControllerStatus.Stopped)
            'End If

        Catch ex As Exception

        End Try

    End Sub

    Public Sub OH_LEFT()
LFT1:   Try
            If My.Computer.Network.Ping("192.168.40.93") Then
            Else
                'OH_BRAKE()
                'GoTo LFT1
                Exit Sub
            End If
            MBmaster.disconnect()
            MBmaster.connect("192.168.40.93", 502)
            Dim ID As UShort = 6
            Dim unit As Byte = Convert.ToByte(0)
            Dim StartAddress As UShort = 0
            'write coil data as bits
            LWCdata(0) = 0
            LWCdata(1) = 0
            LWCdata(2) = 0
            LWCdata(3) = 1
            LWCdata(4) = 0
            LWCdata(5) = 0
            Cdata = GetDataCOILS(5, LWCdata)
            MBmaster.WriteMultipleCoils(ID, unit, StartAddress, Convert.ToByte(5), Cdata)
            MBmaster.disconnect()
            DEVIP = ""
            ii = 0

            'If My.Computer.Network.Ping("192.168.40.93") Then
            'Else
            '    OH_BRAKE()
            '    GoTo LFT1
            'End If
        Catch ex As Exception
            'Dim strL As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\LEFTERR.txt", True)
            'strL.WriteLine(ex.Message)
            'strL.Flush()
            'strL.Close()
            MBmaster.disconnect()
            'GoTo LFT1
        End Try
    End Sub

    Public Sub OH_RIGHT()
RHT1:   Try
            If My.Computer.Network.Ping("192.168.40.93") Then
            Else
                'OH_BRAKE()
                'GoTo RHT1
                Exit Sub
            End If
            MBmaster.disconnect()
            MBmaster.connect("192.168.40.93", 502)
            Dim ID As UShort = 6
            Dim unit As Byte = Convert.ToByte(0)
            Dim StartAddress As UShort = 0
            'write coil data as bits
            LWCdata(0) = 0
            LWCdata(1) = 0
            LWCdata(2) = 0
            LWCdata(3) = 0
            LWCdata(4) = 1
            LWCdata(5) = 0
            Cdata = GetDataCOILS(5, LWCdata)
            MBmaster.WriteMultipleCoils(ID, unit, StartAddress, Convert.ToByte(5), Cdata)
            MBmaster.disconnect()
            DEVIP = ""
            ii = 0

            'If My.Computer.Network.Ping("192.168.40.93") Then
            'Else
            '    OH_BRAKE()
            '    GoTo RHT1
            'End If
        Catch ex As Exception
            'Dim strL As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\RGHTERR.txt", True)
            'strL.WriteLine(ex.Message)
            'strL.Flush()
            'strL.Close()
            MBmaster.disconnect()
            'GoTo RHT1
        End Try
    End Sub

    Public Sub OH_BRAKE()
BRK1:   Try
            MBmaster.disconnect()
            MBmaster.connect("192.168.40.93", 502)
            Dim ID As UShort = 6
            Dim unit As Byte = Convert.ToByte(0)
            Dim StartAddress As UShort = 0
            'write coil data as bits
            LWCdata(0) = 0
            LWCdata(1) = 0
            LWCdata(2) = 0
            LWCdata(3) = 0
            LWCdata(4) = 0
            LWCdata(5) = 0
            Cdata = GetDataCOILS(5, LWCdata)
            MBmaster.WriteMultipleCoils(ID, unit, StartAddress, Convert.ToByte(5), Cdata)
            MBmaster.disconnect()
            DEVIP = ""
            ii = 0

            'If My.Computer.Network.Ping("192.168.40.93") Then
            'Else
            '    OH_BRAKE()
            '    GoTo BRK1
            'End If
        Catch ex As Exception
            'Dim strL As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\BRKERR.txt", True)
            'strL.WriteLine(ex.Message)
            'strL.Flush()
            'strL.Close()
            MBmaster.disconnect()
            'GoTo BRK1
        End Try
    End Sub


    Private Function GetDataCOILS(ByVal num As Integer, ByVal codata As Byte()) As Byte()
        Dim bits As Boolean() = New Boolean(num - 1) {}
        Dim data As Byte() = New [Byte](num - 1) {}

        ' ------------------------------------------------------------------------
        ' Convert data from text boxes
        For ctrl As Integer = 0 To 5
            Dim x As Integer = Convert.ToInt16(ctrl)
            If (x <= bits.GetUpperBound(0)) Then
                bits(x) = Convert.ToBoolean(Convert.ToByte(codata(ctrl)))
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

    Public Sub OH_EMERGENCY_STOP()
        FPOS = 0
EMG1:   Try
            MBmaster.disconnect()
            MBmaster.connect("192.168.40.93", 502)
            Dim ID As UShort = 6
            Dim unit As Byte = Convert.ToByte(0)
            Dim StartAddress As UShort = 0
            'write coil data as bits
            LWCdata(0) = 1
            LWCdata(1) = 0
            LWCdata(2) = 0
            LWCdata(3) = 0
            LWCdata(4) = 0
            LWCdata(5) = 0
            Cdata = GetDataCOILS(5, LWCdata)
            MBmaster.WriteMultipleCoils(ID, unit, StartAddress, Convert.ToByte(5), Cdata)
            MBmaster.disconnect()
            DEVIP = ""
            ii = 0
            Try
                If con1 IsNot Nothing AndAlso con1.ConnectionString <> "" Then
                    Using emgCon As New SqlConnection(con1.ConnectionString)
                        emgCon.Open()
                        Using emgCmd As New SqlCommand("update OHStatus_Data set status='0',statusCode='I' where OHCrane='A'", emgCon)
                            emgCmd.ExecuteNonQuery()
                        End Using
                    End Using
                End If
            Catch
            End Try
        Catch ex As Exception
            MBmaster.disconnect()
            GoTo EMG1
        End Try
    End Sub

    Public Sub OPER_LEFT()
        OH_LEFT()

        While True

            If My.Computer.Network.Ping("192.168.40.99") Then
                If EMG.Equals("0") Then
                    i = 0
                    Dim CRPOS = OH_POS()
                    If FPOS <> 0 Then
                        If CRPOS = FPOS Then
                            Dim str1 As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\LEFT_EQBR_READ.txt", True)
                            str1.WriteLine(CRPOS & "  " & Date.Now.Date & " " & Date.Now.TimeOfDay.ToString)
                            str1.Flush()
                            str1.Close()

                            Call OH_BRAKE()
                            Dim str As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\func_log.txt", True)
                            str.WriteLine("brake called from form OPER_LEFT" & Date.Now.ToString("dd/MM/yyyy HH:mm:ss"))
                            str.Flush()
                            str.Close()

                            FPOS = 0
                            'tmr_L.Enabled = False
                            'tmr_FLFR.Enabled = True
                            'tmr_R.Enabled = False

                            Try
                                If con1.State <> ConnectionState.Open Then con1.Open()
                                Dim q As String = "update OH_ManualOper_Status set manualSt='1' where OHC='A'"
                                Dim com = New SqlCommand(q, con1)
                                com.ExecuteNonQuery()
                            Catch ex As Exception
                            End Try
                            Exit While

                        ElseIf CRPOS < FPOS Then

                            If CRPOS > (FPOS - 250) Then
                                Dim str1 As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\LEFT_GTBR_READ.txt", True)
                                str1.WriteLine(CRPOS & "  " & Date.Now.Date & " " & Date.Now.TimeOfDay.ToString)
                                str1.Flush()
                                str1.Close()

                                Call OH_BRAKE()
                                Dim str = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\func_log.txt", True)
                                str.WriteLine("brake called from form OPER_LEFT" & Date.Now.ToString("dd/MM/yyyy HH:mm:ss"))
                                str.Flush()
                                str.Close()
                                FPOS = 0

                                Try
                                    If con1.State <> ConnectionState.Open Then con1.Open()
                                    Dim q As String = "update OH_ManualOper_Status set manualSt='1' where OHC='A'"
                                    Dim com = New SqlCommand(q, con1)
                                    com.ExecuteNonQuery()
                                Catch ex As Exception
                                End Try
                                Exit While
                            Else
                                Dim str1 As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\LEFT_READ.txt", True)
                                str1.WriteLine(CRPOS & "  " & Date.Now.Date & " " & Date.Now.TimeOfDay.ToString)
                                str1.Flush()
                                str1.Close()
                                Call OH_LEFT()
                                Dim str = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\func_log.txt", True)
                                str.WriteLine("Left called from form OPER_LEFT" & Date.Now.ToString("dd/MM/yyyy HH:mm:ss"))
                                str.Flush()
                                str.Close()
                            End If

                            'break point
                        ElseIf CRPOS > FPOS Then

                            If (CRPOS - FPOS) <= 5000 Then
                                Dim str1 As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\LEFT_GTBR_READ.txt", True)
                                str1.WriteLine(CRPOS & "  " & Date.Now.Date & " " & Date.Now.TimeOfDay.ToString)
                                str1.Flush()
                                str1.Close()

                                Call OH_BRAKE()
                                Dim str = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\func_log.txt", True)
                                str.WriteLine("brake called from form OPER_LEFT" & Date.Now.ToString("dd/MM/yyyy HH:mm:ss"))
                                str.Flush()
                                str.Close()
                                FPOS = 0

                                Try
                                    If con1.State <> ConnectionState.Open Then con1.Open()
                                    Dim q As String = "update OH_ManualOper_Status set manualSt='1' where OHC='A'"
                                    Dim com = New SqlCommand(q, con1)
                                    com.ExecuteNonQuery()
                                Catch ex As Exception
                                End Try
                                Exit While
                            Else
                                Dim str1 As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\LEFT_READ.txt", True)
                                str1.WriteLine(CRPOS & "  " & Date.Now.Date & " " & Date.Now.TimeOfDay.ToString)
                                str1.Flush()
                                str1.Close()
                                Call OH_LEFT()
                                Dim str = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\func_log.txt", True)
                                str.WriteLine("OH_LEFT called from form OPER_LEFT" & Date.Now.ToString("dd/MM/yyyy HH:mm:ss"))
                                str.Flush()
                                str.Close()
                            End If

                        End If

                    ElseIf FPOS = 0 Then
                        Call OH_BRAKE()
                        Dim str As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\func_log.txt", True)
                        str.WriteLine("brake called from form OPER_LEFT" & Date.Now.ToString("dd/MM/yyyy HH:mm:ss"))
                        str.Flush()
                        str.Close()
                        FPOS = 0
                        'tmr_L.Enabled = False
                        'tmr_FLFR.Enabled = True
                        'tmr_R.Enabled = False

                        Try
                            Dim q As String = "update OH_ManualOper_Status set manualSt='1' where OHC='A'"
                            Dim com = New SqlCommand(q, con1)
                            com.ExecuteNonQuery()
                            Exit While

                        Catch ex As Exception
                        End Try
                    End If
                Else
                    Exit While
                End If

            Else
                i += 1
                If i >= 100 Then

                    Try
                        Dim q As String = "update OH_ManualOper_Status set manualSt='1' where OHC='A'"
                        Dim q1 As String = "delete from OHRequest_Queue_Data where OHCrane='A'"
                        Dim q2 As String = "update OHStatus_Data set statuscode='I' where OHCrane='A'"
                        Dim com = New SqlCommand(q, con1)
                        Dim com1 = New SqlCommand(q1, con1)
                        Dim com2 = New SqlCommand(q2, con2)
                        com.ExecuteNonQuery()
                        com1.ExecuteNonQuery()
                        com2.ExecuteNonQuery()
                        FPOS = 0

                        Exit While
                    Catch ex As Exception
                    End Try

                End If


            End If


            'If My.Computer.Network.Ping("192.168.40.95") Then

            '    If EMG.Equals("0") Then
            '        Dim CRPOS = OH_POS()
            '        If FPOS <> 0 Then
            '            If CRPOS = FPOS Then
            '                Dim str1 As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\LEFT_EQBR_READ.txt", True)
            '                str1.WriteLine(CRPOS & "  " & Date.Now.Date & " " & Date.Now.TimeOfDay.ToString)
            '                str1.Flush()
            '                str1.Close()

            '                Call OH_BRAKE()
            '                FPOS = 0
            '                'tmr_L.Enabled = False
            '                'tmr_FLFR.Enabled = True
            '                'tmr_R.Enabled = False

            '                Try
            '                    Dim q As String = "update OH_ManualOper_Status set manualSt='1' where OHC='A'"
            '                    Dim com = New SqlCommand(q, con1)
            '                    com.ExecuteNonQuery()
            '                    Exit While

            '                Catch ex As Exception
            '                End Try

            '            ElseIf CRPOS < FPOS Then

            '                If CRPOS > (FPOS - 250) Then
            '                    Dim str1 As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\LEFT_GTBR_READ.txt", True)
            '                    str1.WriteLine(CRPOS & "  " & Date.Now.Date & " " & Date.Now.TimeOfDay.ToString)
            '                    str1.Flush()
            '                    str1.Close()

            '                    Call OH_BRAKE()
            '                    FPOS = 0

            '                    Try
            '                        Dim q As String = "update OH_ManualOper_Status set manualSt='1' where OHC='A'"
            '                        Dim com = New SqlCommand(q, con1)
            '                        com.ExecuteNonQuery()
            '                        Exit While

            '                    Catch ex As Exception
            '                    End Try
            '                Else
            '                    Dim str1 As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\LEFT_READ.txt", True)
            '                    str1.WriteLine(CRPOS & "  " & Date.Now.Date & " " & Date.Now.TimeOfDay.ToString)
            '                    str1.Flush()
            '                    str1.Close()
            '                    Call OH_LEFT()
            '                End If

            '                'break point
            '            ElseIf CRPOS > FPOS Then

            '                If FPOS - CRPOS = 250 Then
            '                    Dim str1 As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\LEFT_GTBR_READ.txt", True)
            '                    str1.WriteLine(CRPOS & "  " & Date.Now.Date & " " & Date.Now.TimeOfDay.ToString)
            '                    str1.Flush()
            '                    str1.Close()

            '                    Call OH_BRAKE()
            '                    FPOS = 0

            '                    Try
            '                        Dim q As String = "update OH_ManualOper_Status set manualSt='1' where OHC='A'"
            '                        Dim com = New SqlCommand(q, con1)
            '                        com.ExecuteNonQuery()
            '                        Exit While

            '                    Catch ex As Exception
            '                    End Try
            '                Else
            '                    Dim str1 As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\LEFT_READ.txt", True)
            '                    str1.WriteLine(CRPOS & "  " & Date.Now.Date & " " & Date.Now.TimeOfDay.ToString)
            '                    str1.Flush()
            '                    str1.Close()
            '                    Call OH_LEFT()
            '                End If

            '            End If

            '        ElseIf FPOS = 0 Then
            '            Call OH_BRAKE()
            '            FPOS = 0
            '            'tmr_L.Enabled = False
            '            'tmr_FLFR.Enabled = True
            '            'tmr_R.Enabled = False

            '            Try
            '                Dim q As String = "update OH_ManualOper_Status set manualSt='1' where OHC='A'"
            '                Dim com = New SqlCommand(q, con1)
            '                com.ExecuteNonQuery()
            '                Exit While

            '            Catch ex As Exception
            '            End Try
            '        End If
            '    Else
            '        Exit While
            '    End If

            'Else
            '    Try
            '        Dim q As String = "update OH_ManualOper_Status set manualSt='1' where OHC='A'"
            '        Dim q1 As String = "delete from OHRequest_Queue_Data where OHCrane='A'"
            '        Dim q2 As String = "update OHStatus_Data set statuscode='I' where OHCrane='A'"
            '        Dim com = New SqlCommand(q, con1)
            '        Dim com1 = New SqlCommand(q1, con1)
            '        Dim com2 = New SqlCommand(q2, con2)
            '        com.ExecuteNonQuery()
            '        com1.ExecuteNonQuery()
            '        com2.ExecuteNonQuery()
            '        FPOS = 0

            '        Exit While
            '    Catch ex As Exception
            '    End Try

            'End If

        End While
    End Sub

    Dim i As Integer = 0
    Public Sub OPER_RIGHT()
        OH_RIGHT()
        Dim str As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\func_log.txt", True)
        str.WriteLine("Right called from form OPER_RIGHT" & Date.Now.ToString("dd/MM/yyyy HH:mm:ss"))
        str.Flush()
        str.Close()

        While True

            If My.Computer.Network.Ping("192.168.40.99") Then
                If EMG.Equals("0") Then
                    i = 0
                    Dim CRPOS = OH_POS()
                    If FPOS <> 0 Then
                        If CRPOS = FPOS Then
                            Dim str1 As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\RIGHT_EQBR_READ.txt", True)
                            str1.WriteLine(CRPOS & "  " & Date.Now.Date & " " & Date.Now.TimeOfDay.ToString)
                            str1.Flush()
                            str1.Close()

                            Call OH_BRAKE()
                            str = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\func_log.txt", True)
                            str.WriteLine("brake called from form OPER_RIGHT" & Date.Now.ToString("dd/MM/yyyy HH:mm:ss"))
                            str.Flush()
                            str.Close()
                            FPOS = 0
                            Try
                                If con1.State <> ConnectionState.Open Then con1.Open()
                                Dim q As String = "update OH_ManualOper_Status set manualSt='1' where OHC='A'"
                                Dim com = New SqlCommand(q, con1)
                                com.ExecuteNonQuery()
                            Catch ex As Exception
                            End Try
                            Exit While

                        ElseIf CRPOS > FPOS Then

                            If CRPOS < (FPOS + 250) Then
                                Dim str1 As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\RIGHT_LTBR_READ.txt", True)
                                str1.WriteLine(CRPOS & "  " & Date.Now.Date & " " & Date.Now.TimeOfDay.ToString)
                                str1.Flush()
                                str1.Close()

                                Call OH_BRAKE()
                                str = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\func_log.txt", True)
                                str.WriteLine("brake called from form OPER_RIGHT" & Date.Now.ToString("dd/MM/yyyy HH:mm:ss"))
                                str.Flush()
                                str.Close()
                                FPOS = 0

                                Try
                                    If con1.State <> ConnectionState.Open Then con1.Open()
                                    Dim q As String = "update OH_ManualOper_Status set manualSt='1' where OHC='A'"
                                    Dim com = New SqlCommand(q, con1)
                                    com.ExecuteNonQuery()
                                Catch ex As Exception
                                End Try
                                Exit While
                            Else
                                Dim str1 As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\RIGHT_READ.txt", True)
                                str1.WriteLine(CRPOS & "  " & Date.Now.Date & " " & Date.Now.TimeOfDay.ToString)
                                str1.Flush()
                                str1.Close()

                                Call OH_RIGHT()
                                str = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\func_log.txt", True)
                                str.WriteLine("RIGHT called from form OPER_RIGHT" & Date.Now.ToString("dd/MM/yyyy HH:mm:ss"))
                                str.Flush()
                                str.Close()
                            End If

                            'Break point
                        ElseIf CRPOS < FPOS Then
                            If (FPOS - CRPOS) <= 5000 Then
                                Dim str1 As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\LEFT_GTBR_READ.txt", True)
                                str1.WriteLine(CRPOS & "  " & Date.Now.Date & " " & Date.Now.TimeOfDay.ToString)
                                str1.Flush()
                                str1.Close()
                                OH_BRAKE()
                                str = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\func_log.txt", True)
                                str.WriteLine("brake called from form OPER_RIGHT" & Date.Now.ToString("dd/MM/yyyy HH:mm:ss"))
                                str.Flush()
                                str.Close()
                                FPOS = 0

                                Try
                                    If con1.State <> ConnectionState.Open Then con1.Open()
                                    Dim q As String = "update OH_ManualOper_Status set manualSt='1' where OHC='A'"
                                    Dim com = New SqlCommand(q, con1)
                                    com.ExecuteNonQuery()
                                Catch ex As Exception
                                End Try
                                Exit While
                            Else
                                Dim str1 As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\LEFT_READ.txt", True)
                                str1.WriteLine(CRPOS & "  " & Date.Now.Date & " " & Date.Now.TimeOfDay.ToString)
                                str1.Flush()
                                str1.Close()
                                Call OH_RIGHT()
                                str = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\func_log.txt", True)
                                str.WriteLine("RIGHT called from form OPER_RIGHT" & Date.Now.ToString("dd/MM/yyyy HH:mm:ss"))
                                str.Flush()
                                str.Close()

                            End If
                        End If

                    ElseIf FPOS = 0 Then
                        Call OH_BRAKE()
                        str = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\func_log.txt", True)
                        str.WriteLine("brake called from form OPER_RIGHT" & Date.Now.ToString("dd/MM/yyyy HH:mm:ss"))
                        str.Flush()
                        str.Close()

                        FPOS = 0
                        Try
                            Dim q As String = "update OH_ManualOper_Status set manualSt='1' where OHC='A'"
                            Dim com = New SqlCommand(q, con1)
                            com.ExecuteNonQuery()
                            Exit While

                        Catch ex As Exception
                        End Try
                    End If
                Else
                    Exit While
                End If

            Else

                i += 1
                If i >= 100 Then

                    Try
                        Dim q As String = "update OH_ManualOper_Status set manualSt='1' where OHC='A'"
                        Dim q1 As String = "delete from OHRequest_Queue_Data where OHCrane='A'"
                        Dim q2 As String = "update OHStatus_Data set statuscode='I' where OHCrane='A'"
                        Dim com = New SqlCommand(q, con1)
                        Dim com1 = New SqlCommand(q1, con1)
                        Dim com2 = New SqlCommand(q2, con2)
                        com.ExecuteNonQuery()
                        com1.ExecuteNonQuery()
                        com2.ExecuteNonQuery()
                        FPOS = 0

                        Exit While
                    Catch ex As Exception
                    End Try

                End If
            End If


            'If My.Computer.Network.Ping("192.168.40.95") Then

            '    If EMG.Equals("0") Then
            '        Dim CRPOS = OH_POS()
            '        If FPOS <> 0 Then
            '            If CRPOS = FPOS Then
            '                Dim str1 As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\RIGHT_EQBR_READ.txt", True)
            '                str1.WriteLine(CRPOS & "  " & Date.Now.Date & " " & Date.Now.TimeOfDay.ToString)
            '                str1.Flush()
            '                str1.Close()

            '                Call OH_BRAKE()
            '                FPOS = 0
            '                Try
            '                    Dim q As String = "update OH_ManualOper_Status set manualSt='1' where OHC='A'"
            '                    Dim com = New SqlCommand(q, con1)
            '                    com.ExecuteNonQuery()
            '                    Exit While

            '                Catch ex As Exception
            '                End Try

            '            ElseIf CRPOS > FPOS Then

            '                If CRPOS < (FPOS + 250) Then
            '                    Dim str1 As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\RIGHT_LTBR_READ.txt", True)
            '                    str1.WriteLine(CRPOS & "  " & Date.Now.Date & " " & Date.Now.TimeOfDay.ToString)
            '                    str1.Flush()
            '                    str1.Close()

            '                    Call OH_BRAKE()
            '                    FPOS = 0

            '                    Try
            '                        Dim q As String = "update OH_ManualOper_Status set manualSt='1' where OHC='A'"
            '                        Dim com = New SqlCommand(q, con1)
            '                        com.ExecuteNonQuery()
            '                        Exit While

            '                    Catch ex As Exception
            '                    End Try
            '                Else
            '                    Dim str1 As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\RIGHT_READ.txt", True)
            '                    str1.WriteLine(CRPOS & "  " & Date.Now.Date & " " & Date.Now.TimeOfDay.ToString)
            '                    str1.Flush()
            '                    str1.Close()

            '                    Call OH_RIGHT()
            '                End If

            '                'Break point
            '            ElseIf CRPOS < FPOS Then
            '                If CRPOS - FPOS = 250 Then
            '                    Dim str1 As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\LEFT_GTBR_READ.txt", True)
            '                    str1.WriteLine(CRPOS & "  " & Date.Now.Date & " " & Date.Now.TimeOfDay.ToString)
            '                    str1.Flush()
            '                    str1.Close()
            '                    OH_BRAKE()

            '                    FPOS = 0

            '                    Try
            '                        Dim q As String = "update OH_ManualOper_Status set manualSt='1' where OHC='A'"
            '                        Dim com = New SqlCommand(q, con1)
            '                        com.ExecuteNonQuery()
            '                        Exit While

            '                    Catch ex As Exception
            '                    End Try
            '                Else
            '                    Dim str1 As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\LEFT_READ.txt", True)
            '                    str1.WriteLine(CRPOS & "  " & Date.Now.Date & " " & Date.Now.TimeOfDay.ToString)
            '                    str1.Flush()
            '                    str1.Close()
            '                    Call OH_RIGHT()


            '                End If
            '            End If

            '        ElseIf FPOS = 0 Then
            '            Call OH_BRAKE()
            '            FPOS = 0
            '            Try
            '                Dim q As String = "update OH_ManualOper_Status set manualSt='1' where OHC='A'"
            '                Dim com = New SqlCommand(q, con1)
            '                com.ExecuteNonQuery()
            '                Exit While

            '            Catch ex As Exception
            '            End Try
            '        End If
            '    Else
            '        Exit While
            '    End If

            'Else
            '    Try
            '        Dim q As String = "update OH_ManualOper_Status set manualSt='1' where OHC='A'"
            '        Dim q1 As String = "delete from OHRequest_Queue_Data where OHCrane='A'"
            '        Dim q2 As String = "update OHStatus_Data set statuscode='I' where OHCrane='A'"
            '        Dim com = New SqlCommand(q, con1)
            '        Dim com1 = New SqlCommand(q1, con1)
            '        Dim com2 = New SqlCommand(q2, con2)
            '        com.ExecuteNonQuery()
            '        com1.ExecuteNonQuery()
            '        com2.ExecuteNonQuery()
            '        FPOS = 0

            '        Exit While
            '    Catch ex As Exception
            '    End Try

            'End If

        End While
    End Sub

    Dim clientSoc As TcpClient
    Dim EMG As String = "0"
    Public Sub OH_EMG_OPER()
        While True
            clientSoc = serverSocketE.AcceptTcpClient()
            Dim networkStream As NetworkStream =
                                    clientSoc.GetStream()
            Dim bytesFrom(20) As Byte
            networkStream.Read(bytesFrom, 0, bytesFrom.Length)
            Dim dataFromClient As String =
                    System.Text.Encoding.ASCII.GetString(bytesFrom)
            Dim b As String = dataFromClient
            Dim e As String = b.Substring(0, 1).Trim

            If (e.Contains("E")) Then
                EMG = "1"
                OH_EMERGENCY_STOP()
                Dim str As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\func_log.txt", True)
                str.WriteLine("ESTOP called from form OH_EMG_OPER" & Date.Now.ToString("dd/MM/yyyy HH:mm:ss"))
                str.Flush()
                str.Close()
            Else
                EMG = "0"
            End If
            networkStream.Flush()
            clientSoc.Close()
        End While
    End Sub

    Dim DEVIP As String = ""
    Public Sub OH_DEST_POS()
        While True
            Try
                clientSocket = serverSocket.AcceptTcpClient()
                Dim networkStream As NetworkStream =
                                        clientSocket.GetStream()
                Dim bytesFrom(30) As Byte
                Dim bytesRead As Integer = networkStream.Read(bytesFrom, 0, bytesFrom.Length)
                Dim dataFromClient As String =
                        System.Text.Encoding.ASCII.GetString(bytesFrom, 0, bytesRead)
                Dim b As String = dataFromClient
                Dim Dist1 As Integer = 0
                Dim Dist2 As Integer = 0
                EMG = "0"
                ii = 0
                FPOS = 0
                OH_BRAKE()
                If (b.Contains(":")) Then
                    Dim arr() = b.Split(":")
                    FPOS = Convert.ToInt32(arr(0).Trim(Chr(0), " "c, ControlChars.Cr, ControlChars.Lf))
                    DEVIP = arr(1).ToString.Trim(Chr(0), " "c, ControlChars.Cr, ControlChars.Lf)
                End If

                clientSocket.Close()

                ''Dim str As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\FPOS.txt", True)
                ''str.WriteLine(FPOS)
                ''str.Flush()
                ''str.Close()

                'If FPOS <> 0 Then
                '    Try
                '        Dim CHK_POS = OH_POS()
                '        If CHK_POS <> 0 Then
                '            If CHK_POS = FPOS Then
                '                Call OH_BRAKE()
                '                FPOS = 0
                '            ElseIf CHK_POS < FPOS Then
                '                OPER_LEFT()
                '            ElseIf CHK_POS > FPOS Then
                '                OPER_RIGHT()
                '            End If
                '        ElseIf CHK_POS = 0 Then
                '            OH_BRAKE()
                '        End If
                '    Catch ex As Exception
                '        Dim strE As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\ERROR_POS.txt", True)
                '        strE.WriteLine(ex.Message)
                '        strE.Flush()
                '        strE.Close()
                '    End Try

                'End If

                'Logic to find the shortest path

                Dim CHK_POS = ""
                If FPOS <> 0 Then
                    Try
                        CHK_POS = OH_POS()

                        If CHK_POS <> 0 Then
                            If CHK_POS = FPOS Then
                                Call OH_BRAKE()
                                FPOS = 0

                                'defining ranges for Chk_Position to choose the shortest path

                            ElseIf CHK_POS > 0 And CHK_POS < 105000 Then
                                If FPOS > CHK_POS Then
                                    Dist1 = FPOS - CHK_POS
                                    Dist2 = (230000 - FPOS) + CHK_POS

                                    If Dist1 < Dist2 Then
                                        OPER_LEFT()
                                    Else
                                        OPER_RIGHT()

                                    End If

                                ElseIf FPOS < CHK_POS Then
                                    OPER_RIGHT()


                                End If

                            ElseIf CHK_POS > 105000 And CHK_POS < 230000 Then
                                If FPOS < CHK_POS Then
                                    Dist1 = CHK_POS - FPOS
                                    Dist2 = (230000 - CHK_POS) + FPOS

                                    If Dist1 < Dist2 Then
                                        OPER_RIGHT()
                                    Else
                                        OPER_LEFT()

                                    End If

                                ElseIf FPOS > CHK_POS Then
                                    OPER_LEFT()

                                End If

                            End If

                        ElseIf CHK_POS = 0 Or CHK_POS = 230000 Then
                            If FPOS > 105000 And FPOS < 230000 Then
                                OPER_LEFT()
                            ElseIf FPOS > 0 And FPOS <= 105000 Then
                                OPER_RIGHT()
                            End If

                        ElseIf CHK_POS = 105000 Then
                            If FPOS > 105000 And FPOS < 230000 Then
                                OPER_RIGHT()
                            ElseIf FPOS > 0 And FPOS <= 105000 Then
                                OPER_LEFT()
                            End If

                        End If
                    Catch ex As Exception
                        Dim strE As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\ERROR_POS.txt", True)
                        strE.WriteLine(ex.Message)
                        strE.Flush()
                        strE.Close()
                    End Try

                ElseIf FPOS = 0 Then
                    If CHK_POS > 0 And CHK_POS <= 105000 Then
                        OPER_RIGHT()
                    Else
                        OPER_LEFT()
                    End If


                End If

            Catch ex As Exception
                Dim strE As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\ERROR_SOC.txt", True)
                strE.WriteLine(ex.Message)
                strE.Flush()
                strE.Close()
            End Try
        End While
    End Sub

    Public Function OH_POS() As Integer
        Try
            Dim serverAddress As String = "192.168.40.99"

            Dim serverPort As Integer = 4202
            Dim hexData1 As String = ""
            ' Data to be sent in hexadecimal format
            Dim hexData As String = "847B"

            ' Convert the hexadecimal data to bytes
            Dim dataBytes As Byte() = Enumerable.Range(0, hexData.Length \ 2).
            Select(Function(i) Convert.ToByte(hexData.Substring(i * 2, 2), 16)).ToArray()

            ' Create a TCP/IP socket
            Using clientSocket As New TcpClient()
                ' Connect to the server
                clientSocket.Connect(serverAddress, serverPort)
                ' Get the network stream for sending data
                Dim networkStream As NetworkStream = clientSocket.GetStream()
                ' Send the data
                networkStream.Write(dataBytes, 0, dataBytes.Length)
                ' Close the network stream and socket

                ' Receive the data
                Dim dataBytes1(clientSocket.ReceiveBufferSize) As Byte
                Dim bytesRead1 As Integer = networkStream.Read(dataBytes1, 0, clientSocket.ReceiveBufferSize)

                ' Convert the received data to hexadecimal
                hexData1 = BitConverter.ToString(dataBytes1, 0, bytesRead1).Replace("-", "")

                If hexData1.Length = 12 Then
                    If hexData1.StartsWith("04") Then
                        hexData1 = hexData1.Remove(0, 4)
                        hexData1 = hexData1.Substring(0, 6)
                        Dim binaryValue As String = Convert.ToString(Convert.ToInt32(hexData1, 16), 2)
                        If binaryValue.Length < 24 Then
                            binaryValue = binaryValue.PadLeft(24, "0"c)
                        End If
                        ' Split the binary string into chunks of 8 bits
                        Dim chunks As List(Of String) = New List(Of String)()

                        For i As Integer = 0 To binaryValue.Length - 1 Step 8
                            Dim chunk As String = binaryValue.Substring(i, Math.Min(8, binaryValue.Length - i))
                            chunks.Add(chunk)
                        Next
                        Dim finalstring As String = Nothing
                        For Each chunk As String In chunks
                            finalstring += chunk.Remove(0, 1)
                        Next
                        Dim decimalNumber As Integer = Convert.ToInt32(finalstring, 2)
                        MM = decimalNumber.ToString()
                        'txtHEXA.Text = hexData1
                    Else
                        'txtHEXA.Text = "Set Height"
                    End If
                Else
                    'txtHEXA.Text = "LENGTH ERROR"
                End If
                networkStream.Close()
                clientSocket.Close()
            End Using
            'write MM to socket
            'txtHEXA.Text = hexData1
            'Return Convert.ToInt32(MM)
            'txtPOSA.Text = MM

            Return Convert.ToInt32(MM)
        Catch ex As Exception
            MBmaster.disconnect()
            Return Convert.ToInt32("0")
        End Try
    End Function

    'Public Function OH_POS() As Integer
    '    Try
    '        MBmaster.disconnect()
    '        MBmaster.connect("192.168.40.93", 502)
    '        If MBmaster.connected Then
    '            'fetch current pos from plc
    '            'read holding registers
    '            Dim ID As UShort = 3
    '            Dim unit As Byte = Convert.ToByte(0)
    '            Dim StartAddress As UShort = 0
    '            Dim Length As Byte = Convert.ToByte(32)
    '            MBmaster.ReadHoldingRegister(ID, unit, StartAddress, Length, data)
    '            'MM = "0"
    '            'If data.Length > 0 Then
    '            '    Dim str As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\demo.txt", True)
    '            '    Dim strn As String = data(0).ToString
    '            '    strn += "," + data(1).ToString
    '            '    strn += "," + data(2).ToString
    '            '    strn += "," + data(3).ToString
    '            '    strn += "," + data(4).ToString
    '            '    strn += "," + data(5).ToString
    '            '    str.WriteLine(strn)
    '            '    str.Flush()
    '            '    str.Close()
    '            'End If

    '            'read as word
    '            Dim word As Integer() = New Integer(0) {}
    '            If data Is Nothing Then
    '            ElseIf data.Length < 2 Then
    '            Else
    '                MBmaster.disconnect()
    '                MM = "0"
    '                word = New Integer(data.Length \ 2 - 1) {}
    '                Dim y As Integer = 0
    '                While y < data.Length
    '                    word(y \ 2) = data(y) * 256 + data(y + 1)
    '                    y = y + 2
    '                End While

    '                For ctrl As Integer = 0 To 5
    '                    Dim x As Integer = Convert.ToInt16(ctrl)
    '                    If x = 0 Then
    '                        plcStr = ""
    '                    End If

    '                    Try
    '                        If x <= word.GetUpperBound(0) Then
    '                            If x = 0 Then
    '                                bStr = ""
    '                                hexStr = ""
    '                                plcStr = word(x).ToString
    '                                hxStr = Hex(Convert.ToInt64(plcStr))
    '                                If hxStr.Length = 3 Then
    '                                    hxStr = "0" & hxStr
    '                                    hexStr += hxStr
    '                                ElseIf hxStr.Length = 1 Then
    '                                    hxStr = "000" & hxStr
    '                                    hexStr += hxStr
    '                                ElseIf hxStr.Length = 2 Then
    '                                    hxStr = "00" & hxStr
    '                                    hexStr += hxStr
    '                                Else
    '                                    hexStr += hxStr
    '                                End If
    '                            ElseIf x = 1 Then
    '                                plcStr = word(x).ToString
    '                                hxStr = Hex(Convert.ToInt64(plcStr))
    '                                If hxStr.Length = 3 Then
    '                                    hxStr = "0" & hxStr
    '                                    hexStr += hxStr
    '                                ElseIf hxStr.Length = 1 Then
    '                                    hxStr = "000" & hxStr
    '                                    hexStr += hxStr
    '                                ElseIf hxStr.Length = 2 Then
    '                                    hxStr = "00" & hxStr
    '                                    hexStr += hxStr
    '                                Else
    '                                    hexStr += hxStr
    '                                End If
    '                            ElseIf x = 2 Then
    '                                plcStr = word(x).ToString
    '                                hxStr = Hex(Convert.ToInt64(plcStr))
    '                                If hxStr.Length = 3 Then
    '                                    hxStr = "0" & hxStr
    '                                    hexStr += hxStr
    '                                ElseIf hxStr.Length = 1 Then
    '                                    hxStr = "000" & hxStr
    '                                    hexStr += hxStr
    '                                ElseIf hxStr.Length = 2 Then
    '                                    hxStr = "00" & hxStr
    '                                    hexStr += hxStr
    '                                Else
    '                                    hexStr += hxStr
    '                                End If
    '                            ElseIf x = 3 Then
    '                                plcStr = word(x).ToString
    '                                hxStr = Hex(Convert.ToInt64(plcStr))
    '                                If hxStr.Length = 3 Then
    '                                    hxStr = "0" & hxStr
    '                                    hexStr += hxStr
    '                                ElseIf hxStr.Length = 1 Then
    '                                    hxStr = "000" & hxStr
    '                                    hexStr += hxStr
    '                                ElseIf hxStr.Length = 2 Then
    '                                    hxStr = "00" & hxStr
    '                                    hexStr += hxStr
    '                                Else
    '                                    hexStr += hxStr
    '                                End If
    '                            End If
    '                            Dim HexNumber As String = ""
    '                            If x >= 0 And x < 4 Then
    '                                Dim BinaryNumber As String = ""
    '                                Try
    '                                    HexNumber = hxStr.Substring(0, 1)
    '                                Catch ex As Exception

    '                                End Try
    '                                Dim Number As Integer = CInt("&H" & HexNumber)
    '                                If Number > 0 Then
    '                                    Do While Number > 0
    '                                        BinaryNumber = (Number Mod 2).ToString & BinaryNumber
    '                                        Number = Number \ 2
    '                                    Loop
    '                                Else
    '                                    BinaryNumber = "0000"
    '                                End If

    '                                If BinaryNumber.Length = 1 Then
    '                                    BinaryNumber = "000" & BinaryNumber
    '                                ElseIf BinaryNumber.Length = 2 Then
    '                                    BinaryNumber = "00" & BinaryNumber
    '                                ElseIf BinaryNumber.Length = 3 Then
    '                                    BinaryNumber = "0" & BinaryNumber
    '                                Else
    '                                    BinaryNumber = BinaryNumber
    '                                End If
    '                                bStr += BinaryNumber

    '                                BinaryNumber = ""
    '                                Try
    '                                    HexNumber = hxStr.Substring(1, 1)
    '                                Catch ex As Exception
    '                                End Try
    '                                Number = CInt("&H" & HexNumber)
    '                                If Number > 0 Then
    '                                    Do While Number > 0
    '                                        BinaryNumber = (Number Mod 2).ToString & BinaryNumber
    '                                        Number = Number \ 2
    '                                    Loop
    '                                Else
    '                                    BinaryNumber += "0000"
    '                                End If
    '                                If BinaryNumber.Length = 1 Then
    '                                    BinaryNumber = "000" & BinaryNumber
    '                                ElseIf BinaryNumber.Length = 2 Then
    '                                    BinaryNumber = "00" & BinaryNumber
    '                                ElseIf BinaryNumber.Length = 3 Then
    '                                    BinaryNumber = "0" & BinaryNumber
    '                                Else
    '                                    BinaryNumber = BinaryNumber
    '                                End If
    '                                bStr += BinaryNumber

    '                                BinaryNumber = ""
    '                                Try
    '                                    HexNumber = hxStr.Substring(2, 1)
    '                                Catch ex As Exception

    '                                End Try
    '                                Number = CInt("&H" & HexNumber)
    '                                If Number > 0 Then
    '                                    Do While Number > 0
    '                                        BinaryNumber = (Number Mod 2).ToString & BinaryNumber
    '                                        Number = Number \ 2
    '                                    Loop
    '                                Else
    '                                    BinaryNumber += "0000"
    '                                End If
    '                                If BinaryNumber.Length = 1 Then
    '                                    BinaryNumber = "000" & BinaryNumber
    '                                ElseIf BinaryNumber.Length = 2 Then
    '                                    BinaryNumber = "00" & BinaryNumber
    '                                ElseIf BinaryNumber.Length = 3 Then
    '                                    BinaryNumber = "0" & BinaryNumber
    '                                Else
    '                                    BinaryNumber = BinaryNumber
    '                                End If
    '                                bStr += BinaryNumber

    '                                BinaryNumber = ""
    '                                Try
    '                                    HexNumber = hxStr.Substring(3, 1)
    '                                Catch ex As Exception

    '                                End Try
    '                                Number = CInt("&H" & HexNumber)
    '                                If Number > 0 Then
    '                                    Do While Number > 0
    '                                        BinaryNumber = (Number Mod 2).ToString & BinaryNumber
    '                                        Number = Number \ 2
    '                                    Loop
    '                                Else
    '                                    BinaryNumber += "0000"
    '                                End If
    '                                If BinaryNumber.Length = 1 Then
    '                                    BinaryNumber = "000" & BinaryNumber
    '                                ElseIf BinaryNumber.Length = 2 Then
    '                                    BinaryNumber = "00" & BinaryNumber
    '                                ElseIf BinaryNumber.Length = 3 Then
    '                                    BinaryNumber = "0" & BinaryNumber
    '                                Else
    '                                    BinaryNumber = BinaryNumber
    '                                End If
    '                                bStr += BinaryNumber
    '                            ElseIf x > 3 Then
    '                                Dim second As String = bStr.Substring(13, 3)
    '                                Dim third As String = bStr.Substring(17, 7)
    '                                Dim fourth As String = bStr.Substring(25, 7)
    '                                Dim fifth As String = bStr.Substring(33, 7)
    '                                Dim finalB As String = second & third & fourth & fifth
    '                                MM = Bin_To_Dec(finalB)
    '                            End If
    '                        End If
    '                    Catch ex As Exception
    '                    End Try
    '                Next
    '            End If
    '            'write MM to socket
    '            MBmaster.disconnect()
    '            Return Convert.ToInt32(MM)
    '        End If

    '    Catch ex As Exception
    '        MBmaster.disconnect()
    '        Return Convert.ToInt32("0")
    '    End Try
    'End Function

    Public Function Bin_To_Dec(ByVal Bin As String)
        Dim dec As Double = Nothing
        Dim length As Integer = Len(Bin)
        Dim temp As Integer = Nothing
        Dim x As Integer = Nothing

        For x = 1 To length
            temp = Val(Mid(Bin, length, 1))
            length = length - 1
            If temp <> "0" Then
                dec += (2 ^ (x - 1))
            End If
        Next

        Return dec
    End Function

End Class
