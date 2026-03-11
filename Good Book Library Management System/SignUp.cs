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
    public partial class SignUp : Form
    {
        public SignUp()
        {
            InitializeComponent();
        }

        private void btnclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            this.Hide();
            Login log = new Login();
            log.Show();
        }

        private void btnSign_Click(object sender, EventArgs e)
        {
            String staff_name = txtname.Text;
            String username = txtuser.Text;
            String pword = txtpwd.Text;

            SqlConnection conn = new SqlConnection();
            conn.ConnectionString = "data source = LAPTOP-77K8A74E; database = librarymanagementsystem ; integrated security = True ";
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = conn;

            conn.Open();
            cmd.CommandText = "insert into Staff (staff_name,username,pword) values ('" + staff_name + "' , '" + username + "' , '" + pword + "')";
            cmd.ExecuteNonQuery();
            conn.Close();

            MessageBox.Show("Added", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
        }

        private void txtpwd_MouseClick(object sender, MouseEventArgs e)
        {

        }

        private void btnSign_Click_1(object sender, EventArgs e)
        {

        }
    }
}
