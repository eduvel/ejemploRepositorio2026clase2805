Public Class Form1
    Private Sub cmdEjecutar_Click(sender As Object, e As EventArgs) Handles cmdEjecutar.Click
        Dim Valor As Integer
        Valor = CInt(txtIngreso.Text)
        lblMostrar.Text = "El valor es" & Valor
    End Sub
End Class
