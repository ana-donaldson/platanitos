Imports System.Data.SqlClient
Imports System.IO
Public Class ReporteVentas
    Dim cn As SqlConnection = DatosMantenimiento.Conexion
    Private Sub ReporteVentas_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim ds As New DataSet
        Dim daCategories As New SqlDataAdapter("select FC.COD_CABECERA,COD_CLI,DIRECCION,COD_DIST,TELEFONO,FECHA,COD_PRO,CANTIDAD,PRECIO,TOTAL from FACTURA_CABECERA FC, FACTURA_DETALLE FD WHERE FC.COD_CABECERA=FD.COD_CABECERA", cn)
        ds.Clear()
        daCategories.Fill(ds, "FACTURA")
        DataGridView1.DataSource = ds
        DataGridView1.DataMember = "FACTURA"
    End Sub

    Private Sub btnsalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Close()
    End Sub

    Private Sub CheckBox1_Click(sender As System.Object, e As System.EventArgs) Handles CheckBox1.Click
        If (CheckBox1.Checked = True) Then
            cbodia.Enabled = True
        Else
            cbodia.Enabled = False
        End If
    End Sub
    Private Sub CheckBox2_Click(sender As System.Object, e As System.EventArgs) Handles CheckBox2.Click
        If (CheckBox2.Checked = True) Then
            cbomes.Enabled = True
        Else
            cbomes.Enabled = False
        End If
    End Sub
    Private Sub CheckBox3_Click(sender As System.Object, e As System.EventArgs) Handles CheckBox3.Click
        If (CheckBox3.Checked = True) Then
            cboaño.Enabled = True
        Else
            cboaño.Enabled = False
        End If
    End Sub
    Public Sub BUSCAR()
        Dim buscar As String
        buscar = "select FC.COD_CABECERA,COD_CLI,DIRECCION,COD_DIST,TELEFONO,FECHA,COD_PRO,CANTIDAD,PRECIO,TOTAL from FACTURA_CABECERA FC, FACTURA_DETALLE FD WHERE FC.COD_CABECERA = FD.COD_CABECERA"
        If (CheckBox1.Checked = True) Then
            buscar += " And Day(FECHA)=(" + cbodia.Text + ")"
        End If

        If (CheckBox2.Checked = True) Then
            buscar += " And month(FECHA)=(" + (cbomes.SelectedIndex + 1).ToString + ")"
        Else
            buscar += " And month(FECHA)=(" + Month(Now).ToString + ")"
        End If

        If (CheckBox3.Checked = True) Then
            buscar += " And year(FECHA)=(" + cboaño.Text.ToString + ")"
        Else
            buscar += " And year(FECHA)=(" + Year(Now).ToString + ")"
        End If

        Dim ds As New DataSet
        Dim daCategories As New SqlDataAdapter(buscar, cn)
        ds.Clear()
        daCategories.Fill(ds, "FACTURA")
        DataGridView1.DataSource = ds
        DataGridView1.DataMember = "FACTURA"
    End Sub
    Private Sub ReporteVentas_KeyDown(sender As System.Object, e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
        If e.Control And e.KeyCode = Keys.B Then
            BUSCAR()
        End If
        If e.Control And e.KeyCode = Keys.S Then
            Close()
        End If

    End Sub
End Class