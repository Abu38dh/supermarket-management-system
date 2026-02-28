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
using System.Windows.Forms.VisualStyles;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace project
{
    public partial class adminuser : UserControl
    {
        public admindashbord DashboardControl { get; set; }
        public adminuser()
        {
            InitializeComponent();

        }
        private int selecteduserid = -1;
        private void showdata()
        {
            using (SuperMarketEntities1 db = new SuperMarketEntities1())
            {
                var user = db.Users
                    .Select(c => new
                    {
                        c.ID,
                        c.Username,
                        c.Password,
                        c.Role,
                        c.status,
                        c.Date_Added

                    })
                    .ToList();

                dataGridView1.DataSource = user;

            }
            
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
        }

        private void adminuser_Load(object sender, EventArgs e)
        {
            showdata();

            dataGridView1.BackgroundColor = ColorTranslator.FromHtml("#e6ebef"); // خلفية الجدول
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#cbd7df"); // لون الصفوف المتناوبة
            dataGridView1.DefaultCellStyle.BackColor = ColorTranslator.FromHtml("#e6ebef"); // لون الصفوف العادية
            dataGridView1.DefaultCellStyle.ForeColor = ColorTranslator.FromHtml("#3a3f44"); // لون النصوص في الجدول
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#7d9aa6"); // خلفية عناوين الأعمدة
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = ColorTranslator.FromHtml("#ffffff"); // لون نص عناوين الأعمدة
            dataGridView1.EnableHeadersVisualStyles = false; // لتطبيق ألوان مخصصة للعناوين
            
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {
            
            // إنشاء كائن جديد من فئة User
            User newUser = new User();

            // تعيين القيم من عناصر الفورم
            newUser.Username = textBox2.Text.Trim();
            newUser.Password = textBox1.Text.Trim();
            newUser.Role = comboBox1.Text;
            newUser.status = comboBox2.Text;
            newUser.Date_Added = DateTime.Now;

            // التحقق من أن الحقول المطلوبة غير فارغة
            if (string.IsNullOrEmpty(newUser.Username) || string.IsNullOrEmpty(newUser.Password) ||
                string.IsNullOrEmpty(newUser.Role) || string.IsNullOrEmpty(newUser.status))
            {
                MessageBox.Show("يرجى تعبئة جميع الحقول.");
                return;
            }

            // استخدام كائن Entity Framework لتحديث قاعدة البيانات
            using (SuperMarketEntities1 db = new SuperMarketEntities1())
            {
                try
                {
                    // إضافة المستخدم الجديد إلى مجموعة المستخدمين
                    db.Users.Add(newUser); // لاحظ الحرف الكبير في Users

                    // حفظ التغييرات في قاعدة البيانات
                    db.SaveChanges();

                    // مسح الحقول بعد الإضافة
                    textBox2.Clear();
                    textBox1.Clear();
                    comboBox1.SelectedIndex = -1;
                    comboBox2.SelectedIndex = -1;

                    MessageBox.Show("تم إضافة المستخدم بنجاح.");
                    showdata(); // دالة لعرض المستخدمين في الجدول

                    DashboardControl?.LoadUserCount();
                }
                catch (Exception ex)
                {
                    // التعامل مع الأخطاء في حالة حدوثها
                    MessageBox.Show("حدث خطأ أثناء إضافة المستخدم: " + ex.Message);
                }
            }
            

        }

        private void pictureBox4_Click_1(object sender, EventArgs e)
        {
            if (selecteduserid == -1)
            {
                MessageBox.Show("يرجى اختيار مستخدم لتعديله.");
                return;
            }


            using (var db = new SuperMarketEntities1())
            {
                var user = db.Users.Find(selecteduserid);
                if (user != null)
                {
                    user.Username = textBox2.Text;
                    user.Password = textBox1.Text;
                    user.Role = comboBox1.Text;
                    user.status = comboBox2.Text;
                    db.SaveChanges();
                    MessageBox.Show("تم التعديل بنجاح.");
                    showdata();

                    // إعادة ضبط النموذج
                    textBox2.Clear();
                    textBox1.Clear();
                    comboBox1.SelectedIndex = -1;
                    comboBox2.SelectedIndex = -1;
                    selecteduserid = -1;

                }
            }
            
        }

        private void pictureBox2_Click_1(object sender, EventArgs e)
        {
            if (selecteduserid == -1)
            {
                MessageBox.Show("يرجى اختيار مستخدم لحذفه.");
                return;
            }

            var confirm = MessageBox.Show("هل أنت متأكد أنك تريد حذف هذا الحساب؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm == DialogResult.No)
                return;

            using (var db = new SuperMarketEntities1())
            {
                var user = db.Users.Find(selecteduserid);
                if (user != null)
                {
                    db.Users.Remove(user);
                    db.SaveChanges();
                    MessageBox.Show("تم حذف الحساب بنجاح.");
                    showdata();

                    DashboardControl?.LoadUserCount();


                    textBox2.Clear();
                    textBox1.Clear();
                    comboBox1.SelectedIndex = -1;
                    comboBox2.SelectedIndex = -1;
                    selecteduserid = -1;
                }
                else
                {
                    MessageBox.Show("الحساب غير موجود.");
                }
            }
            

        }

        private void pictureBox3_Click_1(object sender, EventArgs e)
        {
            textBox2.Clear();
            textBox1.Clear();
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
            selecteduserid = -1;
            selecteduserid = -1;
            
        }

        private void dataGridView1_CellDoubleClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];


                textBox2.Text = row.Cells["Username"].Value?.ToString();
                textBox1.Text = row.Cells["Password"].Value?.ToString();
                comboBox1.Text = row.Cells["Role"].Value?.ToString();
                comboBox2.Text = row.Cells["Status"].Value?.ToString();

            
            }



            selecteduserid = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["ID"].Value);
            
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

        private void pictureBox2_MouseEnter(object sender, EventArgs e)
        {
            
            pictureBox2.BackColor = Color.LightGray; // أو أي لون يعطي إحساس بالتفاعل
            pictureBox2.Padding = new Padding(2);    // يعطي إحساس بحد خفيف
            
        }



        private void pictureBox3_MouseEnter(object sender, EventArgs e)
        {
            pictureBox3.BackColor = Color.LightGray; // أو أي لون يعطي إحساس بالتفاعل
            pictureBox3.Padding = new Padding(2);    // يعطي إحساس بحد خفيف
            
        }


        private void pictureBox2_MouseLeave_1(object sender, EventArgs e)
        {
            pictureBox2.BackColor = Color.Transparent; // يرجع للون الأصلي
            pictureBox2.Padding = new Padding(0);
            
        }

        private void pictureBox3_MouseLeave_1(object sender, EventArgs e)
        {
            pictureBox3.BackColor = Color.Transparent; // يرجع للون الأصلي
            pictureBox3.Padding = new Padding(0);
            

        }

        

        private void panel2_Paint_1(object sender, PaintEventArgs e)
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

        private void panel1_Paint_1(object sender, PaintEventArgs e)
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

        private void pictureBox2_MouseLeave(object sender, EventArgs e)
        {
            pictureBox2.BackColor = Color.Transparent; // يرجع للون الأصلي
            pictureBox2.Padding = new Padding(0);
        }

        private void pictureBox3_MouseLeave(object sender, EventArgs e)
        {
            pictureBox3.BackColor = Color.Transparent; // يرجع للون الأصلي
            pictureBox3.Padding = new Padding(0);
        }
    }
    }


