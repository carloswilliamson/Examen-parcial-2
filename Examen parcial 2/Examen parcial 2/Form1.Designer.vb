<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.components = New System.ComponentModel.Container()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Contador = New System.Windows.Forms.Label()
        Me.ComboBox1 = New System.Windows.Forms.ComboBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Bonus3 = New System.Windows.Forms.PictureBox()
        Me.Bonus2 = New System.Windows.Forms.PictureBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Tiempo = New System.Windows.Forms.Label()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        CType(Me.Bonus3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Bonus2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(122, 40)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(72, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Clicks totales:"
        '
        'Contador
        '
        Me.Contador.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Contador.Location = New System.Drawing.Point(200, 31)
        Me.Contador.Name = "Contador"
        Me.Contador.Size = New System.Drawing.Size(40, 26)
        Me.Contador.TabIndex = 1
        Me.Contador.Text = "0"
        '
        'ComboBox1
        '
        Me.ComboBox1.FormattingEnabled = True
        Me.ComboBox1.Items.AddRange(New Object() {"Modo normal", "Bonus x2", "Bonus x3"})
        Me.ComboBox1.Location = New System.Drawing.Point(103, 91)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(121, 21)
        Me.ComboBox1.TabIndex = 2
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(103, 190)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(137, 62)
        Me.Button1.TabIndex = 3
        Me.Button1.Text = "Click"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Bonus3
        '
        Me.Bonus3.Image = Global.Examen_parcial_2.My.Resources.Resources.x3_convertido_de_jpg
        Me.Bonus3.Location = New System.Drawing.Point(492, 67)
        Me.Bonus3.Name = "Bonus3"
        Me.Bonus3.Size = New System.Drawing.Size(236, 209)
        Me.Bonus3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.Bonus3.TabIndex = 5
        Me.Bonus3.TabStop = False
        Me.Bonus3.Visible = False
        '
        'Bonus2
        '
        Me.Bonus2.Image = Global.Examen_parcial_2.My.Resources.Resources.x2_convertido_de_jpg
        Me.Bonus2.Location = New System.Drawing.Point(472, 53)
        Me.Bonus2.Name = "Bonus2"
        Me.Bonus2.Size = New System.Drawing.Size(279, 241)
        Me.Bonus2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.Bonus2.TabIndex = 4
        Me.Bonus2.TabStop = False
        Me.Bonus2.Visible = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(100, 320)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(68, 13)
        Me.Label2.TabIndex = 6
        Me.Label2.Text = "Tiempo total:"
        '
        'Tiempo
        '
        Me.Tiempo.AutoSize = True
        Me.Tiempo.Location = New System.Drawing.Point(174, 320)
        Me.Tiempo.Name = "Tiempo"
        Me.Tiempo.Size = New System.Drawing.Size(34, 13)
        Me.Tiempo.TabIndex = 7
        Me.Tiempo.Text = "00:00"
        '
        'Timer1
        '
        Me.Timer1.Interval = 1000
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.Tiempo)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Bonus3)
        Me.Controls.Add(Me.Bonus2)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.ComboBox1)
        Me.Controls.Add(Me.Contador)
        Me.Controls.Add(Me.Label1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.Bonus3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Bonus2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Contador As Label
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents Button1 As Button
    Friend WithEvents Bonus2 As PictureBox
    Friend WithEvents Bonus3 As PictureBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Tiempo As Label
    Friend WithEvents Timer1 As Timer
End Class
