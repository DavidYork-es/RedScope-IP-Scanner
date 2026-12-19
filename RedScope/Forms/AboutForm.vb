Option Strict On
Option Explicit On

Imports System
Imports System.Drawing
Imports System.Reflection
Imports System.Windows.Forms

Namespace RedScope.Forms
    ''' <summary>
    ''' Ventana de información y uso responsable integrada en el propio ejecutable.
    ''' </summary>
    Public NotInheritable Class AboutForm
        Inherits Form

        Public Sub New()
            Text = Lang.T("about.window")
            StartPosition = FormStartPosition.CenterParent
            FormBorderStyle = FormBorderStyle.FixedDialog
            MaximizeBox = False
            MinimizeBox = False
            ShowInTaskbar = False
            ClientSize = New Size(530, 455)
            BackColor = Color.White
            Font = New Font("Segoe UI", 9.0F)
            Try
                Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath)
            Catch ex As Exception
                ' El diálogo sigue siendo funcional sin icono durante depuración.
            End Try

            Dim header As New Panel With {.Dock = DockStyle.Top, .Height = 92, .BackColor = Color.FromArgb(18, 35, 58)}
            Dim iconPicture As New PictureBox With {
                .Location = New Point(22, 20),
                .Size = New Size(54, 54),
                .SizeMode = PictureBoxSizeMode.Zoom,
                .BackColor = Color.Transparent
            }
            AppIconHelper.AssignTo(iconPicture, 54)
            Dim title As New Label With {
                .Text = "RedScope",
                .Font = New Font("Segoe UI Semibold", 18.0F),
                .ForeColor = Color.White,
                .AutoSize = True,
                .Location = New Point(91, 19)
            }
            Dim version As String = Assembly.GetExecutingAssembly().GetName().Version.ToString()
            Dim versionLabel As New Label With {
                .Text = Lang.T("about.version", version),
                .ForeColor = Color.FromArgb(182, 202, 226),
                .AutoSize = True,
                .Location = New Point(94, 55)
            }
            header.Controls.Add(iconPicture)
            header.Controls.Add(title)
            header.Controls.Add(versionLabel)
            Controls.Add(header)

            Dim description As New Label With {
                .Text = Lang.T("about.description"),
                .ForeColor = Color.FromArgb(45, 58, 75),
                .AutoSize = False,
                .Size = New Size(481, 181),
                .Location = New Point(24, 108)
            }
            Controls.Add(description)

            Dim ownerLabel As New Label With {
                .Text = Lang.T("about.owner"),
                .ForeColor = Color.FromArgb(42, 113, 204),
                .Font = New Font("Segoe UI Semibold", 9.0F),
                .AutoSize = False,
                .Size = New Size(481, 36),
                .Location = New Point(24, 294)
            }
            Controls.Add(ownerLabel)

            Dim warningPanel As New Panel With {
                .Location = New Point(24, 337),
                .Size = New Size(481, 61),
                .BackColor = Color.FromArgb(255, 248, 225)
            }
            Dim warning As New Label With {
                .Text = Lang.T("about.warning"),
                .ForeColor = Color.FromArgb(121, 82, 18),
                .AutoSize = False,
                .Location = New Point(13, 11),
                .Size = New Size(452, 40)
            }
            warningPanel.Controls.Add(warning)
            Controls.Add(warningPanel)

            Dim closeButton As New Button With {
                .Text = Lang.T("action.close"),
                .DialogResult = DialogResult.OK,
                .BackColor = Color.FromArgb(42, 113, 204),
                .ForeColor = Color.White,
                .FlatStyle = FlatStyle.Flat,
                .Size = New Size(105, 34),
                .Location = New Point(400, 411)
            }
            closeButton.FlatAppearance.BorderSize = 0
            Controls.Add(closeButton)
            AcceptButton = closeButton
            CancelButton = closeButton
        End Sub
    End Class
End Namespace
