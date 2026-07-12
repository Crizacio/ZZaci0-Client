<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Principal
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        Dim TreeNode1 As TreeNode = New TreeNode("Miss shots")
        Dim TreeNode2 As TreeNode = New TreeNode("Aimbot", New TreeNode() {TreeNode1})
        Dim TreeNode3 As TreeNode = New TreeNode("Wallhack")
        Dim TreeNode4 As TreeNode = New TreeNode("Selection")
        Dim TreeNode5 As TreeNode = New TreeNode("Body target")
        Dim TreeNode6 As TreeNode = New TreeNode("Target", New TreeNode() {TreeNode4, TreeNode5})
        Dim TreeNode7 As TreeNode = New TreeNode("Hit hunger")
        Dim TreeNode8 As TreeNode = New TreeNode("Aim", New TreeNode() {TreeNode2, TreeNode3, TreeNode6, TreeNode7})
        Dim TreeNode9 As TreeNode = New TreeNode("Positioning")
        Dim TreeNode10 As TreeNode = New TreeNode("Strategy")
        Dim TreeNode11 As TreeNode = New TreeNode("Kill hunger")
        Dim TreeNode12 As TreeNode = New TreeNode("Movement", New TreeNode() {TreeNode9, TreeNode10, TreeNode11})
        Dim TreeNode13 As TreeNode = New TreeNode("Mind reader")
        Dim TreeNode14 As TreeNode = New TreeNode("Environment")
        Dim TreeNode15 As TreeNode = New TreeNode("Fight reader")
        Dim TreeNode16 As TreeNode = New TreeNode("Ult usage")
        Dim TreeNode17 As TreeNode = New TreeNode("Cooldowns")
        Dim TreeNode18 As TreeNode = New TreeNode("Prophet", New TreeNode() {TreeNode13, TreeNode14, TreeNode15, TreeNode16, TreeNode17})
        Dim TreeNode19 As TreeNode = New TreeNode("Conservation")
        Dim TreeNode20 As TreeNode = New TreeNode("Trust")
        Dim TreeNode21 As TreeNode = New TreeNode("Freedom")
        Dim TreeNode22 As TreeNode = New TreeNode("Learning", New TreeNode() {TreeNode19, TreeNode20, TreeNode21})
        Dim TreeNode23 As TreeNode = New TreeNode("Main Agent", New TreeNode() {TreeNode8, TreeNode12, TreeNode18, TreeNode22})
        Dim TreeNode24 As TreeNode = New TreeNode("Reward and DEATH")
        Dim TreeNode25 As TreeNode = New TreeNode("State")
        Dim TreeNode26 As TreeNode = New TreeNode("Help and Support")
        Dim TreeNode27 As TreeNode = New TreeNode("Records")
        Dim TreeNode28 As TreeNode = New TreeNode("Observer Agent", New TreeNode() {TreeNode24, TreeNode25, TreeNode26, TreeNode27})
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Principal))
        Panel1 = New Panel()
        lblCurrentOnlineUsers = New Label()
        pbIcon = New PictureBox()
        lblMinimize = New Label()
        btnPanicButton = New Button()
        lblClose = New Label()
        lblTitle = New Label()
        TabControl1 = New TabControl()
        TabPageGeneral = New TabPage()
        gbLicenseStatus = New GroupBox()
        lblLicenseExpires = New Label()
        lblLicenseType = New Label()
        lbNeedSupport = New LinkLabel()
        lbRenewLicense = New LinkLabel()
        lbGoToMyAccount = New LinkLabel()
        lblLicensePaymentAmount = New Label()
        lblLicenseHasCustoms = New Label()
        lblLicensePlan = New Label()
        lblLicenseNextPayment = New Label()
        lblLicenseLastPayment = New Label()
        lblLicenseEmail = New Label()
        lblLicenseUsername = New Label()
        gbOverwatchInstance = New GroupBox()
        cbGeneralSteamCompatible = New CheckBox()
        cbGeneralEnableMultiInstance = New CheckBox()
        cbGeneralAutoAttach = New CheckBox()
        btnGeneralAttachIt = New Button()
        cbGeneralOverwatchInstance = New ComboBox()
        lblGeneralOverwatchInstance = New Label()
        gbGeneralFastClientOptions = New GroupBox()
        CheckBox8 = New CheckBox()
        CheckBox7 = New CheckBox()
        CheckBox6 = New CheckBox()
        CheckBox5 = New CheckBox()
        cbGeneralPanicButtonPoliteQuits = New CheckBox()
        cbGeneralEnableTelemetry = New CheckBox()
        cbGeneralAlwaysVisible = New CheckBox()
        cbGeneralHideOnWindowsSwitch = New CheckBox()
        cbGeneralHideFromTaskbar = New CheckBox()
        cbGeneralStreamerMode = New CheckBox()
        cbGeneralHideFromCapture = New CheckBox()
        cbGeneralShowHUDInGame = New CheckBox()
        cbGeneralDeactivateIfSpectatorJoins = New CheckBox()
        TabPageTheBasics = New TabPage()
        HScrollBar1 = New HScrollBar()
        gbWallHack = New GroupBox()
        CheckBox34 = New CheckBox()
        ComboBox6 = New ComboBox()
        CheckBox33 = New CheckBox()
        CheckBox32 = New CheckBox()
        ComboBox5 = New ComboBox()
        Label6 = New Label()
        NumericUpDown4 = New NumericUpDown()
        CheckBox9 = New CheckBox()
        CheckBox31 = New CheckBox()
        CheckBox30 = New CheckBox()
        CheckBox29 = New CheckBox()
        CheckBox28 = New CheckBox()
        CheckBox14 = New CheckBox()
        CheckBox12 = New CheckBox()
        Button2 = New Button()
        CheckBox10 = New CheckBox()
        Label5 = New Label()
        CheckBox11 = New CheckBox()
        CheckBox15 = New CheckBox()
        gbAimbot = New GroupBox()
        CheckBox4 = New CheckBox()
        CheckBox3 = New CheckBox()
        Button1 = New Button()
        Label4 = New Label()
        Label3 = New Label()
        ComboBox1 = New ComboBox()
        NumericUpDown3 = New NumericUpDown()
        CheckBox2 = New CheckBox()
        CheckBox1 = New CheckBox()
        NumericUpDown2 = New NumericUpDown()
        CheckBox27 = New CheckBox()
        CheckBox26 = New CheckBox()
        CheckBox25 = New CheckBox()
        ComboBox4 = New ComboBox()
        ComboBox3 = New ComboBox()
        CheckBox24 = New CheckBox()
        CheckBox23 = New CheckBox()
        CheckBox22 = New CheckBox()
        CheckBox21 = New CheckBox()
        NumericUpDown1 = New NumericUpDown()
        CheckBox20 = New CheckBox()
        CheckBox19 = New CheckBox()
        CheckBox18 = New CheckBox()
        CheckBox17 = New CheckBox()
        CheckBox16 = New CheckBox()
        ComboBox2 = New ComboBox()
        Label2 = New Label()
        CheckBox13 = New CheckBox()
        TabPageTheAI = New TabPage()
        gbModelOptions = New GroupBox()
        cbTheAiOverrideModelOptions = New CheckBox()
        CheckedListBox1 = New CheckedListBox()
        GroupBox2 = New GroupBox()
        btnTheAiReload = New Button()
        btnTheAiStop = New Button()
        btnTheAiLoad = New Button()
        btnTheAiStart = New Button()
        cbTheAiModelSelector = New ComboBox()
        gbModelMessages = New GroupBox()
        Label1 = New Label()
        btnTheAiSaveState = New Button()
        btnTheAiDispose = New Button()
        rtbTheAiMessages = New RichTextBox()
        gbBasicTweaks = New GroupBox()
        cbTheAiStopsWhenModelError = New CheckBox()
        cbTheAiStopWhenGPURAMUsage = New CheckBox()
        cbTheAiStopsIfSpectatorJoins = New CheckBox()
        cbTheAiAutoStartWhenAFK = New CheckBox()
        cbTheAiStopWhenUserInput = New CheckBox()
        lblTheAiModelInfo = New Label()
        tvModelNodes = New TreeView()
        TabPageMisc = New TabPage()
        TabPageSettings = New TabPage()
        btnGeneralExport = New Button()
        btnGeneralImport = New Button()
        ProgressBar1 = New ProgressBar()
        ToolTip1 = New ToolTip(components)
        NotifyIcon1 = New NotifyIcon(components)
        LinkLabel1 = New LinkLabel()
        Timer1 = New Timer(components)
        Panel1.SuspendLayout()
        CType(pbIcon, ComponentModel.ISupportInitialize).BeginInit()
        TabControl1.SuspendLayout()
        TabPageGeneral.SuspendLayout()
        gbLicenseStatus.SuspendLayout()
        gbOverwatchInstance.SuspendLayout()
        gbGeneralFastClientOptions.SuspendLayout()
        TabPageTheBasics.SuspendLayout()
        gbWallHack.SuspendLayout()
        CType(NumericUpDown4, ComponentModel.ISupportInitialize).BeginInit()
        gbAimbot.SuspendLayout()
        CType(NumericUpDown3, ComponentModel.ISupportInitialize).BeginInit()
        CType(NumericUpDown2, ComponentModel.ISupportInitialize).BeginInit()
        CType(NumericUpDown1, ComponentModel.ISupportInitialize).BeginInit()
        TabPageTheAI.SuspendLayout()
        gbModelOptions.SuspendLayout()
        GroupBox2.SuspendLayout()
        gbModelMessages.SuspendLayout()
        gbBasicTweaks.SuspendLayout()
        TabPageSettings.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.DarkOrange
        Panel1.Controls.Add(lblCurrentOnlineUsers)
        Panel1.Controls.Add(pbIcon)
        Panel1.Controls.Add(lblMinimize)
        Panel1.Controls.Add(btnPanicButton)
        Panel1.Controls.Add(lblClose)
        Panel1.Controls.Add(lblTitle)
        Panel1.Dock = DockStyle.Top
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(784, 50)
        Panel1.TabIndex = 0
        ' 
        ' lblCurrentOnlineUsers
        ' 
        lblCurrentOnlineUsers.ForeColor = Color.Chocolate
        lblCurrentOnlineUsers.Location = New Point(661, 20)
        lblCurrentOnlineUsers.Name = "lblCurrentOnlineUsers"
        lblCurrentOnlineUsers.Size = New Size(120, 27)
        lblCurrentOnlineUsers.TabIndex = 5
        lblCurrentOnlineUsers.Text = "0 online"
        lblCurrentOnlineUsers.TextAlign = ContentAlignment.MiddleCenter
        lblCurrentOnlineUsers.Visible = False
        ' 
        ' pbIcon
        ' 
        pbIcon.Cursor = Cursors.Hand
        pbIcon.ErrorImage = Nothing
        pbIcon.ImageLocation = ""
        pbIcon.InitialImage = Nothing
        pbIcon.Location = New Point(3, 3)
        pbIcon.Name = "pbIcon"
        pbIcon.Size = New Size(48, 48)
        pbIcon.SizeMode = PictureBoxSizeMode.CenterImage
        pbIcon.TabIndex = 1
        pbIcon.TabStop = False
        ToolTip1.SetToolTip(pbIcon, "We are a software shop" & vbCrLf & "We bUiLD SoFtWaRE")
        ' 
        ' lblMinimize
        ' 
        lblMinimize.AutoSize = True
        lblMinimize.BackColor = Color.DarkOrange
        lblMinimize.Cursor = Cursors.Hand
        lblMinimize.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblMinimize.ForeColor = Color.Yellow
        lblMinimize.Location = New Point(661, 0)
        lblMinimize.Name = "lblMinimize"
        lblMinimize.Size = New Size(73, 20)
        lblMinimize.TabIndex = 2
        lblMinimize.Text = "minimize"
        ' 
        ' btnPanicButton
        ' 
        btnPanicButton.BackColor = Color.Red
        btnPanicButton.Cursor = Cursors.Hand
        btnPanicButton.Font = New Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnPanicButton.ForeColor = Color.White
        btnPanicButton.Location = New Point(518, 3)
        btnPanicButton.Name = "btnPanicButton"
        btnPanicButton.Size = New Size(137, 44)
        btnPanicButton.TabIndex = 1
        btnPanicButton.Text = "PANIC!" & vbCrLf
        ToolTip1.SetToolTip(btnPanicButton, "OH, GET THE FUCK AWAY FROM HERE")
        btnPanicButton.UseVisualStyleBackColor = False
        ' 
        ' lblClose
        ' 
        lblClose.AutoSize = True
        lblClose.BackColor = Color.DarkOrange
        lblClose.Cursor = Cursors.Hand
        lblClose.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblClose.ForeColor = Color.Red
        lblClose.Location = New Point(740, 0)
        lblClose.Name = "lblClose"
        lblClose.Size = New Size(44, 20)
        lblClose.TabIndex = 1
        lblClose.Text = "close"
        ' 
        ' lblTitle
        ' 
        lblTitle.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left
        lblTitle.Font = New Font("Candara", 26.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTitle.Location = New Point(57, 0)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(455, 50)
        lblTitle.TabIndex = 1
        lblTitle.Text = "ZZaci0 Client for Overwatch"
        lblTitle.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' TabControl1
        ' 
        TabControl1.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        TabControl1.Controls.Add(TabPageGeneral)
        TabControl1.Controls.Add(TabPageTheBasics)
        TabControl1.Controls.Add(TabPageTheAI)
        TabControl1.Controls.Add(TabPageMisc)
        TabControl1.Controls.Add(TabPageSettings)
        TabControl1.Location = New Point(12, 70)
        TabControl1.Name = "TabControl1"
        TabControl1.SelectedIndex = 0
        TabControl1.Size = New Size(760, 379)
        TabControl1.TabIndex = 1
        ' 
        ' TabPageGeneral
        ' 
        TabPageGeneral.Controls.Add(gbLicenseStatus)
        TabPageGeneral.Controls.Add(gbOverwatchInstance)
        TabPageGeneral.Controls.Add(gbGeneralFastClientOptions)
        TabPageGeneral.Location = New Point(4, 24)
        TabPageGeneral.Name = "TabPageGeneral"
        TabPageGeneral.Padding = New Padding(3)
        TabPageGeneral.Size = New Size(752, 351)
        TabPageGeneral.TabIndex = 0
        TabPageGeneral.Text = "General"
        TabPageGeneral.UseVisualStyleBackColor = True
        ' 
        ' gbLicenseStatus
        ' 
        gbLicenseStatus.Controls.Add(lblLicenseExpires)
        gbLicenseStatus.Controls.Add(lblLicenseType)
        gbLicenseStatus.Controls.Add(lbNeedSupport)
        gbLicenseStatus.Controls.Add(lbRenewLicense)
        gbLicenseStatus.Controls.Add(lbGoToMyAccount)
        gbLicenseStatus.Controls.Add(lblLicensePaymentAmount)
        gbLicenseStatus.Controls.Add(lblLicenseHasCustoms)
        gbLicenseStatus.Controls.Add(lblLicensePlan)
        gbLicenseStatus.Controls.Add(lblLicenseNextPayment)
        gbLicenseStatus.Controls.Add(lblLicenseLastPayment)
        gbLicenseStatus.Controls.Add(lblLicenseEmail)
        gbLicenseStatus.Controls.Add(lblLicenseUsername)
        gbLicenseStatus.Location = New Point(387, 6)
        gbLicenseStatus.Name = "gbLicenseStatus"
        gbLicenseStatus.Size = New Size(359, 205)
        gbLicenseStatus.TabIndex = 4
        gbLicenseStatus.TabStop = False
        gbLicenseStatus.Text = "License Status"
        ' 
        ' lblLicenseExpires
        ' 
        lblLicenseExpires.Location = New Point(212, 60)
        lblLicenseExpires.Name = "lblLicenseExpires"
        lblLicenseExpires.Size = New Size(144, 15)
        lblLicenseExpires.TabIndex = 12
        lblLicenseExpires.TextAlign = ContentAlignment.TopCenter
        ' 
        ' lblLicenseType
        ' 
        lblLicenseType.Font = New Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblLicenseType.Location = New Point(212, 15)
        lblLicenseType.Name = "lblLicenseType"
        lblLicenseType.Size = New Size(144, 45)
        lblLicenseType.TabIndex = 11
        lblLicenseType.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lbNeedSupport
        ' 
        lbNeedSupport.AutoSize = True
        lbNeedSupport.Cursor = Cursors.Hand
        lbNeedSupport.Location = New Point(237, 159)
        lbNeedSupport.Name = "lbNeedSupport"
        lbNeedSupport.Size = New Size(84, 15)
        lbNeedSupport.TabIndex = 9
        lbNeedSupport.TabStop = True
        lbNeedSupport.Text = "Need support?"
        ' 
        ' lbRenewLicense
        ' 
        lbRenewLicense.AutoSize = True
        lbRenewLicense.Cursor = Cursors.Hand
        lbRenewLicense.Location = New Point(147, 159)
        lbRenewLicense.Name = "lbRenewLicense"
        lbRenewLicense.Size = New Size(84, 15)
        lbRenewLicense.TabIndex = 8
        lbRenewLicense.TabStop = True
        lbRenewLicense.Text = "Renew License"
        ' 
        ' lbGoToMyAccount
        ' 
        lbGoToMyAccount.AutoSize = True
        lbGoToMyAccount.Cursor = Cursors.Hand
        lbGoToMyAccount.Location = New Point(37, 159)
        lbGoToMyAccount.Name = "lbGoToMyAccount"
        lbGoToMyAccount.Size = New Size(104, 15)
        lbGoToMyAccount.TabIndex = 7
        lbGoToMyAccount.TabStop = True
        lbGoToMyAccount.Text = "Go to my Account"
        ' 
        ' lblLicensePaymentAmount
        ' 
        lblLicensePaymentAmount.AutoSize = True
        lblLicensePaymentAmount.Location = New Point(15, 120)
        lblLicensePaymentAmount.Name = "lblLicensePaymentAmount"
        lblLicensePaymentAmount.Size = New Size(105, 15)
        lblLicensePaymentAmount.TabIndex = 6
        lblLicensePaymentAmount.Text = "Payment amount: "
        ' 
        ' lblLicenseHasCustoms
        ' 
        lblLicenseHasCustoms.AutoSize = True
        lblLicenseHasCustoms.Location = New Point(15, 105)
        lblLicenseHasCustoms.Name = "lblLicenseHasCustoms"
        lblLicenseHasCustoms.Size = New Size(86, 15)
        lblLicenseHasCustoms.TabIndex = 5
        lblLicenseHasCustoms.Text = "Has customs?: "
        ' 
        ' lblLicensePlan
        ' 
        lblLicensePlan.AutoSize = True
        lblLicensePlan.Location = New Point(15, 90)
        lblLicensePlan.Name = "lblLicensePlan"
        lblLicensePlan.Size = New Size(78, 15)
        lblLicensePlan.TabIndex = 4
        lblLicensePlan.Text = "License Plan: "
        ' 
        ' lblLicenseNextPayment
        ' 
        lblLicenseNextPayment.AutoSize = True
        lblLicenseNextPayment.Location = New Point(15, 75)
        lblLicenseNextPayment.Name = "lblLicenseNextPayment"
        lblLicenseNextPayment.Size = New Size(88, 15)
        lblLicenseNextPayment.TabIndex = 3
        lblLicenseNextPayment.Text = "Next payment: "
        ' 
        ' lblLicenseLastPayment
        ' 
        lblLicenseLastPayment.AutoSize = True
        lblLicenseLastPayment.Location = New Point(15, 60)
        lblLicenseLastPayment.Name = "lblLicenseLastPayment"
        lblLicenseLastPayment.Size = New Size(84, 15)
        lblLicenseLastPayment.TabIndex = 2
        lblLicenseLastPayment.Text = "Last payment: "
        ' 
        ' lblLicenseEmail
        ' 
        lblLicenseEmail.AutoSize = True
        lblLicenseEmail.Location = New Point(15, 45)
        lblLicenseEmail.Name = "lblLicenseEmail"
        lblLicenseEmail.Size = New Size(47, 15)
        lblLicenseEmail.TabIndex = 1
        lblLicenseEmail.Text = "E-mail: "
        ' 
        ' lblLicenseUsername
        ' 
        lblLicenseUsername.AutoSize = True
        lblLicenseUsername.Location = New Point(15, 30)
        lblLicenseUsername.Name = "lblLicenseUsername"
        lblLicenseUsername.Size = New Size(66, 15)
        lblLicenseUsername.TabIndex = 0
        lblLicenseUsername.Text = "Username: "
        ' 
        ' gbOverwatchInstance
        ' 
        gbOverwatchInstance.Controls.Add(cbGeneralSteamCompatible)
        gbOverwatchInstance.Controls.Add(cbGeneralEnableMultiInstance)
        gbOverwatchInstance.Controls.Add(cbGeneralAutoAttach)
        gbOverwatchInstance.Controls.Add(btnGeneralAttachIt)
        gbOverwatchInstance.Controls.Add(cbGeneralOverwatchInstance)
        gbOverwatchInstance.Controls.Add(lblGeneralOverwatchInstance)
        gbOverwatchInstance.Location = New Point(6, 6)
        gbOverwatchInstance.Name = "gbOverwatchInstance"
        gbOverwatchInstance.Size = New Size(375, 205)
        gbOverwatchInstance.TabIndex = 3
        gbOverwatchInstance.TabStop = False
        gbOverwatchInstance.Text = "Overwatch Instance"
        ' 
        ' cbGeneralSteamCompatible
        ' 
        cbGeneralSteamCompatible.AutoSize = True
        cbGeneralSteamCompatible.Location = New Point(6, 180)
        cbGeneralSteamCompatible.Name = "cbGeneralSteamCompatible"
        cbGeneralSteamCompatible.Size = New Size(122, 19)
        cbGeneralSteamCompatible.TabIndex = 6
        cbGeneralSteamCompatible.Text = "Steam compatible"
        ToolTip1.SetToolTip(cbGeneralSteamCompatible, "Allow detect and attach to Steam lauched game")
        cbGeneralSteamCompatible.UseVisualStyleBackColor = True
        ' 
        ' cbGeneralEnableMultiInstance
        ' 
        cbGeneralEnableMultiInstance.AutoSize = True
        cbGeneralEnableMultiInstance.Location = New Point(228, 180)
        cbGeneralEnableMultiInstance.Name = "cbGeneralEnableMultiInstance"
        cbGeneralEnableMultiInstance.Size = New Size(141, 19)
        cbGeneralEnableMultiInstance.TabIndex = 5
        cbGeneralEnableMultiInstance.Text = "Enable multi-instance"
        ToolTip1.SetToolTip(cbGeneralEnableMultiInstance, "Allows attach to multiple instances of the game" & vbCrLf & "This works like fucking shit, not recomended.")
        cbGeneralEnableMultiInstance.UseVisualStyleBackColor = True
        ' 
        ' cbGeneralAutoAttach
        ' 
        cbGeneralAutoAttach.AutoSize = True
        cbGeneralAutoAttach.Checked = True
        cbGeneralAutoAttach.CheckState = CheckState.Checked
        cbGeneralAutoAttach.Location = New Point(212, 110)
        cbGeneralAutoAttach.Name = "cbGeneralAutoAttach"
        cbGeneralAutoAttach.Size = New Size(90, 19)
        cbGeneralAutoAttach.TabIndex = 4
        cbGeneralAutoAttach.Text = "Auto-attach"
        ToolTip1.SetToolTip(cbGeneralAutoAttach, "Allows ZZaci0 get on your game everytime it cans" & vbCrLf)
        cbGeneralAutoAttach.UseVisualStyleBackColor = True
        ' 
        ' btnGeneralAttachIt
        ' 
        btnGeneralAttachIt.Cursor = Cursors.Hand
        btnGeneralAttachIt.Location = New Point(73, 107)
        btnGeneralAttachIt.Name = "btnGeneralAttachIt"
        btnGeneralAttachIt.Size = New Size(111, 23)
        btnGeneralAttachIt.TabIndex = 0
        btnGeneralAttachIt.Text = "attach it"
        ToolTip1.SetToolTip(btnGeneralAttachIt, "Let the ZZaci0 get on your game")
        btnGeneralAttachIt.UseVisualStyleBackColor = True
        ' 
        ' cbGeneralOverwatchInstance
        ' 
        cbGeneralOverwatchInstance.FormattingEnabled = True
        cbGeneralOverwatchInstance.Items.AddRange(New Object() {"Overwatch", "Overwatch Application"})
        cbGeneralOverwatchInstance.Location = New Point(73, 78)
        cbGeneralOverwatchInstance.Name = "cbGeneralOverwatchInstance"
        cbGeneralOverwatchInstance.Size = New Size(229, 23)
        cbGeneralOverwatchInstance.TabIndex = 1
        cbGeneralOverwatchInstance.Text = "Overwatch (auto-detect)"
        ' 
        ' lblGeneralOverwatchInstance
        ' 
        lblGeneralOverwatchInstance.AutoSize = True
        lblGeneralOverwatchInstance.Location = New Point(132, 60)
        lblGeneralOverwatchInstance.Name = "lblGeneralOverwatchInstance"
        lblGeneralOverwatchInstance.Size = New Size(111, 15)
        lblGeneralOverwatchInstance.TabIndex = 2
        lblGeneralOverwatchInstance.Text = "Overwatch Instance"
        ' 
        ' gbGeneralFastClientOptions
        ' 
        gbGeneralFastClientOptions.Controls.Add(CheckBox8)
        gbGeneralFastClientOptions.Controls.Add(CheckBox7)
        gbGeneralFastClientOptions.Controls.Add(CheckBox6)
        gbGeneralFastClientOptions.Controls.Add(CheckBox5)
        gbGeneralFastClientOptions.Controls.Add(cbGeneralPanicButtonPoliteQuits)
        gbGeneralFastClientOptions.Controls.Add(cbGeneralEnableTelemetry)
        gbGeneralFastClientOptions.Controls.Add(cbGeneralAlwaysVisible)
        gbGeneralFastClientOptions.Controls.Add(cbGeneralHideOnWindowsSwitch)
        gbGeneralFastClientOptions.Controls.Add(cbGeneralHideFromTaskbar)
        gbGeneralFastClientOptions.Controls.Add(cbGeneralStreamerMode)
        gbGeneralFastClientOptions.Controls.Add(cbGeneralHideFromCapture)
        gbGeneralFastClientOptions.Controls.Add(cbGeneralShowHUDInGame)
        gbGeneralFastClientOptions.Controls.Add(cbGeneralDeactivateIfSpectatorJoins)
        gbGeneralFastClientOptions.Location = New Point(6, 217)
        gbGeneralFastClientOptions.Name = "gbGeneralFastClientOptions"
        gbGeneralFastClientOptions.Size = New Size(740, 128)
        gbGeneralFastClientOptions.TabIndex = 0
        gbGeneralFastClientOptions.TabStop = False
        gbGeneralFastClientOptions.Text = "Fast Client options"
        ' 
        ' CheckBox8
        ' 
        CheckBox8.AutoSize = True
        CheckBox8.Location = New Point(581, 97)
        CheckBox8.Name = "CheckBox8"
        CheckBox8.Size = New Size(101, 19)
        CheckBox8.TabIndex = 14
        CheckBox8.Text = "TheAI Enabled"
        ToolTip1.SetToolTip(CheckBox8, "Fasly enable/disable the module")
        CheckBox8.UseVisualStyleBackColor = True
        ' 
        ' CheckBox7
        ' 
        CheckBox7.AutoSize = True
        CheckBox7.Checked = True
        CheckBox7.CheckState = CheckState.Checked
        CheckBox7.Location = New Point(581, 72)
        CheckBox7.Name = "CheckBox7"
        CheckBox7.Size = New Size(104, 19)
        CheckBox7.TabIndex = 13
        CheckBox7.Text = "CoolD Enabled"
        ToolTip1.SetToolTip(CheckBox7, "Fasly enable/disable the module")
        CheckBox7.UseVisualStyleBackColor = True
        ' 
        ' CheckBox6
        ' 
        CheckBox6.AutoSize = True
        CheckBox6.Location = New Point(581, 47)
        CheckBox6.Name = "CheckBox6"
        CheckBox6.Size = New Size(119, 19)
        CheckBox6.TabIndex = 12
        CheckBox6.Text = "Wallhack Enabled"
        ToolTip1.SetToolTip(CheckBox6, "Fasly enable/disable the module")
        CheckBox6.UseVisualStyleBackColor = True
        ' 
        ' CheckBox5
        ' 
        CheckBox5.AutoSize = True
        CheckBox5.Checked = True
        CheckBox5.CheckState = CheckState.Checked
        CheckBox5.Location = New Point(581, 22)
        CheckBox5.Name = "CheckBox5"
        CheckBox5.Size = New Size(111, 19)
        CheckBox5.TabIndex = 11
        CheckBox5.Text = "Aimbot enabled"
        ToolTip1.SetToolTip(CheckBox5, "Fasly enable/disable the module")
        CheckBox5.UseVisualStyleBackColor = True
        ' 
        ' cbGeneralPanicButtonPoliteQuits
        ' 
        cbGeneralPanicButtonPoliteQuits.AutoSize = True
        cbGeneralPanicButtonPoliteQuits.Location = New Point(353, 80)
        cbGeneralPanicButtonPoliteQuits.Name = "cbGeneralPanicButtonPoliteQuits"
        cbGeneralPanicButtonPoliteQuits.Size = New Size(156, 19)
        cbGeneralPanicButtonPoliteQuits.TabIndex = 10
        cbGeneralPanicButtonPoliteQuits.Text = "Panic button polite quits"
        ToolTip1.SetToolTip(cbGeneralPanicButtonPoliteQuits, "ZZaci0 politely stops and leaves")
        cbGeneralPanicButtonPoliteQuits.UseVisualStyleBackColor = True
        ' 
        ' cbGeneralEnableTelemetry
        ' 
        cbGeneralEnableTelemetry.AutoSize = True
        cbGeneralEnableTelemetry.Checked = True
        cbGeneralEnableTelemetry.CheckState = CheckState.Checked
        cbGeneralEnableTelemetry.Enabled = False
        cbGeneralEnableTelemetry.Location = New Point(353, 55)
        cbGeneralEnableTelemetry.Name = "cbGeneralEnableTelemetry"
        cbGeneralEnableTelemetry.Size = New Size(114, 19)
        cbGeneralEnableTelemetry.TabIndex = 9
        cbGeneralEnableTelemetry.Text = "Enable telemetry"
        ToolTip1.SetToolTip(cbGeneralEnableTelemetry, "Send telemetry to ZZaci0 dev team")
        cbGeneralEnableTelemetry.UseVisualStyleBackColor = True
        ' 
        ' cbGeneralAlwaysVisible
        ' 
        cbGeneralAlwaysVisible.AutoSize = True
        cbGeneralAlwaysVisible.Location = New Point(353, 30)
        cbGeneralAlwaysVisible.Name = "cbGeneralAlwaysVisible"
        cbGeneralAlwaysVisible.Size = New Size(99, 19)
        cbGeneralAlwaysVisible.TabIndex = 8
        cbGeneralAlwaysVisible.Text = "Always visible"
        ToolTip1.SetToolTip(cbGeneralAlwaysVisible, "Keep ZZaci0 windows always on top")
        cbGeneralAlwaysVisible.UseVisualStyleBackColor = True
        ' 
        ' cbGeneralHideOnWindowsSwitch
        ' 
        cbGeneralHideOnWindowsSwitch.AutoSize = True
        cbGeneralHideOnWindowsSwitch.Location = New Point(192, 80)
        cbGeneralHideOnWindowsSwitch.Name = "cbGeneralHideOnWindowsSwitch"
        cbGeneralHideOnWindowsSwitch.Size = New Size(155, 19)
        cbGeneralHideOnWindowsSwitch.TabIndex = 7
        cbGeneralHideOnWindowsSwitch.Text = "Hide on windows switch"
        ToolTip1.SetToolTip(cbGeneralHideOnWindowsSwitch, "Hide ZZaci0 from appearing when using ALT+TAB")
        cbGeneralHideOnWindowsSwitch.UseVisualStyleBackColor = True
        ' 
        ' cbGeneralHideFromTaskbar
        ' 
        cbGeneralHideFromTaskbar.AutoSize = True
        cbGeneralHideFromTaskbar.Checked = True
        cbGeneralHideFromTaskbar.CheckState = CheckState.Checked
        cbGeneralHideFromTaskbar.Location = New Point(192, 55)
        cbGeneralHideFromTaskbar.Name = "cbGeneralHideFromTaskbar"
        cbGeneralHideFromTaskbar.Size = New Size(122, 19)
        cbGeneralHideFromTaskbar.TabIndex = 6
        cbGeneralHideFromTaskbar.Text = "Hide from Taskbar"
        ToolTip1.SetToolTip(cbGeneralHideFromTaskbar, "Hides ZZaci0 from appearing in the taskbar")
        cbGeneralHideFromTaskbar.UseVisualStyleBackColor = True
        ' 
        ' cbGeneralStreamerMode
        ' 
        cbGeneralStreamerMode.AutoSize = True
        cbGeneralStreamerMode.Location = New Point(192, 30)
        cbGeneralStreamerMode.Name = "cbGeneralStreamerMode"
        cbGeneralStreamerMode.Size = New Size(107, 19)
        cbGeneralStreamerMode.TabIndex = 5
        cbGeneralStreamerMode.Text = "Streamer Mode"
        ToolTip1.SetToolTip(cbGeneralStreamerMode, "Hide stuff from HUD and client windows")
        cbGeneralStreamerMode.UseVisualStyleBackColor = True
        ' 
        ' cbGeneralHideFromCapture
        ' 
        cbGeneralHideFromCapture.AutoSize = True
        cbGeneralHideFromCapture.Location = New Point(15, 80)
        cbGeneralHideFromCapture.Name = "cbGeneralHideFromCapture"
        cbGeneralHideFromCapture.Size = New Size(123, 19)
        cbGeneralHideFromCapture.TabIndex = 4
        cbGeneralHideFromCapture.Text = "Hide from capture"
        ToolTip1.SetToolTip(cbGeneralHideFromCapture, "Prevents the client to be listed on capture software, like OBS or Windows Screenshots")
        cbGeneralHideFromCapture.UseVisualStyleBackColor = True
        ' 
        ' cbGeneralShowHUDInGame
        ' 
        cbGeneralShowHUDInGame.AutoSize = True
        cbGeneralShowHUDInGame.Location = New Point(15, 55)
        cbGeneralShowHUDInGame.Name = "cbGeneralShowHUDInGame"
        cbGeneralShowHUDInGame.Size = New Size(131, 19)
        cbGeneralShowHUDInGame.TabIndex = 3
        cbGeneralShowHUDInGame.Text = "Show HUD in-game"
        ToolTip1.SetToolTip(cbGeneralShowHUDInGame, "Show the HUD, and every module that has an HUD")
        cbGeneralShowHUDInGame.UseVisualStyleBackColor = True
        ' 
        ' cbGeneralDeactivateIfSpectatorJoins
        ' 
        cbGeneralDeactivateIfSpectatorJoins.AutoSize = True
        cbGeneralDeactivateIfSpectatorJoins.Checked = True
        cbGeneralDeactivateIfSpectatorJoins.CheckState = CheckState.Checked
        cbGeneralDeactivateIfSpectatorJoins.Location = New Point(15, 30)
        cbGeneralDeactivateIfSpectatorJoins.Name = "cbGeneralDeactivateIfSpectatorJoins"
        cbGeneralDeactivateIfSpectatorJoins.Size = New Size(171, 19)
        cbGeneralDeactivateIfSpectatorJoins.TabIndex = 2
        cbGeneralDeactivateIfSpectatorJoins.Text = "Deactivate if spectator joins"
        ToolTip1.SetToolTip(cbGeneralDeactivateIfSpectatorJoins, "If a player starts observing, disable all stuff")
        cbGeneralDeactivateIfSpectatorJoins.UseVisualStyleBackColor = True
        ' 
        ' TabPageTheBasics
        ' 
        TabPageTheBasics.Controls.Add(HScrollBar1)
        TabPageTheBasics.Controls.Add(gbWallHack)
        TabPageTheBasics.Controls.Add(gbAimbot)
        TabPageTheBasics.Location = New Point(4, 24)
        TabPageTheBasics.Name = "TabPageTheBasics"
        TabPageTheBasics.Padding = New Padding(3)
        TabPageTheBasics.Size = New Size(752, 351)
        TabPageTheBasics.TabIndex = 1
        TabPageTheBasics.Text = "The Basics"
        TabPageTheBasics.UseVisualStyleBackColor = True
        ' 
        ' HScrollBar1
        ' 
        HScrollBar1.LargeChange = 11
        HScrollBar1.Location = New Point(0, 334)
        HScrollBar1.Maximum = 25
        HScrollBar1.Name = "HScrollBar1"
        HScrollBar1.Size = New Size(752, 17)
        HScrollBar1.TabIndex = 2
        ' 
        ' gbWallHack
        ' 
        gbWallHack.Controls.Add(CheckBox34)
        gbWallHack.Controls.Add(ComboBox6)
        gbWallHack.Controls.Add(CheckBox33)
        gbWallHack.Controls.Add(CheckBox32)
        gbWallHack.Controls.Add(ComboBox5)
        gbWallHack.Controls.Add(Label6)
        gbWallHack.Controls.Add(NumericUpDown4)
        gbWallHack.Controls.Add(CheckBox9)
        gbWallHack.Controls.Add(CheckBox31)
        gbWallHack.Controls.Add(CheckBox30)
        gbWallHack.Controls.Add(CheckBox29)
        gbWallHack.Controls.Add(CheckBox28)
        gbWallHack.Controls.Add(CheckBox14)
        gbWallHack.Controls.Add(CheckBox12)
        gbWallHack.Controls.Add(Button2)
        gbWallHack.Controls.Add(CheckBox10)
        gbWallHack.Controls.Add(Label5)
        gbWallHack.Controls.Add(CheckBox11)
        gbWallHack.Controls.Add(CheckBox15)
        gbWallHack.Location = New Point(381, 6)
        gbWallHack.Name = "gbWallHack"
        gbWallHack.Size = New Size(365, 325)
        gbWallHack.TabIndex = 1
        gbWallHack.TabStop = False
        gbWallHack.Text = "Wall Hack"
        ' 
        ' CheckBox34
        ' 
        CheckBox34.AutoSize = True
        CheckBox34.Location = New Point(262, 183)
        CheckBox34.Name = "CheckBox34"
        CheckBox34.Size = New Size(85, 19)
        CheckBox34.TabIndex = 42
        CheckBox34.Text = "Auto shoot"
        ToolTip1.SetToolTip(CheckBox34, "Shoot the bish")
        CheckBox34.UseVisualStyleBackColor = True
        ' 
        ' ComboBox6
        ' 
        ComboBox6.FormattingEnabled = True
        ComboBox6.Items.AddRange(New Object() {"Nearest enemy to nearest wall", "Nearest wall", "Nearest enemy", "Nearest to crosshair"})
        ComboBox6.Location = New Point(122, 181)
        ComboBox6.Name = "ComboBox6"
        ComboBox6.Size = New Size(134, 23)
        ComboBox6.TabIndex = 41
        ComboBox6.Text = "Nearest to wall"
        ToolTip1.SetToolTip(ComboBox6, "The crosshair can lock on this part of the body")
        ' 
        ' CheckBox33
        ' 
        CheckBox33.AutoSize = True
        CheckBox33.Location = New Point(15, 183)
        CheckBox33.Name = "CheckBox33"
        CheckBox33.Size = New Size(101, 19)
        CheckBox33.TabIndex = 40
        CheckBox33.Text = "Preaim to wall"
        ToolTip1.SetToolTip(CheckBox33, "Allow aim to lock to walls")
        CheckBox33.UseVisualStyleBackColor = True
        ' 
        ' CheckBox32
        ' 
        CheckBox32.AutoSize = True
        CheckBox32.Location = New Point(15, 122)
        CheckBox32.Name = "CheckBox32"
        CheckBox32.Size = New Size(115, 19)
        CheckBox32.TabIndex = 39
        CheckBox32.Text = "Show hero name"
        ToolTip1.SetToolTip(CheckBox32, "Show the hero name")
        CheckBox32.UseVisualStyleBackColor = True
        ' 
        ' ComboBox5
        ' 
        ComboBox5.FormattingEnabled = True
        ComboBox5.Items.AddRange(New Object() {"Always", "Scoped", "Unscoped"})
        ComboBox5.Location = New Point(106, 41)
        ComboBox5.Name = "ComboBox5"
        ComboBox5.Size = New Size(83, 23)
        ComboBox5.TabIndex = 30
        ComboBox5.Text = "Always"
        ToolTip1.SetToolTip(ComboBox5, "Activates when a certain type of scope is in use")
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(15, 44)
        Label6.Name = "Label6"
        Label6.Size = New Size(49, 15)
        Label6.TabIndex = 29
        Label6.Text = "Enabled"
        ' 
        ' NumericUpDown4
        ' 
        NumericUpDown4.Location = New Point(118, 147)
        NumericUpDown4.Maximum = New Decimal(New Integer() {180, 0, 0, 0})
        NumericUpDown4.Name = "NumericUpDown4"
        NumericUpDown4.Size = New Size(44, 23)
        NumericUpDown4.TabIndex = 29
        NumericUpDown4.Value = New Decimal(New Integer() {120, 0, 0, 0})
        ' 
        ' CheckBox9
        ' 
        CheckBox9.AutoSize = True
        CheckBox9.Checked = True
        CheckBox9.CheckState = CheckState.Checked
        CheckBox9.Location = New Point(15, 148)
        CheckBox9.Name = "CheckBox9"
        CheckBox9.Size = New Size(97, 19)
        CheckBox9.TabIndex = 38
        CheckBox9.Text = "Show on FOV"
        ToolTip1.SetToolTip(CheckBox9, "Set the FOV to show targets")
        CheckBox9.UseVisualStyleBackColor = True
        ' 
        ' CheckBox31
        ' 
        CheckBox31.AutoSize = True
        CheckBox31.Location = New Point(195, 43)
        CheckBox31.Name = "CheckBox31"
        CheckBox31.Size = New Size(147, 19)
        CheckBox31.TabIndex = 37
        CheckBox31.Text = "Disable when widowed"
        ToolTip1.SetToolTip(CheckBox31, "Disable when game is on widowed window")
        CheckBox31.UseVisualStyleBackColor = True
        ' 
        ' CheckBox30
        ' 
        CheckBox30.AutoSize = True
        CheckBox30.Location = New Point(121, 242)
        CheckBox30.Name = "CheckBox30"
        CheckBox30.Size = New Size(171, 19)
        CheckBox30.TabIndex = 36
        CheckBox30.Text = "Separe HUD in second layer"
        ToolTip1.SetToolTip(CheckBox30, "Show HUD in 2nd layer (CPU USAGE!)")
        CheckBox30.UseVisualStyleBackColor = True
        ' 
        ' CheckBox29
        ' 
        CheckBox29.AutoSize = True
        CheckBox29.Location = New Point(137, 97)
        CheckBox29.Name = "CheckBox29"
        CheckBox29.Size = New Size(115, 19)
        CheckBox29.TabIndex = 35
        CheckBox29.Text = "Show nicknames"
        ToolTip1.SetToolTip(CheckBox29, "Show player names")
        CheckBox29.UseVisualStyleBackColor = True
        ' 
        ' CheckBox28
        ' 
        CheckBox28.AutoSize = True
        CheckBox28.Location = New Point(15, 97)
        CheckBox28.Name = "CheckBox28"
        CheckBox28.Size = New Size(116, 19)
        CheckBox28.TabIndex = 34
        CheckBox28.Text = "Show health bars"
        ToolTip1.SetToolTip(CheckBox28, "Show targets healbars")
        CheckBox28.UseVisualStyleBackColor = True
        ' 
        ' CheckBox14
        ' 
        CheckBox14.AutoSize = True
        CheckBox14.Checked = True
        CheckBox14.CheckState = CheckState.Checked
        CheckBox14.Location = New Point(141, 72)
        CheckBox14.Name = "CheckBox14"
        CheckBox14.Size = New Size(130, 19)
        CheckBox14.TabIndex = 33
        CheckBox14.Text = "Show thought walls"
        ToolTip1.SetToolTip(CheckBox14, "Show only thought obstacle elements")
        CheckBox14.UseVisualStyleBackColor = True
        ' 
        ' CheckBox12
        ' 
        CheckBox12.AutoSize = True
        CheckBox12.Checked = True
        CheckBox12.CheckState = CheckState.Checked
        CheckBox12.Location = New Point(15, 72)
        CheckBox12.Name = "CheckBox12"
        CheckBox12.Size = New Size(120, 19)
        CheckBox12.TabIndex = 32
        CheckBox12.Text = "Show on hitboxes"
        ToolTip1.SetToolTip(CheckBox12, "Show targets outlines")
        CheckBox12.UseVisualStyleBackColor = True
        ' 
        ' Button2
        ' 
        Button2.Cursor = Cursors.Hand
        Button2.Location = New Point(161, 289)
        Button2.Name = "Button2"
        Button2.Size = New Size(185, 30)
        Button2.TabIndex = 28
        Button2.Text = "SUPR"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' CheckBox10
        ' 
        CheckBox10.AutoSize = True
        CheckBox10.Checked = True
        CheckBox10.CheckState = CheckState.Checked
        CheckBox10.Location = New Point(20, 267)
        CheckBox10.Name = "CheckBox10"
        CheckBox10.Size = New Size(109, 19)
        CheckBox10.TabIndex = 30
        CheckBox10.Text = "Prevent capture"
        ToolTip1.SetToolTip(CheckBox10, "Prevent HUD capture")
        CheckBox10.UseVisualStyleBackColor = True
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(161, 271)
        Label5.Name = "Label5"
        Label5.Size = New Size(106, 15)
        Label5.TabIndex = 27
        Label5.Text = "The key/shorcut is "
        ' 
        ' CheckBox11
        ' 
        CheckBox11.AutoSize = True
        CheckBox11.Checked = True
        CheckBox11.CheckState = CheckState.Checked
        CheckBox11.Location = New Point(15, 242)
        CheckBox11.Name = "CheckBox11"
        CheckBox11.Size = New Size(100, 19)
        CheckBox11.TabIndex = 29
        CheckBox11.Text = "Show on HUD"
        ToolTip1.SetToolTip(CheckBox11, "Show module stuff in ZZaci0 HUD")
        CheckBox11.UseVisualStyleBackColor = True
        ' 
        ' CheckBox15
        ' 
        CheckBox15.AutoSize = True
        CheckBox15.Location = New Point(6, 22)
        CheckBox15.Name = "CheckBox15"
        CheckBox15.Size = New Size(68, 19)
        CheckBox15.TabIndex = 3
        CheckBox15.Text = "Enabled"
        ToolTip1.SetToolTip(CheckBox15, "Use this module in-game")
        CheckBox15.UseVisualStyleBackColor = True
        ' 
        ' gbAimbot
        ' 
        gbAimbot.Controls.Add(CheckBox4)
        gbAimbot.Controls.Add(CheckBox3)
        gbAimbot.Controls.Add(Button1)
        gbAimbot.Controls.Add(Label4)
        gbAimbot.Controls.Add(Label3)
        gbAimbot.Controls.Add(ComboBox1)
        gbAimbot.Controls.Add(NumericUpDown3)
        gbAimbot.Controls.Add(CheckBox2)
        gbAimbot.Controls.Add(CheckBox1)
        gbAimbot.Controls.Add(NumericUpDown2)
        gbAimbot.Controls.Add(CheckBox27)
        gbAimbot.Controls.Add(CheckBox26)
        gbAimbot.Controls.Add(CheckBox25)
        gbAimbot.Controls.Add(ComboBox4)
        gbAimbot.Controls.Add(ComboBox3)
        gbAimbot.Controls.Add(CheckBox24)
        gbAimbot.Controls.Add(CheckBox23)
        gbAimbot.Controls.Add(CheckBox22)
        gbAimbot.Controls.Add(CheckBox21)
        gbAimbot.Controls.Add(NumericUpDown1)
        gbAimbot.Controls.Add(CheckBox20)
        gbAimbot.Controls.Add(CheckBox19)
        gbAimbot.Controls.Add(CheckBox18)
        gbAimbot.Controls.Add(CheckBox17)
        gbAimbot.Controls.Add(CheckBox16)
        gbAimbot.Controls.Add(ComboBox2)
        gbAimbot.Controls.Add(Label2)
        gbAimbot.Controls.Add(CheckBox13)
        gbAimbot.Location = New Point(6, 6)
        gbAimbot.Name = "gbAimbot"
        gbAimbot.Size = New Size(365, 325)
        gbAimbot.TabIndex = 0
        gbAimbot.TabStop = False
        gbAimbot.Text = "Aimbot"
        ' 
        ' CheckBox4
        ' 
        CheckBox4.AutoSize = True
        CheckBox4.Checked = True
        CheckBox4.CheckState = CheckState.Checked
        CheckBox4.Location = New Point(236, 211)
        CheckBox4.Name = "CheckBox4"
        CheckBox4.Size = New Size(110, 19)
        CheckBox4.TabIndex = 28
        CheckBox4.Text = "Affects Enemies"
        ToolTip1.SetToolTip(CheckBox4, "Aim and shoot enemies")
        CheckBox4.UseVisualStyleBackColor = True
        ' 
        ' CheckBox3
        ' 
        CheckBox3.AutoSize = True
        CheckBox3.Location = New Point(236, 236)
        CheckBox3.Name = "CheckBox3"
        CheckBox3.Size = New Size(104, 19)
        CheckBox3.TabIndex = 27
        CheckBox3.Text = "Affects Friends"
        ToolTip1.SetToolTip(CheckBox3, "Aim and shoot friends")
        CheckBox3.UseVisualStyleBackColor = True
        ' 
        ' Button1
        ' 
        Button1.Cursor = Cursors.Hand
        Button1.Location = New Point(161, 289)
        Button1.Name = "Button1"
        Button1.Size = New Size(185, 30)
        Button1.TabIndex = 26
        Button1.Text = "INSERT"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(161, 271)
        Label4.Name = "Label4"
        Label4.Size = New Size(106, 15)
        Label4.TabIndex = 25
        Label4.Text = "The key/shorcut is "
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(195, 44)
        Label3.Name = "Label3"
        Label3.Size = New Size(18, 15)
        Label3.TabIndex = 24
        Label3.Text = "to"
        ' 
        ' ComboBox1
        ' 
        ComboBox1.FormattingEnabled = True
        ComboBox1.Items.AddRange(New Object() {"Nearest to crosshair", "Threat", "Whoever (CAUTION!)"})
        ComboBox1.Location = New Point(219, 41)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(125, 23)
        ComboBox1.TabIndex = 23
        ComboBox1.Text = "Nearest to crosshair"
        ToolTip1.SetToolTip(ComboBox1, "Aimbot will lock in the selected to target")
        ' 
        ' NumericUpDown3
        ' 
        NumericUpDown3.Location = New Point(300, 100)
        NumericUpDown3.Name = "NumericUpDown3"
        NumericUpDown3.Size = New Size(44, 23)
        NumericUpDown3.TabIndex = 22
        NumericUpDown3.Value = New Decimal(New Integer() {100, 0, 0, 0})
        ' 
        ' CheckBox2
        ' 
        CheckBox2.AutoSize = True
        CheckBox2.Location = New Point(209, 101)
        CheckBox2.Name = "CheckBox2"
        CheckBox2.Size = New Size(85, 19)
        CheckBox2.TabIndex = 21
        CheckBox2.Text = "Delay (ms) "
        ToolTip1.SetToolTip(CheckBox2, "Add delay to when it starts shooting the target")
        CheckBox2.UseVisualStyleBackColor = True
        ' 
        ' CheckBox1
        ' 
        CheckBox1.AutoSize = True
        CheckBox1.Location = New Point(174, 183)
        CheckBox1.Name = "CheckBox1"
        CheckBox1.Size = New Size(71, 19)
        CheckBox1.TabIndex = 20
        CheckBox1.Text = "Random"
        CheckBox1.UseVisualStyleBackColor = True
        ' 
        ' NumericUpDown2
        ' 
        NumericUpDown2.Location = New Point(124, 182)
        NumericUpDown2.Name = "NumericUpDown2"
        NumericUpDown2.Size = New Size(44, 23)
        NumericUpDown2.TabIndex = 19
        NumericUpDown2.Value = New Decimal(New Integer() {20, 0, 0, 0})
        ' 
        ' CheckBox27
        ' 
        CheckBox27.AutoSize = True
        CheckBox27.Location = New Point(20, 292)
        CheckBox27.Name = "CheckBox27"
        CheckBox27.Size = New Size(78, 19)
        CheckBox27.TabIndex = 18
        CheckBox27.Text = "Show trail"
        ToolTip1.SetToolTip(CheckBox27, "Show a line that keeps an history of aim and shoot events")
        CheckBox27.UseVisualStyleBackColor = True
        ' 
        ' CheckBox26
        ' 
        CheckBox26.AutoSize = True
        CheckBox26.Checked = True
        CheckBox26.CheckState = CheckState.Checked
        CheckBox26.Location = New Point(20, 267)
        CheckBox26.Name = "CheckBox26"
        CheckBox26.Size = New Size(89, 19)
        CheckBox26.TabIndex = 17
        CheckBox26.Text = "Show target"
        ToolTip1.SetToolTip(CheckBox26, "Show current and (probably) next target")
        CheckBox26.UseVisualStyleBackColor = True
        ' 
        ' CheckBox25
        ' 
        CheckBox25.AutoSize = True
        CheckBox25.Checked = True
        CheckBox25.CheckState = CheckState.Checked
        CheckBox25.Location = New Point(15, 242)
        CheckBox25.Name = "CheckBox25"
        CheckBox25.Size = New Size(100, 19)
        CheckBox25.TabIndex = 16
        CheckBox25.Text = "Show on HUD"
        ToolTip1.SetToolTip(CheckBox25, "Show module stuff in ZZaci0 HUD")
        CheckBox25.UseVisualStyleBackColor = True
        ' 
        ' ComboBox4
        ' 
        ComboBox4.FormattingEnabled = True
        ComboBox4.Items.AddRange(New Object() {"Unscoped", "Scoped", "Both"})
        ComboBox4.Location = New Point(106, 99)
        ComboBox4.Name = "ComboBox4"
        ComboBox4.Size = New Size(97, 23)
        ComboBox4.TabIndex = 15
        ComboBox4.Text = "Scoped"
        ToolTip1.SetToolTip(ComboBox4, "Activates when a certain type of scope is in use")
        ' 
        ' ComboBox3
        ' 
        ComboBox3.FormattingEnabled = True
        ComboBox3.Items.AddRange(New Object() {"Unscoped", "Scoped", "Both"})
        ComboBox3.Location = New Point(106, 70)
        ComboBox3.Name = "ComboBox3"
        ComboBox3.Size = New Size(171, 23)
        ComboBox3.TabIndex = 14
        ComboBox3.Text = "Both"
        ToolTip1.SetToolTip(ComboBox3, "Activates when a certain type of scope is in use")
        ' 
        ' CheckBox24
        ' 
        CheckBox24.AutoSize = True
        CheckBox24.Checked = True
        CheckBox24.CheckState = CheckState.Checked
        CheckBox24.Location = New Point(15, 211)
        CheckBox24.Name = "CheckBox24"
        CheckBox24.Size = New Size(104, 19)
        CheckBox24.TabIndex = 13
        CheckBox24.Text = "Visibility check"
        ToolTip1.SetToolTip(CheckBox24, "Allows pre-aim")
        CheckBox24.UseVisualStyleBackColor = True
        ' 
        ' CheckBox23
        ' 
        CheckBox23.AutoSize = True
        CheckBox23.Checked = True
        CheckBox23.CheckState = CheckState.Checked
        CheckBox23.Location = New Point(125, 211)
        CheckBox23.Name = "CheckBox23"
        CheckBox23.Size = New Size(92, 19)
        CheckBox23.TabIndex = 12
        CheckBox23.Text = "Shield check"
        ToolTip1.SetToolTip(CheckBox23, "Don't do stuff if targets is protected by a shield")
        CheckBox23.UseVisualStyleBackColor = True
        ' 
        ' CheckBox22
        ' 
        CheckBox22.AutoSize = True
        CheckBox22.Location = New Point(15, 183)
        CheckBox22.Name = "CheckBox22"
        CheckBox22.Size = New Size(103, 19)
        CheckBox22.TabIndex = 11
        CheckBox22.Text = "Miss Shots (%)"
        ToolTip1.SetToolTip(CheckBox22, "Miss shots in a particular probability")
        CheckBox22.UseVisualStyleBackColor = True
        ' 
        ' CheckBox21
        ' 
        CheckBox21.AutoSize = True
        CheckBox21.Location = New Point(160, 154)
        CheckBox21.Name = "CheckBox21"
        CheckBox21.Size = New Size(71, 19)
        CheckBox21.TabIndex = 10
        CheckBox21.Text = "Random"
        CheckBox21.UseVisualStyleBackColor = True
        ' 
        ' NumericUpDown1
        ' 
        NumericUpDown1.Location = New Point(110, 153)
        NumericUpDown1.Name = "NumericUpDown1"
        NumericUpDown1.Size = New Size(44, 23)
        NumericUpDown1.TabIndex = 9
        NumericUpDown1.Value = New Decimal(New Integer() {50, 0, 0, 0})
        ' 
        ' CheckBox20
        ' 
        CheckBox20.AutoSize = True
        CheckBox20.Checked = True
        CheckBox20.CheckState = CheckState.Checked
        CheckBox20.Location = New Point(15, 154)
        CheckBox20.Name = "CheckBox20"
        CheckBox20.Size = New Size(89, 19)
        CheckBox20.TabIndex = 8
        CheckBox20.Text = "Smooth (%)"
        ToolTip1.SetToolTip(CheckBox20, "Smooth the aim curve")
        CheckBox20.UseVisualStyleBackColor = True
        ' 
        ' CheckBox19
        ' 
        CheckBox19.AutoSize = True
        CheckBox19.Checked = True
        CheckBox19.CheckState = CheckState.Checked
        CheckBox19.Location = New Point(113, 128)
        CheckBox19.Name = "CheckBox19"
        CheckBox19.Size = New Size(102, 19)
        CheckBox19.TabIndex = 7
        CheckBox19.Text = "Ignore Crouch"
        ToolTip1.SetToolTip(CheckBox19, "Allows aimbot when crouching")
        CheckBox19.UseVisualStyleBackColor = True
        ' 
        ' CheckBox18
        ' 
        CheckBox18.AutoSize = True
        CheckBox18.Location = New Point(15, 128)
        CheckBox18.Name = "CheckBox18"
        CheckBox18.Size = New Size(92, 19)
        CheckBox18.TabIndex = 6
        CheckBox18.Text = "Ignore Jump"
        ToolTip1.SetToolTip(CheckBox18, "Allows aimbot when jumping")
        CheckBox18.UseVisualStyleBackColor = True
        ' 
        ' CheckBox17
        ' 
        CheckBox17.AutoSize = True
        CheckBox17.Location = New Point(15, 101)
        CheckBox17.Name = "CheckBox17"
        CheckBox17.Size = New Size(85, 19)
        CheckBox17.TabIndex = 5
        CheckBox17.Text = "Auto shoot"
        CheckBox17.UseVisualStyleBackColor = True
        ' 
        ' CheckBox16
        ' 
        CheckBox16.AutoSize = True
        CheckBox16.Checked = True
        CheckBox16.CheckState = CheckState.Checked
        CheckBox16.Location = New Point(15, 72)
        CheckBox16.Name = "CheckBox16"
        CheckBox16.Size = New Size(65, 19)
        CheckBox16.TabIndex = 4
        CheckBox16.Text = "Aim on"
        CheckBox16.UseVisualStyleBackColor = True
        ' 
        ' ComboBox2
        ' 
        ComboBox2.FormattingEnabled = True
        ComboBox2.Items.AddRange(New Object() {"Head", "Body", "Foot", "Randomize"})
        ComboBox2.Location = New Point(106, 41)
        ComboBox2.Name = "ComboBox2"
        ComboBox2.Size = New Size(83, 23)
        ComboBox2.TabIndex = 3
        ComboBox2.Text = "Head"
        ToolTip1.SetToolTip(ComboBox2, "The crosshair can lock on this part of the body")
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(15, 44)
        Label2.Name = "Label2"
        Label2.Size = New Size(45, 15)
        Label2.TabIndex = 2
        Label2.Text = "Target: "
        ' 
        ' CheckBox13
        ' 
        CheckBox13.AutoSize = True
        CheckBox13.Checked = True
        CheckBox13.CheckState = CheckState.Checked
        CheckBox13.Location = New Point(6, 22)
        CheckBox13.Name = "CheckBox13"
        CheckBox13.Size = New Size(68, 19)
        CheckBox13.TabIndex = 1
        CheckBox13.Text = "Enabled"
        ToolTip1.SetToolTip(CheckBox13, "Use this module in-game")
        CheckBox13.UseVisualStyleBackColor = True
        ' 
        ' TabPageTheAI
        ' 
        TabPageTheAI.Controls.Add(gbModelOptions)
        TabPageTheAI.Controls.Add(GroupBox2)
        TabPageTheAI.Controls.Add(cbTheAiModelSelector)
        TabPageTheAI.Controls.Add(gbModelMessages)
        TabPageTheAI.Controls.Add(gbBasicTweaks)
        TabPageTheAI.Controls.Add(lblTheAiModelInfo)
        TabPageTheAI.Controls.Add(tvModelNodes)
        TabPageTheAI.Location = New Point(4, 24)
        TabPageTheAI.Name = "TabPageTheAI"
        TabPageTheAI.Padding = New Padding(3)
        TabPageTheAI.Size = New Size(752, 351)
        TabPageTheAI.TabIndex = 2
        TabPageTheAI.Text = "The AI"
        TabPageTheAI.UseVisualStyleBackColor = True
        ' 
        ' gbModelOptions
        ' 
        gbModelOptions.Controls.Add(cbTheAiOverrideModelOptions)
        gbModelOptions.Controls.Add(CheckedListBox1)
        gbModelOptions.Enabled = False
        gbModelOptions.Location = New Point(240, 61)
        gbModelOptions.Name = "gbModelOptions"
        gbModelOptions.Size = New Size(222, 163)
        gbModelOptions.TabIndex = 6
        gbModelOptions.TabStop = False
        gbModelOptions.Text = "Model Options"
        ' 
        ' cbTheAiOverrideModelOptions
        ' 
        cbTheAiOverrideModelOptions.AutoSize = True
        cbTheAiOverrideModelOptions.Location = New Point(6, 22)
        cbTheAiOverrideModelOptions.Name = "cbTheAiOverrideModelOptions"
        cbTheAiOverrideModelOptions.Size = New Size(151, 19)
        cbTheAiOverrideModelOptions.TabIndex = 1
        cbTheAiOverrideModelOptions.Text = "Override model options"
        ToolTip1.SetToolTip(cbTheAiOverrideModelOptions, "Allow to enable per-model options." & vbCrLf & "This options are listed below...")
        cbTheAiOverrideModelOptions.UseVisualStyleBackColor = True
        ' 
        ' CheckedListBox1
        ' 
        CheckedListBox1.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        CheckedListBox1.FormattingEnabled = True
        CheckedListBox1.HorizontalScrollbar = True
        CheckedListBox1.Items.AddRange(New Object() {"Try to balance player levels", "Observer doesn't reward/death", "Do not save record (Storage usage)"})
        CheckedListBox1.Location = New Point(6, 45)
        CheckedListBox1.Name = "CheckedListBox1"
        CheckedListBox1.Size = New Size(210, 112)
        CheckedListBox1.TabIndex = 0
        ' 
        ' GroupBox2
        ' 
        GroupBox2.Controls.Add(btnTheAiReload)
        GroupBox2.Controls.Add(btnTheAiStop)
        GroupBox2.Controls.Add(btnTheAiLoad)
        GroupBox2.Controls.Add(btnTheAiStart)
        GroupBox2.Location = New Point(6, 0)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(456, 55)
        GroupBox2.TabIndex = 5
        GroupBox2.TabStop = False
        ' 
        ' btnTheAiReload
        ' 
        btnTheAiReload.Cursor = Cursors.Hand
        btnTheAiReload.Enabled = False
        btnTheAiReload.Location = New Point(375, 19)
        btnTheAiReload.Name = "btnTheAiReload"
        btnTheAiReload.Size = New Size(75, 23)
        btnTheAiReload.TabIndex = 2
        btnTheAiReload.Text = "RELOAD"
        ToolTip1.SetToolTip(btnTheAiReload, "Reload the model from disk")
        btnTheAiReload.UseVisualStyleBackColor = True
        ' 
        ' btnTheAiStop
        ' 
        btnTheAiStop.Cursor = Cursors.Hand
        btnTheAiStop.Enabled = False
        btnTheAiStop.Location = New Point(127, 19)
        btnTheAiStop.Name = "btnTheAiStop"
        btnTheAiStop.Size = New Size(121, 23)
        btnTheAiStop.TabIndex = 1
        btnTheAiStop.Text = "STOP"
        ToolTip1.SetToolTip(btnTheAiStop, "Send the model to the bank")
        btnTheAiStop.UseVisualStyleBackColor = True
        ' 
        ' btnTheAiLoad
        ' 
        btnTheAiLoad.Cursor = Cursors.Hand
        btnTheAiLoad.Location = New Point(300, 19)
        btnTheAiLoad.Name = "btnTheAiLoad"
        btnTheAiLoad.Size = New Size(75, 23)
        btnTheAiLoad.TabIndex = 1
        btnTheAiLoad.Text = "LOAD"
        ToolTip1.SetToolTip(btnTheAiLoad, "Load the module into memory")
        btnTheAiLoad.UseVisualStyleBackColor = True
        ' 
        ' btnTheAiStart
        ' 
        btnTheAiStart.Cursor = Cursors.Hand
        btnTheAiStart.Enabled = False
        btnTheAiStart.Location = New Point(6, 19)
        btnTheAiStart.Name = "btnTheAiStart"
        btnTheAiStart.Size = New Size(121, 23)
        btnTheAiStart.TabIndex = 0
        btnTheAiStart.Text = "START"
        ToolTip1.SetToolTip(btnTheAiStart, "Let the model play")
        btnTheAiStart.UseVisualStyleBackColor = True
        ' 
        ' cbTheAiModelSelector
        ' 
        cbTheAiModelSelector.FormattingEnabled = True
        cbTheAiModelSelector.Items.AddRange(New Object() {"Bad Ass Player w/ Pro Plays", "Average Platino Player", "Average Diamante Player", "Average QuickPlay Player", "Tryhard Player (CAUTION!)", "Sweaty Tryhard (CAUTION!)"})
        cbTheAiModelSelector.Location = New Point(468, 6)
        cbTheAiModelSelector.Name = "cbTheAiModelSelector"
        cbTheAiModelSelector.Size = New Size(278, 23)
        cbTheAiModelSelector.TabIndex = 4
        cbTheAiModelSelector.Text = "Bad Ass Player w/ Pro Plays"
        ToolTip1.SetToolTip(cbTheAiModelSelector, "Select the model that will be playing")
        ' 
        ' gbModelMessages
        ' 
        gbModelMessages.Controls.Add(Label1)
        gbModelMessages.Controls.Add(btnTheAiSaveState)
        gbModelMessages.Controls.Add(btnTheAiDispose)
        gbModelMessages.Controls.Add(rtbTheAiMessages)
        gbModelMessages.Location = New Point(6, 230)
        gbModelMessages.Name = "gbModelMessages"
        gbModelMessages.Size = New Size(456, 115)
        gbModelMessages.TabIndex = 3
        gbModelMessages.TabStop = False
        gbModelMessages.Text = "Model messages"
        ' 
        ' Label1
        ' 
        Label1.Anchor = AnchorStyles.Right
        Label1.AutoSize = True
        Label1.Location = New Point(375, 77)
        Label1.Name = "Label1"
        Label1.Size = New Size(55, 30)
        Label1.TabIndex = 4
        Label1.Text = "GPU: 0%" & vbCrLf & "RAM: 0%"
        ' 
        ' btnTheAiSaveState
        ' 
        btnTheAiSaveState.Anchor = AnchorStyles.Right
        btnTheAiSaveState.Cursor = Cursors.Hand
        btnTheAiSaveState.Enabled = False
        btnTheAiSaveState.Location = New Point(375, 51)
        btnTheAiSaveState.Name = "btnTheAiSaveState"
        btnTheAiSaveState.Size = New Size(75, 23)
        btnTheAiSaveState.TabIndex = 3
        btnTheAiSaveState.Text = "SAVE STATE"
        ToolTip1.SetToolTip(btnTheAiSaveState, "Save the model state, with its memories and states")
        btnTheAiSaveState.UseVisualStyleBackColor = True
        ' 
        ' btnTheAiDispose
        ' 
        btnTheAiDispose.Anchor = AnchorStyles.Right
        btnTheAiDispose.Cursor = Cursors.Hand
        btnTheAiDispose.Enabled = False
        btnTheAiDispose.Location = New Point(375, 22)
        btnTheAiDispose.Name = "btnTheAiDispose"
        btnTheAiDispose.Size = New Size(75, 23)
        btnTheAiDispose.TabIndex = 2
        btnTheAiDispose.Text = "DISPOSE"
        ToolTip1.SetToolTip(btnTheAiDispose, "Clean the model memory")
        btnTheAiDispose.UseVisualStyleBackColor = True
        ' 
        ' rtbTheAiMessages
        ' 
        rtbTheAiMessages.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        rtbTheAiMessages.Font = New Font("Segoe UI", 7.25F)
        rtbTheAiMessages.Location = New Point(6, 22)
        rtbTheAiMessages.Name = "rtbTheAiMessages"
        rtbTheAiMessages.ReadOnly = True
        rtbTheAiMessages.Size = New Size(363, 87)
        rtbTheAiMessages.TabIndex = 0
        rtbTheAiMessages.Text = "Model IS NOT loaded. Click the LOAD button to start the model download."
        ' 
        ' gbBasicTweaks
        ' 
        gbBasicTweaks.Controls.Add(cbTheAiStopsWhenModelError)
        gbBasicTweaks.Controls.Add(cbTheAiStopWhenGPURAMUsage)
        gbBasicTweaks.Controls.Add(cbTheAiStopsIfSpectatorJoins)
        gbBasicTweaks.Controls.Add(cbTheAiAutoStartWhenAFK)
        gbBasicTweaks.Controls.Add(cbTheAiStopWhenUserInput)
        gbBasicTweaks.Enabled = False
        gbBasicTweaks.Location = New Point(6, 61)
        gbBasicTweaks.Name = "gbBasicTweaks"
        gbBasicTweaks.Size = New Size(228, 163)
        gbBasicTweaks.TabIndex = 2
        gbBasicTweaks.TabStop = False
        gbBasicTweaks.Text = "AI Options"
        ' 
        ' cbTheAiStopsWhenModelError
        ' 
        cbTheAiStopsWhenModelError.AutoSize = True
        cbTheAiStopsWhenModelError.Location = New Point(15, 130)
        cbTheAiStopsWhenModelError.Name = "cbTheAiStopsWhenModelError"
        cbTheAiStopsWhenModelError.Size = New Size(152, 19)
        cbTheAiStopsWhenModelError.TabIndex = 4
        cbTheAiStopsWhenModelError.Text = "Stops when model error"
        ToolTip1.SetToolTip(cbTheAiStopsWhenModelError, "The model isn't perfect, so kill it when fails")
        cbTheAiStopsWhenModelError.UseVisualStyleBackColor = True
        ' 
        ' cbTheAiStopWhenGPURAMUsage
        ' 
        cbTheAiStopWhenGPURAMUsage.AutoSize = True
        cbTheAiStopWhenGPURAMUsage.Location = New Point(15, 105)
        cbTheAiStopWhenGPURAMUsage.Name = "cbTheAiStopWhenGPURAMUsage"
        cbTheAiStopWhenGPURAMUsage.Size = New Size(206, 19)
        cbTheAiStopWhenGPURAMUsage.TabIndex = 3
        cbTheAiStopWhenGPURAMUsage.Text = "Stop when +40% GPU/RAM usage" & vbCrLf
        ToolTip1.SetToolTip(cbTheAiStopWhenGPURAMUsage, "The model can be hardware hungry, kill the bich when gets fat")
        cbTheAiStopWhenGPURAMUsage.UseVisualStyleBackColor = True
        ' 
        ' cbTheAiStopsIfSpectatorJoins
        ' 
        cbTheAiStopsIfSpectatorJoins.AutoSize = True
        cbTheAiStopsIfSpectatorJoins.Location = New Point(15, 80)
        cbTheAiStopsIfSpectatorJoins.Name = "cbTheAiStopsIfSpectatorJoins"
        cbTheAiStopsIfSpectatorJoins.Size = New Size(140, 19)
        cbTheAiStopsIfSpectatorJoins.TabIndex = 2
        cbTheAiStopsIfSpectatorJoins.Text = "Stop if spectator joins"
        ToolTip1.SetToolTip(cbTheAiStopsIfSpectatorJoins, "Pause the model when a player spectates, and resumes when this fucker leaves")
        cbTheAiStopsIfSpectatorJoins.UseVisualStyleBackColor = True
        ' 
        ' cbTheAiAutoStartWhenAFK
        ' 
        cbTheAiAutoStartWhenAFK.AutoSize = True
        cbTheAiAutoStartWhenAFK.Location = New Point(15, 55)
        cbTheAiAutoStartWhenAFK.Name = "cbTheAiAutoStartWhenAFK"
        cbTheAiAutoStartWhenAFK.Size = New Size(137, 19)
        cbTheAiAutoStartWhenAFK.TabIndex = 1
        cbTheAiAutoStartWhenAFK.Text = "Auto/Start when AFK"
        ToolTip1.SetToolTip(cbTheAiAutoStartWhenAFK, "Let the model play when you don't want")
        cbTheAiAutoStartWhenAFK.UseVisualStyleBackColor = True
        ' 
        ' cbTheAiStopWhenUserInput
        ' 
        cbTheAiStopWhenUserInput.AutoSize = True
        cbTheAiStopWhenUserInput.Location = New Point(15, 30)
        cbTheAiStopWhenUserInput.Name = "cbTheAiStopWhenUserInput"
        cbTheAiStopWhenUserInput.Size = New Size(138, 19)
        cbTheAiStopWhenUserInput.TabIndex = 0
        cbTheAiStopWhenUserInput.Text = "Stop when user input"
        ToolTip1.SetToolTip(cbTheAiStopWhenUserInput, "Pauses the model when the user wants to play")
        cbTheAiStopWhenUserInput.UseVisualStyleBackColor = True
        ' 
        ' lblTheAiModelInfo
        ' 
        lblTheAiModelInfo.Location = New Point(468, 301)
        lblTheAiModelInfo.Name = "lblTheAiModelInfo"
        lblTheAiModelInfo.Size = New Size(278, 47)
        lblTheAiModelInfo.TabIndex = 1
        lblTheAiModelInfo.Text = "Current Model: Bad Ass Player w/ Pro Plays" & vbCrLf & "Size: 17 GB served by ZZaci0 Server 2" & vbCrLf & "By: ZZaci0 (dev.crizacio.com/ZZaci0)"
        ' 
        ' tvModelNodes
        ' 
        tvModelNodes.FullRowSelect = True
        tvModelNodes.Location = New Point(468, 35)
        tvModelNodes.Name = "tvModelNodes"
        TreeNode1.Name = "Nodo12"
        TreeNode1.Text = "Miss shots"
        TreeNode2.Name = "Nodo5"
        TreeNode2.Text = "Aimbot"
        TreeNode3.Name = "Nodo6"
        TreeNode3.Text = "Wallhack"
        TreeNode4.Name = "Nodo13"
        TreeNode4.Text = "Selection"
        TreeNode5.Name = "Nodo14"
        TreeNode5.Text = "Body target"
        TreeNode6.Name = "Nodo7"
        TreeNode6.Text = "Target"
        TreeNode7.Name = "Nodo11"
        TreeNode7.Text = "Hit hunger"
        TreeNode8.Name = "Nodo1"
        TreeNode8.Text = "Aim"
        TreeNode9.Name = "Nodo8"
        TreeNode9.Text = "Positioning"
        TreeNode10.Name = "Nodo9"
        TreeNode10.Text = "Strategy"
        TreeNode11.Name = "Nodo10"
        TreeNode11.Text = "Kill hunger"
        TreeNode12.Name = "Nodo2"
        TreeNode12.Text = "Movement"
        TreeNode13.Name = "Nodo15"
        TreeNode13.Text = "Mind reader"
        TreeNode14.Name = "Nodo16"
        TreeNode14.Text = "Environment"
        TreeNode15.Name = "Nodo17"
        TreeNode15.Text = "Fight reader"
        TreeNode16.Name = "Nodo18"
        TreeNode16.Text = "Ult usage"
        TreeNode17.Name = "Nodo19"
        TreeNode17.Text = "Cooldowns"
        TreeNode18.Name = "Nodo3"
        TreeNode18.Text = "Prophet"
        TreeNode19.Name = "Nodo20"
        TreeNode19.Text = "Conservation"
        TreeNode20.Name = "Nodo21"
        TreeNode20.Text = "Trust"
        TreeNode21.Name = "Nodo22"
        TreeNode21.Text = "Freedom"
        TreeNode22.Name = "Nodo4"
        TreeNode22.Text = "Learning"
        TreeNode23.Name = "Nodo0"
        TreeNode23.Text = "Main Agent"
        TreeNode24.Name = "Nodo24"
        TreeNode24.Text = "Reward and DEATH"
        TreeNode25.Name = "Nodo25"
        TreeNode25.Text = "State"
        TreeNode26.Name = "Nodo26"
        TreeNode26.Text = "Help and Support"
        TreeNode27.Name = "Nodo27"
        TreeNode27.Text = "Records"
        TreeNode28.Name = "Nodo23"
        TreeNode28.Text = "Observer Agent"
        tvModelNodes.Nodes.AddRange(New TreeNode() {TreeNode23, TreeNode28})
        tvModelNodes.Size = New Size(278, 263)
        tvModelNodes.TabIndex = 0
        ' 
        ' TabPageMisc
        ' 
        TabPageMisc.Location = New Point(4, 24)
        TabPageMisc.Name = "TabPageMisc"
        TabPageMisc.Padding = New Padding(3)
        TabPageMisc.Size = New Size(752, 351)
        TabPageMisc.TabIndex = 3
        TabPageMisc.Text = "Mods"
        TabPageMisc.UseVisualStyleBackColor = True
        ' 
        ' TabPageSettings
        ' 
        TabPageSettings.Controls.Add(btnGeneralExport)
        TabPageSettings.Controls.Add(btnGeneralImport)
        TabPageSettings.Location = New Point(4, 24)
        TabPageSettings.Name = "TabPageSettings"
        TabPageSettings.Padding = New Padding(3)
        TabPageSettings.Size = New Size(752, 351)
        TabPageSettings.TabIndex = 4
        TabPageSettings.Text = "Settings"
        TabPageSettings.UseVisualStyleBackColor = True
        ' 
        ' btnGeneralExport
        ' 
        btnGeneralExport.Location = New Point(337, 178)
        btnGeneralExport.Name = "btnGeneralExport"
        btnGeneralExport.Size = New Size(78, 23)
        btnGeneralExport.TabIndex = 8
        btnGeneralExport.Text = "Export >"
        ToolTip1.SetToolTip(btnGeneralExport, "Let's export the current configuration")
        btnGeneralExport.UseVisualStyleBackColor = True
        ' 
        ' btnGeneralImport
        ' 
        btnGeneralImport.Location = New Point(337, 150)
        btnGeneralImport.Name = "btnGeneralImport"
        btnGeneralImport.Size = New Size(78, 23)
        btnGeneralImport.TabIndex = 7
        btnGeneralImport.Text = "< Import"
        ToolTip1.SetToolTip(btnGeneralImport, "Let's import a configuration")
        btnGeneralImport.UseVisualStyleBackColor = True
        ' 
        ' ProgressBar1
        ' 
        ProgressBar1.Location = New Point(12, 53)
        ProgressBar1.Name = "ProgressBar1"
        ProgressBar1.Size = New Size(760, 11)
        ProgressBar1.TabIndex = 4
        ProgressBar1.Value = 50
        ProgressBar1.Visible = False
        ' 
        ' ToolTip1
        ' 
        ToolTip1.AutoPopDelay = 5000
        ToolTip1.InitialDelay = 800
        ToolTip1.IsBalloon = True
        ToolTip1.ReshowDelay = 300
        ToolTip1.ToolTipIcon = ToolTipIcon.Info
        ToolTip1.ToolTipTitle = "ZZaci0 help desk"
        ToolTip1.UseAnimation = False
        ToolTip1.UseFading = False
        ' 
        ' NotifyIcon1
        ' 
        NotifyIcon1.BalloonTipIcon = ToolTipIcon.Info
        NotifyIcon1.Icon = CType(resources.GetObject("NotifyIcon1.Icon"), Icon)
        NotifyIcon1.Text = "ZZaci0 Client"
        NotifyIcon1.Visible = True
        ' 
        ' LinkLabel1
        ' 
        LinkLabel1.AutoSize = True
        LinkLabel1.Cursor = Cursors.Hand
        LinkLabel1.Location = New Point(636, 73)
        LinkLabel1.Name = "LinkLabel1"
        LinkLabel1.Size = New Size(136, 15)
        LinkLabel1.TabIndex = 13
        LinkLabel1.TabStop = True
        LinkLabel1.Text = "dev.crizacio.com/ZZaci0"
        ' 
        ' Timer1
        ' 
        Timer1.Enabled = True
        Timer1.Interval = 3500
        ' 
        ' Principal
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.DarkOrange
        ClientSize = New Size(784, 461)
        Controls.Add(LinkLabel1)
        Controls.Add(ProgressBar1)
        Controls.Add(TabControl1)
        Controls.Add(Panel1)
        FormBorderStyle = FormBorderStyle.None
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        MaximizeBox = False
        Name = "Principal"
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterScreen
        Text = "ZZaci0"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(pbIcon, ComponentModel.ISupportInitialize).EndInit()
        TabControl1.ResumeLayout(False)
        TabPageGeneral.ResumeLayout(False)
        gbLicenseStatus.ResumeLayout(False)
        gbLicenseStatus.PerformLayout()
        gbOverwatchInstance.ResumeLayout(False)
        gbOverwatchInstance.PerformLayout()
        gbGeneralFastClientOptions.ResumeLayout(False)
        gbGeneralFastClientOptions.PerformLayout()
        TabPageTheBasics.ResumeLayout(False)
        gbWallHack.ResumeLayout(False)
        gbWallHack.PerformLayout()
        CType(NumericUpDown4, ComponentModel.ISupportInitialize).EndInit()
        gbAimbot.ResumeLayout(False)
        gbAimbot.PerformLayout()
        CType(NumericUpDown3, ComponentModel.ISupportInitialize).EndInit()
        CType(NumericUpDown2, ComponentModel.ISupportInitialize).EndInit()
        CType(NumericUpDown1, ComponentModel.ISupportInitialize).EndInit()
        TabPageTheAI.ResumeLayout(False)
        gbModelOptions.ResumeLayout(False)
        gbModelOptions.PerformLayout()
        GroupBox2.ResumeLayout(False)
        gbModelMessages.ResumeLayout(False)
        gbModelMessages.PerformLayout()
        gbBasicTweaks.ResumeLayout(False)
        gbBasicTweaks.PerformLayout()
        TabPageSettings.ResumeLayout(False)
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblClose As Label
    Friend WithEvents pbIcon As PictureBox
    Friend WithEvents lblMinimize As Label
    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents TabPageGeneral As TabPage
    Friend WithEvents TabPageTheBasics As TabPage
    Friend WithEvents TabPageTheAI As TabPage
    Friend WithEvents TabPageMisc As TabPage
    Friend WithEvents TabPageSettings As TabPage
    Friend WithEvents gbGeneralFastClientOptions As GroupBox
    Friend WithEvents btnPanicButton As Button
    Friend WithEvents cbGeneralOverwatchInstance As ComboBox
    Friend WithEvents lblGeneralOverwatchInstance As Label
    Friend WithEvents gbOverwatchInstance As GroupBox
    Friend WithEvents btnGeneralAttachIt As Button
    Friend WithEvents cbGeneralAutoAttach As CheckBox
    Friend WithEvents cbGeneralEnableMultiInstance As CheckBox
    Friend WithEvents cbGeneralShowHUDInGame As CheckBox
    Friend WithEvents cbGeneralDeactivateIfSpectatorJoins As CheckBox
    Friend WithEvents cbGeneralHideOnWindowsSwitch As CheckBox
    Friend WithEvents cbGeneralHideFromTaskbar As CheckBox
    Friend WithEvents cbGeneralStreamerMode As CheckBox
    Friend WithEvents cbGeneralHideFromCapture As CheckBox
    Friend WithEvents cbGeneralPanicButtonPoliteQuits As CheckBox
    Friend WithEvents cbGeneralEnableTelemetry As CheckBox
    Friend WithEvents cbGeneralAlwaysVisible As CheckBox
    Friend WithEvents cbGeneralSteamCompatible As CheckBox
    Friend WithEvents ProgressBar1 As ProgressBar
    Friend WithEvents gbLicenseStatus As GroupBox
    Friend WithEvents lblLicenseUsername As Label
    Friend WithEvents lblLicensePlan As Label
    Friend WithEvents lblLicenseNextPayment As Label
    Friend WithEvents lblLicenseLastPayment As Label
    Friend WithEvents lblLicenseEmail As Label
    Friend WithEvents lblLicenseHasCustoms As Label
    Friend WithEvents lblLicensePaymentAmount As Label
    Friend WithEvents lbNeedSupport As LinkLabel
    Friend WithEvents lbRenewLicense As LinkLabel
    Friend WithEvents lbGoToMyAccount As LinkLabel
    Friend WithEvents ToolTip1 As ToolTip
    Friend WithEvents gbWallHack As GroupBox
    Friend WithEvents gbAimbot As GroupBox
    Friend WithEvents HScrollBar1 As HScrollBar
    Friend WithEvents CheckBox15 As CheckBox
    Friend WithEvents CheckBox13 As CheckBox
    Friend WithEvents Label2 As Label
    Friend WithEvents ComboBox2 As ComboBox
    Friend WithEvents CheckBox16 As CheckBox
    Friend WithEvents CheckBox18 As CheckBox
    Friend WithEvents CheckBox17 As CheckBox
    Friend WithEvents CheckBox20 As CheckBox
    Friend WithEvents CheckBox19 As CheckBox
    Friend WithEvents NumericUpDown1 As NumericUpDown
    Friend WithEvents CheckBox21 As CheckBox
    Friend WithEvents CheckBox22 As CheckBox
    Friend WithEvents CheckBox23 As CheckBox
    Friend WithEvents CheckBox24 As CheckBox
    Friend WithEvents ComboBox4 As ComboBox
    Friend WithEvents ComboBox3 As ComboBox
    Friend WithEvents CheckBox26 As CheckBox
    Friend WithEvents CheckBox25 As CheckBox
    Friend WithEvents CheckBox27 As CheckBox
    Friend WithEvents lblLicenseType As Label
    Friend WithEvents lblLicenseExpires As Label
    Friend WithEvents tvModelNodes As TreeView
    Friend WithEvents lblTheAiModelInfo As Label
    Friend WithEvents gbBasicTweaks As GroupBox
    Friend WithEvents gbModelMessages As GroupBox
    Friend WithEvents rtbTheAiMessages As RichTextBox
    Friend WithEvents btnTheAiSaveState As Button
    Friend WithEvents btnTheAiDispose As Button
    Friend WithEvents btnTheAiLoad As Button
    Friend WithEvents cbTheAiModelSelector As ComboBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents btnTheAiReload As Button
    Friend WithEvents btnTheAiStop As Button
    Friend WithEvents btnTheAiStart As Button
    Friend WithEvents cbTheAiStopWhenUserInput As CheckBox
    Friend WithEvents cbTheAiAutoStartWhenAFK As CheckBox
    Friend WithEvents cbTheAiStopsIfSpectatorJoins As CheckBox
    Friend WithEvents cbTheAiStopWhenGPURAMUsage As CheckBox
    Friend WithEvents cbTheAiStopsWhenModelError As CheckBox
    Friend WithEvents gbModelOptions As GroupBox
    Friend WithEvents CheckedListBox1 As CheckedListBox
    Friend WithEvents cbTheAiOverrideModelOptions As CheckBox
    Friend WithEvents Label1 As Label
    Friend WithEvents NumericUpDown2 As NumericUpDown
    Friend WithEvents CheckBox1 As CheckBox
    Friend WithEvents NumericUpDown3 As NumericUpDown
    Friend WithEvents CheckBox2 As CheckBox
    Friend WithEvents Label3 As Label
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Label5 As Label
    Friend WithEvents CheckBox3 As CheckBox
    Friend WithEvents CheckBox4 As CheckBox
    Friend WithEvents NotifyIcon1 As NotifyIcon
    Friend WithEvents CheckBox8 As CheckBox
    Friend WithEvents CheckBox7 As CheckBox
    Friend WithEvents CheckBox6 As CheckBox
    Friend WithEvents CheckBox5 As CheckBox
    Friend WithEvents LinkLabel1 As LinkLabel
    Friend WithEvents lblCurrentOnlineUsers As Label
    Friend WithEvents CheckBox10 As CheckBox
    Friend WithEvents CheckBox11 As CheckBox
    Friend WithEvents CheckBox14 As CheckBox
    Friend WithEvents CheckBox12 As CheckBox
    Friend WithEvents CheckBox29 As CheckBox
    Friend WithEvents CheckBox28 As CheckBox
    Friend WithEvents CheckBox30 As CheckBox
    Friend WithEvents CheckBox31 As CheckBox
    Friend WithEvents NumericUpDown4 As NumericUpDown
    Friend WithEvents CheckBox9 As CheckBox
    Friend WithEvents ComboBox5 As ComboBox
    Friend WithEvents Label6 As Label
    Friend WithEvents CheckBox32 As CheckBox
    Friend WithEvents CheckBox33 As CheckBox
    Friend WithEvents CheckBox34 As CheckBox
    Friend WithEvents ComboBox6 As ComboBox
    Friend WithEvents Timer1 As Timer
    Friend WithEvents btnGeneralExport As Button
    Friend WithEvents btnGeneralImport As Button

End Class
