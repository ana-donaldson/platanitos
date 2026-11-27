Imports System.Data.SqlClient
Imports System.IO
Imports System.Drawing.Imaging
Public Class Bienvenida
    Dim conectar As SqlConnection = DatosMantenimiento.Conexion
    Private Sub Bienvenida_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Timer1.Start()
        Dim Consulta As String = "SELECT NOMBRES,FOTO,USUARIO,PASS from EMPLEADOS where USUARIO='" + Label2.Text + "' and PASS='" + _
                                           Label4.Text + "'"
        conectar.Open()
        Dim Cadena As SqlDataAdapter = New SqlDataAdapter(Consulta, conectar)
        Dim Dt As DataTable = New DataTable
        Cadena.Fill(Dt)
        conectar.Close()

        If Dt.Rows.Count > 0 Then
            For Each row As DataRow In Dt.Rows
                Dim VALOR As Byte() = CType(row("FOTO"), Byte())
                Dim MEMORIA As New MemoryStream(VALOR)
                Dim MAPABITS As New Bitmap(MEMORIA)
                Me.PictureBox1.Image = MAPABITS
                VALOR = Nothing
            Next

        Else
            'Dim archivo As Image = Image.FromFile("C:\grisson.jpg")
            'PictureBox1.Image = archivo
        End If

    End Sub
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Dim A As Integer = Integer.Parse(lblnumero.Text)
        A = A + 2
        lblnumero.Text = A
        ProgressBar1.Value = A
        If (A = 100) Then
            Timer1.Stop()
            Dim bien As New Menu
            bien.Show()
            Me.Hide()
        End If
    End Sub

    Private Sub PictureBox1_Click(sender As System.Object, e As System.EventArgs) Handles PictureBox1.Click

    End Sub

    Private Sub ProgressBar1_Click(sender As System.Object, e As System.EventArgs) Handles ProgressBar1.Click

    End Sub

   
End Class