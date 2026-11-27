Imports System.Data.SqlClient
Imports System.IO
Imports Microsoft.Office.Interop
Public Class Factura
    Dim conecta As SqlConnection = DatosMantenimiento.Conexion
    Private Sub Factura_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        DataGridView1.AllowUserToAddRows = False

        Dim codfac, AUT As String
        Dim DS3 As New DataSet
        Dim DA3 As New SqlDataAdapter("select MAX(COD_CABECERA) from factura_detalle", conecta)
        DA3.Fill(DS3, "datitos")
        codfac = DS3.Tables("datitos").Rows(0)(0).ToString
        If (Integer.Parse(codfac) > 0) Then
            AUT = Mid(codfac, 5, Len(codfac))
            Dim SING As Integer = Integer.Parse(AUT) + 1
            txtnumfact.Text = Mid(codfac, 1, (Len(codfac) - 2)) & "" & SING
        End If

        lblfecha.Text = DateTime.Now().ToShortDateString()
        Dim ds2 As New DataSet
        Dim proceso As New SqlDataAdapter("SELECT * FROM CLIENTE_PROCESO", conecta)
        ds2.Clear()
        proceso.Fill(ds2, "PROCESO")
        Dim COD As String = ds2.Tables("PROCESO").Rows(0)(0).ToString
        Dim ds As New DataSet
        Dim daCategories As New SqlDataAdapter("SELECT * FROM CLIENTES WHERE COD_CLI='" + COD + "'", conecta)
        ds.Clear()
        daCategories.Fill(ds, "CLIENTE")
        Dim nom, ape As String
        nom = ds.Tables("CLIENTE").Rows(0)(1).ToString
        ape = ds.Tables("CLIENTE").Rows(0)(2).ToString
        txtdireccion.Text = ds.Tables("CLIENTE").Rows(0)(4).ToString
        txtdistrito.Text = DatosMantenimiento.BuscarNombreDistrito(ds.Tables("CLIENTE").Rows(0)(7).ToString)
        txttelefono.Text = ds.Tables("CLIENTE").Rows(0)(3).ToString
        txtnomcli.Text = nom & " " & ape
        Dim ds1 As New DataSet
        Dim carrito As New SqlDataAdapter("SELECT PRODUCTO,PRECIO,CANTIDAD,TOTAL FROM CARRITO", conecta)
        ds1.Clear()
        carrito.Fill(ds1, "producto")
        DataGridView1.DataSource = ds1
        DataGridView1.DataMember = ("producto")

        Dim TOTAL, IGV, SUBTOTAL As Integer

        For I = 0 To DataGridView1.RowCount - 1
            SUBTOTAL = SUBTOTAL + (DataGridView1.Rows(I).Cells(3).Value)
        Next
        IGV = SUBTOTAL * 0.18F
        TOTAL = SUBTOTAL + IGV
        txtsubtotal.Text = SUBTOTAL & ".00"
        txtigv.Text = IGV & ".00"
        txttotalpagar.Text = TOTAL & ".00"

    End Sub
    Public Sub IMPRIMIR()
        DatosMantenimiento.Ejecutar("TRUNCATE TABLE CARRITO")
        DatosMantenimiento.Ejecutar("TRUNCATE TABLE CLIENTE_PROCESO")
        Try
            MsgBox("Generando Factura")
            Dim posicion As Integer
            Dim nom As String
            posicion = InStr(txtnomcli.Text, " ")
            nom = Mid(txtnomcli.Text, 1, posicion - 1)
            Dim codcli As String = DatosMantenimiento.BuscarCodigoCliente(nom)
            Dim coddist As String = DatosMantenimiento.BuscarIdDistritos(txtdistrito.Text)
            DatosMantenimiento.Ejecutar("INSERT INTO FACTURA_CABECERA VALUES('" + txtnumfact.Text + "','" + codcli + "','" + txtdireccion.Text + _
                                        "','" + coddist + "','" + txttelefono.Text + "','" + lblfecha.Text + "')")
            Dim producto, codpro As String
            Dim can, pre, total As Integer

            For i = 0 To DataGridView1.RowCount - 1
                producto = DataGridView1.Rows(i).Cells(0).Value
                codpro = DatosMantenimiento.BuscarCodigoProducto(producto)
                can = DataGridView1.Rows(i).Cells(1).Value
                pre = DataGridView1.Rows(i).Cells(2).Value
                total = DataGridView1.Rows(i).Cells(3).Value

                Dim CMD As New SqlCommand("FACTURA_INSERT", conecta)
                Dim PAR As New SqlParameter
                conecta.Open()
                With CMD
                    .CommandType = CommandType.StoredProcedure
                    PAR = .Parameters.Add("@CONDICION", SqlDbType.VarChar, 1)
                    PAR.Value = "I"
                    PAR = .Parameters.Add("@COD_CABECERA", SqlDbType.Char, 6)
                    PAR.Value = txtnumfact.Text
                    PAR = .Parameters.Add("@COD_PRO", SqlDbType.Char, 5)
                    PAR.Value = codpro
                    PAR = .Parameters.Add("@CANTIDAD", SqlDbType.Int)
                    PAR.Value = can
                    PAR = .Parameters.Add("@PRECIO", SqlDbType.Decimal, 7.2)
                    PAR.Value = pre
                    PAR = .Parameters.Add("@TOTAL", SqlDbType.Decimal, 7.2)
                    PAR.Value = total
                    .ExecuteNonQuery()
                    conecta.Close()
                End With

            Next
            Dim SUM As Integer = Integer.Parse(txtnumfact.Text)
            SUM += 1

        Catch ex As Exception

        End Try
        Close()
    End Sub
    Public Sub CANCELAR()
        DatosMantenimiento.Ejecutar("TRUNCATE TABLE CLIENTE_PROCESO")
        DatosMantenimiento.Ejecutar("TRUNCATE TABLE CARRITO")
        Close()
    End Sub
    Private Sub Factura_KeyDown(sender As System.Object, e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
        If e.Control And e.KeyCode = Keys.S Then
            IMPRIMIR()
        End If
        If e.Control And e.KeyCode = Keys.C Then
            CANCELAR()
        End If
    End Sub
End Class