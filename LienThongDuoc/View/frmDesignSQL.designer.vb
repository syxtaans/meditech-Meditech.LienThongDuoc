<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDesignSQL
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmDesignSQL))
        Me.Gr = New System.Windows.Forms.Panel()
        Me.ToolStripNoiDung = New System.Windows.Forms.ToolStrip()
        Me.TAddKhoi = New System.Windows.Forms.ToolStripButton()
        Me.dtgCot = New System.Windows.Forms.DataGridView()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnthoat = New System.Windows.Forms.Button()
        Me.btnluu = New System.Windows.Forms.Button()
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.TStatus = New System.Windows.Forms.ToolStripStatusLabel()
        Me.stt = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.tencot = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SortType = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.thutu = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SDIn = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.groupBy = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.Gr.SuspendLayout()
        Me.ToolStripNoiDung.SuspendLayout()
        CType(Me.dtgCot, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.StatusStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Gr
        '
        Me.Gr.AutoScroll = True
        Me.Gr.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Gr.Controls.Add(Me.ToolStripNoiDung)
        Me.Gr.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Gr.Location = New System.Drawing.Point(504, 0)
        Me.Gr.Name = "Gr"
        Me.Gr.Padding = New System.Windows.Forms.Padding(1)
        Me.Gr.Size = New System.Drawing.Size(743, 491)
        Me.Gr.TabIndex = 11
        '
        'ToolStripNoiDung
        '
        Me.ToolStripNoiDung.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.ToolStripNoiDung.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.TAddKhoi})
        Me.ToolStripNoiDung.Location = New System.Drawing.Point(1, 1)
        Me.ToolStripNoiDung.Name = "ToolStripNoiDung"
        Me.ToolStripNoiDung.RenderMode = System.Windows.Forms.ToolStripRenderMode.System
        Me.ToolStripNoiDung.Size = New System.Drawing.Size(739, 25)
        Me.ToolStripNoiDung.TabIndex = 0
        Me.ToolStripNoiDung.Text = "ToolStrip1"
        '
        'TAddKhoi
        '
        Me.TAddKhoi.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.TAddKhoi.Image = CType(resources.GetObject("TAddKhoi.Image"), System.Drawing.Image)
        Me.TAddKhoi.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.TAddKhoi.Name = "TAddKhoi"
        Me.TAddKhoi.Size = New System.Drawing.Size(23, 22)
        Me.TAddKhoi.Text = "ToolStripButton1"
        '
        'dtgCot
        '
        Me.dtgCot.AllowUserToDeleteRows = False
        Me.dtgCot.AllowUserToResizeColumns = False
        Me.dtgCot.AllowUserToResizeRows = False
        Me.dtgCot.BackgroundColor = System.Drawing.Color.WhiteSmoke
        Me.dtgCot.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dtgCot.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dtgCot.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.stt, Me.tencot, Me.SortType, Me.thutu, Me.SDIn, Me.groupBy})
        Me.dtgCot.Dock = System.Windows.Forms.DockStyle.Left
        Me.dtgCot.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter
        Me.dtgCot.EnableHeadersVisualStyles = False
        Me.dtgCot.Location = New System.Drawing.Point(0, 0)
        Me.dtgCot.Name = "dtgCot"
        Me.dtgCot.RowHeadersVisible = False
        Me.dtgCot.Size = New System.Drawing.Size(504, 491)
        Me.dtgCot.TabIndex = 12
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.btnthoat)
        Me.Panel1.Controls.Add(Me.btnluu)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel1.Location = New System.Drawing.Point(0, 491)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1247, 39)
        Me.Panel1.TabIndex = 13
        '
        'btnthoat
        '
        Me.btnthoat.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnthoat.ForeColor = System.Drawing.Color.Red

        Me.btnthoat.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnthoat.Location = New System.Drawing.Point(1144, 3)
        Me.btnthoat.Margin = New System.Windows.Forms.Padding(2)
        Me.btnthoat.Name = "btnthoat"
        Me.btnthoat.Size = New System.Drawing.Size(99, 33)
        Me.btnthoat.TabIndex = 8
        Me.btnthoat.Text = "Thoát (Esc)"
        Me.btnthoat.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnthoat.UseVisualStyleBackColor = True
        '
        'btnluu
        '
        Me.btnluu.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnluu.ForeColor = System.Drawing.Color.Black
        Me.btnluu.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnluu.Location = New System.Drawing.Point(1065, 3)
        Me.btnluu.Margin = New System.Windows.Forms.Padding(2)
        Me.btnluu.Name = "btnluu"
        Me.btnluu.Size = New System.Drawing.Size(78, 33)
        Me.btnluu.TabIndex = 7
        Me.btnluu.Text = "Lưu (F2)"
        Me.btnluu.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnluu.UseVisualStyleBackColor = True
        '
        'StatusStrip1
        '
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.TStatus})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 530)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(1247, 22)
        Me.StatusStrip1.TabIndex = 14
        Me.StatusStrip1.Text = "StatusStrip1"
        '
        'TStatus
        '
        Me.TStatus.ForeColor = System.Drawing.Color.DarkGoldenrod
        Me.TStatus.Name = "TStatus"
        Me.TStatus.Size = New System.Drawing.Size(0, 17)
        '
        'stt
        '
        Me.stt.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.stt.HeaderText = "TT"
        Me.stt.Name = "stt"
        Me.stt.Width = 30
        '
        'tencot
        '
        Me.tencot.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.tencot.HeaderText = "Cột dữ liệu"
        Me.tencot.Name = "tencot"
        '
        'SortType
        '
        Me.SortType.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.SortType.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.SortType.HeaderText = "Sắp xếp"
        Me.SortType.Name = "SortType"
        '
        'thutu
        '
        Me.thutu.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.thutu.HeaderText = "Thứ tự"
        Me.thutu.Name = "thutu"
        Me.thutu.Width = 50
        '
        'SDIn
        '
        Me.SDIn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.SDIn.HeaderText = "In"
        Me.SDIn.Name = "SDIn"
        Me.SDIn.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.SDIn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.SDIn.Width = 30
        '
        'groupBy
        '
        Me.groupBy.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.groupBy.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.groupBy.HeaderText = "GroupBy"
        Me.groupBy.Name = "groupBy"
        '
        'TI_DesignSQL
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1247, 552)
        Me.Controls.Add(Me.Gr)
        Me.Controls.Add(Me.dtgCot)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.StatusStrip1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Name = "TI_DesignSQL"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.Text = "Design SQL"
        Me.Gr.ResumeLayout(False)
        Me.Gr.PerformLayout()
        Me.ToolStripNoiDung.ResumeLayout(False)
        Me.ToolStripNoiDung.PerformLayout()
        CType(Me.dtgCot, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Gr As System.Windows.Forms.Panel
    Friend WithEvents ToolStripNoiDung As System.Windows.Forms.ToolStrip
    Friend WithEvents TAddKhoi As System.Windows.Forms.ToolStripButton
    Friend WithEvents dtgCot As System.Windows.Forms.DataGridView
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents btnthoat As System.Windows.Forms.Button
    Friend WithEvents btnluu As System.Windows.Forms.Button
    Friend WithEvents StatusStrip1 As System.Windows.Forms.StatusStrip
    Friend WithEvents TStatus As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents stt As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents tencot As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SortType As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents thutu As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SDIn As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents groupBy As System.Windows.Forms.DataGridViewComboBoxColumn
End Class
