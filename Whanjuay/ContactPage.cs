using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Whanjuay
{
    public partial class ContactPage : Form
    {
        public ContactPage()
        {
            InitializeComponent();

            // เชื่อมปุ่ม Back แบบอัตโนมัติ
            // (สมมติว่าคุณตั้งชื่อปุ่มในหน้า Design ว่า "btnBack")
            Control btnBack = this.Controls.Find("btnBack", true).FirstOrDefault();
            if (btnBack != null)
            {
                btnBack.Click -= btnBack_Click; // ลบ Event เดิมกันซ้ำ
                btnBack.Click += btnBack_Click; // เชื่อมฟังก์ชัน
            }
        }

        // ฟังก์ชันสำหรับปุ่มย้อนกลับ (ปิดหน้านี้)
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void resetpw_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}