Imports System.Data.SqlClient
Imports System.IO
Public Class Empleado
    Dim conectar As SqlConnection = DatosMantenimiento.Conexion
    Dim x As Integer = 0
    Dim NOMBREARCHIVO As String = 0
    Dim SW As Integer = 0
    Public Sub BLOQUEO(ByVal OP As Boolean)
        txtnombres.Enabled = OP
        txtapellidos.Enabled = OP : txtdireccion.Enabled = OP : txtemail.Enabled = OP : txtfechacon.Enabled = OP
        PictureBox1.Enabled = OP : txtdni.Enabled = OP : txtfechanac.Enabled = OP : cbodistritos.Enabled = OP
        txtusuario.Enabled = OP : txtcontraseña.Enabled = OP
    End Sub
    Public Sub LIMPIAR()
        txtnombres.Text = ""
        txtapellidos.Text = "" : txtdireccion.Text = "" : txtemail.Text = "" : txtfechacon.Text = "" : txtfechanac.Text = ""
        PictureBox1.Image = Nothing : txtdni.Text = "" : cbodistritos.SelectedIndex = 0
        txtusuario.Text = "" : txtcontraseña.Text = ""
    End Sub
    Public Sub NUEVO()
        LIMPIAR()
        BLOQUEO(True)
        x = 0
        LIMPIAR()
        Dim COD, AUT As String
        Dim DS As New DataSet
        Dim DA1 As New SqlDataAdapter("select max(COD_EMP)from empleados", conectar)
        DA1.Fill(DS, "datitos")
        COD = DS.Tables("datitos").Rows(0)(0).ToString
        If (Len(COD) > 0) Then
            AUT = Mid(COD, 5, Len(COD))
            Dim SING As Integer = Integer.Parse(AUT) + 1
            txtcod.Text = Mid(COD, 1, (Len(COD) - 1)) & "" & SING
        ElseIf (Len(COD) > 9) Then
            txtcod.Text = "E0010"
        Else

            txtcod.Text = "E0001"
        End If
    End Sub
    Public Sub GUARDAR()
        Dim usuario As String = "SELECT USUARIO FROM EMPLEADOS WHERE USUARIO='" + txtusuario.Text + "'"
        conectar.Open()
        Dim Cadena1 As SqlDataAdapter = New SqlDataAdapter(usuario, conectar)
        Dim Dt1 As DataTable = New DataTable
        Cadena1.Fill(Dt1)
        conectar.Close()

        Dim Consulta As String = "SELECT DNI FROM EMPLEADOS WHERE DNI='" + txtdni.Text + "'"
        conectar.Open()
        Dim Cadena As SqlDataAdapter = New SqlDataAdapter(Consulta, conectar)
        Dim Dt As DataTable = New DataTable
        Cadena.Fill(Dt)
        conectar.Close()

        Dim coddist As String = DatosMantenimiento.BuscarIdDistritos(cbodistritos.Text)
        Dim sexo As String
        Dim estado As String
        If (rbactivo.Checked = True) Then
            estado = "A"
        Else
            estado = "I"
        End If
        If (rbfemenino.Checked = True) Then
            sexo = "F"
        Else
            sexo = "M"
        End If

        If (txtnombres.Text = "" Or txtapellidos.Text = "" Or txtdireccion.Text = "" Or txtdni.Text = "" Or txtemail.Text = "" Or rbfemenino.Checked = False And rbmasculino.Checked = False _
          Or cbodistritos.SelectedIndex = -1 Or txtusuario.Text = "" Or txtcontraseña.Text = "" Or PictureBox1.Image Is Nothing Or rbinactivo.Checked = False And rbactivo.Checked = False) Then
            MsgBox("Complete los campos")
        Else
            If (Len(txtdni.Text) = 8) Then
                If (Dt.Rows.Count = 0) Then
                    If (Dt1.Rows.Count = 0) Then
                        Try
                            If (x = 0) Then

                                'CODIFICANDO O CAMBIANDO EL FORMATO DEL ARCHIVO DE IMAGEN
                                Dim FSFOTO As New FileStream(NOMBREARCHIVO, FileMode.Open, FileAccess.Read)
                                Dim INFOFOTO As FileInfo = New FileInfo(NOMBREARCHIVO)
                                Dim TEMPORAL As Long = INFOFOTO.Length
                                Dim LONGITUD As Long = Convert.ToInt32(TEMPORAL)
                                Dim IMAGEN(LONGITUD) As Byte
                                FSFOTO.Read(IMAGEN, 0, LONGITUD)
                                FSFOTO.Close()
                                'GRABANDO LOS DATOS DEL CLIENTE
                                Dim CMD As New SqlCommand("MANTENIMIENTO_EMPLEADO", conectar)
                                Dim PAR As New SqlParameter
                                conectar.Open()
                                With CMD
                                    .CommandType = CommandType.StoredProcedure
                                    PAR = .Parameters.Add("@CONDICION", SqlDbType.VarChar, 1)
                                    PAR.Value = "I"
                                    PAR = .Parameters.Add("@CONDICION2", SqlDbType.VarChar, 2)
                                    PAR.Value = ""
                                    PAR = .Parameters.Add("@COD_EMP", SqlDbType.Char, 5)
                                    PAR.Direction = ParameterDirection.Output
                                    PAR.Value = ""
                                    PAR = .Parameters.Add("@NOMBRES", SqlDbType.VarChar, 50)
                                    PAR.Value = txtnombres.Text
                                    PAR = .Parameters.Add("@APELLIDOS", SqlDbType.VarChar, 50)
                                    PAR.Value = txtapellidos.Text
                                    PAR = .Parameters.Add("@DIRECCION", SqlDbType.VarChar, 50)
                                    PAR.Value = txtdireccion.Text
                                    PAR = .Parameters.Add("@COD_DIST", SqlDbType.Char, 5)
                                    PAR.Value = coddist
                                    PAR = .Parameters.Add("@DNI", SqlDbType.Char, 8)
                                    PAR.Value = txtdni.Text
                                    PAR = .Parameters.Add("@EMAIL", SqlDbType.VarChar, 30)
                                    PAR.Value = txtemail.Text
                                    PAR = .Parameters.Add("@FEC_NAC", SqlDbType.Date)
                                    PAR.Value = txtfechanac.Text
                                    PAR = .Parameters.Add("@FEC_CON", SqlDbType.Date)
                                    PAR.Value = txtfechacon.Text
                                    PAR = .Parameters.Add("@USUARIO", SqlDbType.VarChar, 50)
                                    PAR.Value = txtusuario.Text
                                    PAR = .Parameters.Add("@PASS", SqlDbType.VarChar, 50)
                                    PAR.Value = txtcontraseña.Text
                                    PAR = .Parameters.Add("@ESTADO", SqlDbType.Char, 1)
                                    PAR.Value = estado
                                    PAR = .Parameters.Add("@SEXO", SqlDbType.Char, 1)
                                    PAR.Value = sexo
                                    PAR = .Parameters.Add("@FOTO", SqlDbType.Image)
                                    PAR.Value = IMAGEN
                                    .ExecuteNonQuery()
                                    txtcod.Text = .Parameters(2).Value
                                    conectar.Close()
                                End With
                                '  CMD.Dispose() : BLOQUEO(False) : btnnuevo.Text = "NUEVO" : SW = 0 : BTNGRABAR.Enabled = False
                                ' BTNCONSULTAR.Enabled = True : btnactualizar.Enabled = False : NOMBREARCHIVO = ""
                                MsgBox("EL EMPLEADO FUE REGISTRADO EXITOSAMENTE :D ")
                            Else

                            End If
                            BLOQUEO(False)
                        Catch ex As Exception
                            MsgBox(ex.ToString)
                        End Try
                    Else
                        MsgBox("El Nombre de Usuario ya Esta en Uso")
                        txtusuario.Text = ""
                        txtusuario.Focus()
                    End If
                Else
                    MsgBox("El DNI ya Existe")
                    txtdni.Text = ""
                    txtdni.Focus()
                End If
            Else
                MsgBox("El campo DNI debe de contener 8 numeros")
                txtdni.Focus()
            End If
        End If
    End Sub
    Public Sub ACTUALIZAR()
        Dim coddist As String = DatosMantenimiento.BuscarIdDistritos(cbodistritos.Text)
        Dim sexo As String
        Dim estado As String
        If (rbactivo.Checked = True) Then
            estado = "A"
        Else
            estado = "I"
        End If
        If (rbfemenino.Checked = True) Then
            sexo = "F"
        Else
            sexo = "M"
        End If

        Dim RES As String = IIf(SW = 1, "SI", "NO") 'VERIFICANDO SI LA IMAGENES O NO PARA ACTUALIZAR
        'GRABANDO LOS DATOS DEL CLIENTE
        Dim CMD As New SqlCommand("MANTENIMIENTO_EMPLEADO", conectar)
        Dim PAR As New SqlParameter
        conectar.Open()
        With CMD
            .CommandType = CommandType.StoredProcedure
            PAR = .Parameters.Add("@CONDICION", SqlDbType.VarChar, 1)
            PAR.Value = "U"
            PAR = .Parameters.Add("@CONDICION2", SqlDbType.VarChar, 2)
            PAR.Value = RES
            PAR = .Parameters.Add("@COD_EMP", SqlDbType.VarChar, 5)
            PAR.Value = txtcod.Text
            PAR = .Parameters.Add("@NOMBRES", SqlDbType.VarChar, 50)
            PAR.Value = txtnombres.Text
            PAR = .Parameters.Add("@APELLIDOS", SqlDbType.VarChar, 50)
            PAR.Value = txtapellidos.Text
            PAR = .Parameters.Add("@DIRECCION", SqlDbType.VarChar, 50)
            PAR.Value = txtdireccion.Text
            PAR = .Parameters.Add("@COD_DIST", SqlDbType.Char, 5)
            PAR.Value = coddist
            PAR = .Parameters.Add("@DNI", SqlDbType.Char, 8)
            PAR.Value = txtdni.Text
            PAR = .Parameters.Add("@EMAIL", SqlDbType.VarChar, 30)
            PAR.Value = txtemail.Text
            PAR = .Parameters.Add("@FEC_NAC", SqlDbType.Date)
            PAR.Value = txtfechanac.Text
            PAR = .Parameters.Add("@FEC_CON", SqlDbType.Date)
            PAR.Value = txtfechacon.Text
            PAR = .Parameters.Add("@USUARIO", SqlDbType.VarChar, 50)
            PAR.Value = txtusuario.Text
            PAR = .Parameters.Add("@PASS", SqlDbType.VarChar, 50)
            PAR.Value = txtcontraseña.Text
            PAR = .Parameters.Add("@ESTADO", SqlDbType.Char, 1)
            PAR.Value = estado
            PAR = .Parameters.Add("@SEXO", SqlDbType.Char, 1)
            PAR.Value = sexo
            PAR = .Parameters.Add("@FOTO", SqlDbType.Image)
            If SW = 1 Then
                'CODIFICANDO O CAMBIANDO EL FORMATO DEL ARCHIVO DE IMAGEN
                Dim FSFOTO As New FileStream(NOMBREARCHIVO, FileMode.Open, FileAccess.Read)
                Dim INFOFOTO As FileInfo = New FileInfo(NOMBREARCHIVO)
                Dim TEMPORAL As Long = INFOFOTO.Length
                Dim LONGITUD As Long = Convert.ToInt32(TEMPORAL)
                Dim IMAGEN(LONGITUD) As Byte
                FSFOTO.Read(IMAGEN, 0, LONGITUD)
                FSFOTO.Close()
                PAR.Value = IMAGEN
            Else
                Dim IMAGEN(0) As Byte
                PAR.Value = IMAGEN

            End If

            .ExecuteNonQuery() : conectar.Close()
        End With
        MsgBox("EL EMPLEADO FUE ACTUALIZADO EXITOSAMENTE")
        BLOQUEO(False)
    End Sub
    Public Sub EDITAR()
        x = 1
        BLOQUEO(True)
        txtnombres.Focus()
    End Sub
    Public Sub BUSCAR_IMAGEN()
        Try
            With OpenFileDialog1
                .Filter = "(ARCHIVOS JPG)*.JPG|*.JPG"
                .InitialDirectory = "C:\"
                .Title = "FOTOS DE CLIENTES"
                If (.ShowDialog = Windows.Forms.DialogResult.OK) Then
                    NOMBREARCHIVO = .FileName
                    PictureBox1.Image = Image.FromFile(NOMBREARCHIVO)
                End If
                If Len(NOMBREARCHIVO) > 0 Then
                    SW = 1
                Else
                    SW = 0
                End If
            End With
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub
    Private Sub Empleado_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        DatosMantenimiento.PoblarDistritos(cbodistritos)
        BLOQUEO(False)
    End Sub
    Public Sub BUSCAR_REGISTRO()
        BLOQUEO(False)
        Dim buscar As New BuscarEmpleado
        buscar.ShowDialog()

    End Sub
    Private Sub txtnombres_KeyPress(sender As System.Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txtnombres.KeyPress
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

    Private Sub txtapellidos_KeyPress(sender As System.Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txtapellidos.KeyPress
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
        A = Mid(txtnombres.Text, 1, 1)
        B = Mid(txtnombres.Text, 2, Len(txtnombres.Text))
        txtnombres.Text = A.ToUpper & "" & B
    End Sub

    Private Sub txtdni_KeyPress(sender As System.Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txtdni.KeyPress
        If InStr(1, "0123456789.-" & Chr(8), e.KeyChar) = 0 Then
            e.KeyChar = ""
            txtdni.Focus()
        End If

        Dim A, B As String
        A = Mid(txtapellidos.Text, 1, 1)
        B = Mid(txtapellidos.Text, 2, Len(txtapellidos.Text))
        txtapellidos.Text = A.ToUpper & "" & B
    End Sub

    Private Sub Empleado_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
        If e.Control And e.KeyCode = Keys.N Then
            NUEVO()
            txtnombres.Focus()
        End If

        If e.Control And e.KeyCode = Keys.G Then
            If (x = 1) Then
                ACTUALIZAR()
            Else
                GUARDAR()
            End If
        End If


        If e.Control And e.KeyCode = Keys.B Then
            BUSCAR_REGISTRO()
        End If

        If e.Control And e.KeyCode = Keys.I Then
            BUSCAR_IMAGEN()
        End If
        If e.Control And e.KeyCode = Keys.S Then
            Close()
        End If
        If e.Control And e.KeyCode = Keys.E Then
            EDITAR()
        End If

    End Sub

    Private Sub GroupBox1_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GroupBox1.Enter

    End Sub
End Class