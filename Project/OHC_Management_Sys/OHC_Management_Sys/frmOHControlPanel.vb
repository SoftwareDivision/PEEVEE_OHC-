Imports System.Data.Sql
Imports System.Data.SqlClient
Imports ModbusTCP
Imports System.IO
Imports System.Configuration
Imports System.Management
Imports System.ServiceProcess
Imports System.Diagnostics
Imports System.Collections.ObjectModel
Imports System.Text
Imports System.Net.Sockets

Public Class frmOHControlPanel
    Dim app As New AppSettingsReader()
    Dim IPA As String = app.GetValue("PLCIPA", GetType(String))
    Dim IPB As String = app.GetValue("PLCIPB", GetType(String))
    Dim IPC As String = app.GetValue("PLCIPC", GetType(String))
    Dim procA, procB, procC As Process
    Dim constr As String = app.GetValue("conL", GetType(String))
    Dim con As New SqlConnection(constr)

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
        Call OH_BRAKE()
    End Sub
    'ES
    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        Button5.BackColor = Color.Red
        Button5.ForeColor = Color.White
        Call OH_STOP()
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

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick

        Try
            Dim serverAddress As String = "192.168.40.99"
            'B=192.168.40.98
            'c=192.168.40.97

            If cboOHC.Text.ToUpper = "A" Then
                serverAddress = "192.168.40.99"
            ElseIf cboOHC.Text.ToUpper = "B" Then
                serverAddress = "192.168.40.98"
            ElseIf cboOHC.Text.ToUpper = "C" Then
                serverAddress = "192.168.40.97"
            End If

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
            txtPOSA.Text = MM

            'Return Convert.ToInt32(MM)
        Catch ex As Exception
            MBmaster.disconnect()
            'Return Convert.ToInt32("0")
        End Try

        ''read holding registers
        'Dim ID As UShort = 3
        'Dim unit As Byte = Convert.ToByte(0)
        'Dim StartAddress As UShort = 0
        'Dim Length As Byte = Convert.ToByte(32)
        'MBmaster.ReadHoldingRegister(ID, unit, StartAddress, Length)

        ''read as word
        'Dim word As Integer() = New Integer(0) {}
        'If data Is Nothing Then
        'ElseIf data.Length < 2 Then
        'Else
        '    word = New Integer(data.Length \ 2 - 1) {}
        '    Dim y As Integer = 0
        '    While y < data.Length
        '        word(y \ 2) = data(y) * 256 + data(y + 1)
        '        y = y + 2
        '    End While

        '    'Dim hextt As String = ""
        '    'For p As Integer = 0 To 5
        '    '    hextt += data(p).ToString
        '    'Next
        '    'txthex.Text = hextt

        '    Dim wrdtt As String = ""
        '    For p As Integer = 0 To 5
        '        wrdtt += word(p).ToString
        '    Next
        '    txtWDA.Text = wrdtt

        '    For ctrl As Integer = 0 To 5
        '        Dim x As Integer = Convert.ToInt16(ctrl)
        '        If x = 0 Then
        '            plcStr = ""
        '        End If

        '        Try
        '            If x <= word.GetUpperBound(0) Then
        '                If x = 0 Then
        '                    bStr = ""
        '                    hexStr = ""
        '                    plcStr = word(x).ToString
        '                    hxStr = Hex(Convert.ToInt64(plcStr))
        '                    If hxStr.Length = 3 Then
        '                        hxStr = "0" & hxStr
        '                        hexStr += hxStr
        '                    ElseIf hxStr.Length = 1 Then
        '                        hxStr = "000" & hxStr
        '                        hexStr += hxStr
        '                    ElseIf hxStr.Length = 2 Then
        '                        hxStr = "00" & hxStr
        '                        hexStr += hxStr
        '                    Else
        '                        hexStr += hxStr
        '                    End If
        '                ElseIf x = 1 Then
        '                    plcStr = word(x).ToString
        '                    hxStr = Hex(Convert.ToInt64(plcStr))
        '                    If hxStr.Length = 3 Then
        '                        hxStr = "0" & hxStr
        '                        hexStr += hxStr
        '                    ElseIf hxStr.Length = 1 Then
        '                        hxStr = "000" & hxStr
        '                        hexStr += hxStr
        '                    ElseIf hxStr.Length = 2 Then
        '                        hxStr = "00" & hxStr
        '                        hexStr += hxStr
        '                    Else
        '                        hexStr += hxStr
        '                    End If
        '                ElseIf x = 2 Then
        '                    plcStr = word(x).ToString
        '                    hxStr = Hex(Convert.ToInt64(plcStr))
        '                    If hxStr.Length = 3 Then
        '                        hxStr = "0" & hxStr
        '                        hexStr += hxStr
        '                    ElseIf hxStr.Length = 1 Then
        '                        hxStr = "000" & hxStr
        '                        hexStr += hxStr
        '                    ElseIf hxStr.Length = 2 Then
        '                        hxStr = "00" & hxStr
        '                        hexStr += hxStr
        '                    Else
        '                        hexStr += hxStr
        '                    End If
        '                ElseIf x = 3 Then
        '                    plcStr = word(x).ToString
        '                    hxStr = Hex(Convert.ToInt64(plcStr))
        '                    If hxStr.Length = 3 Then
        '                        hxStr = "0" & hxStr
        '                        hexStr += hxStr
        '                    ElseIf hxStr.Length = 1 Then
        '                        hxStr = "000" & hxStr
        '                        hexStr += hxStr
        '                    ElseIf hxStr.Length = 2 Then
        '                        hxStr = "00" & hxStr
        '                        hexStr += hxStr
        '                    Else
        '                        hexStr += hxStr
        '                    End If
        '                End If
        '                Dim HexNumber As String = ""
        '                If x >= 0 And x < 4 Then
        '                    Dim BinaryNumber As String = ""
        '                    Try
        '                        HexNumber = hxStr.Substring(0, 1)
        '                    Catch ex As Exception

        '                    End Try
        '                    Dim Number As Integer = CInt("&H" & HexNumber)
        '                    If Number > 0 Then
        '                        Do While Number > 0
        '                            BinaryNumber = (Number Mod 2).ToString & BinaryNumber
        '                            Number = Number \ 2
        '                        Loop
        '                    Else
        '                        BinaryNumber = "0000"
        '                    End If

        '                    If BinaryNumber.Length = 1 Then
        '                        BinaryNumber = "000" & BinaryNumber
        '                    ElseIf BinaryNumber.Length = 2 Then
        '                        BinaryNumber = "00" & BinaryNumber
        '                    ElseIf BinaryNumber.Length = 3 Then
        '                        BinaryNumber = "0" & BinaryNumber
        '                    Else
        '                        BinaryNumber = BinaryNumber
        '                    End If
        '                    bStr += BinaryNumber

        '                    BinaryNumber = ""
        '                    Try
        '                        HexNumber = hxStr.Substring(1, 1)
        '                    Catch ex As Exception
        '                    End Try
        '                    Number = CInt("&H" & HexNumber)
        '                    If Number > 0 Then
        '                        Do While Number > 0
        '                            BinaryNumber = (Number Mod 2).ToString & BinaryNumber
        '                            Number = Number \ 2
        '                        Loop
        '                    Else
        '                        BinaryNumber += "0000"
        '                    End If
        '                    If BinaryNumber.Length = 1 Then
        '                        BinaryNumber = "000" & BinaryNumber
        '                    ElseIf BinaryNumber.Length = 2 Then
        '                        BinaryNumber = "00" & BinaryNumber
        '                    ElseIf BinaryNumber.Length = 3 Then
        '                        BinaryNumber = "0" & BinaryNumber
        '                    Else
        '                        BinaryNumber = BinaryNumber
        '                    End If
        '                    bStr += BinaryNumber

        '                    BinaryNumber = ""
        '                    Try
        '                        HexNumber = hxStr.Substring(2, 1)
        '                    Catch ex As Exception

        '                    End Try
        '                    Number = CInt("&H" & HexNumber)
        '                    If Number > 0 Then
        '                        Do While Number > 0
        '                            BinaryNumber = (Number Mod 2).ToString & BinaryNumber
        '                            Number = Number \ 2
        '                        Loop
        '                    Else
        '                        BinaryNumber += "0000"
        '                    End If
        '                    If BinaryNumber.Length = 1 Then
        '                        BinaryNumber = "000" & BinaryNumber
        '                    ElseIf BinaryNumber.Length = 2 Then
        '                        BinaryNumber = "00" & BinaryNumber
        '                    ElseIf BinaryNumber.Length = 3 Then
        '                        BinaryNumber = "0" & BinaryNumber
        '                    Else
        '                        BinaryNumber = BinaryNumber
        '                    End If
        '                    bStr += BinaryNumber

        '                    BinaryNumber = ""
        '                    Try
        '                        HexNumber = hxStr.Substring(3, 1)
        '                    Catch ex As Exception

        '                    End Try
        '                    Number = CInt("&H" & HexNumber)
        '                    If Number > 0 Then
        '                        Do While Number > 0
        '                            BinaryNumber = (Number Mod 2).ToString & BinaryNumber
        '                            Number = Number \ 2
        '                        Loop
        '                    Else
        '                        BinaryNumber += "0000"
        '                    End If
        '                    If BinaryNumber.Length = 1 Then
        '                        BinaryNumber = "000" & BinaryNumber
        '                    ElseIf BinaryNumber.Length = 2 Then
        '                        BinaryNumber = "00" & BinaryNumber
        '                    ElseIf BinaryNumber.Length = 3 Then
        '                        BinaryNumber = "0" & BinaryNumber
        '                    Else
        '                        BinaryNumber = BinaryNumber
        '                    End If
        '                    bStr += BinaryNumber
        '                ElseIf x > 3 Then
        '                    Dim first As String = bStr.Substring(0, 12)
        '                    Dim second As String = bStr.Substring(13, 3)
        '                    Dim third As String = bStr.Substring(17, 7)
        '                    Dim fourth As String = bStr.Substring(25, 7)
        '                    Dim fifth As String = bStr.Substring(33, 7)
        '                    Dim finalB As String = second & third & fourth & fifth
        '                    MM = Bin_To_Dec(finalB)
        '                End If
        '            End If
        '        Catch ex As Exception
        '        End Try
        '    Next
        '    txtPOSA.Text = MM
        '    txtHEXA.Text = hexStr
        'End If
    End Sub

    Private Sub pbAUP_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pbAUP.Click
        If lblAUP.Text = "UP ON" Then
            Call OH_UP()
            lblAUP.Text = "UP OFF"
        Else
            lblAUP.Text = "UP ON"
            Call OH_BRAKE()
        End If
    End Sub

    Private Sub pbALFT_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pbALFT.Click
        If lblALFT.Text = "LEFT ON" Then
            Call OH_LEFT()
            lblALFT.Text = "LEFT OFF"
        Else
            lblALFT.Text = "LEFT ON"
            Call OH_BRAKE()
        End If
    End Sub

    Private Sub pbARGHT_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pbARGHT.Click
        If lblARGHT.Text = "RIGHT ON" Then
            Call OH_RIGHT()
            lblARGHT.Text = "RIGHT OFF"
        Else
            lblARGHT.Text = "RIGHT ON"
            Call OH_BRAKE()
        End If
    End Sub

    Private Sub pbADWN_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pbADWN.Click
        If lblADWN.Text = "DOWN ON" Then
            Call OH_DOWN()
            lblADWN.Text = "DOWN OFF"
        Else
            lblADWN.Text = "DOWN ON"
            Call OH_BRAKE()
        End If
    End Sub

    Private Sub StartService()
        If cboOHC.Text = "A" Then
            Try
                If chkautoOper.Checked = True Then
                    procA = Process.Start("E:\OHC Data\OHC Services\Server Services\Crane1\OHTEST\OHTEST\bin\Debug\OHTEST.exe")
                End If

                Dim service As ServiceController
                If chkCrane.Checked = True Then
                    service = New ServiceController("OH_A")
                    If ((service.Status.Equals(ServiceControllerStatus.Stopped)) Or (service.Status.Equals(ServiceControllerStatus.StopPending))) Then
                        service.Start()
                        MsgBox(service.DisplayName & " service started!...", MsgBoxStyle.Information)
                    Else
                        service.Stop()
                    End If
                End If

                If chkCompMan.Checked = True Then
                    service = New ServiceController("COMP_MANUAL_A")
                    If ((service.Status.Equals(ServiceControllerStatus.Stopped)) Or (service.Status.Equals(ServiceControllerStatus.StopPending))) Then
                        service.Start()
                        MsgBox(service.DisplayName & " service started!...", MsgBoxStyle.Information)
                    Else
                        service.Stop()
                    End If
                End If

                If chkMdoff.Checked = True Then
                    service = New ServiceController("MANUAL_DOFF_A")
                    If ((service.Status.Equals(ServiceControllerStatus.Stopped)) Or (service.Status.Equals(ServiceControllerStatus.StopPending))) Then
                        service.Start()
                        MsgBox(service.DisplayName & " service started!...", MsgBoxStyle.Information)
                    Else
                        service.Stop()
                    End If
                End If
            Catch ex As Exception
                MsgBox(ex.Message, MsgBoxStyle.Exclamation)
            End Try
        ElseIf cboOHC.Text = "B" Then
            Try
                If chkautoOper.Checked = True Then
                    procB = Process.Start("E:\OHC Data\OHC Services\Server Services\Crane2\OHTEST\OHTEST\bin\Debug\OHTEST.exe")
                End If
                Dim service As ServiceController
                If chkCrane.Checked = True Then
                    service = New ServiceController("OH_B")
                    If ((service.Status.Equals(ServiceControllerStatus.Stopped)) Or (service.Status.Equals(ServiceControllerStatus.StopPending))) Then
                        service.Start()
                        MsgBox(service.DisplayName & " service started!...", MsgBoxStyle.Information)
                    Else
                        service.Stop()
                    End If
                End If

                If chkCompMan.Checked = True Then
                    service = New ServiceController("COMP_MANUAL_B")
                    If ((service.Status.Equals(ServiceControllerStatus.Stopped)) Or (service.Status.Equals(ServiceControllerStatus.StopPending))) Then
                        service.Start()
                        MsgBox(service.DisplayName & " service started!...", MsgBoxStyle.Information)
                    Else
                        service.Stop()
                    End If
                End If

                If chkMdoff.Checked = True Then
                    service = New ServiceController("MANUAL_DOFF_B")
                    If ((service.Status.Equals(ServiceControllerStatus.Stopped)) Or (service.Status.Equals(ServiceControllerStatus.StopPending))) Then
                        service.Start()
                        MsgBox(service.DisplayName & " service started!...", MsgBoxStyle.Information)
                    Else
                        service.Stop()
                    End If
                End If
            Catch ex As Exception
                MsgBox(ex.Message, MsgBoxStyle.Exclamation)
            End Try
        ElseIf cboOHC.Text = "C" Then
            Try
                If chkautoOper.Checked = True Then
                    procC = Process.Start("E:\OHC Data\OHC Services\Server Services\Crane3\OHTEST\OHTEST\bin\Debug\OHTEST.exe")
                End If

                Dim service As ServiceController

                If chkCrane.Checked = True Then
                    service = New ServiceController("OH_C")
                    If ((service.Status.Equals(ServiceControllerStatus.Stopped)) Or (service.Status.Equals(ServiceControllerStatus.StopPending))) Then
                        service.Start()
                        MsgBox(service.DisplayName & " service started!...", MsgBoxStyle.Information)
                    Else
                        service.Stop()
                    End If
                End If

                If chkCompMan.Checked = True Then
                    service = New ServiceController("COMP_MANUAL_C")
                    If ((service.Status.Equals(ServiceControllerStatus.Stopped)) Or (service.Status.Equals(ServiceControllerStatus.StopPending))) Then
                        service.Start()
                        MsgBox(service.DisplayName & " service started!...", MsgBoxStyle.Information)
                    Else
                        service.Stop()
                    End If
                End If

                If chkMdoff.Checked = True Then
                    service = New ServiceController("MANUAL_DOFF_C")
                    If ((service.Status.Equals(ServiceControllerStatus.Stopped)) Or (service.Status.Equals(ServiceControllerStatus.StopPending))) Then
                        service.Start()
                        MsgBox(service.DisplayName & " service started!...", MsgBoxStyle.Information)
                    Else
                        service.Stop()
                    End If
                End If
            Catch ex As Exception
                MsgBox(ex.Message, MsgBoxStyle.Exclamation)
            End Try
        End If
    End Sub

    Private Sub StopService()
        If cboOHC.Text = "A" Then
            Try
                Dim service As ServiceController = New ServiceController("OH_A")
                If ((service.Status.Equals(ServiceControllerStatus.Stopped)) Or (service.Status.Equals(ServiceControllerStatus.StopPending)) Or (service.Status.Equals(ServiceControllerStatus.Running))) Then
                    service.Stop()
                    MsgBox(service.DisplayName & " service stopped!...", MsgBoxStyle.Information)
                End If

                service = New ServiceController("COMP_MANUAL_A")
                If ((service.Status.Equals(ServiceControllerStatus.Stopped)) Or (service.Status.Equals(ServiceControllerStatus.StopPending)) Or (service.Status.Equals(ServiceControllerStatus.Running))) Then
                    service.Stop()
                    MsgBox(service.DisplayName & " service stopped!...", MsgBoxStyle.Information)
                End If

                service = New ServiceController("MANUAL_DOFF_A")
                If ((service.Status.Equals(ServiceControllerStatus.Stopped)) Or (service.Status.Equals(ServiceControllerStatus.StopPending)) Or (service.Status.Equals(ServiceControllerStatus.Running))) Then
                    service.Stop()
                    MsgBox(service.DisplayName & " service stopped!...", MsgBoxStyle.Information)
                End If

                If Not procA Is Nothing Then
                    procA.Kill()
                End If
            Catch ex As Exception
                MsgBox(ex.Message, MsgBoxStyle.Exclamation)
            End Try
        ElseIf cboOHC.Text = "B" Then
            Try
                Dim service As ServiceController = New ServiceController("OH_B")
                If ((service.Status.Equals(ServiceControllerStatus.Stopped)) Or (service.Status.Equals(ServiceControllerStatus.StopPending)) Or (service.Status.Equals(ServiceControllerStatus.Running))) Then
                    service.Stop()
                    MsgBox(service.DisplayName & " service stopped!...", MsgBoxStyle.Information)
                End If

                service = New ServiceController("COMP_MANUAL_B")
                If ((service.Status.Equals(ServiceControllerStatus.Stopped)) Or (service.Status.Equals(ServiceControllerStatus.StopPending)) Or (service.Status.Equals(ServiceControllerStatus.Running))) Then
                    service.Stop()
                    MsgBox(service.DisplayName & " service stopped!...", MsgBoxStyle.Information)
                End If

                service = New ServiceController("MANUAL_DOFF_B")
                If ((service.Status.Equals(ServiceControllerStatus.Stopped)) Or (service.Status.Equals(ServiceControllerStatus.StopPending)) Or (service.Status.Equals(ServiceControllerStatus.Running))) Then
                    service.Stop()
                    MsgBox(service.DisplayName & " service stopped!...", MsgBoxStyle.Information)
                End If

                If Not procB Is Nothing Then
                    procB.Kill()
                End If
            Catch ex As Exception
                MsgBox(ex.Message, MsgBoxStyle.Exclamation)
            End Try
        ElseIf cboOHC.Text = "C" Then
            Try
                Dim service As ServiceController = New ServiceController("OH_C")
                If ((service.Status.Equals(ServiceControllerStatus.Stopped)) Or (service.Status.Equals(ServiceControllerStatus.StopPending)) Or (service.Status.Equals(ServiceControllerStatus.Running))) Then
                    service.Stop()
                    MsgBox(service.DisplayName & " service stopped!...", MsgBoxStyle.Information)
                End If

                service = New ServiceController("COMP_MANUAL_C")
                If ((service.Status.Equals(ServiceControllerStatus.Stopped)) Or (service.Status.Equals(ServiceControllerStatus.StopPending)) Or (service.Status.Equals(ServiceControllerStatus.Running))) Then
                    service.Stop()
                    MsgBox(service.DisplayName & " service stopped!...", MsgBoxStyle.Information)
                End If

                service = New ServiceController("MANUAL_DOFF_C")
                If ((service.Status.Equals(ServiceControllerStatus.Stopped)) Or (service.Status.Equals(ServiceControllerStatus.StopPending)) Or (service.Status.Equals(ServiceControllerStatus.Running))) Then
                    service.Stop()
                    MsgBox(service.DisplayName & " service stopped!...", MsgBoxStyle.Information)
                End If

                If Not procC Is Nothing Then
                    procC.Kill()
                End If
            Catch ex As Exception
                MsgBox(ex.Message, MsgBoxStyle.Exclamation)
            End Try
        End If
    End Sub

    Private Sub btnstartA_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnstartA.Click
        If cboOHC.Text = "A" Then
            Try
                Dim qr = "update Manual_OHOperation set Oper='BR' where OHCrane='A'"
                Dim cm = New SqlCommand(qr, con)
                con.Open()
                cm.ExecuteNonQuery()

                qr = "update OH_ManualOper_Status set manualSt='0' where OHC='A'"
                cm = New SqlCommand(qr, con)
                cm.ExecuteNonQuery()

                qr = "UPDATE OHStatus_Data SET STATUS='0',STATUSCODE='I' WHERE OHCrane='A'"
                cm = New SqlCommand(qr, con)
                cm.ExecuteNonQuery()

                qr = "update OHOperation_Command set Oper='BR' where OHCrane='A'"
                cm = New SqlCommand(qr, con)
                cm.ExecuteNonQuery()

                qr = "delete from OHOperate_Request_Data"
                cm = New SqlCommand(qr, con)
                cm.ExecuteNonQuery()

                qr = "delete from OHRequest_Queue_Data"
                cm = New SqlCommand(qr, con)
                cm.ExecuteNonQuery()

                qr = "delete from OHStart_Request_Data"
                cm = New SqlCommand(qr, con)
                cm.ExecuteNonQuery()

                con.Close()
            Catch ex As Exception
                con.Close()
            End Try
        ElseIf cboOHC.Text = "B" Then
            Try
                Dim qr = "update Manual_OHOperation set Oper='BR' where OHCrane='B'"
                Dim cm = New SqlCommand(qr, con)
                con.Open()
                cm.ExecuteNonQuery()

                qr = "update OH_ManualOper_Status set manualSt='0' where OHC='B'"
                cm = New SqlCommand(qr, con)
                cm.ExecuteNonQuery()

                qr = "UPDATE OHStatus_Data SET STATUS='0',STATUSCODE='I' WHERE OHCrane='B'"
                cm = New SqlCommand(qr, con)
                cm.ExecuteNonQuery()

                qr = "update OHOperation_Command set Oper='BR' where OHCrane='B'"
                cm = New SqlCommand(qr, con)
                cm.ExecuteNonQuery()

                qr = "delete from OHOperate_Request_Data"
                cm = New SqlCommand(qr, con)
                cm.ExecuteNonQuery()

                qr = "delete from OHRequest_Queue_Data"
                cm = New SqlCommand(qr, con)
                cm.ExecuteNonQuery()

                qr = "delete from OHStart_Request_Data"
                cm = New SqlCommand(qr, con)
                cm.ExecuteNonQuery()

                con.Close()
            Catch ex As Exception
                con.Close()
            End Try
        ElseIf cboOHC.Text = "C" Then
            Try
                Dim qr = "update Manual_OHOperation set Oper='BR' where OHCrane='C'"
                Dim cm = New SqlCommand(qr, con)
                con.Open()
                cm.ExecuteNonQuery()

                qr = "update OH_ManualOper_Status set manualSt='0' where OHC='C'"
                cm = New SqlCommand(qr, con)
                cm.ExecuteNonQuery()

                qr = "UPDATE OHStatus_Data SET STATUS='0',STATUSCODE='I' WHERE OHCrane='C'"
                cm = New SqlCommand(qr, con)
                cm.ExecuteNonQuery()

                qr = "update OHOperation_Command set Oper='BR' where OHCrane='C'"
                cm = New SqlCommand(qr, con)
                cm.ExecuteNonQuery()

                qr = "delete from OHOperate_Request_Data"
                cm = New SqlCommand(qr, con)
                cm.ExecuteNonQuery()

                qr = "delete from OHRequest_Queue_Data"
                cm = New SqlCommand(qr, con)
                cm.ExecuteNonQuery()

                qr = "delete from OHStart_Request_Data"
                cm = New SqlCommand(qr, con)
                cm.ExecuteNonQuery()

                con.Close()
            Catch ex As Exception
                con.Close()
            End Try
        End If
        StartService()
    End Sub

    Private Sub btnstopA_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnstopA.Click
        StopService()
    End Sub

    Private Sub btnPOSA_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPOSA.Click
        txtPOSA.Text = OH_POS()
        ' OH_POS()
        'Timer1.Start()
    End Sub

    Private Sub btnSTPOSA_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSTPOSA.Click
        Timer1.Stop()
    End Sub

    Private Sub cboOHC_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboOHC.SelectedIndexChanged
        Try
            ' Create new modbus master and add event functions
            If cboOHC.Text = "A" Then
                MBmaster = New Master(IPA, 502)
            ElseIf cboOHC.Text = "B" Then
                MBmaster = New Master(IPB, 502)
            ElseIf cboOHC.Text = "C" Then
                MBmaster = New Master(IPC, 502)
            End If

            If MBmaster.connected Then
                AddHandler MBmaster.OnResponseData, New Master.ResponseData(AddressOf MBmaster_OnResponseData)
                AddHandler MBmaster.OnException, New Master.ExceptionData(AddressOf MBmaster_OnException)
                lblcondiscon.Text = "Connected"
            Else
                MsgBox("Not connected")
                lblcondiscon.Text = "Dis-Connected"
                Exit Sub
            End If
        Catch EX As SystemException
            MsgBox("Not connected")
            lblcondiscon.Text = "Dis-Connected"
            Exit Sub
        End Try

        'Try
        '    Dim q = "select statusCode from OHStatus_Data where OHCrane='" & cboOHC.Text & "'"
        '    Dim cm = New SqlCommand(q, con)
        '    con.Open()
        '    Dim rd = cm.ExecuteReader
        '    If rd.Read Then
        '        If rd.GetValue(0).ToString = "I" Then
        '            lblohcstatus.Text = "Idle [I]"
        '        ElseIf rd.GetValue(0).ToString = "B" Then
        '            lblohcstatus.Text = "Busy [B]"
        '        End If
        '    End If
        '    con.Close()
        'Catch ex As Exception
        '    con.Close()
        '    Exit Sub
        'End Try

        'Timer2.Start()
    End Sub

    Private Sub Timer2_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer2.Tick
        If MBmaster.connected Then
            lblcondiscon.Text = "Connected"
        Else
            lblcondiscon.Text = "Disconnected"
        End If
    End Sub

    Private Sub btncall_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btncall.Click
        'OH_FLFRB()
        FPOS = Convert.ToInt32(txtdest.Text)
        If FPOS <> 0 Then
            Try
                CPPOS = 0
                CPPOS = Convert.ToInt32(MM)
                If CPPOS <> 0 Then
                    If CPPOS = FPOS Then
                        Call OH_BRAKE()
                        FPOS = 0
                    ElseIf CPPOS < FPOS Then
                        Dim str As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\LEFT.txt", True)
                        str.WriteLine(CPPOS)
                        str.Flush()
                        str.Close()
                        OPER_LEFT()
                    ElseIf CPPOS > FPOS Then
                        Dim str As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\RIGHT.txt", True)
                        str.WriteLine(CPPOS)
                        str.Flush()
                        str.Close()
                        OPER_RIGHT()
                    End If
                End If
            Catch ex As Exception
                Dim strE As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\ERROR_POS.txt", True)
                strE.WriteLine(ex.Message)
                strE.Flush()
                strE.Close()
            End Try
        Else
            'Dim str As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\CONTINUE.txt", True)
            'str.WriteLine(OH_POS())
            'str.Flush()
            'str.Close()
        End If
    End Sub

    Dim CLPOS As Integer = 0
    Public Sub OPER_LEFT()
        'OH_LEFT()
        While True
            CLPOS = 0
            CLPOS = OH_POS()
            If CLPOS <> 0 Then
                If CLPOS = FPOS Then
                    'Dim str1 As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\LEFT_EQBR_READ.txt", True)
                    'str1.WriteLine(CRPOS & "  " & Date.Now.Date & " " & Date.Now.TimeOfDay.ToString)
                    'str1.Flush()
                    'str1.Close()

                    Call OH_BRAKE()
                    FPOS = 0
                    'tmr_L.Enabled = False
                    'tmr_FLFR.Enabled = True
                    'tmr_R.Enabled = False

                    'Try
                    '    Dim q As String = "update OH_ManualOper_Status set manualSt='1' where OHC='C'"
                    '    Dim com = New SqlCommand(q, con1)
                    '    com.ExecuteNonQuery()
                    '    Exit While
                    '    OH_FLFRB()
                    'Catch ex As Exception
                    'End Try
                ElseIf CLPOS > (FPOS - 150) Then
                    'Dim str1 As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\LEFT_GTBR_READ.txt", True)
                    'str1.WriteLine(CRPOS & "  " & Date.Now.Date & " " & Date.Now.TimeOfDay.ToString)
                    'str1.Flush()
                    'str1.Close()

                    Call OH_BRAKE()
                    FPOS = 0

                    'Try
                    '    Dim q As String = "update OH_ManualOper_Status set manualSt='1' where OHC='C'"
                    '    Dim com = New SqlCommand(q, con1)
                    '    com.ExecuteNonQuery()
                    '    Exit While
                    '    OH_FLFRB()
                    'Catch ex As Exception
                    'End Try
                Else
                    'Dim str1 As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\LEFT_READ.txt", True)
                    'str1.WriteLine(CRPOS & "  " & Date.Now.Date & " " & Date.Now.TimeOfDay.ToString)
                    'str1.Flush()
                    'str1.Close()

                    Call OH_LEFT()
                End If
                'ElseIf CRPOS = 0 Then
                '    OH_BRAKE()
                '    Try
                '        Dim q As String = "update OH_ManualOper_Status set manualSt='1' where OHC='C'"
                '        Dim com = New SqlCommand(q, con1)
                '        com.ExecuteNonQuery()
                '        Exit While
                '        OH_FLFRB()
                '    Catch ex As Exception
                '    End Try
            End If

        End While
    End Sub

    Dim CRPOS As Integer = 0
    Public Sub OPER_RIGHT()
        'OH_RIGHT()
        While True
            CRPOS = 0
            CRPOS = OH_POS()
            If CRPOS <> 0 Then
                If CRPOS = FPOS Then
                    'Dim str1 As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\RIGHT_EQBR_READ.txt", True)
                    'str1.WriteLine(CRPOS & "  " & Date.Now.Date & " " & Date.Now.TimeOfDay.ToString)
                    'str1.Flush()
                    'str1.Close()

                    Call OH_BRAKE()
                    FPOS = 0
                    'Try
                    '    Dim q As String = "update OH_ManualOper_Status set manualSt='1' where OHC='C'"
                    '    Dim com = New SqlCommand(q, con1)
                    '    com.ExecuteNonQuery()
                    '    Exit While
                    '    OH_FLFRB()
                    'Catch ex As Exception
                    'End Try
                ElseIf CRPOS < (FPOS + 150) Then
                    'Dim str1 As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\RIGHT_LTBR_READ.txt", True)
                    'str1.WriteLine(CRPOS & "  " & Date.Now.Date & " " & Date.Now.TimeOfDay.ToString)
                    'str1.Flush()
                    'str1.Close()

                    Call OH_BRAKE()
                    FPOS = 0

                    'Try
                    '    Dim q As String = "update OH_ManualOper_Status set manualSt='1' where OHC='C'"
                    '    Dim com = New SqlCommand(q, con1)
                    '    com.ExecuteNonQuery()
                    '    Exit While
                    '    OH_FLFRB()
                    'Catch ex As Exception
                    'End Try
                Else
                    'Dim str1 As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\RIGHT_READ.txt", True)
                    'str1.WriteLine(CRPOS & "  " & Date.Now.Date & " " & Date.Now.TimeOfDay.ToString)
                    'str1.Flush()
                    'str1.Close()

                    Call OH_RIGHT()
                End If
                'ElseIf CRPOS = 0 Then
                '    OH_BRAKE()
                '    Try
                '        Dim q As String = "update OH_ManualOper_Status set manualSt='1' where OHC='C'"
                '        Dim com = New SqlCommand(q, con1)
                '        com.ExecuteNonQuery()
                '        Exit While
                '        OH_FLFRB()
                '    Catch ex As Exception
                '    End Try
            End If

        End While
    End Sub

    Public Function OH_POS() As Integer

        Try
            Dim serverAddress As String = "192.168.40.99"
            'B=192.168.40.98
            'c=192.168.40.97

            If cboOHC.Text.ToUpper = "A" Then
                serverAddress = "192.168.40.99"
            ElseIf cboOHC.Text.ToUpper = "B" Then
                serverAddress = "192.168.40.98"
            ElseIf cboOHC.Text.ToUpper = "C" Then
                serverAddress = "192.168.40.97"
            End If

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

        'Try

        '    'read holding registers
        '    Dim ID As UShort = 3
        '    Dim unit As Byte = Convert.ToByte(0)
        '    Dim StartAddress As UShort = 0
        '    Dim Length As Byte = Convert.ToByte(32)
        '    MBmaster.ReadHoldingRegister(ID, unit, StartAddress, Length)

        '    'read as word
        '    Dim word As Integer() = New Integer(0) {}

        '    If data Is Nothing Then

        '    ElseIf data.Length < 2 Then
        '    Else
        '        word = New Integer(data.Length \ 2 - 1) {}
        '        Dim y As Integer = 0
        '        While y < data.Length
        '            word(y \ 2) = data(y) * 256 + data(y + 1)
        '            y = y + 2
        '        End While

        '        'Dim hextt As String = ""
        '        'For p As Integer = 0 To 5
        '        '    hextt += data(p).ToString
        '        'Next
        '        'txthex.Text = hextt
        '        MessageBox.Show(word.ToString())
        '        Dim wrdtt As String = ""
        '        For p As Integer = 0 To 5
        '            wrdtt += word(p).ToString
        '        Next
        '        txtWDA.Text = wrdtt

        '        For ctrl As Integer = 0 To 5
        '            Dim x As Integer = Convert.ToInt16(ctrl)
        '            If x = 0 Then
        '                plcStr = ""
        '            End If

        '            Try
        '                If x <= word.GetUpperBound(0) Then
        '                    If x = 0 Then
        '                        bStr = ""
        '                        hexStr = ""
        '                        plcStr = word(x).ToString
        '                        hxStr = Hex(Convert.ToInt64(plcStr))
        '                        If hxStr.Length = 3 Then
        '                            hxStr = "0" & hxStr
        '                            hexStr += hxStr
        '                        ElseIf hxStr.Length = 1 Then
        '                            hxStr = "000" & hxStr
        '                            hexStr += hxStr
        '                        ElseIf hxStr.Length = 2 Then
        '                            hxStr = "00" & hxStr
        '                            hexStr += hxStr
        '                        Else
        '                            hexStr += hxStr
        '                        End If
        '                    ElseIf x = 1 Then
        '                        plcStr = word(x).ToString
        '                        hxStr = Hex(Convert.ToInt64(plcStr))
        '                        If hxStr.Length = 3 Then
        '                            hxStr = "0" & hxStr
        '                            hexStr += hxStr
        '                        ElseIf hxStr.Length = 1 Then
        '                            hxStr = "000" & hxStr
        '                            hexStr += hxStr
        '                        ElseIf hxStr.Length = 2 Then
        '                            hxStr = "00" & hxStr
        '                            hexStr += hxStr
        '                        Else
        '                            hexStr += hxStr
        '                        End If
        '                    ElseIf x = 2 Then
        '                        plcStr = word(x).ToString
        '                        hxStr = Hex(Convert.ToInt64(plcStr))
        '                        If hxStr.Length = 3 Then
        '                            hxStr = "0" & hxStr
        '                            hexStr += hxStr
        '                        ElseIf hxStr.Length = 1 Then
        '                            hxStr = "000" & hxStr
        '                            hexStr += hxStr
        '                        ElseIf hxStr.Length = 2 Then
        '                            hxStr = "00" & hxStr
        '                            hexStr += hxStr
        '                        Else
        '                            hexStr += hxStr
        '                        End If
        '                    ElseIf x = 3 Then
        '                        plcStr = word(x).ToString
        '                        hxStr = Hex(Convert.ToInt64(plcStr))
        '                        If hxStr.Length = 3 Then
        '                            hxStr = "0" & hxStr
        '                            hexStr += hxStr
        '                        ElseIf hxStr.Length = 1 Then
        '                            hxStr = "000" & hxStr
        '                            hexStr += hxStr
        '                        ElseIf hxStr.Length = 2 Then
        '                            hxStr = "00" & hxStr
        '                            hexStr += hxStr
        '                        Else
        '                            hexStr += hxStr
        '                        End If
        '                    End If
        '                    Dim HexNumber As String = ""
        '                    If x >= 0 And x < 4 Then
        '                        Dim BinaryNumber As String = ""
        '                        Try
        '                            HexNumber = hxStr.Substring(0, 1)
        '                        Catch ex As Exception

        '                        End Try
        '                        Dim Number As Integer = CInt("&H" & HexNumber)
        '                        If Number > 0 Then
        '                            Do While Number > 0
        '                                BinaryNumber = (Number Mod 2).ToString & BinaryNumber
        '                                Number = Number \ 2
        '                            Loop
        '                        Else
        '                            BinaryNumber = "0000"
        '                        End If

        '                        If BinaryNumber.Length = 1 Then
        '                            BinaryNumber = "000" & BinaryNumber
        '                        ElseIf BinaryNumber.Length = 2 Then
        '                            BinaryNumber = "00" & BinaryNumber
        '                        ElseIf BinaryNumber.Length = 3 Then
        '                            BinaryNumber = "0" & BinaryNumber
        '                        Else
        '                            BinaryNumber = BinaryNumber
        '                        End If
        '                        bStr += BinaryNumber

        '                        BinaryNumber = ""
        '                        Try
        '                            HexNumber = hxStr.Substring(1, 1)
        '                        Catch ex As Exception
        '                        End Try
        '                        Number = CInt("&H" & HexNumber)
        '                        If Number > 0 Then
        '                            Do While Number > 0
        '                                BinaryNumber = (Number Mod 2).ToString & BinaryNumber
        '                                Number = Number \ 2
        '                            Loop
        '                        Else
        '                            BinaryNumber += "0000"
        '                        End If
        '                        If BinaryNumber.Length = 1 Then
        '                            BinaryNumber = "000" & BinaryNumber
        '                        ElseIf BinaryNumber.Length = 2 Then
        '                            BinaryNumber = "00" & BinaryNumber
        '                        ElseIf BinaryNumber.Length = 3 Then
        '                            BinaryNumber = "0" & BinaryNumber
        '                        Else
        '                            BinaryNumber = BinaryNumber
        '                        End If
        '                        bStr += BinaryNumber

        '                        BinaryNumber = ""
        '                        Try
        '                            HexNumber = hxStr.Substring(2, 1)
        '                        Catch ex As Exception

        '                        End Try
        '                        Number = CInt("&H" & HexNumber)
        '                        If Number > 0 Then
        '                            Do While Number > 0
        '                                BinaryNumber = (Number Mod 2).ToString & BinaryNumber
        '                                Number = Number \ 2
        '                            Loop
        '                        Else
        '                            BinaryNumber += "0000"
        '                        End If
        '                        If BinaryNumber.Length = 1 Then
        '                            BinaryNumber = "000" & BinaryNumber
        '                        ElseIf BinaryNumber.Length = 2 Then
        '                            BinaryNumber = "00" & BinaryNumber
        '                        ElseIf BinaryNumber.Length = 3 Then
        '                            BinaryNumber = "0" & BinaryNumber
        '                        Else
        '                            BinaryNumber = BinaryNumber
        '                        End If
        '                        bStr += BinaryNumber

        '                        BinaryNumber = ""
        '                        Try
        '                            HexNumber = hxStr.Substring(3, 1)
        '                        Catch ex As Exception

        '                        End Try
        '                        Number = CInt("&H" & HexNumber)
        '                        If Number > 0 Then
        '                            Do While Number > 0
        '                                BinaryNumber = (Number Mod 2).ToString & BinaryNumber
        '                                Number = Number \ 2
        '                            Loop
        '                        Else
        '                            BinaryNumber += "0000"
        '                        End If
        '                        If BinaryNumber.Length = 1 Then
        '                            BinaryNumber = "000" & BinaryNumber
        '                        ElseIf BinaryNumber.Length = 2 Then
        '                            BinaryNumber = "00" & BinaryNumber
        '                        ElseIf BinaryNumber.Length = 3 Then
        '                            BinaryNumber = "0" & BinaryNumber
        '                        Else
        '                            BinaryNumber = BinaryNumber
        '                        End If
        '                        bStr += BinaryNumber
        '                    ElseIf x > 3 Then
        '                        Dim first As String = bStr.Substring(0, 12)
        '                        Dim second As String = bStr.Substring(13, 3)
        '                        Dim third As String = bStr.Substring(17, 7)
        '                        Dim fourth As String = bStr.Substring(25, 7)
        '                        Dim fifth As String = bStr.Substring(33, 7)
        '                        Dim finalB As String = second & third & fourth & fifth
        '                        MM = Bin_To_Dec(finalB)
        '                    End If
        '                End If
        '            Catch ex As Exception
        '            End Try
        '        Next
        '        'write MM to socket
        '        Return Convert.ToInt32(MM)
        '        'txtPOSA.Text = MM
        '        txtHEXA.Text = hexStr
        '    End If

        'Catch ex As Exception
        '    MessageBox.Show(ex.Message)
        '    Return Convert.ToInt32("0")
        'End Try

    End Function

    'Public Function OH_POS() As Integer
    '    Try
    '        'fetch current pos from plc
    '        'read holding registers
    '        data = New [Byte](10) {}
    '        Dim ID As UShort = 3
    '        Dim unit As Byte = Convert.ToByte(0)
    '        Dim StartAddress As UShort = 0
    '        Dim Length As Byte = Convert.ToByte(32)
    '        MBmaster.ReadHoldingRegister(ID, unit, StartAddress, Length)
    '        'MM = "0"
    '        If data.Length > 0 Then
    '            Dim str As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\demo.txt", True)
    '            Dim strn As String = data(0).ToString
    '            strn += "," + data(1).ToString
    '            strn += "," + data(2).ToString
    '            strn += "," + data(3).ToString
    '            strn += "," + data(4).ToString
    '            strn += "," + data(5).ToString
    '            str.WriteLine(strn)
    '            str.Flush()
    '            str.Close()
    '        End If

    '        'read as word
    '        Dim word As Integer() = New Integer(0) {}
    '        If data Is Nothing Then
    '        ElseIf data.Length < 2 Then
    '        Else
    '            MM = "0"
    '            word = New Integer(data.Length \ 2 - 1) {}
    '            Dim y As Integer = 0
    '            While y < data.Length
    '                word(y \ 2) = data(y) * 256 + data(y + 1)
    '                y = y + 2
    '            End While

    '            For ctrl As Integer = 0 To 4
    '                Dim x As Integer = 0
    '                x = Convert.ToInt16(ctrl)
    '                If x = 0 Then
    '                    plcStr = ""
    '                End If

    '                Try
    '                    If x <= word.GetUpperBound(0) Then
    '                        If x = 0 Then
    '                            bStr = ""
    '                            hexStr = ""
    '                            plcStr = word(x).ToString
    '                            hxStr = Hex(Convert.ToInt64(plcStr))
    '                            If hxStr.Length = 3 Then
    '                                hxStr = "0" & hxStr
    '                                hexStr += hxStr
    '                            ElseIf hxStr.Length = 1 Then
    '                                hxStr = "000" & hxStr
    '                                hexStr += hxStr
    '                            ElseIf hxStr.Length = 2 Then
    '                                hxStr = "00" & hxStr
    '                                hexStr += hxStr
    '                            Else
    '                                hexStr += hxStr
    '                            End If
    '                        ElseIf x = 1 Then
    '                            plcStr = word(x).ToString
    '                            hxStr = Hex(Convert.ToInt64(plcStr))
    '                            If hxStr.Length = 3 Then
    '                                hxStr = "0" & hxStr
    '                                hexStr += hxStr
    '                            ElseIf hxStr.Length = 1 Then
    '                                hxStr = "000" & hxStr
    '                                hexStr += hxStr
    '                            ElseIf hxStr.Length = 2 Then
    '                                hxStr = "00" & hxStr
    '                                hexStr += hxStr
    '                            Else
    '                                hexStr += hxStr
    '                            End If
    '                        ElseIf x = 2 Then
    '                            plcStr = word(x).ToString
    '                            hxStr = Hex(Convert.ToInt64(plcStr))
    '                            If hxStr.Length = 3 Then
    '                                hxStr = "0" & hxStr
    '                                hexStr += hxStr
    '                            ElseIf hxStr.Length = 1 Then
    '                                hxStr = "000" & hxStr
    '                                hexStr += hxStr
    '                            ElseIf hxStr.Length = 2 Then
    '                                hxStr = "00" & hxStr
    '                                hexStr += hxStr
    '                            Else
    '                                hexStr += hxStr
    '                            End If
    '                        ElseIf x = 3 Then
    '                            plcStr = word(x).ToString
    '                            hxStr = Hex(Convert.ToInt64(plcStr))
    '                            If hxStr.Length = 3 Then
    '                                hxStr = "0" & hxStr
    '                                hexStr += hxStr
    '                            ElseIf hxStr.Length = 1 Then
    '                                hxStr = "000" & hxStr
    '                                hexStr += hxStr
    '                            ElseIf hxStr.Length = 2 Then
    '                                hxStr = "00" & hxStr
    '                                hexStr += hxStr
    '                            Else
    '                                hexStr += hxStr
    '                            End If
    '                        End If
    '                        Dim HexNumber As String = ""
    '                        If x >= 0 And x < 4 Then
    '                            Dim BinaryNumber As String = ""
    '                            Try
    '                                HexNumber = hxStr.Substring(0, 1)
    '                            Catch ex As Exception

    '                            End Try
    '                            Dim Number As Integer = CInt("&H" & HexNumber)
    '                            If Number > 0 Then
    '                                Do While Number > 0
    '                                    BinaryNumber = (Number Mod 2).ToString & BinaryNumber
    '                                    Number = Number \ 2
    '                                Loop
    '                            Else
    '                                BinaryNumber = "0000"
    '                            End If

    '                            If BinaryNumber.Length = 1 Then
    '                                BinaryNumber = "000" & BinaryNumber
    '                            ElseIf BinaryNumber.Length = 2 Then
    '                                BinaryNumber = "00" & BinaryNumber
    '                            ElseIf BinaryNumber.Length = 3 Then
    '                                BinaryNumber = "0" & BinaryNumber
    '                            Else
    '                                BinaryNumber = BinaryNumber
    '                            End If
    '                            bStr += BinaryNumber

    '                            BinaryNumber = ""
    '                            Try
    '                                HexNumber = hxStr.Substring(1, 1)
    '                            Catch ex As Exception
    '                            End Try
    '                            Number = CInt("&H" & HexNumber)
    '                            If Number > 0 Then
    '                                Do While Number > 0
    '                                    BinaryNumber = (Number Mod 2).ToString & BinaryNumber
    '                                    Number = Number \ 2
    '                                Loop
    '                            Else
    '                                BinaryNumber += "0000"
    '                            End If
    '                            If BinaryNumber.Length = 1 Then
    '                                BinaryNumber = "000" & BinaryNumber
    '                            ElseIf BinaryNumber.Length = 2 Then
    '                                BinaryNumber = "00" & BinaryNumber
    '                            ElseIf BinaryNumber.Length = 3 Then
    '                                BinaryNumber = "0" & BinaryNumber
    '                            Else
    '                                BinaryNumber = BinaryNumber
    '                            End If
    '                            bStr += BinaryNumber

    '                            BinaryNumber = ""
    '                            Try
    '                                HexNumber = hxStr.Substring(2, 1)
    '                            Catch ex As Exception

    '                            End Try
    '                            Number = CInt("&H" & HexNumber)
    '                            If Number > 0 Then
    '                                Do While Number > 0
    '                                    BinaryNumber = (Number Mod 2).ToString & BinaryNumber
    '                                    Number = Number \ 2
    '                                Loop
    '                            Else
    '                                BinaryNumber += "0000"
    '                            End If
    '                            If BinaryNumber.Length = 1 Then
    '                                BinaryNumber = "000" & BinaryNumber
    '                            ElseIf BinaryNumber.Length = 2 Then
    '                                BinaryNumber = "00" & BinaryNumber
    '                            ElseIf BinaryNumber.Length = 3 Then
    '                                BinaryNumber = "0" & BinaryNumber
    '                            Else
    '                                BinaryNumber = BinaryNumber
    '                            End If
    '                            bStr += BinaryNumber

    '                            BinaryNumber = ""
    '                            Try
    '                                HexNumber = hxStr.Substring(3, 1)
    '                            Catch ex As Exception

    '                            End Try
    '                            Number = CInt("&H" & HexNumber)
    '                            If Number > 0 Then
    '                                Do While Number > 0
    '                                    BinaryNumber = (Number Mod 2).ToString & BinaryNumber
    '                                    Number = Number \ 2
    '                                Loop
    '                            Else
    '                                BinaryNumber += "0000"
    '                            End If
    '                            If BinaryNumber.Length = 1 Then
    '                                BinaryNumber = "000" & BinaryNumber
    '                            ElseIf BinaryNumber.Length = 2 Then
    '                                BinaryNumber = "00" & BinaryNumber
    '                            ElseIf BinaryNumber.Length = 3 Then
    '                                BinaryNumber = "0" & BinaryNumber
    '                            Else
    '                                BinaryNumber = BinaryNumber
    '                            End If
    '                            bStr += BinaryNumber
    '                        ElseIf x > 3 Then
    '                            Dim second As String = bStr.Substring(13, 3)
    '                            Dim third As String = bStr.Substring(17, 7)
    '                            Dim fourth As String = bStr.Substring(25, 7)
    '                            Dim fifth As String = bStr.Substring(33, 7)
    '                            Dim finalB As String = second & third & fourth & fifth
    '                            MM = Bin_To_Dec(finalB)
    '                        End If
    '                    End If
    '                Catch ex As Exception
    '                End Try
    '            Next
    '        End If
    '        'write MM to socket
    '        Return Convert.ToInt32(MM)
    '    Catch ex As Exception
    '        Return Convert.ToInt32("0")
    '    End Try
    'End Function

    Dim FPOS As Integer = 0
    Dim CPPOS As Integer = 0
    Public Sub OH_FLFRB()
        While True
            If FPOS <> 0 Then
                Try
                    CPPOS = 0
                    CPPOS = OH_POS()
                    If CPPOS <> 0 Then
                        If CPPOS = FPOS Then
                            Call OH_BRAKE()
                            FPOS = 0
                        ElseIf CPPOS < FPOS Then
                            Dim str As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\LEFT.txt", True)
                            str.WriteLine(CPPOS)
                            str.Flush()
                            str.Close()
                            OH_LEFT()
                        ElseIf CPPOS > FPOS Then
                            Dim str As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\RIGHT.txt", True)
                            str.WriteLine(CPPOS)
                            str.Flush()
                            str.Close()
                            OPER_RIGHT()
                        End If
                    End If
                Catch ex As Exception
                    Dim strE As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\ERROR_POS.txt", True)
                    strE.WriteLine(ex.Message)
                    strE.Flush()
                    strE.Close()
                End Try
            Else
                'Dim str As StreamWriter = New StreamWriter(AppDomain.CurrentDomain.BaseDirectory & "\CONTINUE.txt", True)
                'str.WriteLine(OH_POS())
                'str.Flush()
                'str.Close()
            End If
        End While
    End Sub

    
End Class
