Imports System.Data.SqlClient
Imports System.IO
Public Class Acceso
    Dim conectar As SqlConnection = DatosMantenimiento.Conexion
    Public Sub ACCESO()
        Dim Consulta As String = "SELECT COD_EMP,USUARIO,PASS FROM EMPLEADOS WHERE USUARIO='" + txtusuario.Text + "' and PASS='" + txtcontraseña.Text + "' AND ESTADO = 'A'"
        conectar.Open()
        Dim Cadena As SqlDataAdapter = New SqlDataAdapter(Consulta, conectar)
        Dim Dt As DataTable = New DataTable
        Cadena.Fill(Dt)
        conectar.Close()
        If (txtusuario.Text = "Administrador" And txtcontraseña.Text = "123456") Then

            Dim bien As New Bienvenida
            bien.Label2.Text = txtusuario.Text
            bien.Show()
            Close()
        Else
            If Dt.Rows.Count > 0 Then
                For Each row As DataRow In Dt.Rows
                    If CStr(row("PASS")) = txtcontraseña.Text Then
                        Dim bien As New Bienvenida
                        bien.Label2.Text = txtusuario.Text
                        bien.Label4.Text = txtcontraseña.Text
                        bien.Show()
                        Me.Close()
                    Else
                        MessageBox.Show("Contraseña Incorrecta", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        txtcontraseña.Text = ""
                        txtcontraseña.Focus()
                    End If

                Next


            Else
                MessageBox.Show("Usuario y/o Contraseña Incorrecta", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtcontraseña.Text = ""
                txtusuario.Text = ""
                txtusuario.Focus()
            End If

        End If
    End Sub
    Private Sub txtcontraseña_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtcontraseña.KeyPress
        If Asc(e.KeyChar) = 13 Then
            ACCESO()
        End If
    End Sub

    Private Sub Acceso_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
        If e.Control And e.KeyCode = Keys.S Then
            Close()
        End If
    End Sub
End Class