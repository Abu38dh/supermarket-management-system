using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common.CommandTrees.ExpressionBuilder;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Drawing.Printing;
using System.Data.Entity.Validation;
using System.IO;
using System.Reflection.Emit;




namespace project
{
    public partial class caherorder : UserControl
    {


        public string CurrentUsername { get; set; }




        public caherorder()
        {
            InitializeComponent();
            
            printDocument1.DefaultPageSettings.PaperSize = new PaperSize("Receipt", 280, 600); // عرض 80 ملم، طول متغير

            printDocument1.PrintPage += new PrintPageEventHandler(printDocument1_PrintPage);
            printPreviewDialog1.Document = printDocument1;
            
        }
        
        List<Order> tempOrders = new List<Order>();
        private PrintDocument printDocument1 = new PrintDocument();
        private PrintPreviewDialog printPreviewDialog1 = new PrintPreviewDialog();
        private int totalWidth;
        private int rowIndex;
        private int headerHeight;
        

        private void showProd()
        {
            using (SuperMarketEntities1 db = new SuperMarketEntities1())
            {

                var products = (from p in db.Products
                                join c in db.Categories on p.Category_ID equals c.ID
                                select new
                                {
                                    p.ID,
                                    p.Prod_Name,
                                    Category = c.CategoryName, // عرض الاسم بدل ID
                                    p.Price,
                                    p.Stock,
                                    p.Status,
                                    p.Date_Inserted,
                                    p.Image_Path,
                                }).ToList();

                dataGridView1.DataSource = products;
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView1.Columns["Image_Path"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;



                var imageCol = dataGridView1.Columns["Image_Path"] as DataGridViewImageColumn;
                if (imageCol != null)
                {
                    imageCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
                }
            }
            


        }
        private void caherorder_Load(object sender, EventArgs e)
        {
            using (SuperMarketEntities1 db = new SuperMarketEntities1())
            {
                var category = (from x in db.Categories select x.CategoryName).ToList();

                foreach (var x in category) { comboBox1.Items.Add(x); }


            }
            label20.Text = $"Welcome, {CurrentUsername}"; // ✅ تم التعديل هنا



            showProd();
            
        }


        private void UpdateTotalAmount()
            
        {
            
            decimal total = (decimal)(from o in tempOrders
                                      select o.Total_Price).Sum();
            label9.Text = total.ToString("0.00");
            
        }




        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            Font titleFont = new Font("Arial", 12, FontStyle.Bold);
            Font headerFont = new Font("Arial", 8, FontStyle.Bold);
            Font contentFont = new Font("Arial", 8, FontStyle.Regular);
            Brush brush = Brushes.Black;

            int leftMargin = 10;
            int yPos = 10;
            float lineHeight = contentFont.GetHeight(e.Graphics) + 2;

            // 🖼 طباعة الشعار
            Image logo = Properties.Resources.storelogo;
            int logoHeight = 80;
            e.Graphics.DrawImage(logo, leftMargin + 60, yPos, 120, logoHeight); // الحجم مناسب للفاتورة
            yPos += logoHeight + 10; // ترك مسافة تحت الصورة

            // 🧾 العنوان الرئيسي
            e.Graphics.DrawString("alsbab altybah Supermarket", titleFont, brush, leftMargin + 10, yPos);
            yPos += (int)(lineHeight * 2);

            // 🕒 معلومات التاريخ والوقت
            e.Graphics.DrawString("Date: " + DateTime.Now.ToString("yyyy/MM/dd"), contentFont, brush, leftMargin, yPos);
            yPos += (int)lineHeight;
            e.Graphics.DrawString("Time: " + DateTime.Now.ToString("hh:mm tt"), contentFont, brush, leftMargin, yPos);
            yPos += (int)lineHeight;

            // 👤 اسم المستخدم
            e.Graphics.DrawString("Cashier: " + CurrentUsername, contentFont, brush, leftMargin, yPos);
            yPos += (int)lineHeight;

            // فاصل
            e.Graphics.DrawString("----------------------------------------", contentFont, brush, leftMargin, yPos);
            yPos += (int)lineHeight;

            // 🧾 رؤوس الأعمدة
            e.Graphics.DrawString("Item", headerFont, brush, leftMargin, yPos);
            e.Graphics.DrawString("Qty", headerFont, brush, leftMargin + 90, yPos);
            e.Graphics.DrawString("Price", headerFont, brush, leftMargin + 130, yPos);
            e.Graphics.DrawString("Total", headerFont, brush, leftMargin + 180, yPos);
            yPos += (int)lineHeight;
            e.Graphics.DrawString("----------------------------------------", contentFont, brush, leftMargin, yPos);
            yPos += (int)lineHeight;

            double grandTotal = 0;

            while (rowIndex < dataGridView2.Rows.Count)
            {
                DataGridViewRow row = dataGridView2.Rows[rowIndex];
                if (row.IsNewRow) break;

                string name = row.Cells["Prod_Name"].Value?.ToString();
                string qty = row.Cells["Quantity"].Value?.ToString();
                string price = row.Cells["Price"].Value?.ToString();

                if (double.TryParse(qty, out double dQty) && double.TryParse(price, out double dPrice))
                {
                    double lineTotal = dQty * dPrice;
                    grandTotal += lineTotal;

                    e.Graphics.DrawString(name, contentFont, brush, leftMargin, yPos);
                    e.Graphics.DrawString(qty, contentFont, brush, leftMargin + 90, yPos);
                    e.Graphics.DrawString(dPrice.ToString("0.00"), contentFont, brush, leftMargin + 130, yPos);
                    e.Graphics.DrawString(lineTotal.ToString("0.00"), contentFont, brush, leftMargin + 180, yPos);

                    yPos += (int)lineHeight;
                }

                rowIndex++;
            }

            yPos += (int)lineHeight;
            e.Graphics.DrawString("----------------------------------------", contentFont, brush, leftMargin, yPos);
            yPos += (int)lineHeight;

            e.Graphics.DrawString("Grand Total:", headerFont, brush, leftMargin + 100, yPos);
            e.Graphics.DrawString(grandTotal.ToString("0.00") + " SAR", headerFont, brush, leftMargin + 180, yPos);

            yPos += (int)(lineHeight * 2);
            e.Graphics.DrawString("Thank you for shopping from alsbab altybah store!", contentFont, brush, leftMargin, yPos);

            // ✋ لا مزيد من الصفحات
            e.HasMorePages = false;
            

        }




        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            totalWidth = 0;
            foreach (DataGridViewColumn dgvGridCol in dataGridView2.Columns)
            {
                totalWidth += dgvGridCol.Width;
            }

