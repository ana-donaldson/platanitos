Imports System.Data.SqlClient
Imports System.IO
Public Class Cliente
    Dim conecta As SqlConnection = DatosMantenimiento.Conexion
    Dim x As Integer = 0
    Private Sub Cliente_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        DataGridView1.AllowUserToAddRows = False
        DatosMantenimiento.PoblarDistritos(cbodistrito)
        BLOQUEO(False)
        CARGAR()
    End Sub
    Public Sub SALIR()
        Close()
    End Sub
    Public Sub NUEVO()
        LIMPIAR()
        BLOQUEO(True)
        x = 0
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
    Public Sub ACTUALIZAR()
        x = 1
        BLOQUEO(True)
    End Sub
    Public Sub ACTUALIZANDO()
        Dim coddist As String = DatosMantenimiento.BuscarIdDistritos(cbodistrito.Text)
        Dim sexo As String
        If (rbfe.Checked = True) Then
            sexo = "F"
        Else
            sexo = "M"
        End If

        Dim CMD As New SqlCommand("MANTENIMIENTO_CLIENTES", conecta)
        Dim PAR As New SqlParameter
        conecta.Open()
        With CMD
            .CommandType = CommandType.StoredProcedure
            PAR = .Parameters.Add("@CONDICION", SqlDbType.VarChar, 1)
            PAR.Value = "U"
            PAR = .Parameters.Add("@COD_CLI", SqlDbType.VarChar, 5)
            PAR.Value = txtcod.Text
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
            .ExecuteNonQuery() : conecta.Close()
        End With
        MsgBox("EL CLIENTE FUE ACTUALIZADO EXITOSAMENTE")
        BLOQUEO(False)
    End Sub
    Public Sub GUARDAR()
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

        If (txtnombre.Text = "" Or txtApellidos.Text = "" Or txtdireccion.Text = "" Or txtdni.Text = "" Or txttelefono.Text = "" Or rbfe.Checked = False And rbmas.Checked = False _
            Or cbodistrito.SelectedIndex = -1) Then
            MsgBox("Complete los campos")
        Else
            If (Len(txttelefono.Text) = 7) Then
                If (Len(txtdni.Text) = 8) Then
                    If (Dt.Rows.Count = 0) Then
                        If (Dt1.Rows.Count = 0) Then
                            Dim coddist As String = DatosMantenimiento.BuscarIdDistritos(cbodistrito.Text)
                            Dim sexo As String
                            If (rbfe.Checked = True) Then
                                sexo = "F"
                            Else
                                sexo = "M"
                            End If

                            Try
                                If (x = 0) Then

                                    'GRABANDO LOS DATOS DEL CLIENTE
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
                                    '  CMD.Dispose() : BLOQUEO(False) : btnnuevo.Text = "NUEVO" : SW = 0 : BTNGRABAR.Enabled = False
                                    ' BTNCONSULTAR.Enabled = True : btnactualizar.Enabled = False : NOMBREARCHIVO = ""
                                    MsgBox("EL CLIENTE FUE REGISTRADO EXITOSAMENTE :D ")
                                Else
                                    '..............
                                End If
                                BLOQUEO(False)
                            Catch ex As Exception
                                MsgBox(ex.ToString)
                            End Try
                            CARGAR()
                        Else
                            MsgBox("El Telefono Ya Existe")
                            txttelefono.Text = ""
                            txttelefono.Focus()
                        End If
                    Else
                        MsgBox("El DNI ya existe")
                        txtdni.Text = ""
                        txtdni.Focus()
                    End If
                Else
                    MsgBox("El campo dni debe de contener 8 numeros")
                    txtdni.Focus()
                End If
            Else
                MsgBox("El Campo Telefono debe de contener 7 numeros")
                txttelefono.Focus()
            End If
        End If
    End Sub
    Sub displayar_registros()
        With DataGridView1.CurrentRow
            txtcod.Text = .Cells(0).Value
            txtnombre.Text = .Cells(1).Value
            txtApellidos.Text = .Cells(2).Value
            txttelefono.Text = .Cells(3).Value
            txtdireccion.Text = .Cells(4).Value
            txtdni.Text = .Cells(5).Value

            If (.Cells(6).Value.ToString = "M") Then
                rbmas.Checked = True
            Else
                rbfe.Checked = True
            End If
            cbodistrito.Text = DatosMantenimiento.BuscarNombreDistrito(.Cells(7).Value.ToString)
        End With
        BLOQUEO(False)
    End Sub
    Public Sub CARGAR()
        Dim ds As New DataSet
        Dim daCategories As New SqlDataAdapter("SELECT * FROM CLIENTES", conecta)
        ds.Clear()
        daCategories.Fill(ds, "CLIENTES")
        DataGridView1.DataSource = ds
        DataGridView1.DataMember = "CLIENTES"
    End Sub
    Public Sub BLOQUEO(ByVal OP As Boolean)
        txtnombre.Enabled = OP
        txtApellidos.Enabled = OP : txtdireccion.Enabled = OP
        txtdni.Enabled = OP : cbodistrito.Enabled = OP : txttelefono.Enabled = OP
        rbmas.Enabled = OP : rbfe.Enabled = OP
    End Sub
    Public Sub LIMPIAR()
        txtnombre.Text = ""
        txtApellidos.Text = "" : txtdireccion.Text = "" : txttelefono.Text = ""
        txtdni.Text = "" : cbodistrito.Text = ""
        rbmas.Enabled = False : rbfe.Enabled = False
    End Sub
    Private Sub DataGridView1_DoubleClick(sender As System.Object, e As System.EventArgs) Handles DataGridView1.DoubleClick
        displayar_registros()
    End Sub
    Private Sub txtnombre_KeyPress(sender As System.Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txtnombre.KeyPress
        If Char.IsLetter(e.KeyChar) Then
            e.Handled = False
        ElseIf Char.IsControl(e.KeyChar) Then
            e.Handled = False
        ElseIf Char.IsSeparator(e.KeyChar) Then
            e.Handled = False
        Else
            e.Handled = True
        End If
       
    End Sub
    Private Sub txtApellidos_KeyPress(sender As System.Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txtApellidos.KeyPress
        If Char.IsLetter(e.KeyChar) Then
            e.Handled = False
        ElseIf Char.IsControl(e.KeyChar) Then
            e.Handled = False
        ElseIf Char.IsSeparator(e.KeyChar) Then
            e.Handled = False
        Else
            e.Handled = True
        End If
        Dim A, B As String
        A = Mid(txtnombre.Text, 1, 1)
        B = Mid(txtnombre.Text, 2, Len(txtnombre.Text))
        txtnombre.Text = A.ToUpper & "" & B
    End Sub
    Private Sub txttelefono_KeyPress(sender As System.Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txttelefono.KeyPress
        If InStr(1, "0123456789.-" & Chr(8), e.KeyChar) = 0 Then
            e.KeyChar = ""
            txttelefono.Focus()
        End If
        Dim A, B As String
        A = Mid(txtApellidos.Text, 1, 1)
        B = Mid(txtApellidos.Text, 2, Len(txtApellidos.Text))
        txtApellidos.Text = A.ToUpper & "" & B
    End Sub

    Private Sub txtdni_KeyPress(sender As System.Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txtdni.KeyPress
        If InStr(1, "0123456789.-" & Chr(8), e.KeyChar) = 0 Then
            e.KeyChar = ""
            txtdni.Focus()
        End If
    End Sub
    Private Sub Cliente_KeyDown(sender As System.Object, e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
        If e.Control And e.KeyCode = Keys.N Then
            NUEVO()
            txtnombre.Focus()
        End If
        If e.Control And e.KeyCode = Keys.G Then

            If (x = 1) Then
                ACTUALIZANDO()
            Else
                GUARDAR()
            End If

        End If
        If e.Control And e.KeyCode = Keys.S Then
            SALIR()
        End If

        If e.Control And e.KeyCode = Keys.U Then
            ACTUALIZAR()
            txtnombre.Focus()
        End If

    End Sub
End Class