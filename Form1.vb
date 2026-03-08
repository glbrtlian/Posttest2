Public Class Form1

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs)

    End Sub

    Private Sub TextBox3_TextChanged(sender As Object, e As EventArgs) Handles TextBox3.TextChanged

    End Sub

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter

    End Sub

    'Procedure menampilkan data ke ListBox
    Sub TampilkanData()

        ListBox1.Items.Clear()

        For i As Integer = 0 To jumlahBuku - 1

            ListBox1.Items.Add(judulBuku(i) & " - " & genreBuku(i))

        Next

    End Sub


    'Button Tambah
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        TambahBuku(TextBox1.Text, TextBox2.Text)

        TampilkanData()

        TextBox1.Clear()
        TextBox2.Clear()

    End Sub


    'Button Hapus
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

        Dim index As Integer

        index = CariBuku(TextBox3.Text)

        If index <> -1 Then

            HapusBuku(index)

            MessageBox.Show("Buku berhasil dihapus")

        Else

            MessageBox.Show("Buku tidak ditemukan")

        End If

        TampilkanData()

        TextBox3.Clear()

    End Sub
End Class


