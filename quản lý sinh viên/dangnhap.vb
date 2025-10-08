Imports System.Data.SqlClient

Public Class dangnhap
    Private Sub btn_dangnhap_Click(sender As Object, e As EventArgs) Handles btn_dangnhap.Click
        Try
            OpenConnection() ' mở kết nối từ module sql

            Dim query As String = "SELECT * FROM Dangky WHERE Username = @user AND Password = @pass"
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@user", txt_dangnhap.Text.Trim())
                cmd.Parameters.AddWithValue("@pass", txt_matkhau.Text.Trim())

                Dim da As New SqlDataAdapter(cmd)
                Dim dt As New DataTable()
                da.Fill(dt)

                If dt.Rows.Count > 0 Then
                    Dim tenDangNhap As String = dt.Rows(0)("Username").ToString()
                    MessageBox.Show("Đăng nhập thành công! Xin chào " & tenDangNhap, "Thông báo")

                    Dim mainForm As New main()
                    mainForm.Show()
                    Me.Hide()
                Else
                    MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng!", "Lỗi")
                End If
            End Using

        Catch ex As Exception
            MessageBox.Show("Lỗi kết nối: " & ex.Message, "Lỗi")
        Finally
            CloseConnection() ' đóng kết nối
        End Try
    End Sub

    Private Sub btn_dangky_Click(sender As Object, e As EventArgs) Handles btn_dangky.Click
        Me.Hide()
        dangky.ShowDialog()
        Me.Show()
    End Sub

    Private Sub dangnhap_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class
