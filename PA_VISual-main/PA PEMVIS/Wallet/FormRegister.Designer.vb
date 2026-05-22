<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormRegister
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
        Me.txtUsername = New System.Windows.Forms.TextBox()
        Me.txtPassword = New System.Windows.Forms.TextBox()
        Me.txtConfirm = New System.Windows.Forms.TextBox()
        Me.chkShow = New System.Windows.Forms.CheckBox()
        Me.btnBack = New System.Windows.Forms.Button()
        Me.btnDaftar = New System.Windows.Forms.Button()
        Me.pnlSidebar = New System.Windows.Forms.Panel()
        Me.chkSetuju = New System.Windows.Forms.CheckBox()
        Me.ProgressBar1 = New System.Windows.Forms.ProgressBar()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.lblKekuatan = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label23 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.lblTtlTopup = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.txtNohp = New System.Windows.Forms.MaskedTextBox()
        Me.ErrorProvider1 = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.pnlSidebar.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.ErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtUsername
        '
        Me.txtUsername.BackColor = System.Drawing.Color.MediumPurple
        Me.txtUsername.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtUsername.ForeColor = System.Drawing.SystemColors.Window
        Me.txtUsername.Location = New System.Drawing.Point(31, 128)
        Me.txtUsername.Name = "txtUsername"
        Me.txtUsername.Size = New System.Drawing.Size(421, 27)
        Me.txtUsername.TabIndex = 14
        '
        'txtPassword
        '
        Me.txtPassword.BackColor = System.Drawing.Color.MediumPurple
        Me.txtPassword.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPassword.ForeColor = System.Drawing.SystemColors.Window
        Me.txtPassword.Location = New System.Drawing.Point(31, 272)
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtPassword.Size = New System.Drawing.Size(421, 27)
        Me.txtPassword.TabIndex = 15
        '
        'txtConfirm
        '
        Me.txtConfirm.BackColor = System.Drawing.Color.MediumPurple
        Me.txtConfirm.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtConfirm.ForeColor = System.Drawing.SystemColors.Window
        Me.txtConfirm.Location = New System.Drawing.Point(31, 370)
        Me.txtConfirm.Name = "txtConfirm"
        Me.txtConfirm.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtConfirm.Size = New System.Drawing.Size(421, 27)
        Me.txtConfirm.TabIndex = 16
        '
        'chkShow
        '
        Me.chkShow.AutoSize = True
        Me.chkShow.BackColor = System.Drawing.Color.Transparent
        Me.chkShow.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkShow.ForeColor = System.Drawing.Color.Transparent
        Me.chkShow.Location = New System.Drawing.Point(37, 305)
        Me.chkShow.Name = "chkShow"
        Me.chkShow.Size = New System.Drawing.Size(140, 24)
        Me.chkShow.TabIndex = 17
        Me.chkShow.Text = "Show Password"
        Me.chkShow.UseVisualStyleBackColor = False
        '
        'btnBack
        '
        Me.btnBack.BackColor = System.Drawing.SystemColors.GrayText
        Me.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBack.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBack.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.btnBack.Location = New System.Drawing.Point(31, 579)
        Me.btnBack.Name = "btnBack"
        Me.btnBack.Size = New System.Drawing.Size(421, 40)
        Me.btnBack.TabIndex = 18
        Me.btnBack.Text = "KEMBALI"
        Me.btnBack.UseVisualStyleBackColor = False
        '
        'btnDaftar
        '
        Me.btnDaftar.BackColor = System.Drawing.Color.DarkSlateBlue
        Me.btnDaftar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDaftar.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDaftar.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.btnDaftar.Location = New System.Drawing.Point(31, 488)
        Me.btnDaftar.Name = "btnDaftar"
        Me.btnDaftar.Size = New System.Drawing.Size(421, 40)
        Me.btnDaftar.TabIndex = 19
        Me.btnDaftar.Text = "➥ DAFTAR SEKARANG"
        Me.btnDaftar.UseVisualStyleBackColor = False
        '
        'pnlSidebar
        '
        Me.pnlSidebar.BackColor = System.Drawing.Color.Transparent
        Me.pnlSidebar.BackgroundImage = Global.Wallet.My.Resources.Resources.bg_2_pemvis1
        Me.pnlSidebar.Controls.Add(Me.txtNohp)
        Me.pnlSidebar.Controls.Add(Me.chkSetuju)
        Me.pnlSidebar.Controls.Add(Me.ProgressBar1)
        Me.pnlSidebar.Controls.Add(Me.lblStatus)
        Me.pnlSidebar.Controls.Add(Me.lblKekuatan)
        Me.pnlSidebar.Controls.Add(Me.Label14)
        Me.pnlSidebar.Controls.Add(Me.txtPassword)
        Me.pnlSidebar.Controls.Add(Me.Label11)
        Me.pnlSidebar.Controls.Add(Me.btnBack)
        Me.pnlSidebar.Controls.Add(Me.chkShow)
        Me.pnlSidebar.Controls.Add(Me.btnDaftar)
        Me.pnlSidebar.Controls.Add(Me.Label13)
        Me.pnlSidebar.Controls.Add(Me.txtConfirm)
        Me.pnlSidebar.Controls.Add(Me.Label7)
        Me.pnlSidebar.Controls.Add(Me.Label8)
        Me.pnlSidebar.Controls.Add(Me.Label10)
        Me.pnlSidebar.Controls.Add(Me.Label9)
        Me.pnlSidebar.Controls.Add(Me.Label12)
        Me.pnlSidebar.Controls.Add(Me.txtUsername)
        Me.pnlSidebar.Font = New System.Drawing.Font("Segoe UI", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnlSidebar.ForeColor = System.Drawing.Color.Transparent
        Me.pnlSidebar.Location = New System.Drawing.Point(409, 29)
        Me.pnlSidebar.Name = "pnlSidebar"
        Me.pnlSidebar.Size = New System.Drawing.Size(480, 641)
        Me.pnlSidebar.TabIndex = 67
        '
        'chkSetuju
        '
        Me.chkSetuju.AutoSize = True
        Me.chkSetuju.Font = New System.Drawing.Font("Segoe UI", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkSetuju.ForeColor = System.Drawing.Color.MediumPurple
        Me.chkSetuju.Location = New System.Drawing.Point(34, 447)
        Me.chkSetuju.Name = "chkSetuju"
        Me.chkSetuju.Size = New System.Drawing.Size(378, 21)
        Me.chkSetuju.TabIndex = 24
        Me.chkSetuju.Text = "Saya setuju dengan Syarat, Ketentuan dan Kebijakan Privacy"
        Me.chkSetuju.UseVisualStyleBackColor = True
        '
        'ProgressBar1
        '
        Me.ProgressBar1.Location = New System.Drawing.Point(216, 414)
        Me.ProgressBar1.Name = "ProgressBar1"
        Me.ProgressBar1.Size = New System.Drawing.Size(200, 13)
        Me.ProgressBar1.TabIndex = 23
        '
        'lblStatus
        '
        Me.lblStatus.AutoSize = True
        Me.lblStatus.Font = New System.Drawing.Font("Segoe UI", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStatus.ForeColor = System.Drawing.Color.IndianRed
        Me.lblStatus.Location = New System.Drawing.Point(161, 410)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(49, 17)
        Me.lblStatus.TabIndex = 22
        Me.lblStatus.Text = "Lemah"
        '
        'lblKekuatan
        '
        Me.lblKekuatan.AutoSize = True
        Me.lblKekuatan.Font = New System.Drawing.Font("Segoe UI", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblKekuatan.Location = New System.Drawing.Point(31, 410)
        Me.lblKekuatan.Name = "lblKekuatan"
        Me.lblKekuatan.Size = New System.Drawing.Size(124, 17)
        Me.lblKekuatan.TabIndex = 21
        Me.lblKekuatan.Text = "Kekuatan Password:"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.BackColor = System.Drawing.Color.Transparent
        Me.Label14.Font = New System.Drawing.Font("Segoe UI", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.Location = New System.Drawing.Point(37, 170)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(154, 25)
        Me.Label14.TabIndex = 19
        Me.Label14.Text = "🕻 Phone Number"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.BackColor = System.Drawing.Color.Transparent
        Me.Label11.Font = New System.Drawing.Font("Segoe UI", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(32, 244)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(118, 25)
        Me.Label11.TabIndex = 4
        Me.Label11.Text = "🔒︎Password"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.BackColor = System.Drawing.Color.Transparent
        Me.Label13.Font = New System.Drawing.Font("Segoe UI", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.Location = New System.Drawing.Point(32, 342)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(191, 25)
        Me.Label13.TabIndex = 18
        Me.Label13.Text = "🔒︎Confirm Password"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.BackColor = System.Drawing.Color.Transparent
        Me.Label7.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(63, 544)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(360, 23)
        Me.Label7.TabIndex = 12
        Me.Label7.Text = "──────────────── atau ──────────────────"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.BackColor = System.Drawing.Color.Transparent
        Me.Label8.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(22, 52)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(418, 20)
        Me.Label8.TabIndex = 11
        Me.Label8.Text = "Isi data diri Anda dengan benar untuk membuat akun FlowPay"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.BackColor = System.Drawing.Color.Transparent
        Me.Label10.Font = New System.Drawing.Font("Times New Roman", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.SystemColors.HighlightText
        Me.Label10.Location = New System.Drawing.Point(33, 136)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(0, 19)
        Me.Label10.TabIndex = 2
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.BackColor = System.Drawing.Color.Transparent
        Me.Label9.Font = New System.Drawing.Font("Segoe UI", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(32, 100)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(123, 25)
        Me.Label9.TabIndex = 3
        Me.Label9.Text = "👤Username"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.BackColor = System.Drawing.Color.Transparent
        Me.Label12.Font = New System.Drawing.Font("Segoe UI", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.Location = New System.Drawing.Point(19, 14)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(449, 38)
        Me.Label12.TabIndex = 1
        Me.Label12.Text = "Daftar Akun Baru ദ്ദി(˵ •̀ ᴗ - ˵ ) ✧"
        '
        'Label23
        '
        Me.Label23.BackColor = System.Drawing.Color.Transparent
        Me.Label23.Font = New System.Drawing.Font("Times New Roman", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label23.ForeColor = System.Drawing.SystemColors.HighlightText
        Me.Label23.Location = New System.Drawing.Point(97, 39)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(88, 27)
        Me.Label23.TabIndex = 68
        Me.Label23.Text = "E-WALLET"
        Me.Label23.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 19.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.Label1.Location = New System.Drawing.Point(38, 118)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(318, 45)
        Me.Label1.TabIndex = 69
        Me.Label1.Text = "Buat Akun FlowPay"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 19.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.MediumPurple
        Me.Label2.Location = New System.Drawing.Point(38, 167)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(223, 45)
        Me.Label2.TabIndex = 70
        Me.Label2.Text = "Lebih Mudah"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Font = New System.Drawing.Font("Segoe UI", 19.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.Label3.Location = New System.Drawing.Point(38, 209)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(277, 45)
        Me.Label3.TabIndex = 71
        Me.Label3.Text = "Aman dan Cepat"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.Label4.Location = New System.Drawing.Point(42, 265)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(320, 23)
        Me.Label4.TabIndex = 72
        Me.Label4.Text = "Daftar sekarang dan nikmati kemudahan"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.Color.Transparent
        Me.Label5.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.Label5.Location = New System.Drawing.Point(42, 288)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(300, 23)
        Me.Label5.TabIndex = 73
        Me.Label5.Text = "topup, transfer, dan kelola saldo Anda"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.Color.Transparent
        Me.Label6.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.Label6.Location = New System.Drawing.Point(42, 311)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(195, 23)
        Me.Label6.TabIndex = 74
        Me.Label6.Text = "dalam satu genggaman."
        '
        'Panel3
        '
        Me.Panel3.BackgroundImage = Global.Wallet.My.Resources.Resources.bg_2_pemvis5
        Me.Panel3.Controls.Add(Me.Label15)
        Me.Panel3.Controls.Add(Me.lblTtlTopup)
        Me.Panel3.Location = New System.Drawing.Point(29, 608)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(84, 76)
        Me.Panel3.TabIndex = 51
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.BackColor = System.Drawing.Color.Transparent
        Me.Label15.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.Label15.Location = New System.Drawing.Point(13, 39)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(57, 23)
        Me.Label15.TabIndex = 53
        Me.Label15.Text = "Aman"
        '
        'lblTtlTopup
        '
        Me.lblTtlTopup.AutoSize = True
        Me.lblTtlTopup.BackColor = System.Drawing.Color.Transparent
        Me.lblTtlTopup.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTtlTopup.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.lblTtlTopup.Location = New System.Drawing.Point(24, 11)
        Me.lblTtlTopup.Name = "lblTtlTopup"
        Me.lblTtlTopup.Size = New System.Drawing.Size(33, 28)
        Me.lblTtlTopup.TabIndex = 52
        Me.lblTtlTopup.Text = "⛊"
        '
        'Panel1
        '
        Me.Panel1.BackgroundImage = Global.Wallet.My.Resources.Resources.bg_2_pemvis5
        Me.Panel1.Controls.Add(Me.Label16)
        Me.Panel1.Controls.Add(Me.Label17)
        Me.Panel1.Location = New System.Drawing.Point(162, 608)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(84, 76)
        Me.Panel1.TabIndex = 54
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.BackColor = System.Drawing.Color.Transparent
        Me.Label16.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.Label16.Location = New System.Drawing.Point(13, 39)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(57, 23)
        Me.Label16.TabIndex = 53
        Me.Label16.Text = "Cepat"
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.BackColor = System.Drawing.Color.Transparent
        Me.Label17.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.Label17.Location = New System.Drawing.Point(24, 11)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(33, 28)
        Me.Label17.TabIndex = 52
        Me.Label17.Text = "🗲"
        '
        'Panel2
        '
        Me.Panel2.BackgroundImage = Global.Wallet.My.Resources.Resources.bg_2_pemvis5
        Me.Panel2.Controls.Add(Me.Label18)
        Me.Panel2.Controls.Add(Me.Label19)
        Me.Panel2.Location = New System.Drawing.Point(293, 608)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(89, 76)
        Me.Panel2.TabIndex = 54
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.BackColor = System.Drawing.Color.Transparent
        Me.Label18.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label18.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.Label18.Location = New System.Drawing.Point(3, 42)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(85, 20)
        Me.Label18.TabIndex = 53
        Me.Label18.Text = "Terpercaya"
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.BackColor = System.Drawing.Color.Transparent
        Me.Label19.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label19.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.Label19.Location = New System.Drawing.Point(29, 11)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(40, 28)
        Me.Label19.TabIndex = 52
        Me.Label19.Text = "🔒︎"
        '
        'txtNohp
        '
        Me.txtNohp.BackColor = System.Drawing.Color.MediumPurple
        Me.txtNohp.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNohp.ForeColor = System.Drawing.SystemColors.Window
        Me.txtNohp.Location = New System.Drawing.Point(31, 198)
        Me.txtNohp.Mask = "08##########"
        Me.txtNohp.Name = "txtNohp"
        Me.txtNohp.Size = New System.Drawing.Size(192, 27)
        Me.txtNohp.TabIndex = 25
        '
        'ErrorProvider1
        '
        Me.ErrorProvider1.ContainerControl = Me
        '
        'FormRegister
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.Wallet.My.Resources.Resources.bg_pemvis2
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(914, 696)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Label23)
        Me.Controls.Add(Me.pnlSidebar)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "FormRegister"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "s"
        Me.pnlSidebar.ResumeLayout(False)
        Me.pnlSidebar.PerformLayout()
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.ErrorProvider1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents txtConfirm As TextBox
    Friend WithEvents chkShow As CheckBox
    Friend WithEvents btnBack As Button
    Friend WithEvents btnDaftar As Button
    Friend WithEvents pnlSidebar As Panel
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Label23 As Label
    Friend WithEvents lblKekuatan As Label
    Friend WithEvents chkSetuju As CheckBox
    Friend WithEvents ProgressBar1 As ProgressBar
    Friend WithEvents lblStatus As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Panel3 As Panel
    Friend WithEvents lblTtlTopup As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label16 As Label
    Friend WithEvents Label17 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label18 As Label
    Friend WithEvents Label19 As Label
    Friend WithEvents txtNohp As MaskedTextBox
    Friend WithEvents ErrorProvider1 As ErrorProvider
End Class
