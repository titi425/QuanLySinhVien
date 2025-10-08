Public Class main
    Private Sub ThoátToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ThoátToolStripMenuItem.Click
        Dim thoat As DialogResult = MessageBox.Show(
        "Bạn có chắc chắn muốn thoát chương trình?",
        "Xác nhận thoát",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question
    )

        If thoat = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub

    Private Sub ĐăngXuấtToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ĐăngXuấtToolStripMenuItem.Click
        Dim dangxuat As DialogResult = MessageBox.Show(
        "Bạn có chắc chắn muốn đăng xuất tài khoản?",
        "Xác nhận đăng xuất",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question
    )

        If dangxuat = DialogResult.Yes Then
            Me.Hide()
            dangnhap.Show()
        End If
    End Sub


    Private Sub DanhSáchNhânViênToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DanhSáchNhânViênToolStripMenuItem.Click
        Me.Hide()
        danhsachsinhvien.Show()
    End Sub

    Private Sub ThêmNhânViênToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ThêmNhânViênToolStripMenuItem.Click
        themsinhvien.Show()
    End Sub

    Private Sub main_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub ChỉnhSửaThôngTinNhânViênToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ChỉnhSửaThôngTinNhânViênToolStripMenuItem.Click
        suathongtin.Show()
    End Sub
End Class