Imports System.Data.Sql
Imports System.Data.SqlClient
Imports ModbusTCP
Imports System.IO
Imports System.Net
Imports System.Net.Sockets
Imports System.Text

Public Class Service1
    Dim tmr_FLFR, tmr_L, tmr_R, tmr_E As Timers.Timer
    Private MBmaster As Master
    Private data As Byte()
    Private Cdata As Byte()
    Dim LWCdata(5), RWCdata(5), BWCdata(5), UWCdata(5), DWCdata(5), EWCdata(5) As Byte
    Dim con1, con2, CON3 As SqlConnection
    Dim str As StreamWriter
    Dim clientSocket, clientSocket1 As TcpClient
    Dim serverSocket As New TcpListener(6000)
    Dim serverSocket1 As New TcpListener(6200)
    Dim FPOS As Integer = 0
    Dim CPOS As Integer = 0
    Dim thC, thL, thLT, thRT As Threading.Thread
    Dim MM As String = "0"
    Dim plcStr As String
    Dim bStr As String
    Dim hxStr As String
    Dim hexStr As String

    Public Sub OH_LEFT()
        Try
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
        Catch ex As Exception
            Dim strL As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\LEFTERR.txt", True)
            strL.WriteLine(ex.Message)
            strL.Flush()
            strL.Close()
        End Try
    End Sub

    Public Sub OH_RIGHT()
        Try
            Dim ID As UShort = 6
            Dim unit As Byte = Convert.ToByte(0)
            Dim StartAddress As UShort = 0
            'write coil data as bits
            RWCdata(0) = 0
            RWCdata(1) = 0
            RWCdata(2) = 0
            RWCdata(3) = 0
            RWCdata(4) = 1
            RWCdata(5) = 0
            Cdata = GetDataCOILS(5, RWCdata)
            MBmaster.WriteMultipleCoils(ID, unit, StartAddress, Convert.ToByte(5), Cdata)
        Catch ex As Exception
            Dim strL As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\RIGHTERR.txt", True)
            strL.WriteLine(ex.Message)
            strL.Flush()
            strL.Close()
        End Try
    End Sub

    Public Sub OH_BRAKE()
        Try
            If MBmaster.connected Then
                Dim ID As UShort = 6
                Dim unit As Byte = Convert.ToByte(0)
                Dim StartAddress As UShort = 0

                BWCdata(0) = 0
                BWCdata(1) = 0
                BWCdata(2) = 0
                BWCdata(3) = 0
                BWCdata(4) = 0
                BWCdata(5) = 0
                Cdata = GetDataCOILS(5, BWCdata)
                MBmaster.WriteMultipleCoils(ID, unit, StartAddress, Convert.ToByte(5), Cdata)
            End If
        Catch ex As Exception
            Dim str As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\ERR_BR-TRACK.txt", True)
            str.WriteLine("BR: " & ex.Message.ToString)
            str.Flush()
            str.Close()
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

    Protected Overrides Sub OnStop()
        ' Add code here to perform any tear-down necessary to stop your service.
        Try
            tmr_E.Enabled = False
            tmr_FLFR.Enabled = False
            tmr_L.Enabled = False
            tmr_R.Enabled = False
            thL.Abort()
        Catch ex As Exception

        End Try
    End Sub

    Protected Overrides Sub OnStart(ByVal args() As String)
        Try
            ' Create new modbus master and add event functions
            MBmaster = New Master("192.168.0.93", 502) '10.10.48.227
            AddHandler MBmaster.OnResponseData, New Master.ResponseData(AddressOf MBmaster_OnResponseData)
            AddHandler MBmaster.OnException, New Master.ExceptionData(AddressOf MBmaster_OnException)

            Dim str As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\PLC_CONNECT.txt", True)
            str.WriteLine("1")
            str.Flush()
            str.Close()

            con1 = New SqlConnection("Data Source=WIN-GK26A8NE9DK;Persist Security Info=True;User ID=sa;Initial Catalog=PeeveeOHCPosSystem1;password=admin@123")
            con2 = New SqlConnection("Data Source=WIN-GK26A8NE9DK;Persist Security Info=True;User ID=sa;Initial Catalog=PeeveeOHCPosSystem1;password=admin@123")
            CON3 = New SqlConnection("Data Source=WIN-GK26A8NE9DK;Persist Security Info=True;User ID=sa;Initial Catalog=PeeveeOHCPosSystem1;password=admin@123")

            con1.Close()
            con1.Open()
            con2.Close()
            con2.Open()
            CON3.Close()
            CON3.Open()

            serverSocket.Start()
            'serverSocket1.Start()

            'thC = New Threading.Thread(AddressOf OH_CUR_POS)
            'thC.IsBackground = True
            'thC.Start()

            thL = New Threading.Thread(AddressOf OH_DEST_POS)
            thL.IsBackground = True
            thL.Start()


            tmr_FLFR = New Timers.Timer()
            tmr_FLFR.Interval = 500
            AddHandler tmr_FLFR.Elapsed, AddressOf OH_FLFRB
            tmr_FLFR.Enabled = True

            tmr_E = New Timers.Timer()
            tmr_E.Interval = 100
            AddHandler tmr_E.Elapsed, AddressOf OH_EMERGENCY_STOP
            tmr_E.Enabled = True

            tmr_L = New Timers.Timer()
            tmr_L.Interval = 100
            AddHandler tmr_L.Elapsed, AddressOf OPER_LEFT

            tmr_R = New Timers.Timer()
            tmr_R.Interval = 100
            AddHandler tmr_R.Elapsed, AddressOf OPER_RIGHT

            ' Show additional fields, enable watchdog
        Catch EX As SystemException
            Dim str As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\ERROR_PLC_CON.txt", True)
            str.WriteLine(EX.Message)
            str.Flush()
            str.Close()
        End Try
    End Sub

    Public Sub OH_EMERGENCY_STOP(ByVal obj As Object, ByVal e As EventArgs)
        Try
            Dim q = "select Oper from Manual_OHOperation where OHCrane='A'"
            Dim cme = New SqlCommand(q, CON3)
            Dim rce = cme.ExecuteReader
            If rce.Read Then
                If rce.GetValue(0).ToString.Trim = "E" Then
                    Dim stre As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\EMERGENCY1.txt", True)
                    stre.WriteLine("E")
                    stre.Flush()
                    stre.Close()

                    Try
                        Dim ID As UShort = 6
                        Dim unit As Byte = Convert.ToByte(0)
                        Dim StartAddress As UShort = 0
                        'write coil data as bits
                        EWCdata(0) = 1
                        EWCdata(1) = 0
                        EWCdata(2) = 0
                        EWCdata(3) = 0
                        EWCdata(4) = 0
                        EWCdata(5) = 0
                        Cdata = GetDataCOILS(5, EWCdata)
                        MBmaster.WriteMultipleCoils(ID, unit, StartAddress, Convert.ToByte(5), Cdata)
                        tmr_L.Enabled = False
                        tmr_R.Enabled = False
                        FPOS = 0
                        tmr_FLFR.Enabled = True
                    Catch ex As Exception

                    End Try
                End If
            End If
            rce.Close()
            'send stop command
            'update database
        Catch ex As Exception
            Dim strerr As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\EMERGENCYerr.txt", True)
            strerr.WriteLine(ex)
            strerr.Flush()
            strerr.Close()
        End Try
    End Sub

    Public Sub OPER_LEFT(ByVal obj As Object, ByVal e As EventArgs)
        If OH_POS() = FPOS Then
            Call OH_BRAKE()
            FPOS = 0
            tmr_L.Enabled = False
            tmr_FLFR.Enabled = True
            tmr_R.Enabled = False
            Try
                Dim q As String = "update OH_ManualOper_Status set manualSt='1' where OHC='A'"
                Dim com = New SqlCommand(q, con1)
                com.ExecuteNonQuery()
            Catch ex As Exception
            End Try
        ElseIf OH_POS() > (FPOS) Then
            Dim str As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\BRAKE-L.txt", True)
            str.WriteLine(OH_POS() & ":" & FPOS)
            str.Flush()
            str.Close()

            Call OH_BRAKE()
            FPOS = 0
            tmr_L.Enabled = False
            tmr_FLFR.Enabled = True
            tmr_R.Enabled = False

            Try
                Dim q As String = "update OH_ManualOper_Status set manualSt='1' where OHC='A'"
                Dim com = New SqlCommand(q, con1)
                com.ExecuteNonQuery()
            Catch ex As Exception
            End Try
        Else
            Call OH_LEFT()
            tmr_FLFR.Enabled = False
        End If
    End Sub

    Public Sub OPER_RIGHT(ByVal obj As Object, ByVal e As EventArgs)
        If OH_POS() = FPOS Then
            Call OH_BRAKE()
            FPOS = 0
            tmr_R.Enabled = False
            tmr_FLFR.Enabled = True
            tmr_L.Enabled = False
            Try
                Dim q As String = "update OH_ManualOper_Status set manualSt='1' where OHC='A'"
                Dim com = New SqlCommand(q, con1)
                com.ExecuteNonQuery()
            Catch ex As Exception
            End Try
        ElseIf OH_POS() < (FPOS) Then
            Dim str As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\BRAKE-R.txt", True)
            str.WriteLine(OH_POS() & ":" & FPOS)
            str.Flush()
            str.Close()

            Call OH_BRAKE()
            FPOS = 0
            tmr_R.Enabled = False
            tmr_FLFR.Enabled = True
            tmr_L.Enabled = False

            Try
                Dim q As String = "update OH_ManualOper_Status set manualSt='1' where OHC='A'"
                Dim com = New SqlCommand(q, con1)
                com.ExecuteNonQuery()
            Catch ex As Exception
            End Try
        Else
            Call OH_RIGHT()
            tmr_FLFR.Enabled = False
        End If
    End Sub

    Public Sub OH_DEST_POS()
        While True
            Try
                clientSocket = serverSocket.AcceptTcpClient()
                Dim networkStream As NetworkStream = _
                                        clientSocket.GetStream()
                Dim bytesFrom(100024) As Byte
                networkStream.Read(bytesFrom, 0, bytesFrom.Length)
                Dim dataFromClient As String = _
                        System.Text.Encoding.ASCII.GetString(bytesFrom)
                Dim b As String = dataFromClient
                Dim pos As String = b.Substring(0, 10)
                FPOS = Convert.ToInt32(pos)
                clientSocket.Close()

                Dim str As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\FPOS.txt", True)
                str.WriteLine(FPOS)
                str.Flush()
                str.Close()
            Catch ex As Exception
            End Try
        End While
    End Sub

    'Public Function OH_CUR_POS() As Integer
    '    While True
    '        Try
    '            clientSocket1 = serverSocket1.AcceptTcpClient()
    '            Dim networkStream1 As NetworkStream = _
    '                                    clientSocket1.GetStream()
    '            Dim bytesFrom1(10024) As Byte
    '            networkStream1.Read(bytesFrom1, 0, bytesFrom1.Length)
    '            Dim dataFromClient1 As String = _
    '                    System.Text.Encoding.ASCII.GetString(bytesFrom1)
    '            Dim b1 As String = dataFromClient1
    '            b1 = b1.Substring(0, 10)

    '            CPOS = Convert.ToInt32(b1)
    '            clientSocket1.Close()

    '            Dim strC As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\CPOS.txt", True)
    '            strC.WriteLine(CPOS & " " & Date.Now.ToString)
    '            strC.Flush()
    '            strC.Close()
    '        Catch ex As Exception

    '        End Try
    '    End While
    'End Function

    Public Sub OH_FLFRB(ByVal obj As Object, ByVal e As EventArgs)
        If FPOS <> 0 Then
            Try
                If OH_POS() = FPOS Then
                    Call OH_BRAKE()
                    FPOS = 0
                ElseIf OH_POS() < FPOS Then
                    Dim str As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\LEFT.txt", True)
                    str.WriteLine(OH_POS())
                    str.Flush()
                    str.Close()
                    tmr_L.Enabled = True
                    'Call OPER_LEFT()
                ElseIf OH_POS() > FPOS Then
                    Dim str As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\RIGHT.txt", True)
                    str.WriteLine(OH_POS())
                    str.Flush()
                    str.Close()
                    tmr_R.Enabled = True
                    'Call OPER_RIGHT()
                End If
            Catch ex As Exception
                Dim strE As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\ERROR_POS.txt", True)
                strE.WriteLine(ex.Message)
                strE.Flush()
                strE.Close()
            End Try
        Else
            Dim str As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\CONTINUE.txt", True)
            str.WriteLine(OH_POS())
            str.Flush()
            str.Close()
        End If
    End Sub

    Public Function OH_POS() As Integer
        While True
            Try
                'fetch current pos from plc
                'read holding registers
                Dim ID As UShort = 3
                Dim unit As Byte = Convert.ToByte(0)
                Dim StartAddress As UShort = 0
                Dim Length As Byte = Convert.ToByte(32)
                MBmaster.ReadHoldingRegister(ID, unit, StartAddress, Length)
                'MM = "0"
                If data.Length > 0 Then
                    Dim str As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\demo.txt", True)
                    Dim strn As String = data(0).ToString
                    strn += "," + data(1).ToString
                    strn += "," + data(2).ToString
                    strn += "," + data(3).ToString
                    strn += "," + data(4).ToString
                    strn += "," + data(5).ToString
                    str.WriteLine(strn)
                    str.Flush()
                    str.Close()
                End If

                'read as word
                Dim word As Integer() = New Integer(0) {}
                If data Is Nothing Then
                ElseIf data.Length < 2 Then
                Else
                    MM = "0"
                    word = New Integer(data.Length \ 2 - 1) {}
                    Dim y As Integer = 0
                    While y < data.Length
                        word(y \ 2) = data(y) * 256 + data(y + 1)
                        y = y + 2
                    End While

                    For ctrl As Integer = 0 To 5
                        Dim x As Integer = Convert.ToInt16(ctrl)
                        If x = 0 Then
                            plcStr = ""
                        End If

                        Try
                            If x <= word.GetUpperBound(0) Then
                                If x = 0 Then
                                    bStr = ""
                                    hexStr = ""
                                    plcStr = word(x).ToString
                                    hxStr = Hex(Convert.ToInt64(plcStr))
                                    If hxStr.Length = 3 Then
                                        hxStr = "0" & hxStr
                                        hexStr += hxStr
                                    ElseIf hxStr.Length = 1 Then
                                        hxStr = "000" & hxStr
                                        hexStr += hxStr
                                    ElseIf hxStr.Length = 2 Then
                                        hxStr = "00" & hxStr
                                        hexStr += hxStr
                                    Else
                                        hexStr += hxStr
                                    End If
                                ElseIf x = 1 Then
                                    plcStr = word(x).ToString
                                    hxStr = Hex(Convert.ToInt64(plcStr))
                                    If hxStr.Length = 3 Then
                                        hxStr = "0" & hxStr
                                        hexStr += hxStr
                                    ElseIf hxStr.Length = 1 Then
                                        hxStr = "000" & hxStr
                                        hexStr += hxStr
                                    ElseIf hxStr.Length = 2 Then
                                        hxStr = "00" & hxStr
                                        hexStr += hxStr
                                    Else
                                        hexStr += hxStr
                                    End If
                                ElseIf x = 2 Then
                                    plcStr = word(x).ToString
                                    hxStr = Hex(Convert.ToInt64(plcStr))
                                    If hxStr.Length = 3 Then
                                        hxStr = "0" & hxStr
                                        hexStr += hxStr
                                    ElseIf hxStr.Length = 1 Then
                                        hxStr = "000" & hxStr
                                        hexStr += hxStr
                                    ElseIf hxStr.Length = 2 Then
                                        hxStr = "00" & hxStr
                                        hexStr += hxStr
                                    Else
                                        hexStr += hxStr
                                    End If
                                ElseIf x = 3 Then
                                    plcStr = word(x).ToString
                                    hxStr = Hex(Convert.ToInt64(plcStr))
                                    If hxStr.Length = 3 Then
                                        hxStr = "0" & hxStr
                                        hexStr += hxStr
                                    ElseIf hxStr.Length = 1 Then
                                        hxStr = "000" & hxStr
                                        hexStr += hxStr
                                    ElseIf hxStr.Length = 2 Then
                                        hxStr = "00" & hxStr
                                        hexStr += hxStr
                                    Else
                                        hexStr += hxStr
                                    End If
                                End If
                                Dim HexNumber As String = ""
                                If x >= 0 And x < 4 Then
                                    Dim BinaryNumber As String = ""
                                    Try
                                        HexNumber = hxStr.Substring(0, 1)
                                    Catch ex As Exception

                                    End Try
                                    Dim Number As Integer = CInt("&H" & HexNumber)
                                    If Number > 0 Then
                                        Do While Number > 0
                                            BinaryNumber = (Number Mod 2).ToString & BinaryNumber
                                            Number = Number \ 2
                                        Loop
                                    Else
                                        BinaryNumber = "0000"
                                    End If

                                    If BinaryNumber.Length = 1 Then
                                        BinaryNumber = "000" & BinaryNumber
                                    ElseIf BinaryNumber.Length = 2 Then
                                        BinaryNumber = "00" & BinaryNumber
                                    ElseIf BinaryNumber.Length = 3 Then
                                        BinaryNumber = "0" & BinaryNumber
                                    Else
                                        BinaryNumber = BinaryNumber
                                    End If
                                    bStr += BinaryNumber

                                    BinaryNumber = ""
                                    Try
                                        HexNumber = hxStr.Substring(1, 1)
                                    Catch ex As Exception
                                    End Try
                                    Number = CInt("&H" & HexNumber)
                                    If Number > 0 Then
                                        Do While Number > 0
                                            BinaryNumber = (Number Mod 2).ToString & BinaryNumber
                                            Number = Number \ 2
                                        Loop
                                    Else
                                        BinaryNumber += "0000"
                                    End If
                                    If BinaryNumber.Length = 1 Then
                                        BinaryNumber = "000" & BinaryNumber
                                    ElseIf BinaryNumber.Length = 2 Then
                                        BinaryNumber = "00" & BinaryNumber
                                    ElseIf BinaryNumber.Length = 3 Then
                                        BinaryNumber = "0" & BinaryNumber
                                    Else
                                        BinaryNumber = BinaryNumber
                                    End If
                                    bStr += BinaryNumber

                                    BinaryNumber = ""
                                    Try
                                        HexNumber = hxStr.Substring(2, 1)
                                    Catch ex As Exception

                                    End Try
                                    Number = CInt("&H" & HexNumber)
                                    If Number > 0 Then
                                        Do While Number > 0
                                            BinaryNumber = (Number Mod 2).ToString & BinaryNumber
                                            Number = Number \ 2
                                        Loop
                                    Else
                                        BinaryNumber += "0000"
                                    End If
                                    If BinaryNumber.Length = 1 Then
                                        BinaryNumber = "000" & BinaryNumber
                                    ElseIf BinaryNumber.Length = 2 Then
                                        BinaryNumber = "00" & BinaryNumber
                                    ElseIf BinaryNumber.Length = 3 Then
                                        BinaryNumber = "0" & BinaryNumber
                                    Else
                                        BinaryNumber = BinaryNumber
                                    End If
                                    bStr += BinaryNumber

                                    BinaryNumber = ""
                                    Try
                                        HexNumber = hxStr.Substring(3, 1)
                                    Catch ex As Exception

                                    End Try
                                    Number = CInt("&H" & HexNumber)
                                    If Number > 0 Then
                                        Do While Number > 0
                                            BinaryNumber = (Number Mod 2).ToString & BinaryNumber
                                            Number = Number \ 2
                                        Loop
                                    Else
                                        BinaryNumber += "0000"
                                    End If
                                    If BinaryNumber.Length = 1 Then
                                        BinaryNumber = "000" & BinaryNumber
                                    ElseIf BinaryNumber.Length = 2 Then
                                        BinaryNumber = "00" & BinaryNumber
                                    ElseIf BinaryNumber.Length = 3 Then
                                        BinaryNumber = "0" & BinaryNumber
                                    Else
                                        BinaryNumber = BinaryNumber
                                    End If
                                    bStr += BinaryNumber
                                ElseIf x > 3 Then
                                    Dim second As String = bStr.Substring(13, 3)
                                    Dim third As String = bStr.Substring(17, 7)
                                    Dim fourth As String = bStr.Substring(25, 7)
                                    Dim fifth As String = bStr.Substring(33, 7)
                                    Dim finalB As String = second & third & fourth & fifth
                                    MM = Bin_To_Dec(finalB)
                                End If
                            End If
                        Catch ex As Exception
                        End Try
                    Next
                End If
                'write MM to socket
                Return Convert.ToInt32(MM)
            Catch ex As Exception
            End Try
        End While
    End Function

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
