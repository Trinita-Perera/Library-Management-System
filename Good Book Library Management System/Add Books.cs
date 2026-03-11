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
    public partial class Add_Books : Form
    {
        public Add_Books()
        {
            InitializeComponent();
        }

        private void btnadd_Click(object sender, EventArgs e)

        {
            if (txtbname.Text != "" && txtauthor.Text != "" && txtpub.Text != "" && txtcat.Text != "" && txtqnt.Text != "")
            {
                String Bname = txtbname.Text;
                String Author = txtauthor.Text;
                String Bpublisher = txtpub.Text;
                String Category = txtcat.Text;
                String Adate = dateTimePicker1.Text;
                Int64 Quantity = Int64.Parse(txtqnt.Text);

                SqlConnection conn = new SqlConnection();
                conn.ConnectionString = "data source = LAPTOP-77K8A74E; database = librarymanagementsystem ; integrated security = True ";
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;

                conn.Open();
                cmd.CommandText = "insert into Book (Bname,Author,Bpublisher,Category,Adate,Quantity) values ('" + Bname + "','" + Author + "','" + Bpublisher + "','" + Category + "','" + Adate + "'," + Quantity + ")";
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Added", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtbname.Clear();
                txtauthor.Clear();
                txtpub.Clear();
                txtcat.Clear();
                txtqnt.Clear();
            }

            else
            {
                MessageBox.Show("Some Fields are missing or incomplete", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Data is NOT Saved", "Are you sure?", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
            {

                this.Close();
            }
        }
    }
}
