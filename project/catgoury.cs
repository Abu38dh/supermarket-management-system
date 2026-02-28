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
    public partial class catgoury : UserControl
    {
        public catgoury()
        {
            InitializeComponent();
        }
        private int selectedCategoryId = -1;
        private void showdata()
        {
            using (SuperMarketEntities1 db = new SuperMarketEntities1())
            {
                var categories = db.Categories
                    .Select(c => new
                    {
                        c.ID,
                        c.CategoryName,
                        c.Date_Added
                    })
                    .ToList();

                dataGridView1.DataSource = categories;

            }
            

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            if (selectedCategoryId == -1)
            {
                MessageBox.Show("يرجى اختيار تصنيف لتعديله.");
                return;
            }

            string newName = textBox2.Text.Trim();
            if (string.IsNullOrEmpty(newName))
            {
                MessageBox.Show("اسم التصنيف لا يمكن أن يكون فارغاً.");
                return;
            }

            using (var db = new SuperMarketEntities1())
            {
                var category = db.Categories.Find(selectedCategoryId);
                if (category != null)
                {
                    category.CategoryName = newName;
                    category.Date_Added = DateTime.Now;

                    db.SaveChanges();
                    MessageBox.Show("تم تعديل التصنيف بنجاح.");
                    showdata();

                    // إعادة ضبط النموذج
                    textBox2.Clear();
                    selectedCategoryId = -1;

                }
                else
                {
                    MessageBox.Show("التصنيف غير موجود.");
                }

            }
            

        }

        private void catgoury_Load(object sender, EventArgs e)
        {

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

            showdata();
            
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            // إنشاء كائن جديد من فئة Category
            Category newCategory = new Category();

            // تعيين اسم التصنيف من TextBox
            newCategory.CategoryName = textBox2.Text.Trim();
            newCategory.Date_Added = DateTime.Now;

            // التحقق من أن المستخدم قد أدخل اسم التصنيف
            if (string.IsNullOrEmpty(newCategory.CategoryName))
            {
                MessageBox.Show("يرجى إدخال اسم التصنيف.");
                return;
            }

            // استخدام كائن Entity Framework لتحديث قاعدة البيانات
            using (SuperMarketEntities1 db = new SuperMarketEntities1())
            {
                try
                {
                    // إضافة التصنيف الجديد إلى مجموعة التصنيفات
                    db.Categories.Add(newCategory); // لاحظ الحرف الكبير في Categories

                    // حفظ التغييرات في قاعدة البيانات
                    db.SaveChanges();



                    // مسح النص في TextBox بعد الإضافة
                    textBox2.Clear();



                    MessageBox.Show("تم إضافة التصنيف بنجاح.");
                    showdata();
                }
                catch (Exception ex)
                {
                    // التعامل مع الأخطاء في حالة حدوثها
                    MessageBox.Show("حدث خطأ أثناء إضافة التصنيف: " + ex.Message);
                }


            }
            

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            if (selectedCategoryId == -1)
            {
                MessageBox.Show("يرجى اختيار تصنيف لحذفه.");
                return;
            }

            var confirm = MessageBox.Show("هل أنت متأكد من حذف التصنيف وجميع المنتجات المرتبطة به؟",
                                          "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm == DialogResult.No)
                return;

            using (SuperMarketEntities1 db = new SuperMarketEntities1())
            {
                var category = db.Categories.Find(selectedCategoryId);
                if (category != null)
                {
                    // حذف كل المنتجات المرتبطة بهذا التصنيف
                    var relatedProducts = db.Products
                                            .Where(p => p.Category_ID == selectedCategoryId)
                                            .ToList();

                    foreach (var product in relatedProducts)
                    {
                        db.Products.Remove(product);
                    }

                    // الآن حذف التصنيف
                    db.Categories.Remove(category);

                    db.SaveChanges();

                    MessageBox.Show("تم حذف التصنيف وجميع المنتجات المرتبطة به بنجاح.");
                    showdata();

                    // إعادة تعيين واجهة المستخدم
                    textBox2.Clear();
                    selectedCategoryId = -1;
                }
                else
                {
                    MessageBox.Show("التصنيف غير موجود.");
                }
            }
            
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedCategoryId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["ID"].Value);
                textBox2.Text = dataGridView1.Rows[e.RowIndex].Cells["CategoryName"].Value.ToString();


            }
            
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            textBox2.Text = "";
            selectedCategoryId = -1;
            
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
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

        private void pictureBox1_MouseHover(object sender, EventArgs e)
        {
           
        }

        private void pictureBox1_MouseLeave(object sender, EventArgs e)
        {
            pictureBox1.BackColor = Color.Transparent; // يرجع للون الأصلي
            pictureBox1.Padding = new Padding(0);
        }

        private void pictureBox1_MouseEnter(object sender, EventArgs e)
        {
            pictureBox1.BackColor = Color.LightGray; // أو أي لون يعطي إحساس بالتفاعل
            pictureBox1.Padding = new Padding(2);    // يعطي إحساس بحد خفيف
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

        private void pictureBox2_MouseLeave(object sender, EventArgs e)
        {
            pictureBox2.BackColor = Color.Transparent; // يرجع للون الأصلي
            pictureBox2.Padding = new Padding(0);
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
