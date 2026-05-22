Imports MySqlConnector

Public Class FormTopup

    Private Sub FormTopup_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        lblSaldo.Text = "Rp " & saldo.ToString("N0")

        dgvTopup.ColumnCount = 4

        dgvTopup.Columns(0).Name = "Tanggal"
        dgvTopup.Columns(1).Name = "Pembayaran"
        dgvTopup.Columns(2).Name = "Nominal"
        dgvTopup.Columns(3).Name = "Status"

        dtTanggal.Value = Date.Now

        MuatRiwayatTopup()

    End Sub

    Private Sub MuatRiwayatTopup()

        dgvTopup.Rows.Clear()

        If Not BukaKoneksi() Then Exit Sub

        Try

            Dim query As String =
                "SELECT created_at, pembayaran, nominal, status " &
                "FROM transaksi " &
                "WHERE user_id = @uid AND jenis = 'TOPUP' " &
                "ORDER BY created_at DESC LIMIT 50"

            Dim cmd As New MySqlCommand(query, conn)

            cmd.Parameters.AddWithValue("@uid", userId)

            Dim dr As MySqlDataReader = cmd.ExecuteReader()

            While dr.Read()

                dgvTopup.Rows.Add(
                    dr.GetDateTime("created_at").ToString("dd/MM/yyyy HH:mm"),
                    If(dr.IsDBNull(dr.GetOrdinal("pembayaran")),
                    "-",
                    dr.GetString("pembayaran")),
                    "Rp " & dr.GetInt64("nominal").ToString("N0"),
                    dr.GetString("status")
                )

            End While

            dr.Close()

        Catch ex As Exception

            MessageBox.Show("Gagal muat riwayat: " & ex.Message,
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)

        Finally

            TutupKoneksi()

        End Try

    End Sub

    Private Sub btn50_Click(sender As Object, e As EventArgs) Handles btn50.Click

        txtNominal.Text = "50000"

    End Sub

    Private Sub btn100_Click(sender As Object, e As EventArgs) Handles btn100.Click

        txtNominal.Text = "100000"

    End Sub

    Private Sub btn200_Click(sender As Object, e As EventArgs) Handles btn200.Click

        txtNominal.Text = "200000"

    End Sub

    Private Sub btnUpload_Click(sender As Object, e As EventArgs) Handles btnUpload.Click

        OpenFileDialog1.Filter =
            "Image Files|*.jpg;*.jpeg;*.png"

        If OpenFileDialog1.ShowDialog = DialogResult.OK Then

            txtBukti.Text = OpenFileDialog1.FileName

        End If

    End Sub

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click

        Dim pembayaran As String = ""

        If rbIndomaret.Checked Then

            pembayaran = "Indomaret"

        ElseIf rbAlfamidi.Checked Then

            pembayaran = "Alfamidi"

        End If

        SaveFileDialog1.Filter = "Text File|*.txt"

        SaveFileDialog1.FileName =
            "StrukTopup.txt"

        If SaveFileDialog1.ShowDialog = DialogResult.OK Then

            Dim isi As String =
                "===== STRUK TOP UP =====" & vbCrLf &
                "Tanggal : " & dtTanggal.Text & vbCrLf &
                "User : " & usernameLogin & vbCrLf &
                "Nominal : Rp " & txtNominal.Text & vbCrLf &
                "Pembayaran : " & pembayaran

            IO.File.WriteAllText(
                SaveFileDialog1.FileName,
                isi
            )

            MessageBox.Show("Struk berhasil disimpan!",
                            "Informasi",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information)

        End If

    End Sub

    Private Sub btnTopUp_Click(sender As Object, e As EventArgs) Handles btnTopUp.Click

        Dim pembayaran As String = ""

        If rbIndomaret.Checked Then

            pembayaran = "Indomaret"

        ElseIf rbAlfamidi.Checked Then

            pembayaran = "Alfamidi"

        End If

        If pembayaran = "" Then

            MessageBox.Show("Pilih tempat pembayaran!",
                            "Peringatan",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)

            Exit Sub

        End If

        If txtNominal.Text = "" Then

            MessageBox.Show("Masukkan nominal!",
                            "Peringatan",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)

            Exit Sub

        End If

        Dim nominal As Long

        If Not Long.TryParse(txtNominal.Text.Trim(), nominal) Then

            MessageBox.Show("Nominal tidak valid!",
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)

            Exit Sub

        End If

        If nominal < 10000 Then

            MessageBox.Show("Minimal top up Rp10.000",
                            "Peringatan",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)

            Exit Sub

        End If

        If Not BukaKoneksi() Then Exit Sub

        Try

            Dim cmdUpdate As New MySqlCommand(
                "UPDATE users SET saldo = saldo + @nominal WHERE id = @uid",
                conn)

            cmdUpdate.Parameters.AddWithValue("@nominal", nominal)
            cmdUpdate.Parameters.AddWithValue("@uid", userId)

            cmdUpdate.ExecuteNonQuery()

            Dim cmdInsert As New MySqlCommand(
                "INSERT INTO transaksi " &
                "(user_id, jenis, nominal, pembayaran, status) " &
                "VALUES (@uid, 'TOPUP', @nominal, @bayar, 'Berhasil')",
                conn)

            cmdInsert.Parameters.AddWithValue("@uid", userId)
            cmdInsert.Parameters.AddWithValue("@nominal", nominal)
            cmdInsert.Parameters.AddWithValue("@bayar", pembayaran)

            cmdInsert.ExecuteNonQuery()

            saldo += nominal

            lblSaldo.Text =
                "Rp " & saldo.ToString("N0")

            dgvTopup.Rows.Add(
                Date.Now.ToString("dd/MM/yyyy HH:mm"),
                pembayaran,
                "Rp " & nominal.ToString("N0"),
                "Berhasil"
            )

            txtKode.Text =
                "TU-" &
                Date.Now.ToString("yyyyMMddHHmmss") &
                "-" &
                userId.ToString()

            MessageBox.Show(
                "Top Up Rp " &
                nominal.ToString("N0") &
                " berhasil!" &
                vbCrLf &
                "Saldo sekarang: Rp " &
                saldo.ToString("N0"),
                "Berhasil",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            )

            txtNominal.Clear()

            rbIndomaret.Checked = False
            rbAlfamidi.Checked = False

        Catch ex As Exception

            MessageBox.Show("Gagal Top Up: " & ex.Message,
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)

        Finally

            TutupKoneksi()

        End Try

    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click

        FormDashboard.Show()
        Me.Hide()

    End Sub

    Private Sub txtNominal_TextChanged(sender As Object, e As EventArgs) Handles txtNominal.TextChanged

    End Sub

    Private Sub txtKode_TextChanged(sender As Object, e As EventArgs) Handles txtKode.TextChanged

    End Sub

    Private Sub Label18_Click(sender As Object, e As EventArgs) Handles Label18.Click

    End Sub

    Private Sub Panel4_Paint(sender As Object, e As PaintEventArgs) Handles Panel4.Paint

    End Sub

End Class