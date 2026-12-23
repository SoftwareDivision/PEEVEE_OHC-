Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports Microsoft.Reporting.WinForms
Imports System.Configuration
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
        Try
            Dim q As String = "select distinct(Sort_no) from Article"
            Dim com = New SqlCommand(q, conL)
            conL.Open()
            Dim rd = com.ExecuteReader
            cbosort.Items.Clear()
            While rd.Read
                cbosort.Items.Add(rd.GetValue(0))
            End While
            conL.Close()
        Catch ex As Exception
            conL.Close()
        End Try
    End Sub

    Public Sub fill_Loom()
        Try
            Dim q As String = "select distinct loomno from LoomRollBarcodeGeneration order by loomno"
            Dim com As SqlCommand = New SqlCommand(q, con)
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            cboLoom.Items.Clear()
            While rd.Read
                cboLoom.Items.Add(rd.GetValue(0))
            End While
            con.Close()
        Catch ex As Exception
            con.Close()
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

        'datewise
        If chkallLoom.Checked = True And chkallSort.Checked = True Then
            Try
                con.Open()
                ds = New DataSet
                Dim yy As String = dtpfrom.Text.Substring(8, 2)
                Dim sql As String = "select * from LoomRollBarcodeGeneration where convert(date,edate,104) between convert(date,'" & Format(dtpfrom.Value, "dd/MM/yyyy").ToString & "',104) and convert(date,'" & Format(dtpto.Value, "dd/MM/yyyy").ToString & "',104) order by convert(date,edate,104),RollNo asc"
                da = New SqlDataAdapter(sql, con)
                da.Fill(ds, "loomrolldata")
                sReportDataSource.Name = "DataSet1_loomrolldata"
                frmPrint.ReportViewer1.LocalReport.ReportEmbeddedResource = "OHC_Management_Sys.rptLoomRollReport.rdlc"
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
            Catch ex As Exception
                con.Close()
            End Try

            'sort wise
        ElseIf chkallLoom.Checked = False And chkallSort.Checked = True Then
            Try
                con.Open()
                ds = New DataSet
                Dim yy As String = dtpfrom.Text.Substring(8, 2)
                Dim sql As String = "select * from LoomRollBarcodeGeneration where loomno='" & cboLoom.Text & "' and convert(date,edate,104) between convert(date,'" & Format(dtpfrom.Value, "dd/MM/yyyy").ToString & "',104) and convert(date,'" & Format(dtpto.Value, "dd/MM/yyyy").ToString & "',104) order by RollNo desc"
                da = New SqlDataAdapter(sql, con)
                da.Fill(ds, "loomrolldata")
                sReportDataSource.Name = "DataSet1_loomrolldata"
                frmPrint.ReportViewer1.LocalReport.ReportEmbeddedResource = "BarcodePrintUtiliti.rptLoomRollReport.rdlc"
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
                params3(0) = New Microsoft.Reporting.WinForms.ReportParameter("Report_Parameter_3", "Loom No: " & cboLoom.Text.ToUpper.Trim)
                params4(0) = New Microsoft.Reporting.WinForms.ReportParameter("Report_Parameter_4", sIMGBASE64)

                frmPrint.ReportViewer1.LocalReport.SetParameters(params)
                frmPrint.ReportViewer1.LocalReport.SetParameters(params1)
                frmPrint.ReportViewer1.LocalReport.SetParameters(params2)
                frmPrint.ReportViewer1.LocalReport.SetParameters(params3)
                frmPrint.ReportViewer1.LocalReport.SetParameters(params4)
            Catch ex As Exception
                con.Close()
            End Try

            'loom wise
        ElseIf chkallLoom.Checked = True And chkallSort.Checked = False Then
            Try
                con.Open()
                ds = New DataSet
                Dim yy As String = dtpfrom.Text.Substring(8, 2)
                Dim sql As String = "select * from LoomRollBarcodeGeneration where sortno=" & cboSort.Text.ToUpper & " and convert(date,edate,104) between convert(date,'" & Format(dtpfrom.Value, "dd/MM/yyyy").ToString & "',104) and convert(date,'" & Format(dtpto.Value, "dd/MM/yyyy").ToString & "',104) order by RollNo desc"
                da = New SqlDataAdapter(sql, con)
                da.Fill(ds, "loomrolldata")
                sReportDataSource.Name = "DataSet1_loomrolldata"
                frmPrint.ReportViewer1.LocalReport.ReportEmbeddedResource = "BarcodePrintUtiliti.rptLoomRollReport.rdlc"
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
                params3(0) = New Microsoft.Reporting.WinForms.ReportParameter("Report_Parameter_3", "Sort No: " & cboSort.Text.ToUpper.Trim)
                params4(0) = New Microsoft.Reporting.WinForms.ReportParameter("Report_Parameter_4", sIMGBASE64)

                frmPrint.ReportViewer1.LocalReport.SetParameters(params)
                frmPrint.ReportViewer1.LocalReport.SetParameters(params1)
                frmPrint.ReportViewer1.LocalReport.SetParameters(params2)
                frmPrint.ReportViewer1.LocalReport.SetParameters(params3)
                frmPrint.ReportViewer1.LocalReport.SetParameters(params4)
            Catch ex As Exception
                con.Close()
            End Try
        End If
        frmPrint.ReportViewer1.RefreshReport()
        frmPrint.Show()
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