Imports System.Windows.Forms
Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Configuration
Imports System.Data.OleDb
Imports System.Text.RegularExpressions
Public Class MDI
    Private Sub ArticleMasterToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ArticleMasterToolStripMenuItem.Click
        frmArticleMaster.MdiParent = Me
        frmArticleMaster.Show()
    End Sub

    Private Sub LoomRollBarcodeReportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LoomRollBarcodeReportToolStripMenuItem.Click
        frmLoomRollReport.MdiParent = Me
        frmLoomRollReport.Show()
    End Sub

    Private Sub EXITToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EXITToolStripMenuItem.Click
        Application.Exit()
    End Sub

    Private Sub OperateToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OperateToolStripMenuItem.Click
        frmOHControlPanel.MdiParent = Me
        frmOHControlPanel.Show()
    End Sub

    Private Sub AutoDoffReportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AutoDoffReportToolStripMenuItem.Click
        frmAutoDoffReport.MdiParent = Me
        frmAutoDoffReport.Show()
    End Sub

    Private Sub RequestDeletionToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RequestDeletionToolStripMenuItem.Click
        frmrequestdeletion.MdiParent = Me
        frmrequestdeletion.Show()
    End Sub
End Class
