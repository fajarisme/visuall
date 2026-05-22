Imports MySqlConnector

Public Class FormTransfer

    Dim daftarNominal() As Integer = {10000, 50000, 100000}

    Private Sub FormTransfer_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        lblSaldo.Text = "Rp " & saldo.ToString("N0")

        dgvTransfer.ColumnCount = 4
        dgvTransfer.Columns(0).Name = "Tanggal"
        dgvTransfer.Columns(1).Name = "Penerima"
        dgvTransfer.Columns(2).Name = "Nominal"
        dgvTransfer.Columns(3).Name = "Status"

        dgvTransfer.AllowUserToAddRows = False

        MuatRiwayatTransfer()

    End Sub

    Private Sub MuatRiwayatTransfer()

        dgvTransfer.Rows.Clear()

        If Not BukaKoneksi() Then Exit Sub

        Try

            Dim cmd As New MySqlCommand(
                "SELECT created_at, nama_penerima, nominal, status FROM transaksi " &
                "WHERE user_id=@uid AND jenis='TRANSFER' " &
                "ORDER BY created_at DESC LIMIT 50", conn)

            cmd.Parameters.AddWithValue("@uid", userId)

            Dim dr As MySqlDataReader = cmd.ExecuteReader()

            While dr.Read()

                dgvTransfer.Rows.Add(
                    dr.GetDateTime("created_at").ToString("dd/MM/yyyy HH:mm"),
                    If(dr.IsDBNull(dr.GetOrdinal("nama_penerima")),
                    "-",
                    dr.GetString("nama_penerima")),
                    "Rp " & dr.GetInt64("nominal").ToString("N0"),
                    dr.GetString("status"))

            End While

            dr.Close()

        Catch ex As Exception

            MessageBox.Show("Gagal muat riwayat: " & ex.Message)

        Finally

            TutupKoneksi()

        End Try

    End Sub

    Private Sub Btn10_Click(sender As Object, e As EventArgs) Handles btn10.Click

        txtNominalTransfer.Text = daftarNominal(0)

    End Sub

    Private Sub Btn50_Click(sender As Object, e As EventArgs) Handles btn50.Click

        txtNominalTransfer.Text = daftarNominal(1)

    End Sub

    Private Sub Btn100_Click(sender As Object, e As EventArgs) Handles btn100.Click

        txtNominalTransfer.Text = daftarNominal(2)

    End Sub

    Private Sub TxtNoTujuan_TextChanged(sender As Object, e As EventArgs) Handles txtNoTujuan.TextChanged

        txtNamaPenerima.Clear()

        Dim noHp As String = txtNoTujuan.Text.Trim()

        If noHp.Length < 8 Then Exit Sub

        If Not BukaKoneksi() Then Exit Sub

        Try

            Dim cmd As New MySqlCommand(
                "SELECT username FROM users " &
                "WHERE no_hp=@hp AND id<>@uid LIMIT 1", conn)

            cmd.Parameters.AddWithValue("@hp", noHp)
            cmd.Parameters.AddWithValue("@uid", userId)

            Dim result = cmd.ExecuteScalar()

            If result IsNot Nothing Then

                TxtNamaPenerima.Text = result.ToString()

            End If

        Catch

        Finally

            TutupKoneksi()

        End Try

    End Sub

    Private Sub BtnTransfer_Click(sender As Object, e As EventArgs) Handles btnTransfer.Click

        ErrorProvider1.Clear()

        If txtNamaPenerima.Text = "" Then

            ErrorProvider1.SetError(txtNoTujuan,
                                    "Nomor tujuan tidak ditemukan!")

            Exit Sub

        End If

        If txtNominalTransfer.Text = "" Then

            ErrorProvider1.SetError(txtNominalTransfer,
                                    "Masukkan nominal transfer!")

            Exit Sub

        End If

        If txtPassword.Text = "" Then

            ErrorProvider1.SetError(txtPassword,
                                    "Masukkan password!")

            Exit Sub

        End If

        Dim nominal As Long

        If Not Long.TryParse(txtNominalTransfer.Text.Trim(),
                             nominal) Then

            MessageBox.Show("Nominal tidak valid!")

            Exit Sub

        End If

        If nominal < 10000 Then

            MessageBox.Show("Minimal transfer Rp10.000")

            Exit Sub

        End If

        If nominal > saldo Then

            MessageBox.Show(
                "Saldo tidak cukup! Saldo: Rp " &
                saldo.ToString("N0"))

            Exit Sub

        End If

        If Not BukaKoneksi() Then Exit Sub

        Try

            Dim cmdPass As New MySqlCommand(
                "SELECT COUNT(*) FROM users " &
                "WHERE id=@uid AND password=@pass", conn)

            cmdPass.Parameters.AddWithValue("@uid", userId)
            cmdPass.Parameters.AddWithValue("@pass",
                                            txtPassword.Text.Trim())

            If Convert.ToInt32(cmdPass.ExecuteScalar()) = 0 Then

                MessageBox.Show("Password salah!",
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error)

                TutupKoneksi()

                Exit Sub

            End If

            Dim cmdKurang As New MySqlCommand(
                "UPDATE users SET saldo=saldo-@nominal " &
                "WHERE id=@uid", conn)

            cmdKurang.Parameters.AddWithValue("@nominal", nominal)
            cmdKurang.Parameters.AddWithValue("@uid", userId)

            cmdKurang.ExecuteNonQuery()

            Dim cmdTambah As New MySqlCommand(
                "UPDATE users SET saldo=saldo+@nominal " &
                "WHERE no_hp=@hp", conn)

            cmdTambah.Parameters.AddWithValue("@nominal", nominal)
            cmdTambah.Parameters.AddWithValue("@hp",
                                             txtNoTujuan.Text.Trim())

            cmdTambah.ExecuteNonQuery()

            Dim cmdInsert As New MySqlCommand(
                "INSERT INTO transaksi " &
                "(user_id,jenis,nominal,no_tujuan,nama_penerima,catatan,status) " &
                "VALUES (@uid,'TRANSFER',@nominal,@notujuan,@nama,@catatan,'Berhasil')",
                conn)

            cmdInsert.Parameters.AddWithValue("@uid", userId)
            cmdInsert.Parameters.AddWithValue("@nominal", nominal)
            cmdInsert.Parameters.AddWithValue("@notujuan",
                                             txtNoTujuan.Text.Trim())
            cmdInsert.Parameters.AddWithValue("@nama",
                                             txtNamaPenerima.Text)
            cmdInsert.Parameters.AddWithValue("@catatan",
                                             txtCatatan.Text)

            cmdInsert.ExecuteNonQuery()

            saldo -= nominal

            lblSaldo.Text =
                "Rp " & saldo.ToString("N0")

            dgvTransfer.Rows.Add(
                Date.Now.ToString("dd/MM/yyyy HH:mm"),
                txtNamaPenerima.Text,
                "Rp " & nominal.ToString("N0"),
                "Berhasil")

            FormStruk.lblNama.Text =
                txtNamaPenerima.Text

            FormStruk.lblNomor.Text =
                txtNoTujuan.Text.Trim()

            FormStruk.lblWallet.Text =
                "FlowPay"

            FormStruk.lblNominal.Text =
                "Rp " & nominal.ToString("N0")

            FormStruk.lblCatatan.Text =
                If(txtCatatan.Text = "",
                "-",
                txtCatatan.Text)

            Dim tanya As DialogResult = MessageBox.Show(
                "Transfer Rp " &
                nominal.ToString("N0") &
                " ke " &
                txtNamaPenerima.Text &
                " berhasil!" &
                vbCrLf &
                "Saldo sekarang: Rp " &
                saldo.ToString("N0") &
                vbCrLf & vbCrLf &
                "Cetak bukti transfer?",
                "Transfer Berhasil",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information)

            txtNoTujuan.Clear()
            txtNamaPenerima.Clear()
            txtNominalTransfer.Clear()
            txtCatatan.Clear()
            txtPassword.Clear()

            If tanya = DialogResult.Yes Then

                FormStruk.Show()

            End If

        Catch ex As Exception

            MessageBox.Show(
                "Gagal Transfer: " & ex.Message,
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

        Finally

            TutupKoneksi()

        End Try

    End Sub

    Private Sub BtnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click

        FormDashboard.Show()
        Me.Hide()

    End Sub

    Private Sub TxtNamaPenerima_TextChanged(sender As Object, e As EventArgs) Handles txtNamaPenerima.TextChanged

    End Sub

End Class