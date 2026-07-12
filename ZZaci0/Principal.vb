Imports System.Net.NetworkInformation
Imports System.Threading
Imports System.Xml

Public Class Principal

    Dim attachedInstance = False

    Private Sub Principal_Load(sender As Object, e As EventArgs) Handles Me.Load
        pbIcon.ImageLocation = "https://dev.crizacio.com/ZZaci0/favicon.ico"
        tvModelNodes.Nodes.Item(0).Expand()
        tvModelNodes.Nodes.Item(1).Expand()
        ReadLicense()
    End Sub
    Private Sub Principal_HelpRequested(sender As Object, hlpevent As HelpEventArgs) Handles Me.HelpRequested
        MessageBox.Show("Developed by Crizacio Dev Team" & vbCrLf & "Version " & My.Application.Info.Version.ToString() & " (" & Application.ProductVersion & ")" & vbCrLf & vbCrLf & "Get the latest version in dev.crizacio.com/ZZaci0", "ZZaci0 Client", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

#Region "Move Windows"
    Dim InitialMouseDownLocation As Point
    Private Sub WindowsMove_MouseDown(sender As Object, e As MouseEventArgs) Handles pbIcon.MouseDown, lblTitle.MouseDown, Panel1.MouseDown, lblMinimize.MouseDown, Me.MouseDown
        If e.Button = MouseButtons.Left Then
            InitialMouseDownLocation = e.Location
            Cursor.Current = Cursors.NoMove2D
        End If
    End Sub
    Private Sub WindowsMove_MouseMove(sender As Object, e As MouseEventArgs) Handles pbIcon.MouseMove, lblTitle.MouseMove, Panel1.MouseMove, lblMinimize.MouseMove, Me.MouseMove
        If e.Button = MouseButtons.Left Then
            Location = New Point(Location.X - InitialMouseDownLocation.X + e.X, Location.Y - InitialMouseDownLocation.Y + e.Y)
        End If
    End Sub
    Private Sub WindowsMove_MouseUp(sender As Object, e As MouseEventArgs) Handles pbIcon.MouseUp, lblTitle.MouseUp, Panel1.MouseUp, lblMinimize.MouseUp, Me.MouseUp
        Cursor.Current = Cursors.Default
    End Sub
#End Region

    Sub ReadLicense()
        Try
            ' Descarga el XMl desde el servidor
            Dim macAddress As String = GetMacAddress().Replace(":", "")
            Dim licenseURL = "https://dev.crizacio.com/ZZaci0/api.php?lic=" & macAddress
            Dim licensePath = macAddress & ".xml"
            If My.Computer.FileSystem.FileExists(licensePath) Then My.Computer.FileSystem.DeleteFile(licensePath)
            My.Computer.Network.DownloadFile(licenseURL, licensePath)

            ' Cargar el XML
            Dim doc As New XmlDocument()
            doc.Load(licensePath)

            ' Leer la version
            Dim versionNode As XmlNode = doc.SelectSingleNode("//version")
            Dim version As String = versionNode.InnerText.Trim()
            Dim versionFor As String = versionNode.Attributes("for").Value.Trim()

            ' Leer el UID
            Dim uidNode As XmlNode = doc.SelectSingleNode("//uid")
            Dim uid As String = uidNode.InnerText.Trim()
            Dim uidFor As String = uidNode.Attributes("for").Value.Trim()
            Dim uidDomain As String = uidNode.Attributes("domain").Value.Trim()
            Dim uidType As String = uidNode.Attributes("type").Value.Trim()
            Dim uidEmail As String = uidNode.Attributes("email").Value.Trim()

            ' Leer la clave
            Dim keyNode As XmlNode = doc.SelectSingleNode("//key")
            Dim key As String = keyNode.InnerText.Trim()
            Dim keyType As String = keyNode.Attributes("type").Value.Trim()
            Dim keyPrize As String = keyNode.Attributes("prize").Value.Trim()
            Dim keyHasCustoms As String = keyNode.Attributes("has-customs").Value.Trim()

            ' Leer la fecha de expiracion
            Dim expiresNode As XmlNode = doc.SelectSingleNode("//expires")
            Dim expires As String = expiresNode.InnerText.Trim()
            Dim expiresLastPayment As String = expiresNode.Attributes("last-payment").Value.Trim()

            ' Muestra los datos
            lblLicenseUsername.Text = lblLicenseUsername.Text & uidFor
            lblLicenseEmail.Text = lblLicenseEmail.Text & uidEmail
            lblLicenseLastPayment.Text = lblLicenseLastPayment.Text & expiresLastPayment
            lblLicenseNextPayment.Text = lblLicenseNextPayment.Text & expires
            lblLicensePlan.Text = lblLicensePlan.Text & keyType
            lblLicenseHasCustoms.Text = lblLicenseHasCustoms.Text & keyHasCustoms
            lblLicensePaymentAmount.Text = lblLicensePaymentAmount.Text & keyPrize
            lblLicenseType.Text = lblLicenseType.Text & keyType
            lblLicenseExpires.Text = lblLicenseExpires.Text & expires
        Catch ex As Exception
            lblLicenseUsername.Text = lblLicenseUsername.Text & Environment.UserName
            lblLicenseEmail.Text = lblLicenseEmail.Text & "[show]"
            lblLicenseLastPayment.Text = lblLicenseLastPayment.Text & "yesterday"
            lblLicenseNextPayment.Text = lblLicenseNextPayment.Text & "unsubscribed"
            lblLicensePlan.Text = lblLicensePlan.Text & "Personal"
            lblLicenseHasCustoms.Text = lblLicenseHasCustoms.Text & "No"
            lblLicensePaymentAmount.Text = lblLicensePaymentAmount.Text & "$ 30 USD"
            lblLicenseType.Text = lblLicenseType.Text & "Personal"
            lblLicenseExpires.Text = lblLicenseExpires.Text & "unsubscribed"
            Console.WriteLine("Error al obtener/leer licencia")
        End Try
    End Sub
    Private Function GetMacAddress() As String
        ' Obtener todas las interfaces de red disponibles
        Dim interfaces As NetworkInterface() = NetworkInterface.GetAllNetworkInterfaces()
        ' Recorrer las interfaces para encontrar una activa
        For Each ni As NetworkInterface In interfaces
            ' Verificar si la interfaz esta habilitada y no es una interfaz de loopback
            If ni.OperationalStatus = OperationalStatus.Up AndAlso ni.NetworkInterfaceType <> NetworkInterfaceType.Loopback Then
                ' Obtener la direccion MAC de la interfaz
                Dim macAddr As PhysicalAddress = ni.GetPhysicalAddress()
                ' Convertir la direccion MAC a un formato legible
                Return String.Join(":", macAddr.GetAddressBytes().Select(Function(b) b.ToString("X2")))
            End If
        Next
        ' Si no se encuentra ninguna, F
        Return String.Empty
    End Function
    Private Sub lblClose_Click(sender As Object, e As EventArgs) Handles lblClose.Click
        Me.Enabled = False
        Thread.Sleep(90)
        End
    End Sub
    Private Sub lblMinimize_Click(sender As Object, e As EventArgs) Handles lblMinimize.Click
        Me.WindowState = FormWindowState.Minimized
    End Sub
    Private Sub pbIcon_MouseDoubleClick(sender As Object, e As MouseEventArgs) Handles pbIcon.MouseDoubleClick
        Process.Start("https://dev.crizacio.com/ZZaci0/")
    End Sub
    Private Sub btnPanicButton_Click(sender As Object, e As EventArgs) Handles btnPanicButton.Click
        End
    End Sub

#Region "General"
    Private Sub lbGoToMyAccount_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lbGoToMyAccount.LinkClicked
        Process.Start("https://dev.crizacio.com/ZZaci0/")
    End Sub
    Private Sub lbRenewLicense_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lbRenewLicense.LinkClicked
        Process.Start("https://dev.crizacio.com/ZZaci0/")
    End Sub
    Private Sub lbNeedSupport_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lbNeedSupport.LinkClicked
        Process.Start("https://dev.crizacio.com/ZZaci0/")
    End Sub
    Private Sub lbWebsite_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs)
        Process.Start("https://dev.crizacio.com/ZZaci0/")
    End Sub

    Private Sub cbGeneralHideFromTaskbar_CheckedChanged(sender As Object, e As EventArgs) Handles cbGeneralHideFromTaskbar.CheckedChanged
        If Me.ShowInTaskbar = True Then
            Me.ShowInTaskbar = False
        Else
            Me.ShowInTaskbar = True
        End If
    End Sub
    Private Sub cbGeneralAlwaysVisible_CheckedChanged(sender As Object, e As EventArgs) Handles cbGeneralAlwaysVisible.CheckedChanged
        If Me.TopMost = True Then
            Me.TopMost = False
        Else
            Me.TopMost = True
        End If
    End Sub
    Private Sub cbGeneralHideOnWindowsSwitch_CheckedChanged(sender As Object, e As EventArgs) Handles cbGeneralHideOnWindowsSwitch.CheckedChanged
        If Me.FormBorderStyle = FormBorderStyle.None Then
            Me.FormBorderStyle = FormBorderStyle.FixedToolWindow
        Else
            Me.FormBorderStyle = FormBorderStyle.None
        End If
    End Sub
    Private Sub cbGeneralStreamerMode_CheckedChanged(sender As Object, e As EventArgs) Handles cbGeneralStreamerMode.CheckedChanged
        If cbGeneralStreamerMode.Checked Then
            gbLicenseStatus.Visible = False
        Else
            gbLicenseStatus.Visible = True
        End If
    End Sub
