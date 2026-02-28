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
    public partial class admindashbord : UserControl
    {
        public admindashbord()
        {
            InitializeComponent();
        }

        public void LoadUserCount()
        {
            using (SuperMarketEntities1 db = new SuperMarketEntities1())
            {
                int userCount = db.Users.Count();
                label2.Text = userCount.ToString();
            }
            
        }
        public void LoadCustomerCount()
        {
            using (SuperMarketEntities1 db = new SuperMarketEntities1())
            {
                int customerCount = db.Customers.Count();
                label4.Text = customerCount.ToString();
            }
            
        }
        public void LoadIncome()
        {
            using (SuperMarketEntities1 db = new SuperMarketEntities1())
            {
                DateTime today = DateTime.Today;


                decimal totalIncome = (from o in db.Orders
                                       select o.Total_Price ?? 0).DefaultIfEmpty(0).Sum();


                decimal dailyIncome = (from o in db.Orders
                                       where o.Order_Date >= today
                                       select o.Total_Price ?? 0).DefaultIfEmpty(0).Sum();


                label5.Text = dailyIncome.ToString("C");      // الدخل اليومي
                label7.Text = totalIncome.ToString("C");      // الدخل الكلي
            }
            
        }



        private void ShowCustomers()
        {
            using (SuperMarketEntities1 db = new SuperMarketEntities1())
            {
                var customers = (from c in db.Customers
                                 select new
                                 {
                                     c.ID,
                                     c.Coustomer_Paid,
                                     c.Order_Date
                                 }).ToList();

                dataGridView1.DataSource = customers;
            }
            
        }




        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void admindashbord_Load(object sender, EventArgs e)
        {
            
            LoadUserCount();
            LoadCustomerCount();
            LoadIncome();
            ShowCustomers();


            dataGridView1.BackgroundColor = ColorTranslator.FromHtml("#e6ebef"); // خلفية الجدول
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#cbd7df"); // لون الصفوف المتناوبة
            dataGridView1.DefaultCellStyle.BackColor = ColorTranslator.FromHtml("#e6ebef"); // لون الصفوف العادية
            dataGridView1.DefaultCellStyle.ForeColor = ColorTranslator.FromHtml("#3a3f44"); // لون النصوص في الجدول
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#7d9aa6"); // خلفية عناوين الأعمدة
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = ColorTranslator.FromHtml("#ffffff"); // لون نص عناوين الأعمدة
            dataGridView1.EnableHeadersVisualStyles = false; // لتطبيق ألوان مخصصة للعناوين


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

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            ShowCustomers();
        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {
            using (SuperMarketEntities1 db = new SuperMarketEntities1())
            {
                var users = (from c in db.Users
                             select new
                             {
                                 c.ID,
                                 c.Username,
                                 c.User_Income,
                             }).ToList();

                dataGridView1.DataSource = users;
            }
            
        }

        private void pictureBox1_Click_2(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click_1(object sender, EventArgs e)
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

        private void panel6_Paint(object sender, PaintEventArgs e)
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
    }
}