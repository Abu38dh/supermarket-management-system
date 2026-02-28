using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using project;

namespace softeng_project
{
    public partial class AdminAddsProduct : UserControl
    {
        private string selectedImagepath = "";
        OpenFileDialog ofd = new OpenFileDialog();
        public AdminAddsProduct()
        {
            InitializeComponent();
        }
           private int selectedproductId = -1;

        private void showdata()
        {
            using (SuperMarketEntities1 db = new SuperMarketEntities1())
            {
                var products = (from p in db.Products
                                join c in db.Categories on p.Category_ID equals c.ID
                                select new
                                {
                                    p.ID,
                                    p.Prod_Name,
                                    Category = c.CategoryName,
                                    p.Price,
                                    p.Stock,
                                    p.Status,
                                    p.Date_Inserted,

                                }).ToList();

                dataGridView1.DataSource = products;
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            }
            

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void AdminAddsProduct_Load(object sender, EventArgs e)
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
            
            using (SuperMarketEntities1 db = new SuperMarketEntities1())
            {
                var category = (from x in db.Categories select x.CategoryName).ToList();

                foreach (var x in category) { comboBox2.Items.Add(x); }
            }

            showdata();
            
        }


        private void pictureBox4_Click_1(object sender, EventArgs e)
        {
            using (SuperMarketEntities1 db = new SuperMarketEntities1())
            {
                if (comboBox2.SelectedIndex == -1)
                {
                    MessageBox.Show("يرجى اختيار التصنيف أولاً.");
                    return;
                }

                Product pr = new Product();
                pr.Prod_Name = textBox2.Text.Trim();
                pr.Price = Convert.ToDecimal(textBox4.Text);
                pr.Stock = Convert.ToInt32(textBox5.Text);

                if (pr.Stock >= 1)
                {
                    pr.Status = "avalible";

                }
                else
                {
                    pr.Status = "sold out";
                }

                pr.Date_Inserted = DateTime.Now;
                if (!string.IsNullOrEmpty(selectedImagepath))
                {
                    byte[] imageBytes = File.ReadAllBytes(selectedImagepath);
                    pr.Image_Path = imageBytes;
                }



                string selectedCategory = comboBox2.SelectedItem.ToString();

                pr.Category_ID = (from x in db.Categories
                                  where x.CategoryName == selectedCategory
                                  select x.ID).FirstOrDefault();



                db.Products.Add(pr);
                db.SaveChanges();

                MessageBox.Show("تمت إضافة المنتج بنجاح.");
                showdata();
            }



            showdata();
            
        }

        private void pictureBox5_Click_1(object sender, EventArgs e)
        {
            if (selectedproductId == -1)
            {
                MessageBox.Show("يرجى اختيار منتج لتعديله.");
                return;
            }


            using (var db = new SuperMarketEntities1())
            {
                var product = db.Products.Find(selectedproductId);
                if (product != null)
                {
                    product.Prod_Name = textBox2.Text.Trim();
                    product.Price = Convert.ToDecimal(textBox4.Text);
                    product.Stock = Convert.ToInt32(textBox5.Text);


                    product.Status = product.Stock >= 1 ? "avalible" : "sold out";


                    string selectedCategoryName = comboBox2.SelectedItem?.ToString();
                    if (string.IsNullOrEmpty(selectedCategoryName))
                    {
                        MessageBox.Show("يرجى اختيار فئة.");
                        return;
                    }

                    product.Category_ID = db.Categories
                                            .Where(x => x.CategoryName == selectedCategoryName)
                                            .Select(x => x.ID)
                                            .FirstOrDefault();

                    db.SaveChanges();
                    MessageBox.Show("تم تعديل المنتج بنجاح.");
                    showdata();


                    textBox2.Clear();
                    textBox4.Clear();
                    textBox5.Clear();
                    comboBox2.SelectedIndex = -1;
                    selectedproductId = -1;
                }
                else
                {
                    MessageBox.Show("المنتج غير موجود.");
                }
            }
            
        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {
            if (selectedproductId == -1)
            {
                MessageBox.Show("يرجى اختيار منتج للحذف.");
                return;
            }

            var confirm = MessageBox.Show("هل أنت متأكد أنك تريد حذف هذا المنتج؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm == DialogResult.No)
                return;

            using (var db = new SuperMarketEntities1())
            {
                var product = db.Products.Find(selectedproductId);
                if (product != null)
                {
                    db.Products.Remove(product);
                    db.SaveChanges();
                    MessageBox.Show("تم حذف المنتج بنجاح.");
                    showdata();

                    // إعادة ضبط النموذج
                    textBox2.Clear();
                    textBox4.Clear();
                    textBox5.Clear();
                    comboBox2.SelectedIndex = -1;
                    selectedproductId = -1;
                }
                else
                {
                    MessageBox.Show("المنتج غير موجود.");
                }
            }
            

        }

        private void dataGridView1_CellDoubleClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                    textBox2.Text = row.Cells["Prod_Name"].Value?.ToString();
                    textBox4.Text = row.Cells["Price"].Value?.ToString();
                    textBox5.Text = row.Cells["Stock"].Value?.ToString();


                    string categoryName = row.Cells["Category"].Value?.ToString();
                    comboBox2.SelectedItem = categoryName;



                }
            

            }
            selectedproductId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["ID"].Value);


            using (SuperMarketEntities1 db = new SuperMarketEntities1())
            {
                var result = (from x in db.Products
                              where x.ID == selectedproductId
                              select x).FirstOrDefault();

                if (result != null && result.Image_Path != null)
                {
                    using (MemoryStream ms = new MemoryStream(result.Image_Path))
                    {
                        pictureBox6.Image = Image.FromStream(ms);
                    }
                }
                else
                {
                    pictureBox6.Image = null;
                }
            }
            
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            
            ofd.Filter = "Image Files|.jpg;.jpeg;*png;*bmp";
            if (ofd.ShowDialog() == DialogResult.OK)
            {

                selectedImagepath = ofd.FileName;
                pictureBox6.Image = Image.FromFile(selectedImagepath);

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

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            textBox2.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
            comboBox2.Text = "";
            selectedproductId = -1;
            pictureBox1.Image = null;
            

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
    }
}
