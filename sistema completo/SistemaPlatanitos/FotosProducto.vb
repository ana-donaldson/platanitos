
Imports System.Data.SqlClient
Imports System.IO
Imports System.Globalization
Imports System.Diagnostics

Public Class FotosProducto

    Private cargando As Boolean = False
    Private latitud As Decimal
    Private longitud As Decimal

    ' ==================== INICIAR FORMULARIO ====================

    Private Sub FotosProducto_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        dgvFotos.ReadOnly = True
        dgvFotos.AllowUserToAddRows = False
        dgvFotos.AllowUserToDeleteRows = False
        dgvFotos.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvFotos.MultiSelect = False
        dgvFotos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        picFoto.SizeMode = PictureBoxSizeMode.Zoom

        cboProducto.DropDownStyle = ComboBoxStyle.DropDownList

        LimpiarDetalles()
        CargarProductos()
        CargarFotos()

    End Sub

    ' ==================== CARGAR PRODUCTOS ====================

    Private Sub CargarProductos()

        cargando = True

        Try

            Using CN As SqlConnection = DatosMantenimiento.Conexion()

                Dim consulta As String =
                    "SELECT COD_PRO, PRODUCTO FROM dbo.PRODUCTOS ORDER BY PRODUCTO"

                Using adaptador As New SqlDataAdapter(consulta, CN)

                    Dim tabla As New DataTable

                    adaptador.Fill(tabla)

                    Dim fila As DataRow = tabla.NewRow()

                    fila("COD_PRO") = ""
                    fila("PRODUCTO") = "Todos los productos"

                    tabla.Rows.InsertAt(fila, 0)

                    cboProducto.DisplayMember = "PRODUCTO"
                    cboProducto.ValueMember = "COD_PRO"
                    cboProducto.DataSource = tabla
                    cboProducto.SelectedIndex = 0

                End Using

            End Using

        Catch ex As Exception

            MessageBox.Show("Error al cargar productos: " & ex.Message)

        Finally

            cargando = False

        End Try

    End Sub

    ' ==================== CARGAR FOTOGRAFIAS ====================

    Private Sub CargarFotos()

        cargando = True

        LimpiarDetalles()

        Try

            Using CN As SqlConnection = DatosMantenimiento.Conexion()

                Dim consulta As String =
                    "SELECT F.COD_FOTO, P.PRODUCTO, E.USUARIO, F.FECHA " &
                    "FROM dbo.FOTOS_PRODUCTOS F " &
                    "INNER JOIN dbo.PRODUCTOS P ON F.COD_PRO = P.COD_PRO " &
                    "INNER JOIN dbo.EMPLEADOS E ON F.COD_EMP = E.COD_EMP " &
                    "WHERE F.ESTADO = 'A' "

                Dim codigo As String = Convert.ToString(cboProducto.SelectedValue).Trim()
                If codigo <> "" Then

                    consulta &= "AND F.COD_PRO = @producto "

                End If

                consulta &= "ORDER BY F.FECHA DESC"

                Using cmd As New SqlCommand(consulta, CN)

                    If codigo <> "" Then

                        cmd.Parameters.Add("@producto", SqlDbType.Char, 5).Value = codigo

                    End If

                    Using adaptador As New SqlDataAdapter(cmd)

                        Dim tabla As New DataTable

                        adaptador.Fill(tabla)

                        dgvFotos.DataSource = tabla

                    End Using

                End Using

            End Using

            dgvFotos.Columns("COD_FOTO").HeaderText = "Codigo"
            dgvFotos.Columns("PRODUCTO").HeaderText = "Producto"
            dgvFotos.Columns("USUARIO").HeaderText = "Empleado"
            dgvFotos.Columns("FECHA").HeaderText = "Fecha"

            dgvFotos.ClearSelection()

        Catch ex As Exception

            MessageBox.Show("Error al cargar fotografias: " & ex.Message)

        Finally

            cargando = False

        End Try

    End Sub

    ' ==================== MOSTRAR FOTOGRAFIA ====================

    Private Sub MostrarFoto(ByVal codigo As Integer)

        LimpiarDetalles()

        Try

            Using CN As SqlConnection = DatosMantenimiento.Conexion()

                Dim consulta As String =
                    "SELECT F.FOTO, F.FECHA, F.OBSERVACION, " &
                    "F.LATITUD, F.LONGITUD, E.USUARIO " &
                    "FROM dbo.FOTOS_PRODUCTOS F " &
                    "INNER JOIN dbo.EMPLEADOS E ON F.COD_EMP = E.COD_EMP " &
                    "WHERE F.COD_FOTO = @codigo AND F.ESTADO = 'A'"

                Using cmd As New SqlCommand(consulta, CN)

                    cmd.Parameters.Add("@codigo", SqlDbType.Int).Value = codigo

                    CN.Open()

                    Using dr As SqlDataReader = cmd.ExecuteReader()

                        If dr.Read() Then

                            If Not IsDBNull(dr("FOTO")) Then

                                Dim imagen As Byte() = CType(dr("FOTO"), Byte())

                                Using memoria As New MemoryStream(imagen)

                                    Using original As Image = Image.FromStream(memoria)

                                        picFoto.Image = New Bitmap(original)

                                    End Using

                                End Using

                            End If

                            lblEmpleado.Text =
                                "Empleado: " & Convert.ToString(dr("USUARIO"))

                            lblFecha.Text =
                                "Fecha: " & Convert.ToDateTime(dr("FECHA")).ToString("dd/MM/yyyy HH:mm")

                            lblObservacion.Text =
                                "Observacion: " & Convert.ToString(dr("OBSERVACION"))

                            latitud = Convert.ToDecimal(dr("LATITUD"))
                            longitud = Convert.ToDecimal(dr("LONGITUD"))

                            lblUbicacion.Text =
                                "Ubicacion: " & latitud.ToString() & ", " & longitud.ToString()

                            btnMapa.Enabled = True

                        End If

                    End Using

                End Using

            End Using

        Catch ex As Exception

            MessageBox.Show("Error al mostrar fotografia: " & ex.Message)

        End Try

    End Sub

    ' ==================== SELECCIONAR FILA ====================

    Private Sub dgvFotos_SelectionChanged(sender As Object, e As EventArgs) Handles dgvFotos.SelectionChanged

        If cargando Then Return

        If dgvFotos.SelectedRows.Count = 0 Then

            LimpiarDetalles()
            Return

        End If

        Dim codigo As Integer =
            Convert.ToInt32(dgvFotos.SelectedRows(0).Cells("COD_FOTO").Value)

        MostrarFoto(codigo)

    End Sub

    ' ==================== FILTRAR PRODUCTOS ====================

    Private Sub cboProducto_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboProducto.SelectedIndexChanged

        If cargando Then Return

        CargarFotos()

    End Sub

    ' ==================== ACTUALIZAR ====================

    Private Sub btnActualizar_Click(sender As Object, e As EventArgs) Handles btnActualizar.Click

        CargarFotos()

    End Sub

    ' ==================== ABRIR MAPA ====================

    Private Sub btnMapa_Click(sender As Object, e As EventArgs) Handles btnMapa.Click

        Try

            Dim url As String =
                "https://www.google.com/maps?q=" &
                latitud.ToString(CultureInfo.InvariantCulture) & "," &
                longitud.ToString(CultureInfo.InvariantCulture)

            Dim navegador As New ProcessStartInfo(url)

            navegador.UseShellExecute = True

            Process.Start(navegador)

        Catch ex As Exception

            MessageBox.Show("No se pudo abrir el mapa: " & ex.Message)

        End Try

    End Sub

    ' ==================== LIMPIAR DETALLES ====================

    Private Sub LimpiarDetalles()

        If picFoto.Image IsNot Nothing Then

            picFoto.Image.Dispose()
            picFoto.Image = Nothing

        End If

        lblEmpleado.Text = "Empleado:"
        lblFecha.Text = "Fecha:"
        lblObservacion.Text = "Observacion:"
        lblUbicacion.Text = "Ubicacion:"

        btnMapa.Enabled = False

    End Sub

    ' ==================== SALIR ====================

    Private Sub btnSalir_Click(sender As Object, e As EventArgs) Handles btnSalir.Click

        Me.Close()

    End Sub

    Private Sub FotosProducto_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed

        LimpiarDetalles()

    End Sub

End Class
