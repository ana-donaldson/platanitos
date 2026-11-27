Imports System.Data.SqlClient
Imports System.IO
Public Class ReporteEmpleado
    Dim cn As SqlConnection = DatosMantenimiento.Conexion
    Private Sub btnsalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Close()
    End Sub
    Private Sub ReporteEmpleado_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        Dim ds As New DataSet
        Dim daCategories As New SqlDataAdapter("SELECT COD_EMP,NOMBRES,APELLIDOS,DNI,DIRECCION,USUARIO FROM EMPLEADOS", cn)
        ds.Clear()
        daCategories.Fill(ds, "EMPLE")
        DataGridView1.DataSource = ds
        DataGridView1.DataMember = "EMPLE"
    End Sub
    Private Sub txtnombre_TextChanged(sender As System.Object, e As System.EventArgs) Handles txtnombre.TextChanged
        Dim ds As New DataSet
        Dim da As New SqlDataAdapter("", cn)
        If txtnombre.Text.Length > 0 Then
            da = New SqlDataAdapter("SELECT COD_EMP,NOMBRES,APELLIDOS,DNI,DIRECCION,USUARIO FROM EMPLEADOS  where nombres like '" + txtnombre.Text + "%'", cn)
        Else
            da = New SqlDataAdapter("SELECT COD_EMP,NOMBRES,APELLIDOS,DNI,DIRECCION,USUARIO FROM EMPLEADOS", cn)
        End If
        da.Fill(ds, "EMPLE")
        DataGridView1.DataSource = ds.Tables("EMPLE")
    End Sub
    Private Sub ReporteEmpleado_KeyDown(sender As System.Object, e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
        If e.Control And e.KeyCode = Keys.S Then
            Close()
        End If
    End Sub
End Class