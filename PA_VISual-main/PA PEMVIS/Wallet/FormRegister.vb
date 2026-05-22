Imports MySqlConnector

Public Class FormRegister

    Private Sub FormRegister_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        txtPassword.PasswordChar = "●"
        txtConfirm.PasswordChar = "●"

        ProgressBar1.Value = 0
        lblStatus.Text = ""

        txtNohp.Mask = "0000000000000"

        AddHandler btnDaftar.Click, AddressOf btnDaftar_Click
        AddHandler btnBack.Click, AddressOf btnBack_Click

    End Sub

    Private Sub chkShow_CheckedChanged(sender As Object, e As EventArgs) Handles chkShow.CheckedChanged

        If chkShow.Checked Then

            txtPassword.PasswordChar = ""
            txtConfirm.PasswordChar = ""

        Else

            txtPassword.PasswordChar = "●"
            txtConfirm.PasswordChar = "●"

        End If

    End Sub

    Private Sub txtPassword_TextChanged(sender As Object, e As EventArgs) Handles txtPassword.TextChanged

        Dim panjang As Integer = txtPassword.TextLength

        If panjang = 0 Then

            ProgressBar1.Value = 0
            lblStatus.Text = ""

        ElseIf panjang <= 4 Then

            ProgressBar1.Value = 25
            lblStatus.Text = "Lemah"
            lblStatus.ForeColor = Color.Red

        ElseIf panjang <= 7 Then

            ProgressBar1.Value = 60
            lblStatus.Text = "Sedang"
            lblStatus.ForeColor = Color.Orange

        Else

            ProgressBar1.Value = 100
            lblStatus.Text = "Kuat"
            lblStatus.ForeColor = Color.Lime

        End If

    End Sub

    Private Sub btnDaftar_Click(sender As Object, e As EventArgs) Handles btnDaftar.Click

        ErrorProvider1.Clear()

        If txtUsername.Text.Trim() = "" Then
            ErrorProvider1.SetError(txtUsername, "Username wajib diisi")
        End If

        If txtPassword.Text.Trim() = "" Then
            ErrorProvider1.SetError(txtPassword, "Password wajib diisi")
        End If

        If txtConfirm.Text.Trim() = "" Then
            ErrorProvider1.SetError(txtConfirm, "Konfirmasi password wajib diisi")
        End If

        If txtNohp.Text.Trim() = "" Then
            ErrorProvider1.SetError(txtNohp, "Nomor HP wajib diisi")
        End If

        If txtUsername.Text.Trim() = "" OrElse
           txtPassword.Text.Trim() = "" OrElse
           txtConfirm.Text.Trim() = "" OrElse
           txtNohp.Text.Trim() = "" Then

            MessageBox.Show("Data belum lengkap!",
                            "Warning",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)

            Exit Sub

        End If

        If txtPassword.Text <> txtConfirm.Text Then

            MessageBox.Show("Password tidak sama!",
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)

            Exit Sub

        End If

        If chkSetuju.Checked = False Then

            MessageBox.Show("Anda harus menyetujui syarat & ketentuan!",
                            "Peringatan",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)

            Exit Sub

        End If

        If Not BukaKoneksi() Then Exit Sub

        Try

            Dim cekCmd As New MySqlCommand(
                "SELECT COUNT(*) FROM users WHERE username = @user OR no_hp = @hp", conn)

            cekCmd.Parameters.AddWithValue("@user", txtUsername.Text.Trim())
            cekCmd.Parameters.AddWithValue("@hp", txtNohp.Text.Trim())

            Dim jumlah As Integer = Convert.ToInt32(cekCmd.ExecuteScalar())

            If jumlah > 0 Then

                MessageBox.Show("Username atau No HP sudah terdaftar!",
                                "Peringatan",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning)

                Exit Sub

            End If

            Dim insertCmd As New MySqlCommand(
                "INSERT INTO users (username, password, no_hp, saldo) " &
                "VALUES (@user, @pass, @hp, 0)", conn)

            insertCmd.Parameters.AddWithValue("@user", txtUsername.Text.Trim())
            insertCmd.Parameters.AddWithValue("@pass", txtPassword.Text.Trim())
            insertCmd.Parameters.AddWithValue("@hp", txtNohp.Text.Trim())

            Dim baris As Integer = insertCmd.ExecuteNonQuery()

            If baris > 0 Then

                MessageBox.Show("Register berhasil! Silakan login.",
                                "Informasi",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information)

                txtUsername.Clear()
                txtPassword.Clear()
                txtConfirm.Clear()
                txtNohp.Clear()

                ProgressBar1.Value = 0
                lblStatus.Text = ""

                FormLogin.Show()
                Me.Hide()

            Else

                MessageBox.Show("Register gagal, coba lagi!",
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error)

            End If

        Catch ex As MySqlException

            MessageBox.Show("MySQL Error saat register: " & ex.Message,
                            "Error Database",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)

        Catch ex As Exception

            MessageBox.Show("Error: " & ex.Message,
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)

        Finally

            TutupKoneksi()

        End Try

    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click

        FormLogin.Show()
        Me.Hide()

    End Sub

    Private Sub btnDaftar_MouseHover(sender As Object, e As EventArgs) Handles btnDaftar.MouseHover
        btnDaftar.BackColor = Color.RoyalBlue
    End Sub

    Private Sub btnDaftar_MouseLeave(sender As Object, e As EventArgs) Handles btnDaftar.MouseLeave
        btnDaftar.BackColor = Color.DodgerBlue
    End Sub

    Private Sub btnBack_MouseHover(sender As Object, e As EventArgs) Handles btnBack.MouseHover
        btnBack.BackColor = Color.MediumPurple
    End Sub

    Private Sub btnBack_MouseLeave(sender As Object, e As EventArgs) Handles btnBack.MouseLeave
        btnBack.BackColor = Color.BlueViolet
    End Sub

    Private Sub pnlSidebar_Paint(sender As Object, e As PaintEventArgs) Handles pnlSidebar.Paint

    End Sub

    Private Sub Label12_Click(sender As Object, e As EventArgs) Handles Label12.Click

    End Sub

End Class