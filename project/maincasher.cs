using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace project
{
    public partial class maincasher : Form
    {
        public string currentUsername;
        public maincasher(string username)
        {
            InitializeComponent();
           caherorder1.CurrentUsername = username;
        }

        private void caherorder1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("هل تريد الرجوع؟", "تأكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                login loform = new login();
                loform.Show();
                this.Hide();
            }
        }

        private void caherorder1_Load_1(object sender, EventArgs e)
        {
            int radius = 20; // تحدد مدى انحناء الزوايا
            Panel panel = sender as Panel;

            if (panel != null)
            {
                GraphicsPath path = new GraphicsPath();
                path.AddArc(0, 0, radius, radius, 180, 90);
                path.AddArc(panel.Width - radius, 0, radius, radius, 270, 90);
                path.AddArc(panel.Width - radius, panel.Height - radius, radius, radius, 0, 90);
                path.AddArc(0, panel.Height - radius, radius, radius, 90, 90);
                path.CloseAllFigures();

                panel.Region = new Region(path);
            }
        }
    }
}
