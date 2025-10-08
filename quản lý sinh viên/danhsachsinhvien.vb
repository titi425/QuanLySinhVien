Imports System.Data.SqlClient

Public Class danhsachsinhvien
    Private Sub danhsachsinhvien_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub

    ' Hàm load dữ liệu vào DataGridView
    Private Sub LoadData()
        Try
            OpenConnection()
            Dim query As String = "SELECT * FROM SinhVien"
            Dim adapter As New SqlDataAdapter(query, conn)
            Dim table As New DataTable()
            adapter.Fill(table)

            DataGridView1.DataSource = table
        Catch ex As Exception
            MessageBox.Show("Lỗi kết nối hoặc truy vấn: " & ex.Message)
        Finally
            CloseConnection()
        End Try
    End Sub

    ' Nút Xóa sinh viên
    Private Sub btn_xoa_Click(sender As Object, e As EventArgs) Handles btn_xoa.Click
        If DataGridView1.SelectedRows.Count > 0 Then
            Dim maSV As Integer = Convert.ToInt32(DataGridView1.SelectedRows(0).Cells("MaSV").Value)

            ' Nhập mật khẩu ADMIN
            Dim enteredPassword As String = InputBox("Nhập mật khẩu để xóa sinh viên:", "Xác nhận mật khẩu", "")

            ' Dùng mã admin mà bạn quy định (trước bạn nói là "ADMIN123")
            If enteredPassword = "ADMIN123" Then
                Dim result As DialogResult = MessageBox.Show("Bạn có chắc muốn xóa sinh viên này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                If result = DialogResult.Yes Then
                    Try
                        OpenConnection()
                        Dim query As String = "DELETE FROM SinhVien WHERE MaSV = @MaSV"
                        Using cmd As New SqlCommand(query, conn)
                            cmd.Parameters.AddWithValue("@MaSV", maSV)
                            cmd.ExecuteNonQuery()
                        End Using

                        MessageBox.Show("Xóa sinh viên thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        LoadData()
                    Catch ex As Exception
                        MessageBox.Show("Lỗi khi xóa sinh viên: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Finally
                        CloseConnection()
                    End Try
                End If
            Else
                MessageBox.Show("Mật khẩu không đúng. Xóa không thành công.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Else
            MessageBox.Show("Vui lòng chọn sinh viên để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    ' Nút Trở về
    Private Sub btn_trove_Click(sender As Object, e As EventArgs) Handles btn_trove.Click
        Me.Close()
        main.Show()
    End Sub
End Class
