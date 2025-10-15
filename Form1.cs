using buoi6.NewFolder1;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace buoi6
{
    public partial class Form1 : Form
    {
        private StudentContextDB dbContext;



        public Form1()
        {
            InitializeComponent();
            dbContext = new StudentContextDB();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadStudents();
            LoadFaculties();
        }
        private void LoadStudents()
        {
            // Lấy tất cả sinh viên, bao gồm thông tin Khoa (Include)
            var studentList = dbContext.Students
                                        .Include("Faculty") // Kỹ thuật Eager Loading
                                        .Select(s => new
                                        {
                                            MaSSV = s.StudentID,
                                            HoTen = s.FullName,
                                            TenKhoa = s.Faculty.FacultyName, // Hiển thị tên Khoa
                                            DiemTB = s.AverageScore,
                                            FacultyID = s.FacultyID // Giữ lại ID để dễ dàng cập nhật/xử lý
                                        })
                                        .ToList();

            // Thiết lập DataGridView
            dataGridView1.DataSource = studentList;
            dataGridView1.Columns["FacultyID"].Visible = false; // Ẩn cột ID
        }

        private void LoadFaculties()
        {
            // Lấy danh sách Khoa từ CSDL
            var faculties = dbContext.Faculties.ToList();

            // Thiết lập ComboBox
            cmbKhoa.DataSource = faculties;
            cmbKhoa.DisplayMember = "FacultyName"; // Hiển thị tên khoa
            cmbKhoa.ValueMember = "FacultyID";     // Giá trị ẩn là ID khoa
            cmbKhoa.SelectedIndex = -1; // Đặt về trạng thái chưa chọn
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
    if (!ValidateInput()) return;
            HandleStudentData(isAdding: true);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;
            HandleStudentData(isAdding: false);
        }


        private bool ValidateInput()
        {
            // Lấy giá trị từ các điều khiển nhập liệu
            string mssv = txtMaSV.Text.Trim();
            string hoTen = txtHoTen.Text.Trim();
            string diemTB = txtDiemTB.Text.Trim();

            // 1. Kiểm tra thông tin bắt buộc
            if (string.IsNullOrEmpty(mssv) || string.IsNullOrEmpty(hoTen) || string.IsNullOrEmpty(diemTB) || cmbKhoa.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            // 2. Kiểm tra mã số sinh viên 10 ký tự
            if (mssv.Length != 10)
            {
                MessageBox.Show("Mã số sinh viên phải có 10 ký tự!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            // 3. (Optional) Kiểm tra điểm TB là số hợp lệ
            if (!float.TryParse(diemTB, out _))
            {
                MessageBox.Show("Điểm TB phải là một giá trị số!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        // Xử lý thêm mới hoặc cập nhật
        private void HandleStudentData(bool isAdding)
        {
            string mssv = txtMaSV.Text.Trim();
            string hoTen = txtHoTen.Text.Trim();
            float diemTB = float.Parse(txtDiemTB.Text.Trim());
            int facultyId = (int)cmbKhoa.SelectedValue;

            // Tìm sinh viên hiện tại trong CSDL
            var existingStudent = dbContext.Students.FirstOrDefault(s => s.StudentID == mssv);

            if (isAdding) // THÊM MỚI
            {
                if (existingStudent != null)
                {
                    MessageBox.Show("Mã số sinh viên này đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Student newStudent = new Student
                {
                    StudentID = mssv,
                    FullName = hoTen,
                    AverageScore = diemTB,
                    FacultyID = facultyId
                };
                dbContext.Students.Add(newStudent);
                dbContext.SaveChanges();

                MessageBox.Show("Thêm mới dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else // CẬP NHẬT (SỬA)
            {
                if (existingStudent == null)
                {
                    MessageBox.Show("Không tìm thấy MSSV cần sửa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Cập nhật thông tin
                existingStudent.FullName = hoTen;
                existingStudent.AverageScore = diemTB;
                existingStudent.FacultyID = facultyId;

                dbContext.SaveChanges();

                MessageBox.Show("Cập nhật dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            // Reset và Load lại DataGridView sau khi thành công
            ResetInputFields();
            LoadStudents();
        }

        // Hàm Reset (dùng chung cho Thêm/Sửa/Xóa thành công)
        private void ResetInputFields()
        {
            txtMaSV.Clear();
            txtHoTen.Clear();
            txtDiemTB.Clear();
            cmbKhoa.SelectedIndex = -1;
            // Đảm bảo nút "Thêm" được kích hoạt nếu có logic bật/tắt
            // btnThem.Enabled = true; 
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string mssvToDelete = txtMaSV.Text.Trim();

            if (string.IsNullOrEmpty(mssvToDelete))
            {
                MessageBox.Show("Vui lòng nhập MSSV cần xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 1. Kiểm tra MSSV tồn tại
            var studentToDelete = dbContext.Students.FirstOrDefault(s => s.StudentID == mssvToDelete);

            if (studentToDelete == null)
            {
                MessageBox.Show("Không tìm thấy MSSV cần xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 2. Xuất cảnh báo YES/NO
            var result = MessageBox.Show($"Bạn có chắc chắn muốn xóa sinh viên {studentToDelete.FullName} ({mssvToDelete}) không?",
                                         "Xác nhận xóa",
                                         MessageBoxButtons.YesNo,
                                         MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Thực hiện xóa
                dbContext.Students.Remove(studentToDelete);
                dbContext.SaveChanges();

                MessageBox.Show("Xóa sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 3. Reset và Load lại
                ResetInputFields();
                LoadStudents();
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra dòng được chọn có hợp lệ không
            if (e.RowIndex < 0 || e.RowIndex >= dataGridView1.RowCount) return;

            // Lấy dòng dữ liệu hiện tại
            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

            // Lấy các giá trị (Sử dụng tên cột đã alias trong LoadStudents)
            string mssv = row.Cells["MaSSV"].Value.ToString();
            string hoTen = row.Cells["HoTen"].Value.ToString();
            // Giá trị này là object/float/double, cần xử lý
            string diemTB = row.Cells["DiemTB"].Value.ToString();
            int facultyId = (int)row.Cells["FacultyID"].Value;

            // Đổ dữ liệu vào các điều khiển nhập liệu
            txtMaSV.Text = mssv;
            txtHoTen.Text = hoTen;
            txtDiemTB.Text = diemTB;

            // Chọn đúng Khoa trong ComboBox dựa vào FacultyID
            cmbKhoa.SelectedValue = facultyId;

            // (Tùy chọn) Vô hiệu hóa ô MSSV nếu đang ở chế độ chỉnh sửa
            // txtMaSV.Enabled = false; 
            // btnThem.Enabled = false;
            // btnSua.Enabled = true;
        }
    }
}
