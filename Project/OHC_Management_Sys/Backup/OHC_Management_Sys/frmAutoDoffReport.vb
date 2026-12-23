Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports Microsoft.Reporting.WinForms
Imports System.Configuration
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
        Try
            con.Open()
            ds = New DataSet
            Dim yy As String = dtpfrom.Text.Substring(8, 2)
            Dim sql As String = ""
            If chkallCrane.Checked = True Then
                sql = "select * from OHCompleted_Request_Data where convert(date,reqdt,104) between convert(date,'" & dtpfrom.Value & "',104) and convert(date,'" & dtpto.Value & "',104) order by convert(date,reqdt,104),convert(time,reqtime,108),OHCrane,LPS_From_No"
            Else
                sql = "select * from OHCompleted_Request_Data where OHCrane='" & cbocrane.Text.Trim & "' and convert(date,reqdt,104) between convert(date,'" & dtpfrom.Value & "',104) and convert(date,'" & dtpto.Value & "',104) order by OHCrane,LPS_From_No,convert(date,reqdt,104),convert(time,reqtime,108)"
            End If
            da = New SqlDataAdapter(sql, con)
            da.Fill(ds, "autodoff")
            sReportDataSource.Name = "DataSet1_autodoff"
            frmPrint.ReportViewer1.LocalReport.ReportEmbeddedResource = "OHC_Management_Sys.rptAutoDoffReport.rdlc"
            sReportDataSource.Value = ds.Tables(0)
            frmPrint.ReportViewer1.LocalReport.DataSources.Add(sReportDataSource)
            frmPrint.ReportViewer1.LocalReport.EnableExternalImages = True
            con.Close()

            Dim imgCon As New ImageConverter()
            Dim arrPic As Byte() = DirectCast(imgCon.ConvertTo(pbLogo.Image, GetType(Byte())), Byte())
            Dim sIMGBASE64 As String = Convert.ToBase64String(arrPic)
            params(0) = New Microsoft.Reporting.WinForms.ReportParameter("Report_Parameter_0", Format(dtpdt.Value, "dd/MM/yyyy").ToString)
            params1(0) = New Microsoft.Reporting.WinForms.ReportParameter("Report_Parameter_1", Format(dtpfrom.Value, "dd/MM/yyyy").ToString)
            params2(0) = New Microsoft.Reporting.WinForms.ReportParameter("Report_Parameter_2", Format(dtpto.Value, "dd/MM/yyyy").ToString)
            params3(0) = New Microsoft.Reporting.WinForms.ReportParameter("Report_Parameter_3", "Date-wise")
            params4(0) = New Microsoft.Reporting.WinForms.ReportParameter("Report_Parameter_4", sIMGBASE64)

            frmPrint.ReportViewer1.LocalReport.SetParameters(params)
            frmPrint.ReportViewer1.LocalReport.SetParameters(params1)
            frmPrint.ReportViewer1.LocalReport.SetParameters(params2)
            frmPrint.ReportViewer1.LocalReport.SetParameters(params3)
            frmPrint.ReportViewer1.LocalReport.SetParameters(params4)
            frmPrint.ReportViewer1.RefreshReport()
            frmPrint.Show()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Private Sub chkallCrane_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkallCrane.CheckedChanged
        If chkallCrane.Checked = True Then
            cbocrane.Enabled = False
        Else
            cbocrane.Enabled = True
        End If
    End Sub
End Class