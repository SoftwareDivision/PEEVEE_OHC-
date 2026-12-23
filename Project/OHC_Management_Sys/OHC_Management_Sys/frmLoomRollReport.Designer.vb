<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmLoomRollReport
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmLoomRollReport))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.dtpto = New System.Windows.Forms.DateTimePicker
        Me.dtpfrom = New System.Windows.Forms.DateTimePicker
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.chkallLoom = New System.Windows.Forms.CheckBox
        Me.cboLoom = New System.Windows.Forms.ComboBox
        Me.Label5 = New System.Windows.Forms.Label
        Me.GroupBox3 = New System.Windows.Forms.GroupBox
        Me.chkallSort = New System.Windows.Forms.CheckBox
        Me.cboSort = New System.Windows.Forms.ComboBox
        Me.Label7 = New System.Windows.Forms.Label
        Me.btnreset = New System.Windows.Forms.Button
        Me.Label4 = New System.Windows.Forms.Label
        Me.dtpdt = New System.Windows.Forms.DateTimePicker
        Me.pbLogo = New System.Windows.Forms.PictureBox
        Me.btnreport = New System.Windows.Forms.Button
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        CType(Me.pbLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.dtpto)
        Me.GroupBox1.Controls.Add(Me.dtpfrom)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(12, 87)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(244, 100)
        Me.GroupBox1.TabIndex = 1
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Date-wise"
        '
        'dtpto
        '
        Me.dtpto.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpto.Location = New System.Drawing.Point(71, 66)
        Me.dtpto.Name = "dtpto"
        Me.dtpto.Size = New System.Drawing.Size(159, 23)
        Me.dtpto.TabIndex = 1
        '
        'dtpfrom
        '
        Me.dtpfrom.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpfrom.Location = New System.Drawing.Point(71, 32)
        Me.dtpfrom.Name = "dtpfrom"
        Me.dtpfrom.Size = New System.Drawing.Size(159, 23)
        Me.dtpfrom.TabIndex = 1
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(36, 69)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(28, 16)
        Me.Label3.TabIndex = 0
        Me.Label3.Text = "To:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(19, 35)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(44, 16)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "From:"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Arial Narrow", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(158, 20)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(213, 20)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "LOOM ROLL BARCODE REPORT"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.chkallLoom)
        Me.GroupBox2.Controls.Add(Me.cboLoom)
        Me.GroupBox2.Controls.Add(Me.Label5)
        Me.GroupBox2.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox2.Location = New System.Drawing.Point(12, 204)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(451, 73)
        Me.GroupBox2.TabIndex = 1
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Loom-wise"
        '
        'chkallLoom
        '
        Me.chkallLoom.AutoSize = True
        Me.chkallLoom.Checked = True
        Me.chkallLoom.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkallLoom.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkallLoom.Location = New System.Drawing.Point(266, 33)
        Me.chkallLoom.Name = "chkallLoom"
        Me.chkallLoom.Size = New System.Drawing.Size(90, 20)
        Me.chkallLoom.TabIndex = 97
        Me.chkallLoom.Text = "All-Looms"
        Me.chkallLoom.UseVisualStyleBackColor = True
        '
        'cboLoom
        '
        Me.cboLoom.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboLoom.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboLoom.BackColor = System.Drawing.Color.Gainsboro
        Me.cboLoom.Enabled = False
        Me.cboLoom.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cboLoom.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboLoom.ForeColor = System.Drawing.Color.Black
        Me.cboLoom.FormattingEnabled = True
        Me.cboLoom.Items.AddRange(New Object() {"--Select--"})
        Me.cboLoom.Location = New System.Drawing.Point(131, 29)
        Me.cboLoom.Name = "cboLoom"
        Me.cboLoom.Size = New System.Drawing.Size(103, 24)
        Me.cboLoom.TabIndex = 96
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(19, 35)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(100, 16)
        Me.Label5.TabIndex = 0
        Me.Label5.Text = "Loom Number:"
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.chkallSort)
        Me.GroupBox3.Controls.Add(Me.cboSort)
        Me.GroupBox3.Controls.Add(Me.Label7)
        Me.GroupBox3.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox3.Location = New System.Drawing.Point(12, 286)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(451, 70)
        Me.GroupBox3.TabIndex = 1
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Sort-wise"
        '
        'chkallSort
        '
        Me.chkallSort.AutoSize = True
        Me.chkallSort.Checked = True
        Me.chkallSort.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkallSort.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkallSort.Location = New System.Drawing.Point(266, 29)
        Me.chkallSort.Name = "chkallSort"
        Me.chkallSort.Size = New System.Drawing.Size(84, 20)
        Me.chkallSort.TabIndex = 97
        Me.chkallSort.Text = "All-Sorts"
        Me.chkallSort.UseVisualStyleBackColor = True
        '
        'cboSort
        '
        Me.cboSort.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboSort.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboSort.BackColor = System.Drawing.Color.Gainsboro
        Me.cboSort.Enabled = False
        Me.cboSort.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cboSort.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboSort.ForeColor = System.Drawing.Color.Black
        Me.cboSort.FormattingEnabled = True
        Me.cboSort.Items.AddRange(New Object() {"--Select--"})
        Me.cboSort.Location = New System.Drawing.Point(131, 28)
        Me.cboSort.Name = "cboSort"
        Me.cboSort.Size = New System.Drawing.Size(103, 24)
        Me.cboSort.TabIndex = 96
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(28, 32)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(94, 16)
        Me.Label7.TabIndex = 0
        Me.Label7.Text = "Sort Number:"
        '
        'btnreset
        '
        Me.btnreset.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnreset.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnreset.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnreset.Location = New System.Drawing.Point(376, 119)
        Me.btnreset.Name = "btnreset"
        Me.btnreset.Size = New System.Drawing.Size(74, 55)
        Me.btnreset.TabIndex = 3
        Me.btnreset.Text = "Reset"
        Me.btnreset.UseVisualStyleBackColor = True
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(201, 54)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(40, 20)
        Me.Label4.TabIndex = 0
        Me.Label4.Text = "Date:"
        '
        'dtpdt
        '
        Me.dtpdt.Enabled = False
        Me.dtpdt.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpdt.Location = New System.Drawing.Point(245, 51)
        Me.dtpdt.Name = "dtpdt"
        Me.dtpdt.Size = New System.Drawing.Size(125, 26)
        Me.dtpdt.TabIndex = 1
        '
        'pbLogo
        '
        Me.pbLogo.Image = Global.OHC_Management_Sys.My.Resources.Resources.index1
        Me.pbLogo.Location = New System.Drawing.Point(17, 12)
        Me.pbLogo.Name = "pbLogo"
        Me.pbLogo.Size = New System.Drawing.Size(131, 65)
        Me.pbLogo.TabIndex = 4
        Me.pbLogo.TabStop = False
        '
        'btnreport
        '
        Me.btnreport.BackgroundImage = Global.OHC_Management_Sys.My.Resources.Resources.reports
        Me.btnreport.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnreport.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnreport.Location = New System.Drawing.Point(316, 119)
        Me.btnreport.Name = "btnreport"
        Me.btnreport.Size = New System.Drawing.Size(54, 55)
        Me.btnreport.TabIndex = 3
        Me.btnreport.UseVisualStyleBackColor = True
        '
        'frmLoomRollReport
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.BackColor = System.Drawing.Color.Wheat
        Me.ClientSize = New System.Drawing.Size(472, 363)
        Me.Controls.Add(Me.pbLogo)
        Me.Controls.Add(Me.dtpdt)
        Me.Controls.Add(Me.btnreset)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.btnreport)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "frmLoomRollReport"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "frmLoomRollReport"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        CType(Me.pbLogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents dtpto As System.Windows.Forms.DateTimePicker
    Friend WithEvents dtpfrom As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents cboLoom As System.Windows.Forms.ComboBox
    Friend WithEvents cboSort As System.Windows.Forms.ComboBox
    Friend WithEvents chkallLoom As System.Windows.Forms.CheckBox
    Friend WithEvents chkallSort As System.Windows.Forms.CheckBox
    Friend WithEvents btnreport As System.Windows.Forms.Button
    Friend WithEvents btnreset As System.Windows.Forms.Button
    Friend WithEvents pbLogo As System.Windows.Forms.PictureBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents dtpdt As System.Windows.Forms.DateTimePicker
End Class
