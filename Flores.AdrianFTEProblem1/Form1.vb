Public Class Form1

    Public Class Artwork
        Public Property Title As String
        Public Property Artist As String
        Public Property Price As Decimal
        Public Property Category As String
    End Class


    Dim artworks As New List(Of Artwork)


    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Try

            If txtTitle.Text = "" Or txtArtist.Text = "" Or txtPrice.Text = "" Then
                MessageBox.Show("Please fill in all fields.")
                Exit Sub
            End If


            Dim art As New Artwork()
            art.Title = txtTitle.Text
            art.Artist = txtArtist.Text
            art.Price = CDec(txtPrice.Text)
            art.Category = cboCategory.Text

            artworks.Add(art)

            lstArtworks.Items.Add($"{art.Title} by {art.Artist} - {art.Category} - ₱{art.Price}")


            txtTitle.Clear()
            txtArtist.Clear()
            txtPrice.Clear()
            cboCategory.SelectedIndex = -1

        Catch ex As Exception
            MessageBox.Show("Invalid input. Please check your data.")
        End Try
    End Sub


    Private Sub btnAnalyze_Click(sender As Object, e As EventArgs) Handles btnAnalyze.Click
        If artworks.Count = 0 Then
            MessageBox.Show("No artworks to analyze.")
            Exit Sub
        End If

        Dim total = artworks.Count
        Dim avgPrice = artworks.Average(Function(a) a.Price)
        Dim highest = artworks.OrderByDescending(Function(a) a.Price).First()
        Dim lowest = artworks.OrderBy(Function(a) a.Price).First()


        Dim groupResult = artworks.GroupBy(Function(a) a.Category) _
            .Select(Function(g) $"{g.Key}: {g.Count()}").ToList()


        lblResult.Text = $"Total Artworks: {total}" & vbCrLf &
                         $"Average Price: ₱{avgPrice:F2}" & vbCrLf &
                         $"Highest Priced: {highest.Title} by {highest.Artist}" & vbCrLf &
                         $"Lowest Priced: {lowest.Title} by {lowest.Artist}" & vbCrLf &
                         $"Category Breakdown:" & vbCrLf &
                         String.Join(vbCrLf, groupResult)
    End Sub


    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        artworks.Clear()
        lstArtworks.Items.Clear()
        lblResult.Text = ""
    End Sub
End Class
