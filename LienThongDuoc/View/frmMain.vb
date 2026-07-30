Public Class frmMain
    Sub New()
        If Not bConnected Then
            End
            Return
        End If
        'If Not Debugger.IsAttached Then
        '    Dim dlg As New frmLogin
        '    If dlg.ShowDialog <> Windows.Forms.DialogResult.OK Then End
        'End If
        Dim dlg As New frmLogin
        If dlg.ShowDialog <> Windows.Forms.DialogResult.OK Then End
        InitializeComponent()
    End Sub
    Private Sub UI_Main_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        labStatus.Text = "App Version: <" & Reflection.Assembly.GetExecutingAssembly().GetName().Version.ToString() & "> || Server: <" & mData.Server & "> DB: <" & mData.DataSource & ">||"
        labStatus.BackColor = Color.LightPink
        Dim dt As DataTable = mData.QueryToDatatable("Select * From tblThietLapDQG Order By id")
        If IsNothing(dt) OrElse dt.Rows.Count = 0 Then Return
        For Each r As DataRow In dt.Rows
            Dim mx As Cls_CheckLTDUOC.LoaiPhieu = [Enum].Parse(GetType(Cls_CheckLTDUOC.LoaiPhieu), r("loaiphieu"))
            Dim mM = kKetNoi.DropDownItems.Add(Cls_CheckLTDUOC.GetEnumDescription(mx) & " " & r("ID").ToString, SystemIcons.Information.ToBitmap, AddressOf ItemClick)
            mM.Tag = r
            mM.Name = "KT" & r("ID").ToString
        Next
    End Sub
    Private Sub ItemClick(sender As Object, e As EventArgs)
        Dim dlg As New frmLienThongDuoc(sender.tag)
        dlg.Text = sender.Text
        dlg.MdiParent = Me
        dlg.Show()
    End Sub
    Private Sub ThiếtLậpToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ThiếtLậpToolStripMenuItem.Click
        Dim dlg As New frmSetting
        dlg.ShowDialog()
        Dim dt As DataTable = mData.QueryToDatatable("Select * From tblThietLapDQG Order By id")
        For Each r As DataRow In dt.Rows
            If kKetNoi.DropDownItems.ContainsKey("KT" & r("ID").ToString) Then
                kKetNoi.DropDownItems("KT" & r("ID").ToString).Tag = r
            Else
                Dim mM = kKetNoi.DropDownItems.Add("Kết nối " & r("ID").ToString, SystemIcons.Information.ToBitmap, AddressOf ItemClick)
                mM.Tag = r
                mM.Name = "KT" & r("ID").ToString
            End If
        Next
    End Sub
    Private Sub ThoátToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ThoátToolStripMenuItem.Click
        End
    End Sub

    Private Sub DanhMụcToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DanhMụcToolStripMenuItem.Click
        Dim dlg As New frmXuatDanhMuc
        dlg.ShowDialog()
    End Sub

    Private Sub mnuDonThuocQG_Click(sender As Object, e As EventArgs) Handles mnuDonThuocQG.Click
        Dim frmC As New frmDonThuocQuocGia()
        frmC.Text = sender.Text
        frmC.MdiParent = Me
        frmC.WindowState = FormWindowState.Maximized
        frmC.Show()
    End Sub

    Private Sub CấpTàiKhoảnToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CấpTàiKhoảnToolStripMenuItem.Click
        Dim frmC As New frmTaoTaiKhoan()
        frmC.Text = sender.Text
        frmC.StartPosition = FormStartPosition.CenterScreen
        frmC.ShowDialog()
    End Sub
End Class