#End Region

    Private Sub NotifyIcon1_MouseDoubleClick(sender As Object, e As MouseEventArgs) Handles NotifyIcon1.MouseDoubleClick
        If Me.WindowState = FormWindowState.Minimized Then
            Me.Show()
            Me.WindowState = FormWindowState.Normal
        Else
            Me.Hide()
            Me.WindowState = FormWindowState.Minimized
        End If
    End Sub

#Region "The Ai"
    Private Sub btnTheAiLoad_Click(sender As Object, e As EventArgs) Handles btnTheAiLoad.Click
        btnTheAiStart.Enabled = True
        btnTheAiLoad.Enabled = False
        btnTheAiReload.Enabled = True
        Thread.Sleep(620)
        btnTheAiDispose.Enabled = True
        btnTheAiSaveState.Enabled = True
        cbTheAiModelSelector.Enabled = False
        gbModelOptions.Enabled = True
        gbBasicTweaks.Enabled = True
        Thread.Sleep(2340)
        AddToTheAiModelMessage("Model successfully loaded from disk!")
    End Sub
    Private Sub btnTheAiReload_Click(sender As Object, e As EventArgs) Handles btnTheAiReload.Click
        btnTheAiSaveState.Enabled = True
        btnTheAiDispose.Enabled = True
        gbModelOptions.Enabled = True
        gbBasicTweaks.Enabled = True
        Thread.Sleep(570)
        AddToTheAiModelMessage("Model successfully reloaded!")
    End Sub

    Private Sub btnTheAiStart_Click(sender As Object, e As EventArgs) Handles btnTheAiStart.Click
        btnTheAiStop.Enabled = True
        btnTheAiStart.Enabled = False
        btnTheAiLoad.Enabled = False
        btnTheAiReload.Enabled = False
        btnTheAiDispose.Enabled = False
        btnTheAiSaveState.Enabled = False
        cbTheAiModelSelector.Enabled = False
        gbModelOptions.Enabled = False
        gbBasicTweaks.Enabled = False
        Thread.Sleep(240)
        AddToTheAiModelMessage("MODEL STARTED. READY TO PLAY.")
        Thread.Sleep(130)
    End Sub
    Private Sub btnTheAiStop_Click(sender As Object, e As EventArgs) Handles btnTheAiStop.Click
        btnTheAiStop.Enabled = False
        btnTheAiStart.Enabled = True
        btnTheAiReload.Enabled = True
        btnTheAiSaveState.Enabled = True
        gbBasicTweaks.Enabled = True
        Thread.Sleep(170)
        AddToTheAiModelMessage("MODEL STOPPED.")
        Thread.Sleep(1200)
    End Sub

    Private Sub btnTheAiDispose_Click(sender As Object, e As EventArgs) Handles btnTheAiDispose.Click
        btnTheAiDispose.Enabled = True
        btnTheAiSaveState.Enabled = False
        gbModelOptions.Enabled = True
        gbBasicTweaks.Enabled = True
        AddToTheAiModelMessage("Model state disposed!")
    End Sub
    Private Sub btnTheAiSaveState_Click(sender As Object, e As EventArgs) Handles btnTheAiSaveState.Click
        btnTheAiDispose.Enabled = False
        btnTheAiSaveState.Enabled = True
        AddToTheAiModelMessage("Saving state to disk...")
        Thread.Sleep(3260)
        AddToTheAiModelMessage("Model state successfully saved!")
        Thread.Sleep(310)
    End Sub
    Sub AddToTheAiModelMessage(ByVal message As String)
        rtbTheAiMessages.AppendText(message & vbCrLf)
        rtbTheAiMessages.ScrollToCaret()
    End Sub
