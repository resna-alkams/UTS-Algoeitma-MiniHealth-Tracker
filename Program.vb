Imports System

Module Program

    ' Struktur
    Structure DataHarian
        Dim air As Integer
        Dim langkah As Integer
        Dim tidur As Integer
    End Structure

    Sub Main()

        Dim minggu(6) As DataHarian
        Dim jalan As Boolean = True

        While jalan
            TampilkanMenu()

            Dim pilihan As Integer
            If Not Integer.TryParse(Console.ReadLine(), pilihan) Then
                Console.WriteLine("Masukkan angka 1 - 5.")
                Pause()
                Continue While
            End If

            Select Case pilihan
                Case 1
                    InputData(minggu)
                Case 2
                    TampilkanStatistik(minggu)
                Case 3
                    TampilkanRekomendasi(minggu)
                Case 4
                    ResetData(minggu)
                Case 5
                    Console.WriteLine("Program selesai.")
                    jalan = False
                Case Else
                    Console.WriteLine("Pilihan tidak valid.")
                    Pause()
            End Select
        End While

    End Sub

    ' Menu Utana
    Sub TampilkanMenu()
        Console.Clear()
        Console.WriteLine("=== MINI HEALTH TRACKER ===")
        Console.WriteLine("1. Input Data Hari Ini")
        Console.WriteLine("2. Lihat Statistik Mingguan")
        Console.WriteLine("3. Cek Rekomendasi Kesehatan")
        Console.WriteLine("4. Reset Data")
        Console.WriteLine("5. Keluar")
        Console.Write("Pilihan: ")
    End Sub

    ' Fitur 1
    Sub InputData(ByRef minggu() As DataHarian)

        Console.Clear()
        Console.WriteLine("=== INPUT DATA HARIAN ===")
        Console.WriteLine("Tekan 0 kapan saja untuk membatalkan.")
        Console.WriteLine()

        Dim hari As Integer = InputRangeAtauBatal("Hari ke-berapa (1-7, 0 batal): ", 1, 7)
        If hari = 0 Then Batal() : Exit Sub
        hari -= 1

        Dim air As Integer = InputAngkaAtauBatal("Berapa gelas air yang anda minum di hari ini: ")
        If air = -1 Then Batal() : Exit Sub

        Dim langkah As Integer = InputAngkaAtauBatal("Jumlah langkah yang terhitung di hari ini: ")
        If langkah = -1 Then Batal() : Exit Sub

        Dim tidur As Integer = InputAngkaAtauBatal("Berapa jam anda tidur (contoh 7): ")
        If tidur = -1 Then Batal() : Exit Sub

        minggu(hari).air = air
        minggu(hari).langkah = langkah
        minggu(hari).tidur = tidur

        Console.WriteLine()
        Console.WriteLine("Data berhasil disimpan.")
        Pause()
    End Sub

    ' Fitur 2
    Sub TampilkanStatistik(ByVal minggu() As DataHarian)

        Console.Clear()
        Console.WriteLine("=== STATISTIK MINGGU INI ===")
        Console.WriteLine("Hari | Air | Langkah | Tidur")
        Console.WriteLine("----------------------------")

        Dim totalAir, totalLangkah, totalTidur As Integer

        For i As Integer = 0 To 6
            Console.WriteLine($"{i + 1} | {minggu(i).air} | {minggu(i).langkah} | {minggu(i).tidur}")
            totalAir += minggu(i).air
            totalLangkah += minggu(i).langkah
            totalTidur += minggu(i).tidur
        Next

        Console.WriteLine()
        Console.WriteLine("RATA-RATA:")
        Console.WriteLine("- Air     : " & Math.Round(totalAir / 7, 1) & " gelas/hari")
        Console.WriteLine("- Langkah : " & Math.Round(totalLangkah / 7, 0) & " langkah/hari")
        Console.WriteLine("- Tidur   : " & Math.Round(totalTidur / 7, 1) & " jam/hari")

        Pause()
    End Sub

    ' Fitur 3
    Sub TampilkanRekomendasi(ByVal minggu() As DataHarian)

        Dim totalAir, totalLangkah, totalTidur As Integer

        For i As Integer = 0 To 6
            totalAir += minggu(i).air
            totalLangkah += minggu(i).langkah
            totalTidur += minggu(i).tidur
        Next

        Dim rataAir As Double = totalAir / 7
        Dim rataLangkah As Double = totalLangkah / 7
        Dim rataTidur As Double = totalTidur / 7

        Console.Clear()
        Console.WriteLine("=== REKOMENDASI KESEHATAN ===")

        Console.WriteLine("AIR MINUM")
        Console.WriteLine("Target : 8 gelas/hari")
        Console.WriteLine("Anda   : " & Math.Round(rataAir, 1))
        Console.WriteLine("Status : " & If(rataAir < 8, "Kurang", "Cukup"))
        Console.WriteLine()

        Console.WriteLine("AKTIVITAS")
        Console.WriteLine("Target : 5000 langkah/hari")
        Console.WriteLine("Anda   : " & Math.Round(rataLangkah, 0))
        Console.WriteLine("Status : " & If(rataLangkah < 5000, "Hampir tercapai", "Tercapai"))
        Console.WriteLine()

        Console.WriteLine("TIDUR")
        Console.WriteLine("Target : 7-9 jam/malam")
        Console.WriteLine("Anda   : " & Math.Round(rataTidur, 1))
        Console.WriteLine("Status : " & If(rataTidur >= 7 And rataTidur <= 9, "Cukup baik", "Perlu diperbaiki"))

        Pause()
    End Sub

    ' Fitur 4
    Sub ResetData(ByRef minggu() As DataHarian)
        For i As Integer = 0 To 6
            minggu(i) = New DataHarian()
        Next
        Console.WriteLine("Semua data berhasil direset.")
        Pause()
    End Sub

    Function InputRangeAtauBatal(pesan As String, min As Integer, max As Integer) As Integer
        Dim nilai As Integer
        Do
            Console.Write(pesan)
            If Integer.TryParse(Console.ReadLine(), nilai) Then
                If nilai = 0 Then Return 0
                If nilai >= min And nilai <= max Then Return nilai
            End If
            Console.WriteLine($"Masukkan angka {min}-{max} atau 0 untuk batal.")
        Loop
    End Function

    Function InputAngkaAtauBatal(pesan As String) As Integer
        Dim nilai As Integer
        Do
            Console.Write(pesan)
            If Integer.TryParse(Console.ReadLine(), nilai) Then
                If nilai = 0 Then Return -1
                If nilai > 0 Then Return nilai
            End If
            Console.WriteLine("Masukkan angka positif atau 0 untuk batal.")
        Loop
    End Function

    Sub Batal()
        Console.WriteLine()
        Console.WriteLine("Input dibatalkan.")
        Pause()
    End Sub

    Sub Pause()
        Console.WriteLine()
        Console.WriteLine("Tekan tombol apa pun untuk melanjutkan...")
        Console.ReadKey()
    End Sub

End Module

