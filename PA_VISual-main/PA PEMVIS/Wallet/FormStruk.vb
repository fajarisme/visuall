Imports System.Drawing.Printing

Public Class FormStruk

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click

        PrintPreviewDialog1.Document = PrintDocument1
        PrintPreviewDialog1.ShowDialog()

    End Sub

    Private Sub PrintDocument1_PrintPage(sender As Object,
                                         e As PrintPageEventArgs) Handles PrintDocument1.PrintPage

        Dim fontJudul As New Font("Arial", 16, FontStyle.Bold)
        Dim fontIsi As New Font("Arial", 11)
        Dim fontKecil As New Font("Arial", 9)

        Dim x As Integer = 80
        Dim y As Integer = 60

        e.Graphics.DrawString(
            "FlowPay E-Wallet",
            fontJudul,
            Brushes.Black,
            200,
            y)

        y += 35

        e.Graphics.DrawString(
            "BUKTI TRANSFER",
            New Font("Arial", 12, FontStyle.Bold),
            Brushes.Black,
            220,
            y)

        y += 20

        e.Graphics.DrawString(
            New String("-"c, 65),
            fontKecil,
            Brushes.Gray,
            x,
            y)

        y += 25

        e.Graphics.DrawString(
            "Nama Penerima : " & lblNama.Text,
            fontIsi,
            Brushes.Black,
            x,
            y)

        y += 28

        e.Graphics.DrawString(
            "Nomor Tujuan  : " & lblNomor.Text,
            fontIsi,
            Brushes.Black,
            x,
            y)

        y += 28

        e.Graphics.DrawString(
            "E-Wallet      : " & lblWallet.Text,
            fontIsi,
            Brushes.Black,
            x,
            y)

        y += 28

        e.Graphics.DrawString(
            "Nominal       : " & lblNominal.Text,
            fontIsi,
            Brushes.Black,
            x,
            y)

        y += 28

        e.Graphics.DrawString(
            "Catatan       : " & lblCatatan.Text,
            fontIsi,
            Brushes.Black,
            x,
            y)

        y += 28

        e.Graphics.DrawString(
            "Tanggal       : " &
            DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"),
            fontIsi,
            Brushes.Black,
            x,
            y)

        y += 30

        e.Graphics.DrawString(
            New String("-"c, 65),
            fontKecil,
            Brushes.Gray,
            x,
            y)

        y += 20

        e.Graphics.DrawString(
            "Terima kasih telah menggunakan FlowPay",
            fontKecil,
            Brushes.Gray,
            150,
            y)

    End Sub

    Private Sub mnuSimpan_Click(sender As Object,
                                e As EventArgs) Handles mnuSimpan.Click

        SaveFileDialog1.Filter = "Text File|*.txt"

        SaveFileDialog1.FileName =
            "StrukTransfer.txt"

        If SaveFileDialog1.ShowDialog = DialogResult.OK Then

            Dim isi As String =
                "===== STRUK TRANSFER =====" & vbCrLf &
                "Nama Penerima : " & lblNama.Text & vbCrLf &
                "Nomor Tujuan : " & lblNomor.Text & vbCrLf &
                "E-Wallet : " & lblWallet.Text & vbCrLf &
                "Nominal : " & lblNominal.Text & vbCrLf &
                "Catatan : " & lblCatatan.Text & vbCrLf &
                "Tanggal : " &
                DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")

            IO.File.WriteAllText(
                SaveFileDialog1.FileName,
                isi)

            MessageBox.Show(
                "Struk berhasil disimpan!",
                "Informasi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

        End If

    End Sub

    Private Sub mnuKeluar_Click(sender As Object,
                                e As EventArgs) Handles mnuKeluar.Click

        Me.Close()

    End Sub

    Private Sub btnBack_Click(sender As Object,
                              e As EventArgs) Handles btnBack.Click

        FormTransfer.Show()
        Me.Close()

    End Sub

End Class