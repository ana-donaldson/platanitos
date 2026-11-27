Public Class Menu
    Dim X As Integer = 0
    Public Sub CONTROLUSO(ByVal C As Integer)
    End Sub
    Private Sub SalirToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SalirToolStripMenuItem.Click
        End
    End Sub
    Public Sub OpenChildForm(ByVal parent As Form)
        Dim opened As Boolean = False
        For Each frm As Form In parent.MdiChildren
            If frm.Text = parent.Text Then
                opened = True

            Else
                frm.Close()
            End If
        Next
    End Sub
    Private Sub Menu_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'formulario tamaño escritorio
        Me.Location = Screen.PrimaryScreen.WorkingArea.Location
        Me.Size = Screen.PrimaryScreen.WorkingArea.Size

    End Sub

    Private Sub NotepadToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NotepadToolStripMenuItem.Click
        Shell("Notepad.exe", 1)
    End Sub

    Private Sub WordToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles WordToolStripMenuItem.Click
        Shell("c:\Archivos de programa\Microsoft office\office15\Winword.exe", 1)
    End Sub

    Private Sub CalculadoraToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CalculadoraToolStripMenuItem.Click
        Shell("calc.exe", 1)
    End Sub

    Public Sub VentasToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles VentasToolStripMenuItem.Click
        OpenChildForm(Me)
        Ventas.MdiParent = Me
        Ventas.Show()
    End Sub

    Private Sub OrdenDePedidoToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OrdenDePedidoToolStripMenuItem.Click
        OpenChildForm(Me)
        OrdendePedido.MdiParent = Me
        OrdendePedido.Show()
    End Sub

    Private Sub ToolStripMenuItem5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem5.Click
        OpenChildForm(Me)
        Cliente.MdiParent = Me
        cliente.Show()
    End Sub

    Private Sub ToolStripMenuItem6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem6.Click
        OpenChildForm(Me)
        Empleado.MdiParent = Me
        Empleado.Show()
    End Sub

    Private Sub VentasToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles VentasToolStripMenuItem1.Click
        OpenChildForm(Me)
        ReporteVentas.MdiParent = Me
        ReporteVentas.Show()
    End Sub

    Private Sub EmpleadosToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EmpleadosToolStripMenuItem.Click
        OpenChildForm(Me)
        ReporteEmpleado.MdiParent = Me
        ReporteEmpleado.Show()
    End Sub

    Private Sub BackupToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BackupToolStripMenuItem.Click
        OpenChildForm(Me)
        Backup.MdiParent = Me
        Backup.Show()
    End Sub

    Private Sub CerrarSeccionToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CerrarSeccionToolStripMenuItem.Click
        Dim cerrar As New Acceso
        cerrar.Show()
        Me.Close()
    End Sub

    Private Sub EmpresaToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EmpresaToolStripMenuItem.Click
        OpenChildForm(Me)
        Empresa.MdiParent = Me
        Empresa.Show()
    End Sub

    Private Sub ProcesosToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ProcesosToolStripMenuItem.Click

    End Sub

    Private Sub FotografiasToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles FotografiasToolStripMenuItem.Click

        OpenChildForm(Me)

        FotosProducto.MdiParent = Me
        FotosProducto.Show()

    End Sub
End Class