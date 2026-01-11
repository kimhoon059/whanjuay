using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Configuration;

namespace Whanjuay
{
    public partial class Loginpage : Form
    {
        public Loginpage()
        {
            InitializeComponent();

            // --- 1. เชื่อมปุ่ม Register ---
            this.REGISTER.Click -= Register_Click;
            this.REGISTER.Click += Register_Click;

            // --- 2. เชื่อมปุ่ม Submit (เข้าสู่ระบบ) ---
            // ใช้ this.SUBMIT โดยตรง ไม่ต้องค้นหา เพื่อแก้ปัญหากดแล้วเงียบ
            if (this.SUBMIT != null)
            {
                // ลบ Event เก่าที่อาจจะผิด หรือเป็นฟังก์ชันว่างๆ
                this.SUBMIT.Click -= Login_Click;
                this.SUBMIT.Click -= guna2Button1_Click;

                // ใส่ Event ที่ถูกต้อง
                this.SUBMIT.Click += Login_Click;
            }

            // --- 3. เชื่อมปุ่ม Contact ---
            Control btnContact = this.Controls.Find("CONTACT", true).FirstOrDefault();
            if (btnContact != null)
            {
                btnContact.Click -= Contact_Click;
                btnContact.Click += Contact_Click;
            }

            try { MaskAsPassword(this.PASSWORD); } catch { }
            WireForgetPassword();
            // WireLoginButton(); // ไม่ใช้แล้ว
        }

