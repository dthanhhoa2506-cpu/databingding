using System;
using System.Windows.Forms;

namespace lab03_3
{
    // Delegate để gửi dữ liệu về form quản lý sinh viên
    public delegate void AddStudentDelegate(string studentID, string fullName, string gender, string averageScore, string faculty);

    public partial class addstudent : Form
    {
        // Biến delegate để gán từ form quản lý sinh viên
        public AddStudentDelegate OnAddStudent;

        public addstudent()
        {
            InitializeComponent();
       
           

        }

        // Hàm validate dữ liệu
        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtMSSV.Text) ||
                string.IsNullOrWhiteSpace(txtFullname.Text) ||
                (!rdMale.Checked && !rdFemale.Checked) ||
                string.IsNullOrWhiteSpace(txtDTB.Text) ||
                cbFaculty.SelectedItem == null)
            {
                return false;
            }

            // Kiểm tra điểm trung bình có phải số hợp lệ
            if (!double.TryParse(txtDTB.Text, out double dtb) || dtb < 0 || dtb > 10)
                return false;

            return true;
        }

        // Xóa dữ liệu trên form
        private void ClearData()
        {
            txtMSSV.Clear();
            txtFullname.Clear();
            rdMale.Checked = false;
            rdFemale.Checked = false;
            txtDTB.Clear();
            cbFaculty.SelectedIndex = -1;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidateInput())
                {
                    // Lấy dữ liệu từ form
                    string studentID = txtMSSV.Text;
                    string fullName = txtFullname.Text;
                    string gender = rdMale.Checked ? "Nam" : "Nữ";
                    string averageScore = txtDTB.Text;
                    string faculty = cbFaculty.SelectedItem.ToString();

                    // Gọi delegate để gửi dữ liệu về form chính
                    OnAddStudent?.Invoke(studentID, fullName, gender, averageScore, faculty);

                    // Xóa dữ liệu trên form
                    ClearData();

                    // Đóng form sau khi thêm sinh viên thành công
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ và chính xác thông tin", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