            rowIndex = 0;
            headerHeight = 0;

            printPreviewDialog1.ShowDialog();
            
        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {
            decimal tot = 0;
            decimal amount = 0;


            if (!decimal.TryParse(label9.Text, out tot))
            {
                MessageBox.Show("قيمة الإجمالي غير صحيحة.");
                return;
            }

            if (!decimal.TryParse(textBox1.Text, out amount))
            {

                label11.Text = "";
                return;
            }


            if (tot > amount)
            {

                label11.Text = "not Engouh";
            }
            else
            {
                decimal change = amount - tot;
                label11.Text = change.ToString("0.00");
            }
            
        }


        private void comboBox1_SelectedValueChanged_1(object sender, EventArgs e)
        {
            comboBox2.Items.Clear();
            string sel = comboBox1.SelectedItem.ToString();
            using (SuperMarketEntities1 db = new SuperMarketEntities1())
            {
                var result = (from x in db.Products
                              join y in db.Categories
                              on x.Category_ID equals y.ID
                              orderby x.Category_ID
                              where y.CategoryName == sel
                              select x.ID).ToList();

                foreach (var x in result)
                { comboBox2.Items.Add(x); }
            }
            
        }

        private void comboBox2_SelectedValueChanged_1(object sender, EventArgs e)
        {

            int n = Convert.ToInt16(comboBox2.SelectedItem);
            using (SuperMarketEntities1 db = new SuperMarketEntities1())
            {
                var pname = (from x in db.Products
                             where x.ID == n
                             select x.Prod_Name).FirstOrDefault();
                var pprice = (from x in db.Products
                              where x.ID == n
                              select x.Price).FirstOrDefault();

                label8.Text = pname.ToString();
                label7.Text = pprice.ToString();


            }
            
        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null || comboBox2.SelectedItem == null || numericUpDown1.Value == 0)
            {
                MessageBox.Show("الرجاء تحديد الصنف والمنتج والكمية");
                return;
            }



