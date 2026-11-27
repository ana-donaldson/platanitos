Imports System.Data.SqlClient
Imports System.IO
Public Class BuscarProducto2
    Dim conecta As SqlConnection = DatosMantenimiento.Conexion
    Private Sub BuscarProducto2_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim ds As New DataSet
        Dim daCategories As New SqlDataAdapter("SELECT * FROM PRODUCTOS", conecta)
        ds.Clear()
        daCategories.Fill(ds, "PRODUCTOS")
        DataGridView1.DataSource = ds
        DataGridView1.DataMember = "PRODUCTOS"
        DatosMantenimiento.PoblarCategoria(cbocat)
    End Sub
    Private Sub cbotipo_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles cbotipo.SelectedIndexChanged
        Dim a As String = cbocat.Text
        Dim b As String = DatosMantenimiento.BuscarCodigoCategoria(a)
        DatosMantenimiento.PoblarTipo(b, cbotipo)
        Dim z As String = DatosMantenimiento.BuscarCodigoTipo(cbotipo.Text)
        Dim ds As New DataSet
        Dim daCategories As New SqlDataAdapter("SELECT * FROM PRODUCTOS where cod_cat='" + b + "' and COD_TIPO='" + z + "'", conecta)
        ds.Clear()
        daCategories.Fill(ds, "PRODUCTOS")
        DataGridView1.DataSource = ds
        DataGridView1.DataMember = "PRODUCTOS"
    End Sub
    Public Sub ACEPTAR()
        Dim CANTIDAD As Integer = Integer.Parse(InputBox("Ingrese Cantidad"))
        Dim COD, NOMBRE As String
        Dim PRECIO, TOTAL As Integer
        With DataGridView1.CurrentRow
            COD = .Cells(0).Value
            NOMBRE = .Cells(1).Value
            PRECIO = .Cells(2).Value
        End With
        TOTAL = CANTIDAD * PRECIO
        Dim CMD As New SqlCommand("CARRITO_COMPRA", conecta)
        Dim PAR As New SqlParameter
        conecta.Open()
        With CMD
            .CommandType = CommandType.StoredProcedure
            PAR = .Parameters.Add("@CONDICION", SqlDbType.VarChar, 1)
            PAR.Value = "I"
            PAR = .Parameters.Add("@COD_PRO", SqlDbType.Char, 5)
            PAR.Value = COD
            PAR = .Parameters.Add("@PRODUCTO", SqlDbType.VarChar, 50)
            PAR.Value = NOMBRE
            PAR = .Parameters.Add("@PRECIO", SqlDbType.Decimal, 7.2)
            PAR.Value = PRECIO
            PAR = .Parameters.Add("@CANTIDAD", SqlDbType.Int)
            PAR.Value = CANTIDAD
            PAR = .Parameters.Add("@TOTAL", SqlDbType.Decimal, 7.2)
            PAR.Value = TOTAL
            .ExecuteNonQuery()
            conecta.Close()
        End With

        Dim ds As New DataSet
        Dim daCategories As New SqlDataAdapter("SELECT * FROM CARRITO", conecta)
        ds.Clear()
        daCategories.Fill(ds, "PRODUCTOS")
        OrdendePedido.DataGridView1.DataSource = ds
        OrdendePedido.DataGridView1.DataMember = "PRODUCTOS"
        Close()
    End Sub
    Private Sub cbocat_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbocat.SelectedIndexChanged
        cbotipo.SelectedIndex = -1
        Dim a As String = cbocat.Text
        Dim b As String = DatosMantenimiento.BuscarCodigoCategoria(a)
        DatosMantenimiento.PoblarTipo(b, cbotipo)

        Dim ds As New DataSet
        Dim daCategories As New SqlDataAdapter("SELECT * FROM PRODUCTOS where cod_cat='" + b + "'", conecta)
        ds.Clear()
        daCategories.Fill(ds, "PRODUCTOS")
        DataGridView1.DataSource = ds
        DataGridView1.DataMember = "PRODUCTOS"
        If (cbocat.SelectedIndex = 2) Then
            cbotipo.Enabled = False
        Else
            cbotipo.Enabled = True
        End If
    End Sub

    Private Sub BuscarProducto2_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
        If e.Control And e.KeyCode = Keys.Q Then
            ACEPTAR()
        End If

        If e.Control And e.KeyCode = Keys.S Then
            Close()
        End If
    End Sub
End Class