Imports MySqlConnector

Public Class FormLogin

    Private Sub FormLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtPassword.PasswordChar = "*"
    End Sub

    Private Sub chkShow_CheckedChanged(sender As Object, e As EventArgs) Handles chkShow.CheckedChanged

        If chkShow.Checked Then
            txtPassword.PasswordChar = ""
        Else
            txtPassword.PasswordChar = "*"
        End If

    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click

        ErrorProvider1.Clear()

        If txtUsername.Text = "" Then
            ErrorProvider1.SetError(txtUsername, "Username wajib diisi")
        End If

        If txtPassword.Text = "" Then
            ErrorProvider1.SetError(txtPassword, "Password wajib diisi")
        End If

        If txtUsername.Text = "" Or txtPassword.Text = "" Then

            MessageBox.Show("Username dan Password wajib diisi!",
                            "Peringatan",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)

            Exit Sub

        End If

        If Not BukaKoneksi() Then Exit Sub

        Try

            Dim query As String =
                "SELECT id, username, no_hp, saldo FROM users " &
                "WHERE username = @user AND password = @pass LIMIT 1"

            Dim cmd As New MySqlCommand(query, conn)

            cmd.Parameters.AddWithValue("@user", txtUsername.Text.Trim())
            cmd.Parameters.AddWithValue("@pass", txtPassword.Text.Trim())

            Dim dr As MySqlDataReader = cmd.ExecuteReader()

            If dr.Read() Then

                userId = dr.GetInt32("id")
                usernameLogin = dr.GetString("username")
                noHpLogin = dr.GetString("no_hp")
                saldo = dr.GetInt64("saldo")

                dr.Close()

                MessageBox.Show("Login Berhasil! Selamat datang, " & usernameLogin,
                                "Informasi",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information)

                FormDashboard.Show()
                Me.Hide()

            Else

                dr.Close()

                Dim cmdCekUser As New MySqlCommand(
                    "SELECT COUNT(*) FROM users WHERE username = @user", conn)

                cmdCekUser.Parameters.AddWithValue("@user", txtUsername.Text.Trim())

                Dim adaUser As Integer =
                    Convert.ToInt32(cmdCekUser.ExecuteScalar())

                If adaUser = 0 Then

                    MessageBox.Show("Username '" &
                                    txtUsername.Text.Trim() &
                                    "' tidak ditemukan di database!" &
                                    vbCrLf &
                                    "Silakan Register terlebih dahulu.",
                                    "Username Tidak Ada",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error)

                Else

                    MessageBox.Show("Username ditemukan tapi Password salah!" &
                                    vbCrLf &
                                    "Pastikan password sesuai dengan yang didaftarkan.",
                                    "Password Salah",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error)

                End If

            End If

        Catch ex As Exception

            MessageBox.Show("Error: " & ex.Message,
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)

        Finally

            TutupKoneksi()

        End Try

    End Sub

    Private Sub btnRegister_Click(sender As Object, e As EventArgs) Handles btnRegister.Click
        FormRegister.Show()
        Me.Hide()
    End Sub

    Private Sub btnRegister_MouseHover(sender As Object, e As EventArgs) Handles btnRegister.MouseHover
        btnRegister.BackColor = Color.SeaGreen
    End Sub

    Private Sub btnRegister_MouseLeave(sender As Object, e As EventArgs) Handles btnRegister.MouseLeave
        btnRegister.BackColor = Color.MediumSeaGreen
    End Sub

    Private Sub btnLogin_MouseHover(sender As Object, e As EventArgs) Handles btnLogin.MouseHover
        btnLogin.BackColor = Color.RoyalBlue
    End Sub

    Private Sub btnLogin_MouseLeave(sender As Object, e As EventArgs) Handles btnLogin.MouseLeave
        btnLogin.BackColor = Color.DodgerBlue
    End Sub

    Private Sub pnlSidebar_Paint(sender As Object, e As PaintEventArgs) Handles pnlSidebar.Paint

    End Sub

    Private Sub txtUsername_TextChanged(sender As Object, e As EventArgs) Handles txtUsername.TextChanged

    End Sub

End Class