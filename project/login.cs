using System.Linq;
using System.Windows.Forms;
using System;

namespace project
{
    public partial class login : Form
    {
        private SuperMarketEntities1 db = new SuperMarketEntities1();

        public login()
        {
            InitializeComponent();

        }
        bool isPasswordVisible = false;

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();

            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Username is required.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Password is required.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var user = db.Users.FirstOrDefault(u => u.Username == username && u.Password == password);

            if (user != null)
            {
                if (user.Role == "Admin")
                {
                    main_form adminForm = new main_form();
                    adminForm.Show();
                    this.Hide();
                }
                else if (user.Role == "User")
                {
                    maincasher cashierForm = new maincasher(username);
                    cashierForm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Unknown account type.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Incorrect username or password!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            if (isPasswordVisible)
            {
               
                textBox2.PasswordChar = '*';
                isPasswordVisible = false;

              
                pictureBox3.Image = Properties.Resources.eye; 
            }
            else
            {
               
                textBox2.PasswordChar = '\0'; 
                isPasswordVisible = true;

                
                pictureBox3.Image = Properties.Resources.show; 
            }
        }
    }
}
