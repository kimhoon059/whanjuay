using System;
using System.Configuration;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Collections.Generic;

namespace Whanjuay
{
    public partial class ResetPassword : Form
    {
        // รูปแบบรหัสผ่าน: a-zA-Z0-9 ความยาว 8–15
        private static readonly Regex RxPass = new Regex(@"^[A-Za-z0-9]{8,15}$");

        private readonly string _username;
        private readonly string _email;

        // อ้างอิงคอนโทรล (ใช้ Control เพื่อให้รองรับทั้ง Guna และ WinForms ปกติ)
        private Control _tbPass;
        private Control _tbConfirm;
        private Control _btnSubmit;   // <--- เปลี่ยนจาก Button เป็น Control

        public ResetPassword(string username, string email)
        {
            InitializeComponent();
            _username = username;
            _email = email;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // ----- 1) เชื่อมต่อกับคอนโทรลในหน้า Design โดยตรง -----
            // ใช้ชื่อตัวแปรตาม Designer (this.PASSWORD, this.CONFIRMPASS, this.SUBMIT)
            _tbPass = this.PASSWORD;
            _tbConfirm = this.CONFIRMPASS;

            // ใช้ค่าจาก Designer โดยตรง ไม่ต้อง cast เป็น Button
            _btnSubmit = this.SUBMIT;

            // (เผื่อกรณีหาไม่เจอ หรือเปลี่ยนชื่อ)
            if (_btnSubmit == null)
            {
                _btnSubmit = this.Controls.Find("SUBMIT", true).FirstOrDefault()
                             ?? this.Controls.Find("btnSave", true).FirstOrDefault();
            }

            // ----- 2) ตั้งค่าให้ซ่อนรหัสผ่าน (Masking) -----
            MaskAsPassword(_tbPass);
            MaskAsPassword(_tbConfirm);

            // ----- 3) ผูกปุ่ม SUBMIT -----
            if (_btnSubmit == null)
            {
                // ถ้ายังหาปุ่มไม่เจอ ให้เดาจากปุ่มที่มี TabIndex แรกสุด
                // (ต้องกรองหาตัวที่มีคำว่า Button ในชื่อ Type หรือสืบทอดจาก ButtonBase)
                _btnSubmit = GetAllControls(this)
                              .Where(c => c.GetType().Name.Contains("Button"))
                              .OrderBy(c => c.TabIndex).FirstOrDefault();
            }

            if (_btnSubmit != null)
            {
                // ลบ Event เดิมออกก่อนกันซ้ำ แล้วค่อยเพิ่มใหม่
                _btnSubmit.Click -= SUBMIT_Click;
                _btnSubmit.Click -= SUBMIT_Click_1;
                _btnSubmit.Click += SUBMIT_Click;
            }
        }

        // ===== ฟังก์ชันช่วย: ทำให้ช่องเป็นรหัสผ่าน (รองรับ Guna2TextBox) =====
        private void MaskAsPassword(Control c)
        {
            if (c == null) return;

            // 1. ถ้าเป็น TextBox ธรรมดา
            if (c is TextBox tb)
            {
                tb.UseSystemPasswordChar = true;
                return;
            }

            // 2. ถ้าเป็น Guna2TextBox (ใช้ Reflection)
            var t = c.GetType();

            // ตั้งค่า UseSystemPasswordChar
            var pUse = t.GetProperty("UseSystemPasswordChar");
            if (pUse != null && pUse.PropertyType == typeof(bool) && pUse.CanWrite)
            {
                pUse.SetValue(c, true);
            }

            // ตั้งค่า PasswordChar เป็น '●' เผื่อไว้
            var pChar = t.GetProperty("PasswordChar");
            if (pChar != null && pChar.PropertyType == typeof(char) && pChar.CanWrite)
            {
                var currentVal = (char)pChar.GetValue(c);
                if (currentVal == '\0')
                {
                    pChar.SetValue(c, '●');
                }
            }
        }

        // ===== บันทึกรหัสผ่านใหม่ =====
        private void SUBMIT_Click(object sender, EventArgs e)
        {
            if (_tbPass == null || _tbConfirm == null)
            {
                MessageBox.Show("ไม่พบช่องรหัสผ่านในฟอร์ม", "ข้อผิดพลาด",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string p = (_tbPass.Text ?? string.Empty).Trim();
            string c = (_tbConfirm.Text ?? string.Empty).Trim();

            // ตรวจรูปแบบและยืนยันซ้ำ
            if (!RxPass.IsMatch(p))
            {
                MessageBox.Show("รหัสผ่านต้องเป็นตัวอักษร/ตัวเลข 8–15 ตัว",
                    "ข้อมูลไม่ถูกต้อง", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _tbPass.Focus();
                return;
            }
            if (c != p)
            {
                MessageBox.Show("ยืนยันรหัสผ่านไม่ตรงกับรหัสผ่านใหม่",
                    "ข้อมูลไม่ถูกต้อง", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _tbConfirm.Focus();
                return;
            }

            // อัปเดตลงฐานข้อมูล
            try
            {
                if (ConfigurationManager.ConnectionStrings["MyDb"] == null)
                {
                    MessageBox.Show("ไม่พบ Connection String ชื่อ MyDb", "Configuration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string cs = ConfigurationManager.ConnectionStrings["MyDb"].ConnectionString;
                using (var conn = new MySqlConnection(cs))
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand(
                        @"UPDATE users SET password=@p 
                          WHERE LOWER(TRIM(username)) = LOWER(TRIM(@u))
                            AND LOWER(TRIM(email))    = LOWER(TRIM(@e));", conn))
                    {
                        cmd.Parameters.AddWithValue("@p", p);
                        cmd.Parameters.AddWithValue("@u", _username);
                        cmd.Parameters.AddWithValue("@e", _email);

                        int n = cmd.ExecuteNonQuery();
                        if (n == 0)
                        {
                            MessageBox.Show("ไม่สามารถอัปเดตรหัสผ่านได้ (User/Email ไม่ตรงกัน หรือข้อมูลซ้ำเดิม)",
                                "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            // อาจจะยอมให้ผ่านไปหน้า Login ได้ถ้าต้องการ
                        }
                    }
                }

                // ===== พากลับหน้า Login =====
                var res = MessageBox.Show("เปลี่ยนรหัสผ่านสำเร็จ",
                    "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (res == DialogResult.OK)
                {
                    this.DialogResult = DialogResult.OK;

                    // ปิดหน้า ForgetPassword (ที่เป็นแม่ข่าย)
                    if (this.Owner != null && !this.Owner.IsDisposed)
                    {
                        this.Owner.Hide();
                        this.Owner.Close();
                    }

                    // เปิดหน้า Login
                    var login = Application.OpenForms.OfType<Loginpage>().FirstOrDefault();
                    if (login != null && !login.IsDisposed)
                    {
                        login.StartPosition = FormStartPosition.CenterScreen;
                        login.Show();
                    }
                    else
                    {
                        new Loginpage().Show();
                    }

                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("เกิดข้อผิดพลาดในการบันทึก:\n" + ex.Message,
                    "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SUBMIT_Click_1(object sender, EventArgs e)
        {
            SUBMIT_Click(sender, e);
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

        private void resetpw_Paint(object sender, PaintEventArgs e) { }
    }
}