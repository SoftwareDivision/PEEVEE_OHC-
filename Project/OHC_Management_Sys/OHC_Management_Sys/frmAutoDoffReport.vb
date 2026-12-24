Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports Microsoft.Reporting.WinForms
Imports System.Configuration
Imports System.ComponentModel
Public Class frmAutoDoffReport
    Dim app As New AppSettingsReader()
    Dim strL As String = app.GetValue("conL", GetType(String))
    Dim con As New SqlConnection(strL)

    Dim da As SqlDataAdapter
    Dim ds As DataSet
    Dim reportPath As String = "BarcodePrintUtiliti.rptLoomRollReport.rdlc"
    Dim sReportDataSource As New ReportDataSource
    Dim params(0) As Microsoft.Reporting.WinForms.ReportParameter
    Dim params1(0) As Microsoft.Reporting.WinForms.ReportParameter
    Dim params2(0) As Microsoft.Reporting.WinForms.ReportParameter
    Dim params3(0) As Microsoft.Reporting.WinForms.ReportParameter
    Dim params4(0) As Microsoft.Reporting.WinForms.ReportParameter

    Private Sub btnreport_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnreport.Click
        Dim fromStr As String = Format(dtpfrom.Value, "dd/MM/yyyy").ToString()
        Dim toStr As String = Format(dtpto.Value, "dd/MM/yyyy").ToString()
        Dim dtStr As String = Format(dtpdt.Value, "dd/MM/yyyy").ToString()
        Dim allCranes As Boolean = chkallCrane.Checked
        Dim craneVal As String = cbocrane.Text.Trim()
        Dim sql As String = "select * from OHCompleted_Request_Data where convert(date,reqdt,104) between convert(date,@from,104) and convert(date,@to,104)"

        If allCranes Then
            sql &= " order by convert(date,reqdt,104),convert(time,reqtime,108),OHCrane,LPS_From_No"
        Else
            sql &= " and OHCrane=@crane order by OHCrane,LPS_From_No,convert(date,reqdt,104),convert(time,reqtime,108)"
        End If

        btnreport.Enabled = False
        Me.Cursor = Cursors.WaitCursor

        Dim bw As New BackgroundWorker()
        AddHandler bw.DoWork, Sub(s As Object, args As DoWorkEventArgs)
                                  Using bgCon As New SqlConnection(strL)
                                      Using cmd As New SqlCommand(sql, bgCon)
                                          cmd.CommandTimeout = 180
                                          cmd.Parameters.AddWithValue("@from", fromStr)
                                          cmd.Parameters.AddWithValue("@to", toStr)
                                          If Not allCranes Then cmd.Parameters.AddWithValue("@crane", craneVal)
                                          Dim localDs As New DataSet()
                                          Using localDa As New SqlDataAdapter(cmd)
                                              localDa.Fill(localDs, "autodoff")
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
                                                  sReportDataSource.Name = "DataSet1_autodoff"
                                                  sReportDataSource.Value = ds.Tables(0)
                                                  frmPrint.ReportViewer1.LocalReport.DataSources.Clear()
                                                  frmPrint.ReportViewer1.LocalReport.ReportEmbeddedResource = "OHC_Management_Sys.rptAutoDoffReport.rdlc"
                                                  frmPrint.ReportViewer1.LocalReport.DataSources.Add(sReportDataSource)
                                                  frmPrint.ReportViewer1.LocalReport.EnableExternalImages = True

                                                  Dim imgCon As New ImageConverter()
                                                  Dim arrPic As Byte() = DirectCast(imgCon.ConvertTo(pbLogo.Image, GetType(Byte())), Byte())
                                                  Dim sIMGBASE64 As String = Convert.ToBase64String(arrPic)
                                                  params(0) = New Microsoft.Reporting.WinForms.ReportParameter("Report_Parameter_0", dtStr)
                                                  params1(0) = New Microsoft.Reporting.WinForms.ReportParameter("Report_Parameter_1", fromStr)
                                                  params2(0) = New Microsoft.Reporting.WinForms.ReportParameter("Report_Parameter_2", toStr)
                                                  params3(0) = New Microsoft.Reporting.WinForms.ReportParameter("Report_Parameter_3", If(allCranes, "Date-wise", "Crane: " & craneVal))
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

    Private Sub chkallCrane_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkallCrane.CheckedChanged
        If chkallCrane.Checked = True Then
            cbocrane.Enabled = False
        Else
            cbocrane.Enabled = True
        End If
    End Sub
End Class