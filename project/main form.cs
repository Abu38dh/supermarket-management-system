using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using softeng_project;
using System.Drawing.Drawing2D;

namespace project
{
    public partial class main_form : Form
    {
        public main_form()
        {
            InitializeComponent();
        }

        private void main_form_Load(object sender, EventArgs e)
        {
            admindashbord1.Visible = true;
            catgoury1.Visible = false;
            adminAddsProduct1.Visible = false;
            adminuser1.Visible = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void dash1_Load(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            admindashbord1.Visible = false;
            catgoury1.Visible = false;
            adminAddsProduct1.Visible = true;
            adminuser1.Visible = false;

        }

        private void button2_Click(object sender, EventArgs e)
        {
            admindashbord1.Visible=true;
            catgoury1.Visible = false;
            adminAddsProduct1.Visible = false;
            adminuser1.Visible = false;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            admindashbord1.Visible = false;
            catgoury1.Visible = false;
            adminAddsProduct1.Visible = false;
            adminuser1.Visible = true;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            admindashbord1.Visible = false;
            catgoury1.Visible = true;
            adminAddsProduct1.Visible = false;
            adminuser1.Visible = false;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            admindashbord1.Visible = true;
            catgoury1.Visible = false;
            adminAddsProduct1.Visible = false;
            adminuser1.Visible = false;
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            admindashbord1.Visible = false;
            catgoury1.Visible = false;
            adminAddsProduct1.Visible = false;
            adminuser1.Visible = true;
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            admindashbord1.Visible = false;
            catgoury1.Visible = false;
            adminAddsProduct1.Visible = true;
            adminuser1.Visible = false;
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            admindashbord1.Visible = false;
            catgoury1.Visible = true;
            adminAddsProduct1.Visible = false;
            adminuser1.Visible = false;
        }

        private void button7_Click(object sender, EventArgs e)
        {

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

        private void adminAddsProduct1_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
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

        private void adminAddsProduct1_Load_1(object sender, EventArgs e)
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

        private void panel3_Paint(object sender, PaintEventArgs e)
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

        private void pictureBox1_MouseEnter(object sender, EventArgs e)
        {
            pictureBox1.BackColor = Color.LightGray; // أو أي لون يعطي إحساس بالتفاعل
            pictureBox1.Padding = new Padding(2);    // يعطي إحساس بحد خفيف
        }

        private void pictureBox1_MouseLeave(object sender, EventArgs e)
        {
            pictureBox1.BackColor = Color.Transparent; // يرجع للون الأصلي
            pictureBox1.Padding = new Padding(0);
        }

        private void pictureBox2_MouseEnter(object sender, EventArgs e)
        {
            pictureBox2.BackColor = Color.LightGray; // أو أي لون يعطي إحساس بالتفاعل
            pictureBox2.Padding = new Padding(2);    // يعطي إحساس بحد خفيف
        }

        private void pictureBox2_MouseLeave(object sender, EventArgs e)
        {
            pictureBox2.BackColor = Color.Transparent; // يرجع للون الأصلي
            pictureBox2.Padding = new Padding(0);
        }

        private void pictureBox5_MouseEnter(object sender, EventArgs e)
        {
            pictureBox5.BackColor = Color.LightGray; // أو أي لون يعطي إحساس بالتفاعل
            pictureBox5.Padding = new Padding(2);    // يعطي إحساس بحد خفيف
        }

        private void pictureBox5_MouseLeave(object sender, EventArgs e)
        {
            pictureBox5.BackColor = Color.Transparent; // يرجع للون الأصلي
            pictureBox5.Padding = new Padding(0);
        }

        private void pictureBox3_DragEnter(object sender, DragEventArgs e)
        {

        }

        private void pictureBox3_MouseEnter(object sender, EventArgs e)
        {
            pictureBox3.BackColor = Color.LightGray; // أو أي لون يعطي إحساس بالتفاعل
            pictureBox3.Padding = new Padding(2);    // يعطي إحساس بحد خفيف
        }

        private void pictureBox3_MouseLeave(object sender, EventArgs e)
        {
            pictureBox3.BackColor = Color.Transparent; // يرجع للون الأصلي
            pictureBox3.Padding = new Padding(0);
        }

        private void pictureBox4_MouseEnter(object sender, EventArgs e)
        {
            pictureBox4.BackColor = Color.LightGray; // أو أي لون يعطي إحساس بالتفاعل
            pictureBox4.Padding = new Padding(2);    // يعطي إحساس بحد خفيف
        }

        private void pictureBox4_MouseLeave(object sender, EventArgs e)
        {
            pictureBox4.BackColor = Color.Transparent; // يرجع للون الأصلي
            pictureBox4.Padding = new Padding(0);
        }
        /*
private void pictureBox4_Click(object sender, EventArgs e)
{



}
*/
    }
}
