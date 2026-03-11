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
    public partial class Add_Members : Form
    {
        public Add_Members()
        {
            InitializeComponent();
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            if (txtname.Text != "" && txtNIC.Text != "" && txtcon.Text != "" && txtemail.Text != "" && txtJdate.Text != "")
            {
                String Mem_name = txtname.Text;
                Int64 NIC = Int64.Parse(txtNIC.Text);
                Int64 Contact = Int64.Parse(txtcon.Text);
                String Email = txtemail.Text;
                String J_date = txtJdate.Text;
                

                SqlConnection conn = new SqlConnection();
                conn.ConnectionString = "data source = LAPTOP-77K8A74E; database = librarymanagementsystem ; integrated security = True ";
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                conn.Open();

                
                cmd.CommandText = "insert into Members (Mem_name,NIC,Contact,Email,J_date) values ('" + Mem_name + "'," + NIC + "," + Contact + ",'" + Email + "','" + J_date + "' )";
                cmd.ExecuteNonQuery();
                

                MessageBox.Show("Added", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtname.Clear();
                txtNIC.Clear();
                txtcon.Clear();
                txtemail.Clear();

                conn.Close();
            }

            else
            {
                MessageBox.Show("Some Fields are missing or incomplete", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