            int prodId = Convert.ToInt32(comboBox2.SelectedItem);
            string prodName = label8.Text;
            decimal price = Convert.ToDecimal(label7.Text);
            int qty = Convert.ToInt32(numericUpDown1.Value);
            decimal total = price * qty;
            
            using (SuperMarketEntities1 db = new SuperMarketEntities1())
            {
                var product = (from p in db.Products
                               where p.ID == prodId
                               select p).FirstOrDefault();
                if (product != null)
                {
                    int stock = (int)product.Stock;


                    int existingQty = (int)(from o in tempOrders
                                            where o.Product_ID == prodId
                                            select o.Qty).Sum();


                    if (qty + existingQty > stock)
                    {
                        MessageBox.Show("الكمية المطلوبة غير متوفرة في المخزون.");
                        return;
                    }
                }
            
            }

        
            var existingOrder = (from o in tempOrders
                                 where o.Product_ID == prodId
                                 select o).FirstOrDefault();

            if (existingOrder != null)
            {
                // تحديث الكمية والإجمالي إذا المنتج موجود
                existingOrder.Qty += qty;
                existingOrder.Total_Price = existingOrder.Qty * existingOrder.Orig_Price;
            }
            else
            {
                // إضافة منتج جديد
                tempOrders.Add(new Order
                {
                    Product_ID = prodId,
                    Orig_Price = price,
                    Qty = qty,
                    Total_Price = total,
                    Order_Date = DateTime.Now
                });
        
            }

    
            dataGridView2.DataSource = null;
            using (SuperMarketEntities1 db = new SuperMarketEntities1())
            {
                var orders = (from o in tempOrders
                              join p in db.Products on o.Product_ID equals p.ID
                              join c in db.Categories on p.Category_ID equals c.ID
                              select new
                              {
                                  Product_ID = p.ID,
                                  Prod_Name = p.Prod_Name,
                                  Category = c.CategoryName,
                                  Price = o.Orig_Price,
                                  Quantity = o.Qty,
                                  Total = o.Total_Price
                              }).ToList();

                dataGridView2.DataSource = null;
                dataGridView2.DataSource = orders;
                dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                UpdateTotalAmount();


            }
    
        }

