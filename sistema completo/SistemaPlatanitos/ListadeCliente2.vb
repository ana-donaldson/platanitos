Imports System.Data.SqlClient
Imports System.IO
Public Class ListadeCliente2
    Dim CONTROL As Integer = 0
    Dim conectar As SqlConnection = DatosMantenimiento.Conexion
    Private Sub ListadeCliente_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Dim ds As New DataSet
        Dim daCategories As New SqlDataAdapter("SELECT COD_CLI,NOMBRES,APELLIDOS,TELEFONO,DIRECCION,DNI,SEXO,COD_DIST FROM CLIENTES", conectar)
        ds.Clear()
        daCategories.Fill(ds, "CLIENTES")
        DataGridView1.DataSource = ds
        DataGridView1.DataMember = "CLIENTES"
    End Sub
    Public Sub ACEPTAR()
        Dim COD, NOM, APE, DIRECCION, DISTRITO, TELEFONO, SEXO As String
        Dim DNI As Integer
        With DataGridView1.CurrentRow
            COD = .Cells(0).Value
            NOM = .Cells(1).Value
            APE = .Cells(2).Value
            DIRECCION = .Cells(4).Value
            DISTRITO = DatosMantenimiento.BuscarNombreDistrito(.Cells(7).Value)
            TELEFONO = .Cells(3).Value
            DNI = .Cells(5).Value
            SEXO = .Cells(6).Value
        End With
        OrdendePedido.txtcod.Text = COD
        OrdendePedido.txtApellidos.Text = APE
        OrdendePedido.txtdireccion.Text = DIRECCION
        OrdendePedido.txtnombre.Text = NOM
        OrdendePedido.cbodistrito.Text = DISTRITO
        OrdendePedido.txttelefono.Text = TELEFONO
        OrdendePedido.txtdni.Text = DNI
        If (SEXO = "M") Then
            OrdendePedido.rbmas.Checked = True
        Else
            OrdendePedido.rbfe.Checked = True
        End If
        Close()
    End Sub
    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
        Dim ds As New DataSet
        Dim da As New SqlDataAdapter("", conectar)
        If TextBox1.Text.Length > 0 Then
            da = New SqlDataAdapter("SELECT * FROM CLIENTES  where nombres like '" + TextBox1.Text + "%'", conectar)
        Else
            da = New SqlDataAdapter("SELECT * FROM CLIENTES", conectar)
        End If
        da.Fill(ds, "CLIENTE")
        DataGridView1.DataSource = ds.Tables("CLIENTE")

    End Sub
    Private Sub ListadeCliente2_KeyDown(sender As System.Object, e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
        If e.Control And e.KeyCode = Keys.Q Then
            ACEPTAR()
        End If

        If e.Control And e.KeyCode = Keys.S Then
            Close()
        End If

    End Sub
End Class