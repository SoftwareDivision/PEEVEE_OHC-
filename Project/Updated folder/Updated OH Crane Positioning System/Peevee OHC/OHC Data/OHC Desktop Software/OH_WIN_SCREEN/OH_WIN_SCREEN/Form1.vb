Imports System.Data.Sql
Imports System.Data.SqlClient
Imports ModbusTCP
Imports System.IO
Imports System.Configuration
Public Class Form1
    Dim app As New AppSettingsReader()
    Dim IP As String = app.GetValue("PLCIP", GetType(String))
    Dim con As SqlConnection
    Dim tmr_MOper, tmr_FL, tmr_FR, tmr_CPOS, tmr_GO As Timers.Timer
    Private MBmaster As Master
    Private data As Byte()
    Dim Cdata As Byte()
    Dim WCdata(5) As Byte
    Dim WDATA(5) As String
    Dim MM As String
    Dim plcStr As String
    Dim bStr As String
    Dim hxStr As String
    Dim hexStr As String
    'GO
    Public Sub OH_LEFT()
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
        Cdata = GetData(5)
        MBmaster.WriteMultipleCoils(ID, unit, StartAddress, Convert.ToByte(5), Cdata)
    End Sub

    Public Sub OH_RIGHT()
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
        Cdata = GetData(5)
        MBmaster.WriteMultipleCoils(ID, unit, StartAddress, Convert.ToByte(5), Cdata)
    End Sub

    Public Sub OH_UP()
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
        Cdata = GetData(5)
        MBmaster.WriteMultipleCoils(ID, unit, StartAddress, Convert.ToByte(5), Cdata)
    End Sub

    Public Sub OH_DOWN()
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
        Cdata = GetData(5)
        MBmaster.WriteMultipleCoils(ID, unit, StartAddress, Convert.ToByte(5), Cdata)
    End Sub

    Private Function GetData(ByVal num As Integer) As Byte()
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

    Private Function GetDataR(ByVal num As Integer) As Byte()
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

    Private Sub Button6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button6.Click
        Button5.BackColor = Color.Gainsboro
        Button5.ForeColor = Color.Black
        'con = New SqlConnection("Data Source=FUJITSU\SQLEXPRESS;Persist Security Info=True;User ID=sa;Initial Catalog=PeeveeOHCPosSystem1;password=system")
        'con.Close()
        'con.Open()
        'Dim q As String = "update Manual_OHOperation set Oper='S',status='1'"
        'Dim com = New SqlCommand(q, con)
        'com.ExecuteNonQuery()
        'con.Close()
        Call OH_BRAKE()
        '        Call OH_BRAKE() DISABLE WHEN TEST FROM SERVICE
    End Sub
    'ES
    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        Button5.BackColor = Color.Red
        Button5.ForeColor = Color.White
        'con = New SqlConnection("Data Source=FUJITSU\SQLEXPRESS;Persist Security Info=True;User ID=sa;Initial Catalog=PeeveeOHCPosSystem1;password=system")
        'con.Close()
        'con.Open()
        'Dim q As String = "update Manual_OHOperation set Oper='ES',status='1'"
        'Dim com = New SqlCommand(q, con)
        'com.ExecuteNonQuery()
        'con.Close()
        Call OH_STOP()
        '        Call OH_STOP() DISABLE WHEN TEST FROM SERVICE
    End Sub
    'UP
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If Button1.Text = "UP ON" Then
            'con = New SqlConnection("Data Source=FUJITSU\SQLEXPRESS;Persist Security Info=True;User ID=sa;Initial Catalog=PeeveeOHCPosSystem1;password=system")
            'con.Close()
            'con.Open()
            'Dim q As String = "update Manual_OHOperation set Oper='U',status='1'"
            'Dim com = New SqlCommand(q, con)
            'com.ExecuteNonQuery()
            'con.Close()
            Call OH_UP()
            '            Call OH_UP() DISABLE WHEN TEST FROM SERVICE
            Button1.Text = "UP OFF"
        Else
            Button1.Text = "UP ON"
            Call OH_BRAKE()
            '            Call OH_BRAKE() DISABLE WHEN TEST FROM SERVICE
        End If
    End Sub

    'DOWN
    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        If Button4.Text = "DOWN ON" Then
            'con = New SqlConnection("Data Source=FUJITSU\SQLEXPRESS;Persist Security Info=True;User ID=sa;Initial Catalog=PeeveeOHCPosSystem1;password=system")
            'con.Close()
            'con.Open()
            'Dim q As String = "update Manual_OHOperation set Oper='D',status='1'"
            'Dim com = New SqlCommand(q, con)
            'com.ExecuteNonQuery()
            'con.Close()
            Call OH_DOWN()
            '            Call OH_DOWN() DISABLE WHEN TEST FROM SERVICE
            Button4.Text = "DOWN OFF"
        Else
            Button4.Text = "DOWN ON"
            Call OH_BRAKE()
            '            Call OH_BRAKE() DISABLE WHEN TEST FROM SERVICE
        End If
    End Sub
    'RIGHT
    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        If Button3.Text = "RIGHT ON" Then
            'con = New SqlConnection("Data Source=FUJITSU\SQLEXPRESS;Persist Security Info=True;User ID=sa;Initial Catalog=PeeveeOHCPosSystem1;password=system")
            'con.Close()
            'con.Open()
            'Dim q As String = "update Manual_OHOperation set Oper='R',status='1'"
            'Dim com = New SqlCommand(q, con)
            'com.ExecuteNonQuery()
            'con.Close()
            Call OH_RIGHT()
            '            Call OH_RIGHT() DISABLE WHEN TEST FROM SERVICE
            Button3.Text = "RIGHT OFF"
        Else
            Button3.Text = "RIGHT ON"
            Call OH_BRAKE()
            '            Call OH_BRAKE() DISABLE WHEN TEST FROM SERVICE
        End If
    End Sub
    'LEFT
    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        If Button2.Text = "LEFT ON" Then
            'con = New SqlConnection("Data Source=FUJITSU\SQLEXPRESS;Persist Security Info=True;User ID=sa;Initial Catalog=PeeveeOHCPosSystem1;password=system")
            'con.Close()
            'con.Open()
            'Dim q As String = "update Manual_OHOperation set Oper='L',status='1'"
            'Dim com = New SqlCommand(q, con)
            'com.ExecuteNonQuery()
            'con.Close()
            Call OH_LEFT()
            '            Call OH_LEFT() DISABLE WHEN TEST FROM SERVICE
            Button2.Text = "LEFT OFF"
        Else
            Button2.Text = "LEFT ON"
            Call OH_BRAKE()
            '            Call OH_BRAKE() DISABLE WHEN TEST FROM SERVICE
        End If
    End Sub

    Public Sub OH_BRAKE()
        Dim ID As UShort = 6
        Dim unit As Byte = Convert.ToByte(0)
        Dim StartAddress As UShort = 0

        WCdata(0) = 0
        WCdata(1) = 0
        WCdata(2) = 0
        WCdata(3) = 0
        WCdata(4) = 0
        WCdata(5) = 0
        Cdata = GetData(5)
        MBmaster.WriteMultipleCoils(ID, unit, StartAddress, Convert.ToByte(5), Cdata)
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            ' Create new modbus master and add event functions
            MBmaster = New Master(IP, 502)
            If MBmaster.connected Then
                AddHandler MBmaster.OnResponseData, New Master.ResponseData(AddressOf MBmaster_OnResponseData)
                AddHandler MBmaster.OnException, New Master.ExceptionData(AddressOf MBmaster_OnException)
            Else
                MsgBox("not connected")
                Application.Exit()
            End If

            ' Show additional fields, enable watchdog
        Catch EX As SystemException
            MsgBox("not connected")
            Application.Exit()
        End Try
    End Sub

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

    Public Sub OH_STOP()

        Try
            'send stop command
            'update database
            Try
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
                Cdata = GetData(5)
                MBmaster.WriteMultipleCoils(ID, unit, StartAddress, Convert.ToByte(5), Cdata)
            Catch ex As Exception

            End Try
        Catch ex As Exception

        End Try
    End Sub

    Private Sub Button9_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button9.Click
        Try
            Dim q As String = "insert into OHRequest_Queue_Data(OHCrane,OHTrack,LPS_From,LPS_From_No,L_UL_From,LPS_To,LPS_To_No,L_UL_To,ipaddress,port,reqdt,reqtime,deviceID,Operator) values('" & txtCrane.Text & "','" & txtTrack.Text & "','" & txtLPS.Text & "','" & txtLPSno.Text & "','" & cbooper.Text & "','" & cboTo.Text.Substring(1, 1) & "','" & cboTo.Text.Substring(2, 1) & "','" & txtLULTo.Text & "','" & txtip.Text & "'," & txtport.Text & ",'" & dtpReqDt.Text & "','" & Date.Now.TimeOfDay.ToString & "','" & txtDevID.Text & "','" & cboOperator.Text & "')"
            Dim com = New SqlCommand(q, con)
            con.Open()
            com.ExecuteNonQuery()
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Private Sub txtloom_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtloom.KeyPress
        If txtloom.Text.Length = 5 And Convert.ToInt32(e.KeyChar) = 13 Then
            txtCrane.Text = txtloom.Text.Substring(0, 1)

            Try
                Dim q = "select track,ipaddr,port from OHC_Data where OHC='" & txtCrane.Text & "'"
                Dim com = New SqlCommand(q, con)
                con.Open()
                Dim rd = com.ExecuteReader
                If rd.Read Then
                    txtTrack.Text = rd.GetValue(0)
                    txtip.Text = rd.GetValue(1)
                    txtport.Text = rd.GetValue(2)
                End If
                con.Close()
            Catch ex As Exception
                con.Close()
            End Try

            txtLPS.Text = txtloom.Text.Substring(1, 1)
            txtLPSno.Text = txtloom.Text.Substring(2, 3)


        End If
    End Sub

    Private Sub cbooper_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbooper.SelectedIndexChanged
        If cbooper.Text = "L" Then
            txtLULTo.Text = "UL"
        Else
            txtLULTo.Text = "L"
        End If
    End Sub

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
    Dim TH As Threading.Thread
    Private Sub Button7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button7.Click
        'Timer1.Start()
        TH = New Threading.Thread(AddressOf CPOS)
        TH.IsBackground = True
        TH.Start()
    End Sub

    Public Sub CPOS()
        While True
            'read holding registers
            Dim ID As UShort = 3
            Dim unit As Byte = Convert.ToByte(0)
            Dim StartAddress As UShort = 0
            Dim Length As Byte = Convert.ToByte(32)
            MBmaster.ReadHoldingRegister(ID, unit, StartAddress, Length)

            'read as word
            Dim word As Integer() = New Integer(0) {}
            If data Is Nothing Then
            ElseIf data.Length < 2 Then
            Else
                word = New Integer(data.Length \ 2 - 1) {}
                Dim y As Integer = 0
                While y < data.Length
                    word(y \ 2) = data(y) * 256 + data(y + 1)
                    y = y + 2
                End While

                'Dim hextt As String = ""
                'For p As Integer = 0 To 5
                '    hextt += data(p).ToString
                'Next
                'txthex.Text = hextt

                Dim wrdtt As String = ""
                For p As Integer = 0 To 5
                    wrdtt += word(p).ToString
                Next
                'txtwrd.Text = wrdtt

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
                                Dim first As String = bStr.Substring(0, 12)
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
                'txtpos.Text = MM
                'txthex.Text = hexStr
                Dim str As StreamWriter = New StreamWriter(Application.StartupPath & "\DATA.txt", True)
                str.WriteLine(MM & "=" & hexStr & "   " & Date.Now.Date & "   " & Date.Now.TimeOfDay.ToString)
                str.Flush()
                str.Close()
            End If
        End While
    End Sub

    Private Sub Button8_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button8.Click
        Timer1.Stop()
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        'read holding registers
        Dim ID As UShort = 3
        Dim unit As Byte = Convert.ToByte(0)
        Dim StartAddress As UShort = 0
        Dim Length As Byte = Convert.ToByte(32)
        MBmaster.ReadHoldingRegister(ID, unit, StartAddress, Length)

        'read as word
        Dim word As Integer() = New Integer(0) {}
        If data Is Nothing Then
        ElseIf data.Length < 2 Then
        Else
            word = New Integer(data.Length \ 2 - 1) {}
            Dim y As Integer = 0
            While y < data.Length
                word(y \ 2) = data(y) * 256 + data(y + 1)
                y = y + 2
            End While

            'Dim hextt As String = ""
            'For p As Integer = 0 To 5
            '    hextt += data(p).ToString
            'Next
            'txthex.Text = hextt

            Dim wrdtt As String = ""
            For p As Integer = 0 To 5
                wrdtt += word(p).ToString
            Next
            txtwrd.Text = wrdtt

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
                            Dim first As String = bStr.Substring(0, 12)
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
            txtpos.Text = MM
            txthex.Text = hexStr
        End If
    End Sub
End Class
