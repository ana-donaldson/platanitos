<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FotosProducto
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.lblTitulo = New System.Windows.Forms.Label()
        Me.lblProducto = New System.Windows.Forms.Label()
        Me.cboProducto = New System.Windows.Forms.ComboBox()
        Me.dgvFotos = New System.Windows.Forms.DataGridView()
        Me.picFoto = New System.Windows.Forms.PictureBox()
        Me.lblEmpleado = New System.Windows.Forms.Label()
        Me.lblFecha = New System.Windows.Forms.Label()
        Me.lblObservacion = New System.Windows.Forms.Label()
        Me.lblUbicacion = New System.Windows.Forms.Label()
        Me.btnActualizar = New System.Windows.Forms.Button()
        Me.btnMapa = New System.Windows.Forms.Button()
        Me.btnSalir = New System.Windows.Forms.Button()
        CType(Me.dgvFotos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picFoto, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblTitulo
        '
        Me.lblTitulo.AutoSize = True
        Me.lblTitulo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!)
        Me.lblTitulo.Location = New System.Drawing.Point(362, 22)
        Me.lblTitulo.Name = "lblTitulo"
        Me.lblTitulo.Size = New System.Drawing.Size(195, 20)
        Me.lblTitulo.TabIndex = 0
        Me.lblTitulo.Text = "Fotografías de productos"
        '
        'lblProducto
        '
        Me.lblProducto.AutoSize = True
        Me.lblProducto.Location = New System.Drawing.Point(255, 78)
        Me.lblProducto.Name = "lblProducto"
        Me.lblProducto.Size = New System.Drawing.Size(72, 20)
        Me.lblProducto.TabIndex = 1
        Me.lblProducto.Text = "producto"
        '
        'cboProducto
        '
        Me.cboProducto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboProducto.FormattingEnabled = True
        Me.cboProducto.Location = New System.Drawing.Point(345, 75)
        Me.cboProducto.Name = "cboProducto"
        Me.cboProducto.Size = New System.Drawing.Size(269, 28)
        Me.cboProducto.TabIndex = 2
        '
        'dgvFotos
        '
        Me.dgvFotos.AllowUserToAddRows = False
        Me.dgvFotos.AllowUserToDeleteRows = False
        Me.dgvFotos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvFotos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvFotos.Location = New System.Drawing.Point(54, 178)
        Me.dgvFotos.MultiSelect = False
        Me.dgvFotos.Name = "dgvFotos"
        Me.dgvFotos.ReadOnly = True
        Me.dgvFotos.RowHeadersWidth = 62
        Me.dgvFotos.RowTemplate.Height = 28
        Me.dgvFotos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvFotos.Size = New System.Drawing.Size(381, 237)
        Me.dgvFotos.TabIndex = 3
        '
        'picFoto
        '
        Me.picFoto.BackColor = System.Drawing.Color.WhiteSmoke
        Me.picFoto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.picFoto.Location = New System.Drawing.Point(503, 178)
        Me.picFoto.Name = "picFoto"
        Me.picFoto.Size = New System.Drawing.Size(348, 190)
        Me.picFoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picFoto.TabIndex = 4
        Me.picFoto.TabStop = False
        '
        'lblEmpleado
        '
        Me.lblEmpleado.AutoSize = True
        Me.lblEmpleado.Location = New System.Drawing.Point(500, 390)
        Me.lblEmpleado.Name = "lblEmpleado"
        Me.lblEmpleado.Size = New System.Drawing.Size(81, 20)
        Me.lblEmpleado.TabIndex = 5
        Me.lblEmpleado.Text = "Empleado"
        '
        'lblFecha
        '
        Me.lblFecha.AutoSize = True
        Me.lblFecha.Location = New System.Drawing.Point(500, 422)
        Me.lblFecha.Name = "lblFecha"
        Me.lblFecha.Size = New System.Drawing.Size(54, 20)
        Me.lblFecha.TabIndex = 6
        Me.lblFecha.Text = "Fecha"
        '
        'lblObservacion
        '
        Me.lblObservacion.AutoSize = True
        Me.lblObservacion.Location = New System.Drawing.Point(500, 457)
        Me.lblObservacion.Name = "lblObservacion"
        Me.lblObservacion.Size = New System.Drawing.Size(97, 20)
        Me.lblObservacion.TabIndex = 7
        Me.lblObservacion.Text = "Observacion"
        '
        'lblUbicacion
        '
        Me.lblUbicacion.AutoSize = True
        Me.lblUbicacion.Location = New System.Drawing.Point(500, 488)
        Me.lblUbicacion.Name = "lblUbicacion"
        Me.lblUbicacion.Size = New System.Drawing.Size(79, 20)
        Me.lblUbicacion.TabIndex = 8
        Me.lblUbicacion.Text = "Ubicacion"
        '
        'btnActualizar
        '
        Me.btnActualizar.Location = New System.Drawing.Point(523, 541)
        Me.btnActualizar.Name = "btnActualizar"
        Me.btnActualizar.Size = New System.Drawing.Size(91, 36)
        Me.btnActualizar.TabIndex = 9
        Me.btnActualizar.Text = "Actualizar"
        Me.btnActualizar.UseVisualStyleBackColor = True
        '
        'btnMapa
        '
        Me.btnMapa.Location = New System.Drawing.Point(649, 531)
        Me.btnMapa.Name = "btnMapa"
        Me.btnMapa.Size = New System.Drawing.Size(82, 49)
        Me.btnMapa.TabIndex = 10
        Me.btnMapa.Text = "Ver en mapa"
        Me.btnMapa.UseVisualStyleBackColor = True
        '
        'btnSalir
        '
        Me.btnSalir.Location = New System.Drawing.Point(763, 538)
        Me.btnSalir.Name = "btnSalir"
        Me.btnSalir.Size = New System.Drawing.Size(88, 42)
        Me.btnSalir.TabIndex = 11
        Me.btnSalir.Text = "Salir"
        Me.btnSalir.UseVisualStyleBackColor = True
        '
        'FotosProducto
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(978, 594)
        Me.Controls.Add(Me.btnSalir)
        Me.Controls.Add(Me.btnMapa)
        Me.Controls.Add(Me.btnActualizar)
        Me.Controls.Add(Me.lblUbicacion)
        Me.Controls.Add(Me.lblObservacion)
        Me.Controls.Add(Me.lblFecha)
        Me.Controls.Add(Me.lblEmpleado)
        Me.Controls.Add(Me.picFoto)
        Me.Controls.Add(Me.dgvFotos)
        Me.Controls.Add(Me.cboProducto)
        Me.Controls.Add(Me.lblProducto)
        Me.Controls.Add(Me.lblTitulo)
        Me.Name = "FotosProducto"
        Me.Text = "Fotografías de productos"
        CType(Me.dgvFotos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picFoto, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblTitulo As Label
    Friend WithEvents lblProducto As Label
    Friend WithEvents cboProducto As ComboBox
    Friend WithEvents dgvFotos As DataGridView
    Friend WithEvents picFoto As PictureBox
    Friend WithEvents lblEmpleado As Label
    Friend WithEvents lblFecha As Label
    Friend WithEvents lblObservacion As Label
    Friend WithEvents lblUbicacion As Label
    Friend WithEvents btnActualizar As Button
    Friend WithEvents btnMapa As Button
    Friend WithEvents btnSalir As Button
End Class
