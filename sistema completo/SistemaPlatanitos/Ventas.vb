Imports System.Data.SqlClient
Imports System.IO
Public Class Ventas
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
    Private Sub Ventas_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        BLOQUEO(False)
        DataGridView1.AllowUserToAddRows = False
        lblfecha.Text = DateTime.Now().ToShortDateString()
        CARRITO()
        DatosMantenimiento.PoblarDistritos(cbodistrito)
    End Sub
    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        DatosMantenimiento.Ejecutar("truncate table carrito")
        Close()
    End Sub
    Public Sub BUSCAR_CLIENTE()
        BLOQUEO(False)
        Try
            Dim frm As New ListadeCliente
            frm.ShowDialog()
        Catch ex As Exception

        End Try
        'Dim ListaCliente As New ListadeCliente
        'ListaCliente.ShowDialog()
        x = 1
    End Sub
    Public Sub AGREGAR_PRODUCTO()
        Dim LISTA As New BuscarProducto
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
    Public Sub ELIMINAR()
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
    Public Sub GUARDAR()
            Dim coddist As String = DatosMantenimiento.BuscarIdDistritos(cbodistrito.Text)
            Dim sexo As String
            If (rbfe.Checked = True) Then
                sexo = "F"
            Else
                sexo = "M"
            End If

            Dim Consulta1 As String = "SELECT TELEFONO FROM CLIENTES WHERE TELEFONO='" + txttelefono.Text + "'"
            conecta.Open()
            Dim Cadena1 As SqlDataAdapter = New SqlDataAdapter(Consulta1, conecta)
            Dim Dt1 As DataTable = New DataTable
            Cadena1.Fill(Dt1)
            conecta.Close()

            Dim Consulta As String = "SELECT DNI FROM CLIENTES WHERE DNI='" + txtdni.Text + "'"
            conecta.Open()
            Dim Cadena As SqlDataAdapter = New SqlDataAdapter(Consulta, conecta)
            Dim Dt As DataTable = New DataTable
            Cadena.Fill(Dt)
            conecta.Close()
            If (txtnombre.Text = "" Or txtApellidos.Text = "" Or txtdireccion.Text = "" Or txtdni.Text = "" Or txttelefono.Text = "" Or rbfe.Checked = False And rbmas.Checked = False Or cbodistrito.SelectedIndex = -1) Then
                MsgBox("Complete Los Campos")
            Else
                If (Len(txtdni.Text) = 8) Then
                    If (Len(txttelefono.Text) = 7) Then
                        If (Dt.Rows.Count = 0) Then
                            If (Dt1.Rows.Count = 0) Then
                                Dim CMD As New SqlCommand("MANTENIMIENTO_CLIENTES", conecta)
                                Dim PAR As New SqlParameter
                                conecta.Open()
                                With CMD
                                    .CommandType = CommandType.StoredProcedure
                                    PAR = .Parameters.Add("@CONDICION", SqlDbType.VarChar, 1)
                                    PAR.Value = "I"
                                    PAR = .Parameters.Add("@COD_CLI", SqlDbType.Char, 5)
                                    PAR.Direction = ParameterDirection.Output
                                    PAR.Value = ""
                                    PAR = .Parameters.Add("@NOMBRES", SqlDbType.VarChar, 50)
                                    PAR.Value = txtnombre.Text
                                    PAR = .Parameters.Add("@APELLIDOS", SqlDbType.VarChar, 50)
                                    PAR.Value = txtApellidos.Text
                                    PAR = .Parameters.Add("@TELEFONO", SqlDbType.Char, 7)
                                    PAR.Value = txttelefono.Text
                                    PAR = .Parameters.Add("@DIRECCION", SqlDbType.VarChar, 50)
                                    PAR.Value = txtdireccion.Text
                                    PAR = .Parameters.Add("@DNI", SqlDbType.Char, 8)
                                    PAR.Value = txtdni.Text
                                    PAR = .Parameters.Add("@SEXO", SqlDbType.Char, 1)
                                    PAR.Value = sexo
                                    PAR = .Parameters.Add("@COD_DIST", SqlDbType.Char, 5)
                                    PAR.Value = coddist
                                    .ExecuteNonQuery()
                                    txtcod.Text = .Parameters(1).Value
                                    conecta.Close()
                                End With
                                DatosMantenimiento.Ejecutar("INSERT INTO CLIENTE_PROCESO VALUES('" + txtcod.Text + "') ")
                                Dim fac As New Factura
                                fac.Show()
                                Close()
                            Else
                                MsgBox("El Telefono Ya Existe")
                                txttelefono.Text = ""
                                txttelefono.Focus()
                            End If
                        Else
                            MsgBox("El DNI Ya Existe")
                            txtdni.Text = ""
                            txtdni.Focus()
                        End If
                    Else
                        MsgBox("El Campo Telefono debe de contener 7 numeros")
                        txttelefono.Focus()
                    End If
                Else
                    MsgBox("El campo DNI debe de contener 8 numeros")
                    txtdni.Focus()
                End If
            End If
    End Sub
    Public Sub guardarsincliente()
        DatosMantenimiento.Ejecutar("INSERT INTO CLIENTE_PROCESO VALUES('" + txtcod.Text + "') ")
        Close()
        Dim a As New Factura
        a.Show()
    End Sub
    Public Sub NUEVO()
        BLOQUEO(True)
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
        txtnombre.Focus()

    End Sub
    Private Sub txtnombre_KeyPress(sender As System.Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txtnombre.KeyPress
        If Not InStr(1, "0123456789", e.KeyChar) = 0 Then
            MsgBox("* Solo Letras", 16, "AVISO")
            e.KeyChar = ""
        Else
        End If
    End Sub

    Private Sub txtApellidos_KeyPress(sender As System.Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txtApellidos.KeyPress
        If Not InStr(1, "0123456789", e.KeyChar) = 0 Then
            MsgBox("* Solo Letras", 16, "AVISO")
            e.KeyChar = ""
        Else
        End If

        Dim A, B As String
        A = Mid(txtnombre.Text, 1, 1)
        B = Mid(txtnombre.Text, 2, Len(txtnombre.Text))
        txtnombre.Text = A.ToUpper & "" & B
    End Sub

    Private Sub txtdni_KeyPress(sender As System.Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txtdni.KeyPress
        If InStr(1, "0123456789.-" & Chr(8), e.KeyChar) = 0 Then
            e.KeyChar = ""
            txtdni.Focus()
        End If
    End Sub

    Private Sub txttelefono_KeyPress(sender As System.Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txttelefono.KeyPress
        If InStr(1, "0123456789.-" & Chr(8), e.KeyChar) = 0 Then
            e.KeyChar = ""
            txttelefono.Focus()
        End If
    End Sub
    Private Sub Ventas_KeyDown(sender As System.Object, e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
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
            If (DataGridView1.RowCount > 0) Then
                If (x = 1) Then
                    guardarsincliente()
                Else
                    GUARDAR()
                End If
            Else
                MsgBox("Porfavor Agregue Productos al Carrito")
            End If
            
        End If

        If e.Control And e.KeyCode = Keys.N Then
            NUEVO()
        End If
        If e.Control And e.KeyCode = Keys.B Then
            BUSCAR_CLIENTE()
        End If

    End Sub
    Private Sub txtdireccion_KeyPress(sender As System.Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txtdireccion.KeyPress
        Dim A, B As String
        A = Mid(txtApellidos.Text, 1, 1)
        B = Mid(txtApellidos.Text, 2, Len(txtApellidos.Text))
        txtApellidos.Text = A.ToUpper & "" & B
    End Sub
End Class