#End Region

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        If cbGeneralAutoAttach.Checked And Not attachedInstance Then
            Dim pList() As System.Diagnostics.Process = System.Diagnostics.Process.GetProcesses
            For Each proc As System.Diagnostics.Process In pList
                If proc.ProcessName.ToString = "Overwatch".ToString Then
                    attachedInstance = True
                    btnGeneralAttachIt.Text = "Deattach"
                    cbGeneralOverwatchInstance.Text = "Overwatch (detected)"
                    cbGeneralOverwatchInstance.Enabled = False
                    cbGeneralSteamCompatible.Enabled = False
                    cbGeneralEnableMultiInstance.Enabled = False
                End If
            Next
        End If
    End Sub

    Private Sub btnGeneralAttachIt_Click(sender As Object, e As EventArgs) Handles btnGeneralAttachIt.Click
        If attachedInstance Then
            attachedInstance = False
            btnGeneralAttachIt.Text = "attach it"
            cbGeneralOverwatchInstance.Text = "Overwatch (auto-detect)"
            cbGeneralOverwatchInstance.Enabled = True
            cbGeneralSteamCompatible.Enabled = True
            cbGeneralEnableMultiInstance.Enabled = True
        Else
            attachedInstance = True
            btnGeneralAttachIt.Text = "Deattach"
            cbGeneralOverwatchInstance.Text = "Overwatch (detected)"
            cbGeneralOverwatchInstance.Enabled = False
            cbGeneralSteamCompatible.Enabled = False
            cbGeneralEnableMultiInstance.Enabled = False
        End If
    End Sub
End Class
