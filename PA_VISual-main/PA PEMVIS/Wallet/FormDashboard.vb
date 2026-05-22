Imports MySqlConnector

Public Class FormDashboard

    Private WithEvents tmrJam As New System.Windows.Forms.Timer()
    Private sudahLoad As Boolean = False

    ' Context menu untuk klik kanan di dgvRiwayat
    Private WithEvents ctxMenu As New ContextMenuStrip()
    Private WithEvents mnuHapus As New ToolStripMenuItem("🗑 Hapus Transaksi Ini")
    Private WithEvents mnuHapusSemua As New ToolStripMenuItem("🗑 Hapus Semua Riwayat")

    Private Sub FormDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        lblUsername.Text = usernameLogin

        tmrJam.Interval = 1000
        tmrJam.Start()

        ' setup kolom dgvRiwayat
        With dgvRiwayat
            .ColumnCount = 4
            .Columns(0).Name = "Tanggal"
            .Columns(1).Name = "Jenis"
            .Columns(2).Name = "Nominal"
            .Columns(3).Name = "Status"
            .Columns(0).Width = 130
            .Columns(1).Width = 80
            .Columns(2).Width = 120
            .Columns(3).Width = 80
            .AllowUserToAddRows = False
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .MultiSelect = False
            ' simpan id transaksi di tag tiap row pakai column tersembunyi
            .Tag = Nothing
        End With

        ' tambah kolom tersembunyi untuk simpan ID transaksi
        Dim colId As New DataGridViewTextBoxColumn()
        colId.Name = "ID"
        colId.Visible = False
        dgvRiwayat.Columns.Add(colId)

        ' setup context menu klik kanan
        ctxMenu.Items.Add(mnuHapus)
        ctxMenu.Items.Add(New ToolStripSeparator())
        ctxMenu.Items.Add(mnuHapusSemua)
        dgvRiwayat.ContextMenuStrip = ctxMenu

        ' hubungkan Button1 & Button2 Menu Cepat
        AddHandler Button1.Click, AddressOf MenuCepatTopup
        AddHandler Button2.Click, AddressOf MenuCepatTransfer

        MuatSemua()
        sudahLoad = True

    End Sub

    ' ── Menu Cepat ───────────────────────────────────────────
    Private Sub MenuCepatTopup(sender As Object, e As EventArgs)
        FormTopup.Show() : Me.Hide()
    End Sub
    Private Sub MenuCepatTransfer(sender As Object, e As EventArgs)
        FormTransfer.Show() : Me.Hide()
    End Sub

    ' ── Timer jam ────────────────────────────────────────────
    Private Sub tmrJam_Tick(sender As Object, e As EventArgs) Handles tmrJam.Tick
        lblJam.Text = DateTime.Now.ToString("dd/MM/yyyy  HH:mm:ss")
    End Sub

    ' ── Refresh saat kembali ke dashboard ────────────────────
    Private Sub FormDashboard_Activated(sender As Object, e As EventArgs) Handles Me.Activated
        If sudahLoad Then MuatSemua()
    End Sub

    ' ── Muat semua data dari database ────────────────────────
    Private Sub MuatSemua()

        lblUsername.Text = If(usernameLogin <> "", usernameLogin, "User")

        If userId = 0 Then
            MessageBox.Show("Session tidak valid, silakan login ulang.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If Not BukaKoneksi() Then Exit Sub

        Try
            ' 1) saldo terbaru
            Dim cmdSaldo As New MySqlCommand(
                "SELECT saldo FROM users WHERE id=@uid", conn)
            cmdSaldo.Parameters.AddWithValue("@uid", userId)
            Dim hasilSaldo = cmdSaldo.ExecuteScalar()
            If hasilSaldo IsNot Nothing Then
                saldo = Convert.ToInt64(hasilSaldo)
                lblSaldo.Text = "Rp " & saldo.ToString("N0")
                Label7.Text = "Rp " & saldo.ToString("N0")
            End If

            ' 2) total topup
            Dim cmdTopup As New MySqlCommand(
                "SELECT COALESCE(SUM(nominal),0) FROM transaksi " &
                "WHERE user_id=@uid AND jenis='TOPUP'", conn)
            cmdTopup.Parameters.AddWithValue("@uid", userId)
            lblTtlTopup.Text = "Rp " & Convert.ToInt64(cmdTopup.ExecuteScalar()).ToString("N0")

            ' 3) total transfer
            Dim cmdTransfer As New MySqlCommand(
                "SELECT COALESCE(SUM(nominal),0) FROM transaksi " &
                "WHERE user_id=@uid AND jenis='TRANSFER'", conn)
            cmdTransfer.Parameters.AddWithValue("@uid", userId)
            lblTtlTransfer.Text = "Rp " & Convert.ToInt64(cmdTransfer.ExecuteScalar()).ToString("N0")

            ' 4) jumlah transaksi
            Dim cmdTrx As New MySqlCommand(
                "SELECT COUNT(*) FROM transaksi WHERE user_id=@uid", conn)
            cmdTrx.Parameters.AddWithValue("@uid", userId)
            lblTtlTransaksi.Text = Convert.ToInt32(cmdTrx.ExecuteScalar()).ToString() & "x"

            ' 5) riwayat — ambil juga ID transaksi
            dgvRiwayat.Rows.Clear()
            Dim cmdRiwayat As New MySqlCommand(
                "SELECT id, created_at, jenis, nominal, status " &
                "FROM transaksi WHERE user_id=@uid " &
                "ORDER BY created_at DESC LIMIT 50", conn)
            cmdRiwayat.Parameters.AddWithValue("@uid", userId)
            Dim dr As MySqlDataReader = cmdRiwayat.ExecuteReader()
            While dr.Read()
                dgvRiwayat.Rows.Add(
                    dr.GetDateTime("created_at").ToString("dd/MM/yyyy HH:mm"),
                    dr.GetString("jenis"),
                    "Rp " & dr.GetInt64("nominal").ToString("N0"),
                    dr.GetString("status"),
                    dr.GetInt32("id")   ' kolom ID tersembunyi
                )
            End While
            dr.Close()

        Catch ex As Exception
            MessageBox.Show("Gagal memuat data: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            TutupKoneksi()
        End Try

    End Sub

    ' ── HAPUS SATU TRANSAKSI ─────────────────────────────────
    Private Sub mnuHapus_Click(sender As Object, e As EventArgs) Handles mnuHapus.Click

        If dgvRiwayat.SelectedRows.Count = 0 Then
            MessageBox.Show("Pilih baris transaksi yang ingin dihapus dulu!",
                            "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim row As DataGridViewRow = dgvRiwayat.SelectedRows(0)
        Dim idTrx As Integer = Convert.ToInt32(row.Cells("ID").Value)
        Dim tanggal As String = row.Cells("Tanggal").Value.ToString()
        Dim jenis As String = row.Cells("Jenis").Value.ToString()
        Dim nominal As String = row.Cells("Nominal").Value.ToString()

        Dim konfirmasi As DialogResult = MessageBox.Show(
            "Hapus transaksi ini?" & vbCrLf & vbCrLf &
            "Tanggal : " & tanggal & vbCrLf &
            "Jenis   : " & jenis & vbCrLf &
            "Nominal : " & nominal,
            "Konfirmasi Hapus",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If konfirmasi = DialogResult.Yes Then
            If Not BukaKoneksi() Then Exit Sub
            Try
                Dim cmd As New MySqlCommand(
                    "DELETE FROM transaksi WHERE id=@id AND user_id=@uid", conn)
                cmd.Parameters.AddWithValue("@id", idTrx)
                cmd.Parameters.AddWithValue("@uid", userId)
                Dim baris As Integer = cmd.ExecuteNonQuery()

                If baris > 0 Then
                    MessageBox.Show("Transaksi berhasil dihapus!",
                                    "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    MuatSemua()
                Else
                    MessageBox.Show("Gagal menghapus transaksi.", "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If

            Catch ex As Exception
                MessageBox.Show("Error: " & ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                TutupKoneksi()
            End Try
        End If

    End Sub

    ' ── HAPUS SEMUA TRANSAKSI USER ───────────────────────────
    Private Sub mnuHapusSemua_Click(sender As Object, e As EventArgs) Handles mnuHapusSemua.Click

        If dgvRiwayat.Rows.Count = 0 Then
            MessageBox.Show("Tidak ada riwayat transaksi untuk dihapus.",
                            "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim konfirmasi As DialogResult = MessageBox.Show(
            "Yakin ingin menghapus SEMUA riwayat transaksi?" & vbCrLf &
            "Tindakan ini tidak bisa dibatalkan!",
            "Konfirmasi Hapus Semua",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

        If konfirmasi = DialogResult.Yes Then
            If Not BukaKoneksi() Then Exit Sub
            Try
                Dim cmd As New MySqlCommand(
                    "DELETE FROM transaksi WHERE user_id=@uid", conn)
                cmd.Parameters.AddWithValue("@uid", userId)
                Dim baris As Integer = cmd.ExecuteNonQuery()

                MessageBox.Show(baris.ToString() & " transaksi berhasil dihapus!",
                                "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
                MuatSemua()

            Catch ex As Exception
                MessageBox.Show("Error: " & ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                TutupKoneksi()
            End Try
        End If

    End Sub

    ' ── BUTTON SIDEBAR ────────────────────────────────────────
    Private Sub btnTopUp_Click(sender As Object, e As EventArgs) Handles btnTopUp.Click
        FormTopup.Show() : Me.Hide()
    End Sub

    Private Sub btnTransfer_Click(sender As Object, e As EventArgs) Handles btnTransfer.Click
        FormTransfer.Show() : Me.Hide()
    End Sub

    ' ── BUTTON LOGOUT ─────────────────────────────────────────
    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Dim hasil As DialogResult = MessageBox.Show(
            "Yakin ingin logout?", "Logout",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If hasil = DialogResult.Yes Then
            tmrJam.Stop()
            sudahLoad = False
            userId = 0
            usernameLogin = ""
            noHpLogin = ""
            saldo = 0
            FormLogin.Show()
            Me.Hide()
        End If
    End Sub

End Class