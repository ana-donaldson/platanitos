Imports System.Data.SqlClient
Imports System.IO
Public Class BuscarEmpleado
    Dim cn As SqlConnection = DatosMantenimiento.Conexion
    Public Sub ACEPTAR()
        Dim COD, NOMBRE, APE, DIRE, COD_DIST, DNI, EMAIL, FECNAC, FECON, USUARIO, PASS, ESTADO, SEXO As String
        With DataGridView1.CurrentRow
            COD = .Cells(0).Value
            NOMBRE = .Cells(1).Value
            APE = .Cells(2).Value
            DIRE = .Cells(3).Value
            COD_DIST = .Cells(4).Value
            DNI = .Cells(5).Value
            EMAIL = .Cells(6).Value
            FECNAC = .Cells(7).Value
            FECON = .Cells(8).Value
            USUARIO = .Cells(9).Value
            PASS = .Cells(10).Value
            ESTADO = .Cells(11).Value
            SEXO = .Cells(12).Value

        End With
        Empleado.txtcod.Text = COD
        Empleado.txtnombres.Text = NOMBRE
        Empleado.txtapellidos.Text = APE
        Empleado.txtdireccion.Text = DIRE
        Dim NOMDIST As String = DatosMantenimiento.BuscarNombreDistrito(COD_DIST)
        Empleado.cbodistritos.SelectedItem = NOMDIST
        Empleado.txtdni.Text = DNI
        Empleado.txtemail.Text = EMAIL
        Empleado.txtfechanac.Text = FECNAC
        Empleado.txtfechacon.Text = FECON
        Empleado.txtusuario.Text = USUARIO
        Empleado.txtcontraseña.Text = PASS
        If (ESTADO = "A") Then
            Empleado.rbactivo.Checked = True
        Else
            Empleado.rbinactivo.Checked = True
        End If
        If (SEXO = "M") Then
            Empleado.rbmasculino.Checked = True
        Else
            Empleado.rbfemenino.Checked = True
        End If

        Dim ds As New DataSet
        Dim fotito As New SqlDataAdapter("Select foto from empleados where COD_EMP='" + COD + "'", cn)
        ds.Clear()
        fotito.Fill(ds, "fotito")
        Dim valor As Byte() = CType(ds.Tables("fotito").Rows(0)(0), Byte())
        Dim memoria As New MemoryStream(valor)
        Dim mapabits As New Bitmap(memoria)
        Empleado.PictureBox1.Image = mapabits : valor = Nothing
        Close()
    End Sub
    Private Sub BuscarEmpleado_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        Dim ds As New DataSet
        Dim daCategories As New SqlDataAdapter("SELECT * FROM EMPLEADOS", cn)
        ds.Clear()
        daCategories.Fill(ds, "EMPLE")
        DataGridView1.DataSource = ds
        DataGridView1.DataMember = "EMPLE"
    End Sub

    Private Sub txtnombre_TextChanged(sender As System.Object, e As System.EventArgs) Handles txtnombre.TextChanged
        Dim ds As New DataSet
        Dim da As New SqlDataAdapter("", cn)
        If txtnombre.Text.Length > 0 Then
            da = New SqlDataAdapter("SELECT * from empleados  where nombres like '" + txtnombre.Text + "%'", cn)
        Else
            da = New SqlDataAdapter("SELECT * FROM EMPLEADOS", cn)
        End If
        da.Fill(ds, "EMPLE")
        DataGridView1.DataSource = ds.Tables("EMPLE")
    End Sub

    Private Sub BuscarEmpleado_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
        If e.Control And e.KeyCode = Keys.Q Then
            ACEPTAR()
        End If
        If e.Control And e.KeyCode = Keys.S Then
            Close()
        End If
    End Sub
End Class