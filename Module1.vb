Module ModuleBuku

    Public judulBuku(99) As String
    Public genreBuku(99) As String
    Public jumlahBuku As Integer = 0

    'Procedure tambah buku
    Public Sub TambahBuku(ByVal judul As String, ByVal genre As String)

        If jumlahBuku < 100 Then
            judulBuku(jumlahBuku) = judul
            genreBuku(jumlahBuku) = genre
            jumlahBuku += 1
        End If

    End Sub


    'Function mencari buku
    Public Function CariBuku(ByVal judul As String) As Integer

        For i As Integer = 0 To jumlahBuku - 1
            If judulBuku(i).ToLower = judul.ToLower Then
                Return i
            End If
        Next

        Return -1

    End Function


    'Procedure hapus buku
    Public Sub HapusBuku(ByVal index As Integer)

        For i As Integer = index To jumlahBuku - 2
            judulBuku(i) = judulBuku(i + 1)
            genreBuku(i) = genreBuku(i + 1)
        Next

        jumlahBuku -= 1

    End Sub

End Module