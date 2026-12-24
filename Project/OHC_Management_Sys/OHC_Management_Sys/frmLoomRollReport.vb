Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports Microsoft.Reporting.WinForms
Imports System.Configuration
Imports System.ComponentModel
Public Class frmLoomRollReport
    Dim app As New AppSettingsReader()
    Dim str As String = app.GetValue("con", GetType(String))
    Dim con As New SqlConnection(str)
    Dim strL As String = app.GetValue("con", GetType(String))
    Dim conL As New SqlConnection(strL)

    Dim da As SqlDataAdapter
    Dim ds As DataSet
    Dim reportPath As String = "BarcodePrintUtiliti.rptLoomRollReport.rdlc"
    Dim sReportDataSource As New ReportDataSource
    Dim params(0) As Microsoft.Reporting.WinForms.ReportParameter
    Dim params1(0) As Microsoft.Reporting.WinForms.ReportParameter
    Dim params2(0) As Microsoft.Reporting.WinForms.ReportParameter
    Dim params3(0) As Microsoft.Reporting.WinForms.ReportParameter
    Dim params4(0) As Microsoft.Reporting.WinForms.ReportParameter

    Public Sub fill_sort()
        Dim items As New List(Of Object)()
        Try
            Dim q As String = "select distinct(Sort_no) from Article where Sort_no is not null order by Sort_no"
            Dim com As New SqlCommand(q, conL)
            com.CommandTimeout = 120
            conL.Open()
            Dim rd As SqlDataReader = com.ExecuteReader()
            While rd.Read()
                items.Add(rd.GetValue(0))
            End While
            rd.Close()
            cboSort.BeginUpdate()
            cboSort.Items.Clear()
            cboSort.Items.AddRange(items.ToArray())
            cboSort.EndUpdate()
        Catch ex As Exception
        Finally
            If conL.State = ConnectionState.Open Then conL.Close()
        End Try
    End Sub

    Public Sub fill_Loom()
        Dim items As New List(Of Object)()
        Try
            Dim q As String = "select distinct loomno from LoomRollBarcodeGeneration where loomno is not null order by loomno"
            Dim com As New SqlCommand(q, con)
            com.CommandTimeout = 120
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader()
            While rd.Read()
                items.Add(rd.GetValue(0))
            End While
            rd.Close()
            cboLoom.BeginUpdate()
            cboLoom.Items.Clear()
            cboLoom.Items.AddRange(items.ToArray())
            cboLoom.EndUpdate()
        Catch ex As Exception
        Finally
            If con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub

    Private Sub frmLoomRollReport_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Call fill_sort()
        Call fill_Loom()
    End Sub

    Private Sub btnreset_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnreset.Click
        cboLoom.Enabled = False
        cboSort.Enabled = False
        cboLoom.Text = ""
        cboSort.Text = ""
        chkallLoom.Checked = True
        chkallSort.Checked = True
    End Sub

    Private Sub btnreport_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnreport.Click
        Dim fromStr As String = Format(dtpfrom.Value, "dd/MM/yyyy").ToString()
        Dim toStr As String = Format(dtpto.Value, "dd/MM/yyyy").ToString()
        Dim dtStr As String = Format(dtpdt.Value, "dd/MM/yyyy").ToString()
        Dim filterLabel As String = "Date-wise"
        Dim sql As String = "select mrollno, loomno, sortno, setno, doffdt, edate, etime, mtrs from LoomRollBarcodeGeneration where convert(date,edate,104) between convert(date,@from,104) and convert(date,@to,104)"
        Dim loomVal As String = cboLoom.Text.Trim()
        Dim sortVal As String = cboSort.Text.ToUpper().Trim()
        Dim useLoom As Boolean = Not chkallLoom.Checked
        Dim useSort As Boolean = Not chkallSort.Checked

        If useLoom AndAlso Not useSort Then
            sql &= " and loomno = @loomno order by RollNo desc"
            filterLabel = "Loom No: " & loomVal.ToUpper()
        ElseIf Not useLoom AndAlso useSort Then
            sql &= " and sortno = @sortno order by RollNo desc"
            filterLabel = "Sort No: " & sortVal
        ElseIf useLoom AndAlso useSort Then
            sql &= " and loomno = @loomno and sortno = @sortno order by RollNo desc"
            filterLabel = "Loom: " & loomVal.ToUpper() & " | Sort: " & sortVal
        Else
            sql &= " order by convert(date,edate,104), RollNo asc"
        End If

        btnreport.Enabled = False
        Me.Cursor = Cursors.WaitCursor

        Dim bw As New BackgroundWorker()
        AddHandler bw.DoWork, Sub(s As Object, args As DoWorkEventArgs)
                                  Using bgCon As New SqlConnection(str)
                                      Using cmd As New SqlCommand(sql, bgCon)
                                          cmd.CommandTimeout = 180
                                          cmd.Parameters.AddWithValue("@from", fromStr)
                                          cmd.Parameters.AddWithValue("@to", toStr)
                                          If useLoom Then cmd.Parameters.AddWithValue("@loomno", loomVal)
                                          If useSort Then cmd.Parameters.AddWithValue("@sortno", sortVal)
                                          Dim localDs As New DataSet()
                                          Using localDa As New SqlDataAdapter(cmd)
                                              localDa.Fill(localDs, "loomrolldata")
                                          End Using
                                          args.Result = localDs
                                      End Using
                                  End Using
                              End Sub
        AddHandler bw.RunWorkerCompleted, Sub(s As Object, args As RunWorkerCompletedEventArgs)
                                            btnreport.Enabled = True
                                            Me.Cursor = Cursors.Default
                                            If args.Error IsNot Nothing Then
                                                MessageBox.Show("Error generating report: " & args.Error.Message, "Report Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                                Return
                                            End If
                                            Try
                                                ds = DirectCast(args.Result, DataSet)
                                                sReportDataSource.Name = "DataSet1_loomrolldata"
                                                sReportDataSource.Value = ds.Tables(0)
                                                frmPrint.ReportViewer1.LocalReport.DataSources.Clear()
                                                frmPrint.ReportViewer1.LocalReport.ReportEmbeddedResource = "OHC_Management_Sys.rptLoomRollReport.rdlc"
                                                frmPrint.ReportViewer1.LocalReport.DataSources.Add(sReportDataSource)
                                                frmPrint.ReportViewer1.LocalReport.EnableExternalImages = True

                                                Dim imgCon As New ImageConverter()
                                                Dim arrPic As Byte() = DirectCast(imgCon.ConvertTo(pbLogo.Image, GetType(Byte())), Byte())
                                                Dim sIMGBASE64 As String = Convert.ToBase64String(arrPic)
                                                params(0) = New Microsoft.Reporting.WinForms.ReportParameter("Report_Parameter_0", dtStr)
                                                params1(0) = New Microsoft.Reporting.WinForms.ReportParameter("Report_Parameter_1", fromStr)
                                                params2(0) = New Microsoft.Reporting.WinForms.ReportParameter("Report_Parameter_2", toStr)
                                                params3(0) = New Microsoft.Reporting.WinForms.ReportParameter("Report_Parameter_3", filterLabel)
                                                params4(0) = New Microsoft.Reporting.WinForms.ReportParameter("Report_Parameter_4", sIMGBASE64)

                                                frmPrint.ReportViewer1.LocalReport.SetParameters(params)
                                                frmPrint.ReportViewer1.LocalReport.SetParameters(params1)
                                                frmPrint.ReportViewer1.LocalReport.SetParameters(params2)
                                                frmPrint.ReportViewer1.LocalReport.SetParameters(params3)
                                                frmPrint.ReportViewer1.LocalReport.SetParameters(params4)
                                                frmPrint.ReportViewer1.RefreshReport()
                                                frmPrint.Show()
                                            Catch ex As Exception
                                                MessageBox.Show("Error rendering report: " & ex.Message, "Report Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                            End Try
                                        End Sub
        bw.RunWorkerAsync()
    End Sub

    Private Sub chkallLoom_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkallLoom.CheckedChanged
        If chkallLoom.Checked = True Then
            cboLoom.Enabled = False
        Else
            cboLoom.Enabled = True
        End If
    End Sub

    Private Sub chkallSort_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkallSort.CheckedChanged
        If chkallSort.Checked = True Then
            cboSort.Enabled = False
        Else
            cboSort.Enabled = True
        End If
    End Sub
End Class