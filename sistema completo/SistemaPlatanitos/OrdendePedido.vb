Imports System.Data.SqlClient
Imports System.IO
Public Class OrdendePedido
    Dim conecta As SqlConnection = DatosMantenimiento.Conexion
    Dim x As Integer = 0
    Public Sub BLOQUEO(ByVal E As Boolean)
        txtnombre.Enabled = E
        txtApellidos.Enabled = E
        txtdireccion.Enabled = E
        txttelefono.Enabled = E
        txtdni.Enabled = E
        cbodistrito.Enabled = E
        rbmas.Enabled = E
        rbfe.Enabled = E
    End Sub
    Private Sub OrdendePedido_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        BLOQUEO(False)
        lblfecha.Text = DateTime.Now().ToShortDateString()
        CARRITO()
        DatosMantenimiento.PoblarDistritos(cbodistrito)
    End Sub
    Public Sub Nuevo()
        BLOQUEO(True)
        txtnombre.Focus()
        Dim COD, AUT As String
        Dim DS As New DataSet
        Dim DA1 As New SqlDataAdapter("select max(COD_CLI)from CLIENTES", conecta)
        DA1.Fill(DS, "datitos")
        COD = DS.Tables("datitos").Rows(0)(0).ToString
        If (Len(COD) > 0) Then
            AUT = Mid(COD, 5, Len(COD))
            Dim SING As Integer = Integer.Parse(AUT) + 1
            txtcod.Text = Mid(COD, 1, (Len(COD) - 1)) & "" & SING
        Else
            txtcod.Text = "C0001"
        End If
    End Sub
    Public Sub Buscar_Cliente()
        BLOQUEO(False)
        Try
            Dim frm As New ListadeCliente2
            frm.ShowDialog()
        Catch ex As Exception

        End Try
    End Sub
    Public Sub Agregar_Producto()
        Dim LISTA As New BuscarProducto2
        LISTA.ShowDialog()
    End Sub
    Public Sub CARRITO()
        Dim ds As New DataSet
        Dim daCategories As New SqlDataAdapter("SELECT * FROM CARRITO", conecta)
        ds.Clear()
        daCategories.Fill(ds, "PRODUCTOS")
        DataGridView1.DataSource = ds
        DataGridView1.DataMember = "PRODUCTOS"
    End Sub
    Public Sub Eliminar()
        Dim COD As String
        Dim COUN As Integer = DataGridView1.RowCount - 1
        If (COUN > 0) Then
            With DataGridView1.CurrentRow
                COD = .Cells(0).Value
            End With
            Dim result As Integer = MessageBox.Show("Desea Retirar este Producto", "Aviso..", MessageBoxButtons.YesNo)
            If result = DialogResult.No Then
            ElseIf result = DialogResult.Yes Then
                Dim CMD As New SqlCommand("CARRITO_COMPRA", conecta)
                Dim PAR As New SqlParameter
                conecta.Open()
                With CMD
                    .CommandType = CommandType.StoredProcedure
                    PAR = .Parameters.Add("@CONDICION", SqlDbType.VarChar, 1)
                    PAR.Value = "D"
                    PAR = .Parameters.Add("@COD_PRO", SqlDbType.Char, 5)
                    PAR.Value = COD
                    PAR = .Parameters.Add("@PRODUCTO", SqlDbType.VarChar, 50)
                    PAR.Value = ""
                    PAR = .Parameters.Add("@PRECIO", SqlDbType.Decimal, 7.2)
                    PAR.Value = 0.0
                    PAR = .Parameters.Add("@CANTIDAD", SqlDbType.Int)
                    PAR.Value = 0
                    PAR = .Parameters.Add("@TOTAL", SqlDbType.Decimal, 7.2)
                    PAR.Value = 0.0
                    .ExecuteNonQuery() : conecta.Close()
                    CARRITO()
                End With
            End If
        Else
            MsgBox("No hay Productos Registrados")
        End If
    End Sub
    Public Sub Guardar()
        If (txtnombre.Text = "" Or txtApellidos.Text = "" Or txtdireccion.Text = "" Or txtdni.Text = "" Or txttelefono.Text = "" Or rbfe.Checked = False And rbmas.Checked = False Or cbodistrito.SelectedIndex = -1) Then
            MsgBox("Complete Los Campos")
        Else
            If (Len(txtdni.Text) = 8) Then
                If (Len(txttelefono.Text) = 7) Then
                    DatosMantenimiento.Ejecutar("INSERT INTO CLIENTE_PROCESO VALUES('" + txtcod.Text + "') ")
                    Dim fac As New Factura
                    fac.Show()
                    Close()
                Else
                    MsgBox("El Campo Telefono debe de contener 7 numeros")
                End If

            Else
                MsgBox("El campo DNI debe de contener 8 numeros")
            End If

        End If
    End Sub
    Private Sub txtnombre_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtnombre.KeyPress
        If Not InStr(1, "0123456789", e.KeyChar) = 0 Then
            MsgBox("* Solo Letras", 16, "AVISO")
            e.KeyChar = ""
        Else
        End If
    End Sub
    Private Sub txtApellidos_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtApellidos.KeyPress
        If Not InStr(1, "0123456789", e.KeyChar) = 0 Then
            MsgBox("* Solo Letras", 16, "AVISO")
            e.KeyChar = ""
        Else

        End If

    End Sub
    Private Sub txtdni_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtdni.KeyPress
        If InStr(1, "0123456789.-" & Chr(8), e.KeyChar) = 0 Then
            e.KeyChar = ""
            txtdni.Focus()
        End If
    End Sub
    Private Sub txttelefono_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txttelefono.KeyPress
        If InStr(1, "0123456789.-" & Chr(8), e.KeyChar) = 0 Then
            e.KeyChar = ""
            txttelefono.Focus()
        End If
    End Sub
    Private Sub OrdendePedido_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown

        If e.Control And e.KeyCode = Keys.Z Then
            Agregar_Producto()
        End If
        If e.Control And e.KeyCode = Keys.S Then
            DatosMantenimiento.Ejecutar("truncate table carrito")
            Close()
        End If

        If e.Control And e.KeyCode = Keys.E Then
            Eliminar()
        End If

        If e.Control And e.KeyCode = Keys.G Then
            Guardar()
        End If

        If e.Control And e.KeyCode = Keys.N Then
            Nuevo()
        End If
        If e.Control And e.KeyCode = Keys.B Then
            Buscar_Cliente()
        End If
    End Sub
End Class