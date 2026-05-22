Imports MySqlConnector

Module ModuleKoneksi

    ' ============================================================
    '  KONFIGURASI — sesuaikan dengan XAMPP kamu
    ' ============================================================
    Private Const SERVER As String = "localhost"
    Private Const PORT As String = "3306"
    Private Const DATABASE As String = "ewallet_db"
    Private Const USER As String = "root"
    Private Const PASS As String = ""   ' default XAMPP kosong

    Public conn As MySqlConnection

    Public Function BukaKoneksi() As Boolean
        Try
            Dim connStr As String =
                "Server=" & SERVER & ";" &
                "Port=" & PORT & ";" &
                "Database=" & DATABASE & ";" &
                "User Id=" & USER & ";" &
                "Password=" & PASS & ";" &
                "CharSet=utf8mb4;"

            conn = New MySqlConnection(connStr)
            conn.Open()

            If conn.State = ConnectionState.Open Then
                Return True
            Else
                MessageBox.Show("Koneksi tidak terbuka!", "Error Koneksi",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            End If

        Catch ex As MySqlException
            MessageBox.Show("MySQL Error: " & ex.Message & vbCrLf &
                            vbCrLf & "Pastikan:" & vbCrLf &
                            "1. XAMPP MySQL sudah Running" & vbCrLf &
                            "2. Database 'ewallet_db' sudah diimport" & vbCrLf &
                            "3. Username/password MySQL benar (default: root / kosong)",
                            "Error Koneksi MySQL", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message,
                            "Error Koneksi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function

    Public Sub TutupKoneksi()
        If conn IsNot Nothing AndAlso conn.State = ConnectionState.Open Then
            conn.Close()
        End If
    End Sub

End Module