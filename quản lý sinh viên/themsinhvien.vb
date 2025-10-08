Imports System.Data.SqlClient

Public Class themsinhvien
    Private Sub btn_them_Click(sender As Object, e As EventArgs) Handles btn_them.Click
        Dim maAdmin As String = InputBox("Vui lòng nhập mã Admin để xác nhận:", "Xác nhận quyền quản trị")

        ' Kiểm tra mã admin (bắt buộc viết hoa toàn bộ: ADMIN123)
        If maAdmin.Trim() <> "ADMIN123" Then
            MessageBox.Show("Mã admin không hợp lệ. Không thể thêm sinh viên.", "Xác nhận thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            OpenConnection() ' dùng kết nối từ module sql

            ' Câu lệnh SQL INSERT
            Dim query As String = "INSERT INTO SinhVien (HoTen, GioiTinh, NgaySinh, SoDienThoai, Email, DiaChi, NgayNhapHoc) 
                                   VALUES (@HoTen, @GioiTinh, @NgaySinh, @SoDienThoai, @Email, @DiaChi, @NgayNhapHoc)"

            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@HoTen", txt_hoten.Text)
                cmd.Parameters.AddWithValue("@GioiTinh", txt_gioitinh.Text)
                cmd.Parameters.AddWithValue("@NgaySinh", dtp_ngaysinh.Value)
                cmd.Parameters.AddWithValue("@SoDienThoai", txt_sodienthoai.Text)
                cmd.Parameters.AddWithValue("@Email", txt_email.Text)
                cmd.Parameters.AddWithValue("@DiaChi", txt_diachi.Text)
                cmd.Parameters.AddWithValue("@NgayNhapHoc", dtp_nhaphoc.Value)

                cmd.ExecuteNonQuery()
                MessageBox.Show("Thêm sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End Using

        Catch ex As Exception
            MessageBox.Show("Lỗi khi thêm sinh viên: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection() ' đóng kết nối
        End Try
    End Sub

    Private Sub btn_xoa_Click(sender As Object, e As EventArgs) Handles btn_xoa.Click
        Me.Close()
    End Sub

    Private Sub themsinhvien_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Có thể load dữ liệu mặc định nếu cần
    End Sub
End Class
