Imports System.Data.SqlClient

Public Class suathongtin
    Private Sub btn_xoa_Click(sender As Object, e As EventArgs) Handles btn_xoa.Click
        Me.Close()
    End Sub

    Private Sub btn_sua_Click(sender As Object, e As EventArgs) Handles btn_sua.Click
        Try
            OpenConnection() ' mở kết nối từ module sql

            ' Câu lệnh cập nhật thông tin sinh viên dựa trên Email
            Dim query As String = "
                UPDATE SinhVien
                SET HoTen = @HoTen,
                    NgaySinh = @NgaySinh,
                    GioiTinh = @GioiTinh,
                    DiaChi = @DiaChi,
                    SoDienThoai = @SoDienThoai,
                    NgayNhapHoc = @NgayNhapHoc
                WHERE Email = @Email"

            Using command As New SqlCommand(query, conn)
                ' Gán tham số từ form vào SQL
                command.Parameters.AddWithValue("@HoTen", txt_hoten.Text)
                command.Parameters.AddWithValue("@NgaySinh", dtp_ngaysinh.Value)
                command.Parameters.AddWithValue("@GioiTinh", txt_gioitinh.Text)
                command.Parameters.AddWithValue("@DiaChi", txt_diachi.Text)
                command.Parameters.AddWithValue("@SoDienThoai", txt_sodienthoai.Text)
                command.Parameters.AddWithValue("@NgayNhapHoc", dtp_nhaphoc.Value)
                command.Parameters.AddWithValue("@Email", txt_email.Text)

                ' Thực thi lệnh cập nhật
                Dim rowsAffected As Integer = command.ExecuteNonQuery()

                If rowsAffected > 0 Then
                    MessageBox.Show("Sửa thông tin sinh viên thành công.", "Thông báo")
                Else
                    MessageBox.Show("Không tìm thấy sinh viên với email này.", "Thông báo")
                End If
            End Using

        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message, "Lỗi")
        Finally
            CloseConnection() ' đóng kết nối
        End Try
    End Sub

    Private Sub suathongtin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Có thể load dữ liệu sinh viên vào form ở đây nếu cần
    End Sub
End Class
