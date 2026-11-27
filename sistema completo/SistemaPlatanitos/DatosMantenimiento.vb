Imports System.Data.SqlClient
Imports System.IO
Public Class DatosMantenimiento
    Public Shared Function Conexion() As SqlConnection
        Dim Conectar As New SqlConnection("SERVER=localhost\SQLEXPRESS;DATABASE=PLATANITOS;Integrated Security=True;TrustServerCertificate=True;")
        Return Conectar
    End Function
    Public Shared Sub PoblarDistritos(ByVal dat As ComboBox)
        Dim dr As SqlDataReader
        Dim CN As SqlConnection = Conexion()
        Dim cmd As New SqlCommand("select DISTRITO from distritos", CN)
        CN.Open()
        dr = cmd.ExecuteReader
        dat.Items.Clear()
        While dr.Read
            dat.Items.Add(dr("DISTRITO"))
        End While
        CN.Close()
        cmd.Dispose()
    End Sub
    Public Shared Sub PoblarCategoria(ByVal dat As ComboBox)
        Dim dr As SqlDataReader
        Dim CN As SqlConnection = Conexion()
        Dim cmd As New SqlCommand("select CATEGORIA from CATEGORIA", CN)
        CN.Open()
        dr = cmd.ExecuteReader
        dat.Items.Clear()
        While dr.Read
            dat.Items.Add(dr("CATEGORIA"))
        End While
        CN.Close()
        cmd.Dispose()
    End Sub
    Public Shared Sub PoblarTipo(ByVal cat As String, ByVal dat As ComboBox)
        Dim dr As SqlDataReader
        Dim CN As SqlConnection = Conexion()
        Dim cmd As New SqlCommand("select TIPO from TIPO where cod_cat='" + cat + "'", CN)
        CN.Open()
        dr = cmd.ExecuteReader
        dat.Items.Clear()
        While dr.Read
            dat.Items.Add(dr("TIPO"))
        End While
        CN.Close()
        cmd.Dispose()
    End Sub
    Public Shared Function BuscarIdDistritos(ByVal nom As String) As String
        Dim codigo As String = ""
        Dim CN As SqlConnection = Conexion()
        Dim cadena As String = "select COD_DIST from DISTRITOS where DISTRITO='" + nom + "'"
        Dim dr As SqlDataReader
        Dim cmd As New SqlCommand(cadena, CN)
        CN.Open()
        dr = cmd.ExecuteReader()
        While dr.Read
            codigo = dr("COD_DIST")
        End While
        CN.Close()
        cmd.Dispose()
        Return codigo
    End Function
    Public Shared Function BuscarNombreDistrito(ByVal cod As String) As String
        Dim codigo As String = ""
        Dim CN As SqlConnection = Conexion()
        Dim cadena As String = "select DISTRITO from DISTRITOS where COD_DIST='" + cod + "'"
        Dim dr As SqlDataReader
        Dim cmd As New SqlCommand(cadena, CN)
        CN.Open()
        dr = cmd.ExecuteReader()
        While dr.Read
            codigo = dr("DISTRITO")
        End While
        CN.Close()
        cmd.Dispose()
        Return codigo
    End Function
    Public Shared Function BuscarCodigoCategoria(ByVal nom As String) As String
        Dim codigo As String = ""
        Dim CN As SqlConnection = Conexion()
        Dim cadena As String = "select COD_CAT from CATEGORIA where CATEGORIA='" + nom + "'"
        Dim dr As SqlDataReader
        Dim cmd As New SqlCommand(cadena, CN)
        CN.Open()
        dr = cmd.ExecuteReader()
        While dr.Read
            codigo = dr("COD_CAT")
        End While
        CN.Close()
        cmd.Dispose()
        Return codigo
    End Function
    Public Shared Function BuscarCodigoTipo(ByVal nom As String) As String
        Dim codigo As String = ""
        Dim CN As SqlConnection = Conexion()
        Dim cadena As String = "select COD_TIPO  from tipo where TIPO='" + nom + "'"
        Dim dr As SqlDataReader
        Dim cmd As New SqlCommand(cadena, CN)
        CN.Open()
        dr = cmd.ExecuteReader()
        While dr.Read
            codigo = dr("COD_TIPO")
            End While
        CN.Close()
        cmd.Dispose()
        Return codigo
    End Function
    Public Shared Function BuscarCodigoCliente(ByVal nom As String) As String
        Dim codigo As String = ""
        Dim CN As SqlConnection = Conexion()
        Dim cadena As String = "select COD_CLI  from CLIENTES where NOMBRES='" + nom + "'"
        Dim dr As SqlDataReader
        Dim cmd As New SqlCommand(cadena, CN)
        CN.Open()
        dr = cmd.ExecuteReader()
        While dr.Read
            codigo = dr("COD_CLI")
        End While
        CN.Close()
        cmd.Dispose()
        Return codigo
    End Function
    Public Shared Function BuscarCodigoProducto(ByVal nom As String) As String
        Dim codigo As String = ""
        Dim CN As SqlConnection = Conexion()
        Dim cadena As String = "select COD_PRO FROM PRODUCTOS WHERE PRODUCTO='" + nom + "'"
        Dim dr As SqlDataReader
        Dim cmd As New SqlCommand(cadena, CN)
        CN.Open()
        dr = cmd.ExecuteReader()
        While dr.Read
            codigo = dr("COD_PRO")
        End While
        CN.Close()
        cmd.Dispose()
        Return codigo
    End Function

    Public Shared Sub Ejecutar(ByVal cadena As String)
        Dim CN As SqlConnection = Conexion()
        Try
            Dim cmd As New SqlCommand(cadena, CN)
            CN.Open()
            cmd.ExecuteNonQuery()
            CN.Close()
            cmd.Dispose()
        Catch ex As Exception
            MsgBox(ex.ToString)
        End Try
    End Sub
End Class