        private void Login_Click(object sender, EventArgs e)
        {
            string user = (this.USERNAME.Text ?? "").Trim();
            string pass = (this.PASSWORD.Text ?? "").Trim();

            // 1. ตรวจสอบแอดมิน (Hardcoded)
            bool isAdmin =
                string.Equals(user, "adminwj", StringComparison.OrdinalIgnoreCase) &&
                string.Equals(pass, "wj888", StringComparison.OrdinalIgnoreCase);

            if (isAdmin)
            {
                UserSession.CurrentUsername = "Admin";
                OpenAdminForm();
                return;
            }

            // 2. ตรวจสอบผู้ใช้ทั่วไป (Database)
            string authenticatedUser = CheckUserLogin(user, pass);

            if (!string.IsNullOrEmpty(authenticatedUser))
            {
                UserSession.CurrentUsername = authenticatedUser;

                MessageBox.Show($"ยินดีต้อนรับ {authenticatedUser}",
                    "เข้าสู่ระบบสำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);

                OpenMainUserForm();
                return;
            }

            // 3. ถ้าไม่ผ่าน
            MessageBox.Show("Username หรือ Password ไม่ถูกต้อง",
                "เข้าสู่ระบบไม่สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // ฟังก์ชันตรวจสอบ User จากฐานข้อมูล
        private string CheckUserLogin(string username, string password)
        {
            try
            {
                if (ConfigurationManager.ConnectionStrings["MyDb"] == null)
                {
                    MessageBox.Show("ไม่พบ Connection String ชื่อ MyDb ใน App.config", "Configuration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return null;
                }

                string cs = ConfigurationManager.ConnectionStrings["MyDb"].ConnectionString;
                using (var conn = new MySqlConnection(cs))
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand(@"
                        SELECT username
                        FROM users
                        WHERE username = @u AND password = @p;", conn))
                    {
                        cmd.Parameters.AddWithValue("@u", username);
                        cmd.Parameters.AddWithValue("@p", password);

                        object scalar = cmd.ExecuteScalar();

                        if (scalar != null)
                        {
                            return scalar.ToString();
                        }
                        return null;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("เกิดข้อผิดพลาดในการตรวจสอบฐานข้อมูล:\n" + ex.Message,
                    "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        private void Contact_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (var contact = new ContactPage())
            {
                contact.StartPosition = FormStartPosition.CenterParent;
                contact.ShowDialog();
            }
            ResetLoginForm();
            this.Show();
        }

        private void OpenAdminForm()
        {
            var admin = new Admin();
            admin.StartPosition = FormStartPosition.CenterScreen;
            admin.FormClosed += (s, ea) =>
            {
                if (!this.IsDisposed)
                {
                    ResetLoginForm();
                    this.Show();
                }
            };
            this.Hide();
            admin.Show();
        }

        private void OpenMainUserForm()
        {
            var mainForm = new mainpagewj();
            mainForm.StartPosition = FormStartPosition.CenterScreen;
            mainForm.FormClosed += (s, ea) =>
            {
                if (!this.IsDisposed)
                {
                    ResetLoginForm();
                    this.Show();
                }
            };
            this.Hide();
            mainForm.Show();
        }

        private void WireForgetPassword()
        {
            Control forgotCtrl =
                this.Controls.Find("FORGETPASSWORD", true).FirstOrDefault()
                ?? this.Controls.Find("FORGET", true).FirstOrDefault()
                ?? this.Controls.OfType<Control>().FirstOrDefault(c =>
                {
                    var t = (c.Text ?? "").Replace(" ", "");
                    return t.Equals("FORGETPASSWORD", StringComparison.OrdinalIgnoreCase)
                           || t.Equals("FORGET", StringComparison.OrdinalIgnoreCase)
                           || t.Equals("FORGETPASSWORD?", StringComparison.OrdinalIgnoreCase);
                });

            if (forgotCtrl != null)
            {
                forgotCtrl.Click -= FORGETPASSWORD_Click;
                forgotCtrl.Click += FORGETPASSWORD_Click;
                if (forgotCtrl is Label lbl)
                {
                    lbl.Cursor = Cursors.Hand;
                    lbl.ForeColor = Color.RoyalBlue;
                }
            }
        }

        private void FORGETPASSWORD_Click(object sender, EventArgs e)
        {
            var f = new ForgetPassword();
            f.StartPosition = FormStartPosition.CenterScreen;
            f.FormClosed += (s, ea) =>
            {
                if (!this.IsDisposed)
                {
                    ResetLoginForm();
                    this.Show();
                }
            };
            this.Hide();
            f.Show();
        }

        private void ResetLoginForm()
        {
            try
            {
                if (this.USERNAME != null) this.USERNAME.Text = string.Empty;
                if (this.PASSWORD != null) this.PASSWORD.Text = string.Empty;
                try { MaskAsPassword(this.PASSWORD); } catch { }
                if (this.USERNAME != null && this.USERNAME.CanFocus) this.USERNAME.Focus();
            }
            catch { }
        }

        private void MaskAsPassword(Control c)
        {
            if (c == null) return;
            if (c is TextBox tb) { tb.UseSystemPasswordChar = true; return; }
            var t = c.GetType();
            var pUse = t.GetProperty("UseSystemPasswordChar");
            if (pUse != null && pUse.CanWrite) pUse.SetValue(c, true);
        }

        private void Register_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (var reg = new Registerpage())
            {
                reg.StartPosition = FormStartPosition.CenterParent;
                reg.ShowDialog();
            }
            ResetLoginForm();
            this.Show();
        }

        private IEnumerable<Control> GetAllControls(Control root)
        {
            foreach (Control c in root.Controls)
            {
                yield return c;
                foreach (var child in GetAllControls(c))
                    yield return child;
            }
        }

        // Event handler ว่างๆ (เก็บไว้กัน Error ถ้า Designer เรียกใช้)
        private void guna2Button1_Click(object sender, EventArgs e) { }
        private void guna2TextBox1_TextChanged(object sender, EventArgs e) { }
        private void guna2TextBox1_TextChanged_1(object sender, EventArgs e) { }
        private void USERNAME_TextChanged(object sender, EventArgs e) { }
        private void PASSWORD_TextChanged(object sender, EventArgs e) { }
        private void guna2Button1_Click_1(object sender, EventArgs e) { }
        private void LOGIN_Paint(object sender, PaintEventArgs e) { }
        private void guna2Button1_Click_2(object sender, EventArgs e) { }
        private void guna2Button1_Click_3(object sender, EventArgs e) { }
        private void REGISTER_Click_1(object sender, EventArgs e) { }
    }
}