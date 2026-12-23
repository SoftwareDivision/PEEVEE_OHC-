<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmOHControlPanel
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmOHControlPanel))
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.TabPage2 = New System.Windows.Forms.TabPage()
        Me.btncall = New System.Windows.Forms.Button()
        Me.txtdest = New System.Windows.Forms.TextBox()
        Me.chkautoOper = New System.Windows.Forms.CheckBox()
        Me.chkCrane = New System.Windows.Forms.CheckBox()
        Me.chkMdoff = New System.Windows.Forms.CheckBox()
        Me.chkCompMan = New System.Windows.Forms.CheckBox()
        Me.cboOHC = New System.Windows.Forms.ComboBox()
        Me.btnSTPOSA = New System.Windows.Forms.Button()
        Me.btnPOSA = New System.Windows.Forms.Button()
        Me.txtWDA = New System.Windows.Forms.TextBox()
        Me.txtHEXA = New System.Windows.Forms.TextBox()
        Me.txtPOSA = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.btnstartA = New System.Windows.Forms.Button()
        Me.btnstopA = New System.Windows.Forms.Button()
        Me.lblADWN = New System.Windows.Forms.Label()
        Me.lblARGHT = New System.Windows.Forms.Label()
        Me.lblALFT = New System.Windows.Forms.Label()
        Me.lblAUP = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.lblohcstatus = New System.Windows.Forms.Label()
        Me.lblcondiscon = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.pbADWN = New System.Windows.Forms.PictureBox()
        Me.pbARGHT = New System.Windows.Forms.PictureBox()
        Me.pbALFT = New System.Windows.Forms.PictureBox()
        Me.pbAUP = New System.Windows.Forms.PictureBox()
        Me.Button6 = New System.Windows.Forms.Button()
        Me.Button5 = New System.Windows.Forms.Button()
        Me.ShapeContainer1 = New Microsoft.VisualBasic.PowerPacks.ShapeContainer()
        Me.LineShape4 = New Microsoft.VisualBasic.PowerPacks.LineShape()
        Me.LineShape3 = New Microsoft.VisualBasic.PowerPacks.LineShape()
        Me.LineShape2 = New Microsoft.VisualBasic.PowerPacks.LineShape()
        Me.LineShape1 = New Microsoft.VisualBasic.PowerPacks.LineShape()
        Me.TabControl1 = New System.Windows.Forms.TabControl()
        Me.Timer2 = New System.Windows.Forms.Timer(Me.components)
        Me.TabPage2.SuspendLayout()
        CType(Me.pbADWN, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pbARGHT, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pbALFT, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pbAUP, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabControl1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Timer1
        '
        Me.Timer1.Interval = 1000
        '
        'TabPage2
        '
        Me.TabPage2.BackColor = System.Drawing.Color.Wheat
        Me.TabPage2.Controls.Add(Me.btncall)
        Me.TabPage2.Controls.Add(Me.txtdest)
        Me.TabPage2.Controls.Add(Me.chkautoOper)
        Me.TabPage2.Controls.Add(Me.chkCrane)
        Me.TabPage2.Controls.Add(Me.chkMdoff)
        Me.TabPage2.Controls.Add(Me.chkCompMan)
        Me.TabPage2.Controls.Add(Me.cboOHC)
        Me.TabPage2.Controls.Add(Me.btnSTPOSA)
        Me.TabPage2.Controls.Add(Me.btnPOSA)
        Me.TabPage2.Controls.Add(Me.txtWDA)
        Me.TabPage2.Controls.Add(Me.txtHEXA)
        Me.TabPage2.Controls.Add(Me.txtPOSA)
        Me.TabPage2.Controls.Add(Me.Label4)
        Me.TabPage2.Controls.Add(Me.Label5)
        Me.TabPage2.Controls.Add(Me.Label6)
        Me.TabPage2.Controls.Add(Me.Label7)
        Me.TabPage2.Controls.Add(Me.btnstartA)
        Me.TabPage2.Controls.Add(Me.btnstopA)
        Me.TabPage2.Controls.Add(Me.lblADWN)
        Me.TabPage2.Controls.Add(Me.lblARGHT)
        Me.TabPage2.Controls.Add(Me.lblALFT)
        Me.TabPage2.Controls.Add(Me.lblAUP)
        Me.TabPage2.Controls.Add(Me.Label10)
        Me.TabPage2.Controls.Add(Me.lblohcstatus)
        Me.TabPage2.Controls.Add(Me.lblcondiscon)
        Me.TabPage2.Controls.Add(Me.Label2)
        Me.TabPage2.Controls.Add(Me.Label9)
        Me.TabPage2.Controls.Add(Me.Label8)
        Me.TabPage2.Controls.Add(Me.Label3)
        Me.TabPage2.Controls.Add(Me.Label1)
        Me.TabPage2.Controls.Add(Me.pbADWN)
        Me.TabPage2.Controls.Add(Me.pbARGHT)
        Me.TabPage2.Controls.Add(Me.pbALFT)
        Me.TabPage2.Controls.Add(Me.pbAUP)
        Me.TabPage2.Controls.Add(Me.Button6)
        Me.TabPage2.Controls.Add(Me.Button5)
        Me.TabPage2.Controls.Add(Me.ShapeContainer1)
        Me.TabPage2.Location = New System.Drawing.Point(4, 28)
        Me.TabPage2.Name = "TabPage2"
        Me.TabPage2.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage2.Size = New System.Drawing.Size(1094, 525)
        Me.TabPage2.TabIndex = 1
        Me.TabPage2.Text = "DASHBOARD"
        '
        'btncall
        '
        Me.btncall.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btncall.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btncall.Location = New System.Drawing.Point(195, 333)
        Me.btncall.Name = "btncall"
        Me.btncall.Size = New System.Drawing.Size(127, 36)
        Me.btncall.TabIndex = 16
        Me.btncall.Text = "CALL"
        Me.btncall.UseVisualStyleBackColor = True
        '
        'txtdest
        '
        Me.txtdest.Location = New System.Drawing.Point(31, 338)
        Me.txtdest.Name = "txtdest"
        Me.txtdest.Size = New System.Drawing.Size(146, 27)
        Me.txtdest.TabIndex = 20
        '
        'chkautoOper
        '
        Me.chkautoOper.AutoSize = True
        Me.chkautoOper.Checked = True
        Me.chkautoOper.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkautoOper.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkautoOper.Location = New System.Drawing.Point(440, 209)
        Me.chkautoOper.Name = "chkautoOper"
        Me.chkautoOper.Size = New System.Drawing.Size(206, 20)
        Me.chkautoOper.TabIndex = 19
        Me.chkautoOper.Text = "Crane AutoOperate Service"
        Me.chkautoOper.UseVisualStyleBackColor = True
        '
        'chkCrane
        '
        Me.chkCrane.AutoSize = True
        Me.chkCrane.Checked = True
        Me.chkCrane.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkCrane.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkCrane.Location = New System.Drawing.Point(440, 182)
        Me.chkCrane.Name = "chkCrane"
        Me.chkCrane.Size = New System.Drawing.Size(117, 20)
        Me.chkCrane.TabIndex = 19
        Me.chkCrane.Text = "Crane Service"
        Me.chkCrane.UseVisualStyleBackColor = True
        '
        'chkMdoff
        '
        Me.chkMdoff.AutoSize = True
        Me.chkMdoff.Checked = True
        Me.chkMdoff.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkMdoff.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkMdoff.Location = New System.Drawing.Point(440, 155)
        Me.chkMdoff.Name = "chkMdoff"
        Me.chkMdoff.Size = New System.Drawing.Size(156, 20)
        Me.chkMdoff.TabIndex = 19
        Me.chkMdoff.Text = "Manual Doff Service"
        Me.chkMdoff.UseVisualStyleBackColor = True
        '
        'chkCompMan
        '
        Me.chkCompMan.AutoSize = True
        Me.chkCompMan.Checked = True
        Me.chkCompMan.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkCompMan.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkCompMan.Location = New System.Drawing.Point(440, 129)
        Me.chkCompMan.Name = "chkCompMan"
        Me.chkCompMan.Size = New System.Drawing.Size(189, 20)
        Me.chkCompMan.TabIndex = 19
        Me.chkCompMan.Text = "Complete Manual Service"
        Me.chkCompMan.UseVisualStyleBackColor = True
        '
        'cboOHC
        '
        Me.cboOHC.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cboOHC.FormattingEnabled = True
        Me.cboOHC.Items.AddRange(New Object() {"A", "B", "C"})
        Me.cboOHC.Location = New System.Drawing.Point(136, 10)
        Me.cboOHC.Name = "cboOHC"
        Me.cboOHC.Size = New System.Drawing.Size(65, 27)
        Me.cboOHC.TabIndex = 17
        '
        'btnSTPOSA
        '
        Me.btnSTPOSA.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSTPOSA.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSTPOSA.Location = New System.Drawing.Point(239, 258)
        Me.btnSTPOSA.Name = "btnSTPOSA"
        Me.btnSTPOSA.Size = New System.Drawing.Size(127, 36)
        Me.btnSTPOSA.TabIndex = 15
        Me.btnSTPOSA.Text = "STOP"
        Me.btnSTPOSA.UseVisualStyleBackColor = True
        '
        'btnPOSA
        '
        Me.btnPOSA.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPOSA.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPOSA.Location = New System.Drawing.Point(106, 258)
        Me.btnPOSA.Name = "btnPOSA"
        Me.btnPOSA.Size = New System.Drawing.Size(127, 36)
        Me.btnPOSA.TabIndex = 16
        Me.btnPOSA.Text = "POS"
        Me.btnPOSA.UseVisualStyleBackColor = True
        '
        'txtWDA
        '
        Me.txtWDA.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtWDA.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtWDA.Location = New System.Drawing.Point(141, 210)
        Me.txtWDA.Name = "txtWDA"
        Me.txtWDA.ReadOnly = True
        Me.txtWDA.Size = New System.Drawing.Size(249, 26)
        Me.txtWDA.TabIndex = 13
        '
        'txtHEXA
        '
        Me.txtHEXA.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtHEXA.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtHEXA.Location = New System.Drawing.Point(141, 175)
        Me.txtHEXA.Name = "txtHEXA"
        Me.txtHEXA.ReadOnly = True
        Me.txtHEXA.Size = New System.Drawing.Size(249, 26)
        Me.txtHEXA.TabIndex = 14
        '
        'txtPOSA
        '
        Me.txtPOSA.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPOSA.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPOSA.Location = New System.Drawing.Point(141, 143)
        Me.txtPOSA.Name = "txtPOSA"
        Me.txtPOSA.ReadOnly = True
        Me.txtPOSA.Size = New System.Drawing.Size(102, 26)
        Me.txtPOSA.TabIndex = 12
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(64, 214)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(72, 18)
        Me.Label4.TabIndex = 9
        Me.Label4.Text = "WORDS:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(248, 147)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(34, 18)
        Me.Label5.TabIndex = 8
        Me.Label5.Text = "MM"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(92, 179)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(43, 18)
        Me.Label6.TabIndex = 11
        Me.Label6.Text = "HEX:"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(13, 146)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(122, 18)
        Me.Label7.TabIndex = 10
        Me.Label7.Text = "CURRENT POS:"
        '
        'btnstartA
        '
        Me.btnstartA.BackgroundImage = Global.OHC_Management_Sys.My.Resources.Resources.start
        Me.btnstartA.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnstartA.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnstartA.Location = New System.Drawing.Point(456, 247)
        Me.btnstartA.Name = "btnstartA"
        Me.btnstartA.Size = New System.Drawing.Size(81, 76)
        Me.btnstartA.TabIndex = 3
        Me.btnstartA.UseVisualStyleBackColor = True
        '
        'btnstopA
        '
        Me.btnstopA.BackgroundImage = Global.OHC_Management_Sys.My.Resources.Resources.stop11
        Me.btnstopA.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnstopA.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnstopA.Location = New System.Drawing.Point(543, 247)
        Me.btnstopA.Name = "btnstopA"
        Me.btnstopA.Size = New System.Drawing.Size(81, 76)
        Me.btnstopA.TabIndex = 4
        Me.btnstopA.UseVisualStyleBackColor = True
        '
        'lblADWN
        '
        Me.lblADWN.AutoSize = True
        Me.lblADWN.Location = New System.Drawing.Point(833, 350)
        Me.lblADWN.Name = "lblADWN"
        Me.lblADWN.Size = New System.Drawing.Size(95, 19)
        Me.lblADWN.TabIndex = 2
        Me.lblADWN.Text = "DOWN  ON"
        '
        'lblARGHT
        '
        Me.lblARGHT.AutoSize = True
        Me.lblARGHT.Location = New System.Drawing.Point(992, 248)
        Me.lblARGHT.Name = "lblARGHT"
        Me.lblARGHT.Size = New System.Drawing.Size(97, 19)
        Me.lblARGHT.TabIndex = 2
        Me.lblARGHT.Text = "RIGHT  ON"
        '
        'lblALFT
        '
        Me.lblALFT.AutoSize = True
        Me.lblALFT.Location = New System.Drawing.Point(687, 248)
        Me.lblALFT.Name = "lblALFT"
        Me.lblALFT.Size = New System.Drawing.Size(82, 19)
        Me.lblALFT.TabIndex = 2
        Me.lblALFT.Text = "LEFT  ON"
        '
        'lblAUP
        '
        Me.lblAUP.AutoSize = True
        Me.lblAUP.Location = New System.Drawing.Point(847, 143)
        Me.lblAUP.Name = "lblAUP"
        Me.lblAUP.Size = New System.Drawing.Size(66, 19)
        Me.lblAUP.TabIndex = 2
        Me.lblAUP.Text = "UP  ON"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.SteelBlue
        Me.Label10.Location = New System.Drawing.Point(776, 29)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(188, 18)
        Me.Label10.TabIndex = 2
        Me.Label10.Text = "Crane Operating Status:"
        '
        'lblohcstatus
        '
        Me.lblohcstatus.AutoSize = True
        Me.lblohcstatus.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblohcstatus.ForeColor = System.Drawing.Color.SteelBlue
        Me.lblohcstatus.Location = New System.Drawing.Point(966, 29)
        Me.lblohcstatus.Name = "lblohcstatus"
        Me.lblohcstatus.Size = New System.Drawing.Size(72, 18)
        Me.lblohcstatus.TabIndex = 2
        Me.lblohcstatus.Text = "Busy [B]"
        '
        'lblcondiscon
        '
        Me.lblcondiscon.AutoSize = True
        Me.lblcondiscon.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblcondiscon.ForeColor = System.Drawing.Color.MidnightBlue
        Me.lblcondiscon.Location = New System.Drawing.Point(966, 8)
        Me.lblcondiscon.Name = "lblcondiscon"
        Me.lblcondiscon.Size = New System.Drawing.Size(86, 18)
        Me.lblcondiscon.TabIndex = 2
        Me.lblcondiscon.Text = "Connected"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.MidnightBlue
        Me.Label2.Location = New System.Drawing.Point(855, 8)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(109, 18)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Crane Status:"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(16, 13)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(118, 19)
        Me.Label9.TabIndex = 2
        Me.Label9.Text = "Select Crane:"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(125, 88)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(197, 19)
        Me.Label8.TabIndex = 2
        Me.Label8.Text = "Crane-Current Position"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(428, 88)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(196, 19)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Control Crane-Services"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(779, 88)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(217, 19)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "Crane-Manual Operations"
        '
        'pbADWN
        '
        Me.pbADWN.BackgroundImage = Global.OHC_Management_Sys.My.Resources.Resources.dwn
        Me.pbADWN.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.pbADWN.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pbADWN.Location = New System.Drawing.Point(845, 286)
        Me.pbADWN.Name = "pbADWN"
        Me.pbADWN.Size = New System.Drawing.Size(71, 61)
        Me.pbADWN.TabIndex = 1
        Me.pbADWN.TabStop = False
        '
        'pbARGHT
        '
        Me.pbARGHT.BackgroundImage = Global.OHC_Management_Sys.My.Resources.Resources.right
        Me.pbARGHT.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.pbARGHT.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pbARGHT.Location = New System.Drawing.Point(915, 226)
        Me.pbARGHT.Name = "pbARGHT"
        Me.pbARGHT.Size = New System.Drawing.Size(71, 61)
        Me.pbARGHT.TabIndex = 1
        Me.pbARGHT.TabStop = False
        '
        'pbALFT
        '
        Me.pbALFT.BackgroundImage = Global.OHC_Management_Sys.My.Resources.Resources.left
        Me.pbALFT.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.pbALFT.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pbALFT.Location = New System.Drawing.Point(775, 226)
        Me.pbALFT.Name = "pbALFT"
        Me.pbALFT.Size = New System.Drawing.Size(71, 61)
        Me.pbALFT.TabIndex = 1
        Me.pbALFT.TabStop = False
        '
        'pbAUP
        '
        Me.pbAUP.BackgroundImage = Global.OHC_Management_Sys.My.Resources.Resources.up
        Me.pbAUP.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.pbAUP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pbAUP.Location = New System.Drawing.Point(845, 165)
        Me.pbAUP.Name = "pbAUP"
        Me.pbAUP.Size = New System.Drawing.Size(71, 61)
        Me.pbAUP.TabIndex = 1
        Me.pbAUP.TabStop = False
        '
        'Button6
        '
        Me.Button6.BackgroundImage = Global.OHC_Management_Sys.My.Resources.Resources.go_live
        Me.Button6.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button6.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button6.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button6.Location = New System.Drawing.Point(937, 143)
        Me.Button6.Name = "Button6"
        Me.Button6.Size = New System.Drawing.Size(71, 61)
        Me.Button6.TabIndex = 0
        Me.Button6.UseVisualStyleBackColor = True
        '
        'Button5
        '
        Me.Button5.BackgroundImage = Global.OHC_Management_Sys.My.Resources.Resources.emergency
        Me.Button5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Button5.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button5.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button5.Location = New System.Drawing.Point(755, 143)
        Me.Button5.Name = "Button5"
        Me.Button5.Size = New System.Drawing.Size(70, 62)
        Me.Button5.TabIndex = 0
        Me.Button5.UseVisualStyleBackColor = True
        '
        'ShapeContainer1
        '
        Me.ShapeContainer1.Location = New System.Drawing.Point(3, 3)
        Me.ShapeContainer1.Margin = New System.Windows.Forms.Padding(0)
        Me.ShapeContainer1.Name = "ShapeContainer1"
        Me.ShapeContainer1.Shapes.AddRange(New Microsoft.VisualBasic.PowerPacks.Shape() {Me.LineShape4, Me.LineShape3, Me.LineShape2, Me.LineShape1})
        Me.ShapeContainer1.Size = New System.Drawing.Size(1088, 519)
        Me.ShapeContainer1.TabIndex = 18
        Me.ShapeContainer1.TabStop = False
        '
        'LineShape4
        '
        Me.LineShape4.Name = "LineShape4"
        Me.LineShape4.X1 = -1
        Me.LineShape4.X2 = 1095
        Me.LineShape4.Y1 = 419
        Me.LineShape4.Y2 = 419
        '
        'LineShape3
        '
        Me.LineShape3.Name = "LineShape3"
        Me.LineShape3.X1 = 658
        Me.LineShape3.X2 = 658
        Me.LineShape3.Y1 = 71
        Me.LineShape3.Y2 = 418
        '
        'LineShape2
        '
        Me.LineShape2.Name = "LineShape2"
        Me.LineShape2.X1 = -4
        Me.LineShape2.X2 = 1093
        Me.LineShape2.Y1 = 71
        Me.LineShape2.Y2 = 71
        '
        'LineShape1
        '
        Me.LineShape1.Name = "LineShape1"
        Me.LineShape1.X1 = 404
        Me.LineShape1.X2 = 404
        Me.LineShape1.Y1 = 71
        Me.LineShape1.Y2 = 418
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.TabPage2)
        Me.TabControl1.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabControl1.Location = New System.Drawing.Point(6, 4)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(1102, 557)
        Me.TabControl1.TabIndex = 1
        '
        'Timer2
        '
        Me.Timer2.Interval = 10000
        '
        'frmOHControlPanel
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.ClientSize = New System.Drawing.Size(1108, 561)
        Me.Controls.Add(Me.TabControl1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "frmOHControlPanel"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "OHC Controller Panel"
        Me.TabPage2.ResumeLayout(False)
        Me.TabPage2.PerformLayout()
        CType(Me.pbADWN, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pbARGHT, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pbALFT, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pbAUP, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabControl1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents TabPage2 As System.Windows.Forms.TabPage
    Friend WithEvents Button6 As System.Windows.Forms.Button
    Friend WithEvents Button5 As System.Windows.Forms.Button
    Friend WithEvents TabControl1 As System.Windows.Forms.TabControl
    Friend WithEvents pbAUP As System.Windows.Forms.PictureBox
    Friend WithEvents pbALFT As System.Windows.Forms.PictureBox
    Friend WithEvents pbARGHT As System.Windows.Forms.PictureBox
    Friend WithEvents pbADWN As System.Windows.Forms.PictureBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents lblAUP As System.Windows.Forms.Label
    Friend WithEvents lblADWN As System.Windows.Forms.Label
    Friend WithEvents lblARGHT As System.Windows.Forms.Label
    Friend WithEvents lblALFT As System.Windows.Forms.Label
    Friend WithEvents btnstartA As System.Windows.Forms.Button
    Friend WithEvents btnstopA As System.Windows.Forms.Button
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents btnSTPOSA As System.Windows.Forms.Button
    Friend WithEvents btnPOSA As System.Windows.Forms.Button
    Friend WithEvents txtWDA As System.Windows.Forms.TextBox
    Friend WithEvents txtHEXA As System.Windows.Forms.TextBox
    Friend WithEvents txtPOSA As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents cboOHC As System.Windows.Forms.ComboBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents lblohcstatus As System.Windows.Forms.Label
    Friend WithEvents lblcondiscon As System.Windows.Forms.Label
    Friend WithEvents Timer2 As System.Windows.Forms.Timer
    Friend WithEvents ShapeContainer1 As Microsoft.VisualBasic.PowerPacks.ShapeContainer
    Friend WithEvents LineShape2 As Microsoft.VisualBasic.PowerPacks.LineShape
    Friend WithEvents LineShape1 As Microsoft.VisualBasic.PowerPacks.LineShape
    Friend WithEvents LineShape3 As Microsoft.VisualBasic.PowerPacks.LineShape
    Friend WithEvents LineShape4 As Microsoft.VisualBasic.PowerPacks.LineShape
    Friend WithEvents chkCompMan As System.Windows.Forms.CheckBox
    Friend WithEvents chkCrane As System.Windows.Forms.CheckBox
    Friend WithEvents chkMdoff As System.Windows.Forms.CheckBox
    Friend WithEvents chkautoOper As System.Windows.Forms.CheckBox
    Friend WithEvents txtdest As System.Windows.Forms.TextBox
    Friend WithEvents btncall As System.Windows.Forms.Button

End Class
