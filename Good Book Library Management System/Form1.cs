using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Good_Book_Library_Management_System
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
            Application.Exit();
        }

        private void txtuser_MouseClick(object sender, MouseEventArgs e)
        {
            if (txtuser.Text == "Username")
            {
                txtuser.Clear();
            }

        }

        private void txtpwd_MouseClick(object sender, MouseEventArgs e)
        {
            if (txtpwd.Text == "Password")
            {
                txtpwd.Clear();
                txtpwd.PasswordChar = '*';
            }
        }

        private void btnlog_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection();
            conn.ConnectionString = "data source = LAPTOP-77K8A74E; database = librarymanagementsystem ; integrated security = True ";
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = conn;

            cmd.CommandText = "Select * from Staff where username = '" + txtuser.Text + "' and pword = '" + txtpwd.Text + "'";

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);

            if (ds.Tables[0].Rows.Count != 0)
            {
                this.Hide();
                Dashboard dsa = new Dashboard();
                dsa.Show();

            }
            else
            {
                MessageBox.Show("Wrong Username OR Password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnsignup_Click(object sender, EventArgs e)
        {
            this.Hide();
            SignUp up = new SignUp();
            up.Show();
        }
    }
}
