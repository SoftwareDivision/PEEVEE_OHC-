<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class MDI
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub


    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(MDI))
        Me.MenuStrip = New System.Windows.Forms.MenuStrip
        Me.StatusStrip = New System.Windows.Forms.StatusStrip
        Me.ToolStripLabel1 = New System.Windows.Forms.ToolStripLabel
        Me.ToolStripLabel4 = New System.Windows.Forms.ToolStripLabel
        Me.ToolStripLabel2 = New System.Windows.Forms.ToolStripLabel
        Me.ToolStripLabel5 = New System.Windows.Forms.ToolStripLabel
        Me.ToolTip = New System.Windows.Forms.ToolTip(Me.components)
        Me.RequestDeletionToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.MasterToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.ArticleMasterToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.OperateToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.ReportToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.LoomRollBarcodeReportToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.AutoDoffReportToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.EXITToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.MenuStrip.SuspendLayout()
        Me.StatusStrip.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuStrip
        '
        Me.MenuStrip.BackColor = System.Drawing.Color.DarkOrange
        Me.MenuStrip.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.MasterToolStripMenuItem, Me.OperateToolStripMenuItem, Me.ReportToolStripMenuItem, Me.EXITToolStripMenuItem, Me.RequestDeletionToolStripMenuItem})
        Me.MenuStrip.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip.Name = "MenuStrip"
        Me.MenuStrip.Padding = New System.Windows.Forms.Padding(9, 3, 0, 3)
        Me.MenuStrip.Size = New System.Drawing.Size(1229, 28)
        Me.MenuStrip.TabIndex = 5
        Me.MenuStrip.Text = "MenuStrip"
        '
        'StatusStrip
        '
        Me.StatusStrip.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripLabel1, Me.ToolStripLabel4, Me.ToolStripLabel2, Me.ToolStripLabel5})
        Me.StatusStrip.Location = New System.Drawing.Point(0, 629)
        Me.StatusStrip.Name = "StatusStrip"
        Me.StatusStrip.Padding = New System.Windows.Forms.Padding(2, 0, 21, 0)
        Me.StatusStrip.Size = New System.Drawing.Size(1229, 22)
        Me.StatusStrip.TabIndex = 7
        Me.StatusStrip.Text = "StatusStrip"
        '
        'ToolStripLabel1
        '
        Me.ToolStripLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStripLabel1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ToolStripLabel1.Name = "ToolStripLabel1"
        Me.ToolStripLabel1.Size = New System.Drawing.Size(368, 20)
        Me.ToolStripLabel1.Text = "Developed By : -  Aarkay Techno Consultant Pvt. Ltd. Nagpur"
        '
        'ToolStripLabel4
        '
        Me.ToolStripLabel4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStripLabel4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ToolStripLabel4.Name = "ToolStripLabel4"
        Me.ToolStripLabel4.Size = New System.Drawing.Size(188, 20)
        Me.ToolStripLabel4.Text = "Website : - www.atcgroup.co.in"
        '
        'ToolStripLabel2
        '
        Me.ToolStripLabel2.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right
        Me.ToolStripLabel2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStripLabel2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ToolStripLabel2.Name = "ToolStripLabel2"
        Me.ToolStripLabel2.Size = New System.Drawing.Size(183, 20)
        Me.ToolStripLabel2.Text = "e-mail  : - soft@atcgroup.co.in"
        '
        'ToolStripLabel5
        '
        Me.ToolStripLabel5.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right
        Me.ToolStripLabel5.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStripLabel5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ToolStripLabel5.Name = "ToolStripLabel5"
        Me.ToolStripLabel5.Size = New System.Drawing.Size(224, 20)
        Me.ToolStripLabel5.Text = "Contact No. :- 0712-2252443/2251696"
        '
        'RequestDeletionToolStripMenuItem
        '
        Me.RequestDeletionToolStripMenuItem.BackColor = System.Drawing.Color.FloralWhite
        Me.RequestDeletionToolStripMenuItem.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold)
        Me.RequestDeletionToolStripMenuItem.Name = "RequestDeletionToolStripMenuItem"
        Me.RequestDeletionToolStripMenuItem.Size = New System.Drawing.Size(148, 22)
        Me.RequestDeletionToolStripMenuItem.Text = "Request Deletion"
        '
        'MasterToolStripMenuItem
        '
        Me.MasterToolStripMenuItem.BackColor = System.Drawing.Color.FloralWhite
        Me.MasterToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ArticleMasterToolStripMenuItem})
        Me.MasterToolStripMenuItem.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MasterToolStripMenuItem.Image = Global.OHC_Management_Sys.My.Resources.Resources.masterDt
        Me.MasterToolStripMenuItem.Name = "MasterToolStripMenuItem"
        Me.MasterToolStripMenuItem.Size = New System.Drawing.Size(88, 22)
        Me.MasterToolStripMenuItem.Text = "Master"
        '
        'ArticleMasterToolStripMenuItem
        '
        Me.ArticleMasterToolStripMenuItem.BackColor = System.Drawing.Color.Honeydew
        Me.ArticleMasterToolStripMenuItem.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ArticleMasterToolStripMenuItem.ForeColor = System.Drawing.Color.MidnightBlue
        Me.ArticleMasterToolStripMenuItem.Image = Global.OHC_Management_Sys.My.Resources.Resources.masterDt
        Me.ArticleMasterToolStripMenuItem.Name = "ArticleMasterToolStripMenuItem"
        Me.ArticleMasterToolStripMenuItem.Size = New System.Drawing.Size(169, 22)
        Me.ArticleMasterToolStripMenuItem.Text = "Article Master"
        '
        'OperateToolStripMenuItem
        '
        Me.OperateToolStripMenuItem.BackColor = System.Drawing.Color.FloralWhite
        Me.OperateToolStripMenuItem.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.OperateToolStripMenuItem.Image = Global.OHC_Management_Sys.My.Resources.Resources.oper
        Me.OperateToolStripMenuItem.Name = "OperateToolStripMenuItem"
        Me.OperateToolStripMenuItem.Size = New System.Drawing.Size(97, 22)
        Me.OperateToolStripMenuItem.Text = "Operate"
        '
        'ReportToolStripMenuItem
        '
        Me.ReportToolStripMenuItem.BackColor = System.Drawing.Color.FloralWhite
        Me.ReportToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.LoomRollBarcodeReportToolStripMenuItem, Me.AutoDoffReportToolStripMenuItem})
        Me.ReportToolStripMenuItem.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ReportToolStripMenuItem.Image = Global.OHC_Management_Sys.My.Resources.Resources.rpt
        Me.ReportToolStripMenuItem.Name = "ReportToolStripMenuItem"
        Me.ReportToolStripMenuItem.Size = New System.Drawing.Size(87, 22)
        Me.ReportToolStripMenuItem.Text = "Report"
        '
        'LoomRollBarcodeReportToolStripMenuItem
        '
        Me.LoomRollBarcodeReportToolStripMenuItem.BackColor = System.Drawing.Color.Honeydew
        Me.LoomRollBarcodeReportToolStripMenuItem.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LoomRollBarcodeReportToolStripMenuItem.ForeColor = System.Drawing.Color.MidnightBlue
        Me.LoomRollBarcodeReportToolStripMenuItem.Image = Global.OHC_Management_Sys.My.Resources.Resources.rpt
        Me.LoomRollBarcodeReportToolStripMenuItem.Name = "LoomRollBarcodeReportToolStripMenuItem"
        Me.LoomRollBarcodeReportToolStripMenuItem.Size = New System.Drawing.Size(243, 22)
        Me.LoomRollBarcodeReportToolStripMenuItem.Text = "Loom Roll Barcode Report"
        '
        'AutoDoffReportToolStripMenuItem
        '
        Me.AutoDoffReportToolStripMenuItem.BackColor = System.Drawing.Color.Honeydew
        Me.AutoDoffReportToolStripMenuItem.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.AutoDoffReportToolStripMenuItem.ForeColor = System.Drawing.Color.MidnightBlue
        Me.AutoDoffReportToolStripMenuItem.Image = Global.OHC_Management_Sys.My.Resources.Resources.rpt
        Me.AutoDoffReportToolStripMenuItem.Name = "AutoDoffReportToolStripMenuItem"
        Me.AutoDoffReportToolStripMenuItem.Size = New System.Drawing.Size(243, 22)
        Me.AutoDoffReportToolStripMenuItem.Text = "Auto Doff Report"
        '
        'EXITToolStripMenuItem
        '
        Me.EXITToolStripMenuItem.BackColor = System.Drawing.Color.FloralWhite
        Me.EXITToolStripMenuItem.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.EXITToolStripMenuItem.Image = Global.OHC_Management_Sys.My.Resources.Resources._exit
        Me.EXITToolStripMenuItem.Name = "EXITToolStripMenuItem"
        Me.EXITToolStripMenuItem.Size = New System.Drawing.Size(65, 22)
        Me.EXITToolStripMenuItem.Text = "Exit"
        '
        'MDI
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 18.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1229, 651)
        Me.Controls.Add(Me.MenuStrip)
        Me.Controls.Add(Me.StatusStrip)
        Me.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.IsMdiContainer = True
        Me.MainMenuStrip = Me.MenuStrip
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "MDI"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "OH-Crane Positioning Management System"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.MenuStrip.ResumeLayout(False)
        Me.MenuStrip.PerformLayout()
        Me.StatusStrip.ResumeLayout(False)
        Me.StatusStrip.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents ToolTip As System.Windows.Forms.ToolTip
    Friend WithEvents StatusStrip As System.Windows.Forms.StatusStrip
    Friend WithEvents MenuStrip As System.Windows.Forms.MenuStrip
    Friend WithEvents MasterToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ToolStripLabel1 As System.Windows.Forms.ToolStripLabel
    Friend WithEvents ToolStripLabel4 As System.Windows.Forms.ToolStripLabel
    Friend WithEvents ToolStripLabel2 As System.Windows.Forms.ToolStripLabel
    Friend WithEvents ToolStripLabel5 As System.Windows.Forms.ToolStripLabel
    Friend WithEvents ReportToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents EXITToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents LoomRollBarcodeReportToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ArticleMasterToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents OperateToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents AutoDoffReportToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents RequestDeletionToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem

End Class
