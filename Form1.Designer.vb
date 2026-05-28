<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        txtIngreso = New TextBox()
        lblMostrar = New Label()
        cmdEjecutar = New Button()
        SuspendLayout()
        ' 
        ' txtIngreso
        ' 
        txtIngreso.Location = New Point(266, 38)
        txtIngreso.Name = "txtIngreso"
        txtIngreso.Size = New Size(207, 27)
        txtIngreso.TabIndex = 0
        ' 
        ' lblMostrar
        ' 
        lblMostrar.AutoSize = True
        lblMostrar.Location = New Point(280, 86)
        lblMostrar.Name = "lblMostrar"
        lblMostrar.Size = New Size(160, 20)
        lblMostrar.TabIndex = 1
        lblMostrar.Text = "Acá se va mostrar algo"
        ' 
        ' cmdEjecutar
        ' 
        cmdEjecutar.Location = New Point(266, 125)
        cmdEjecutar.Name = "cmdEjecutar"
        cmdEjecutar.Size = New Size(199, 54)
        cmdEjecutar.TabIndex = 2
        cmdEjecutar.Text = "Ejecutar"
        cmdEjecutar.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(cmdEjecutar)
        Controls.Add(lblMostrar)
        Controls.Add(txtIngreso)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtIngreso As TextBox
    Friend WithEvents lblMostrar As Label
    Friend WithEvents cmdEjecutar As Button

End Class
