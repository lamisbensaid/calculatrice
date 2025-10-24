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
        TxtA = New TextBox()
        TxtB = New TextBox()
        lblResultat = New Label()
        btnPlus = New Button()
        btnMult = New Button()
        btnEqual = New Button()
        SuspendLayout()
        ' 
        ' TxtA
        ' 
        TxtA.Location = New Point(118, 47)
        TxtA.Name = "TxtA"
        TxtA.Size = New Size(100, 23)
        TxtA.TabIndex = 0
        ' 
        ' TxtB
        ' 
        TxtB.Location = New Point(118, 214)
        TxtB.Name = "TxtB"
        TxtB.Size = New Size(100, 23)
        TxtB.TabIndex = 1
        ' 
        ' lblResultat
        ' 
        lblResultat.AutoSize = True
        lblResultat.Location = New Point(270, 273)
        lblResultat.Name = "lblResultat"
        lblResultat.Size = New Size(0, 15)
        lblResultat.TabIndex = 2
        ' 
        ' btnPlus
        ' 
        btnPlus.Location = New Point(339, 46)
        btnPlus.Name = "btnPlus"
        btnPlus.Size = New Size(75, 23)
        btnPlus.TabIndex = 3
        btnPlus.Text = "+"
        btnPlus.UseVisualStyleBackColor = True
        ' 
        ' btnMult
        ' 
        btnMult.Location = New Point(328, 214)
        btnMult.Name = "btnMult"
        btnMult.Size = New Size(75, 23)
        btnMult.TabIndex = 4
        btnMult.Text = "*"
        btnMult.UseVisualStyleBackColor = True
        ' 
        ' btnEqual
        ' 
        btnEqual.Location = New Point(473, 46)
        btnEqual.Name = "btnEqual"
        btnEqual.Size = New Size(75, 190)
        btnEqual.TabIndex = 5
        btnEqual.Text = "="
        btnEqual.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnEqual)
        Controls.Add(btnMult)
        Controls.Add(btnPlus)
        Controls.Add(lblResultat)
        Controls.Add(TxtB)
        Controls.Add(TxtA)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents TxtA As TextBox
    Friend WithEvents TxtB As TextBox
    Friend WithEvents lblResultat As Label
    Friend WithEvents btnPlus As Button
    Friend WithEvents btnMult As Button
    Friend WithEvents btnEqual As Button

End Class