        private void textBox2_TextChanged_1(object sender, EventArgs e)
        {
            string searchText = textBox2.Text.ToLower();

            using (SuperMarketEntities1 db = new SuperMarketEntities1())
            {
                var filtered = (from p in db.Products
                                join c in db.Categories on p.Category_ID equals c.ID
                                where p.Prod_Name.ToLower().Contains(searchText)
                                select new
                                {
                                    p.ID,
                                    p.Prod_Name,
                                    Category = c.CategoryName,
                                    p.Price,
                                    p.Stock,
                                    p.Status,
                                    p.Date_Inserted,
                                    p.Image_Path,
                                }).ToList();

                dataGridView1.DataSource = filtered;
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            decimal totalRequired = tempOrders.Sum(t => t.Total_Price ?? 0);


            // قراءة المبلغ المدفوع من TextBox والتحقق من صحته
            if (!decimal.TryParse(textBox1.Text, out decimal paidAmount))
            {
                MessageBox.Show("يرجى إدخال مبلغ صحيح.");
                return;
            }

            // التحقق من أن المبلغ المدفوع كافٍ
            if (paidAmount < totalRequired)
            {
                MessageBox.Show("المبلغ المدفوع أقل من المبلغ المطلوب. يرجى استكمال المبلغ.");
                return;
            }

            // إذا وصلنا هنا، فالمبلغ كافٍ وننفذ العملية
            using (SuperMarketEntities1 db = new SuperMarketEntities1())
            {
                var user = (from u in db.Users
                            where u.Username == CurrentUsername
                            select u).FirstOrDefault();

                if (user == null)
                {
                    MessageBox.Show("المستخدم غير موجود.");
                    return;
                }

                foreach (var tempOrder in tempOrders)
                {
                    Order order = new Order()
                    {
                        Product_ID = tempOrder.Product_ID,
                        Qty = tempOrder.Qty,
                        Orig_Price = tempOrder.Orig_Price,
                        Total_Price = tempOrder.Total_Price,
                        Order_Date = DateTime.Now,
                        User_ID = user.ID
                    };

                    Customer customer = new Customer()
                    {
                        Coustomer_Paid = paidAmount, // حفظ المبلغ الإجمالي المدفوع
                        Order_Date = DateTime.Now
                    };

                    db.Orders.Add(order);
                    db.Customers.Add(customer);

                    var product = (from p in db.Products
                                   where p.ID == order.Product_ID
                                   select p).FirstOrDefault();

                    if (product != null)
                    {
                        product.Stock -= order.Qty;
                    }

                    if (user.User_Income == null)
                    {
                        user.User_Income = 0;
                    }

                    user.User_Income += tempOrder.Total_Price;
                }

                try
                {
                    db.SaveChanges();
                }
                catch (DbEntityValidationException ex)
                {
                    foreach (var validationErrors in ex.EntityValidationErrors)
                    {
                        foreach (var validationError in validationErrors.ValidationErrors)
                        {
                            MessageBox.Show($"Property: {validationError.PropertyName} Error: {validationError.ErrorMessage}");
                        }
                    }
                    return;
                }
            }

            DialogResult result = MessageBox.Show("تمت عملية الدفع وتخزين الطلبات بنجاح.\nهل ترغب في طباعة الفاتورة؟", "طباعة الفاتورة", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                totalWidth = 0;
                foreach (DataGridViewColumn dgvGridCol in dataGridView2.Columns)
                {
                    totalWidth += dgvGridCol.Width;
                }

                rowIndex = 0;
                headerHeight = 0;

                printPreviewDialog1.ShowDialog();

                // التنظيف بعد إغلاق نافذة المعاينة
                tempOrders.Clear();
                dataGridView2.DataSource = null;
            }
            else
            {
                // التنظيف لو رفض الطباعة
                tempOrders.Clear();
                dataGridView2.DataSource = null;
            }

        }



        private void pictureBox2_Click_1(object sender, EventArgs e)
        {
            if (dataGridView2.CurrentRow != null)
            {

                int prodId = Convert.ToInt32(dataGridView2.CurrentRow.Cells["Product_ID"].Value);


                var itemToRemove = (from o in tempOrders
                                    where o.Product_ID == prodId
                                    select o).FirstOrDefault();
                if (itemToRemove != null)
                {
                    tempOrders.Remove(itemToRemove);
                }


                dataGridView2.DataSource = null;
                dataGridView2.DataSource = tempOrders.Select(o => new
                {
                    o.Product_ID,

                    o.Orig_Price,
                    o.Qty,
                    o.Total_Price
                }).ToList();
                UpdateTotalAmount();
            }
            
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                string prodName = row.Cells["Prod_Name"].Value?.ToString();
                string price = row.Cells["Price"].Value?.ToString();
                string category = row.Cells["Category"].Value?.ToString();
                string productId = row.Cells["ID"].Value?.ToString();

                label8.Text = prodName;
                label7.Text = price;

                if (comboBox1.Items.Contains(category))
                {
                    comboBox1.SelectedItem = category;
                }

                comboBox2.Items.Clear();
                using (SuperMarketEntities1 db = new SuperMarketEntities1())
                {
                    var result = (from x in db.Products
                                  join y in db.Categories
                                  on x.Category_ID equals y.ID
                                  where y.CategoryName == category
                                  select x.ID).ToList();

                    foreach (var id in result)
                    {
                        comboBox2.Items.Add(id);
                    }

                    if (comboBox2.Items.Contains(Convert.ToInt32(productId)))
                    {
                        comboBox2.SelectedItem = Convert.ToInt32(productId);
                    }


                }
                using (SuperMarketEntities1 db = new SuperMarketEntities1())
                {
                    int id = Convert.ToInt32(productId);
                    var product = (from p in db.Products
                                   where p.ID == id
                                   select p).FirstOrDefault();

                    if (product != null && product.Image_Path != null)
                    {
                        try
                        {
                            using (var ms = new MemoryStream(product.Image_Path))
                            {
                                pictureBox4.Image?.Dispose(); // Dispose the old image if any
                                pictureBox4.Image = Image.FromStream(ms);
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Error loading image: " + ex.Message);
                        }
                    }
                    else
                    {
                        pictureBox4.Image = null; // Clear the picture box if no image
                    }
                }


            }
            
        }

        private void label20_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            label8.Text = "";
            textBox2.Clear();
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
            numericUpDown1.Value = 0;
            pictureBox4.Image = null;
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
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