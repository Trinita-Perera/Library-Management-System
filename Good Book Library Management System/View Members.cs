using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Good_Book_Library_Management_System
{
    public partial class View_Members : Form
    {
        public View_Members()
        {
            InitializeComponent();
        }

        private void View_Members_Load(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection();
            conn.ConnectionString = "data source = LAPTOP-77K8A74E; database = librarymanagementsystem ; integrated security = True ";
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = conn;

            cmd.CommandText = "Select * from Members";
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);

            ViewM.DataSource = ds.Tables[0];
        }
        int bid;
        Int64 rowid;

        private void ViewM_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (ViewM.Rows[e.RowIndex].Cells[e.ColumnIndex].Value != null)
            {
                bid = int.Parse(ViewM.Rows[e.RowIndex].Cells[0].Value.ToString());
                //MessageBox.Show(ViewB.Rows[e.RowIndex].Cells[0].Value.ToString());
            }

            SqlConnection conn = new SqlConnection();
            conn.ConnectionString = "data source = LAPTOP-77K8A74E; database = librarymanagementsystem ; integrated security = True ";
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = conn;

            cmd.CommandText = "Select * from Members where Mem_id = " + bid + "";
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);

            rowid = Int64.Parse(ds.Tables[0].Rows[0][0].ToString());

            txtname.Text = ds.Tables[0].Rows[0][1].ToString();
            txtNIC.Text = ds.Tables[0].Rows[0][2].ToString();
            txtcon.Text = ds.Tables[0].Rows[0][3].ToString();
            txtemail.Text = ds.Tables[0].Rows[0][4].ToString();
            txtJdate.Text = ds.Tables[0].Rows[0][5].ToString();
            
        }

        private void textmem_TextChanged(object sender, EventArgs e)
        {
            if (textmem.Text != "")
            {
                SqlConnection conn = new SqlConnection();
                conn.ConnectionString = "data source = LAPTOP-77K8A74E; database = librarymanagementsystem ; integrated security = True ";
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;

                cmd.CommandText = "Select * from Members where Mem_name LIKE '" + textmem.Text + "%'";
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);

                ViewM.DataSource = ds.Tables[0];
            }
            else
            {
                SqlConnection conn = new SqlConnection();
                conn.ConnectionString = "data source = LAPTOP-77K8A74E; database = librarymanagementsystem ; integrated security = True ";
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;

                cmd.CommandText = "Select * from Members";
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);

                ViewM.DataSource = ds.Tables[0];
            }
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            textmem.Clear();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Confirm Data Update", "Updated", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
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

                cmd.CommandText = "update Members set Mem_Name = '" + Mem_name + "', NIC = " +NIC + " , Contact = " + Contact + " , Email = '" + Email + "' , J_date = '" + J_date + "' where Mem_id = " + rowid + " ";
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);

                MessageBox.Show("Updated", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Data Will Be Deleted.", "Confirmation Dialog", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                SqlConnection conn = new SqlConnection();
                conn.ConnectionString = "data source = LAPTOP-77K8A74E; database = librarymanagementsystem ; integrated security = True ";
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;

                cmd.CommandText = "delete from Members where Mem_id = " + rowid + " ";
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);

                MessageBox.Show("Deleted", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void ViewM_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
  
}
