using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.AxHost;
using System.Xml.Linq;

namespace Good_Book_Library_Management_System
{
    public partial class View_Books : Form
    {
        public View_Books()
        {
            InitializeComponent();
        }

        private void View_Books_Load(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection();
            conn.ConnectionString = "data source = LAPTOP-77K8A74E; database = librarymanagementsystem ; integrated security = True ";
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = conn;
           

            cmd.CommandText = "Select * from Book";
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);

            ViewB.DataSource = ds.Tables[0];
        }
        int Bid;
        Int64 rowid;

        private void ViewB_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (ViewB.Rows[e.RowIndex].Cells[e.ColumnIndex].Value != null)
            {
                Bid = int.Parse(ViewB.Rows[e.RowIndex].Cells[0].Value.ToString());
                //MessageBox.Show(ViewB.Rows[e.RowIndex].Cells[0].Value.ToString());
            }

            SqlConnection conn = new SqlConnection();
            conn.ConnectionString = "data source = LAPTOP-77K8A74E; database = librarymanagementsystem ; integrated security = True ";
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = conn;

            cmd.CommandText = "Select * from Book where Bid = "+Bid+"";
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);

            rowid = Int64.Parse(ds.Tables[0].Rows[0][0].ToString());

            txtBname.Text = ds.Tables[0].Rows[0][1].ToString();
            txtauthor.Text = ds.Tables[0].Rows[0][2].ToString();
            txtpub.Text = ds.Tables[0].Rows[0][3].ToString();
            txtcat.Text = ds.Tables[0].Rows[0][4].ToString();
            txtadate.Text = ds.Tables[0].Rows[0][5].ToString();
            txtqnt.Text = ds.Tables[0].Rows[0][6].ToString();
        }

        private void textBook_TextChanged(object sender, EventArgs e)
        {
            if (textBook.Text != "")
            {
                SqlConnection conn = new SqlConnection();
                conn.ConnectionString = "data source = LAPTOP-77K8A74E; database = librarymanagementsystem ; integrated security = True ";
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;

                cmd.CommandText = "Select * from Book where Bname LIKE '"+textBook.Text+"%'";
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);

                ViewB.DataSource = ds.Tables[0];
            }
            else
            {
                SqlConnection conn = new SqlConnection();
                conn.ConnectionString = "data source = LAPTOP-77K8A74E; database = librarymanagementsystem ; integrated security = True ";
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;

                cmd.CommandText = "Select * from Book";
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);

                ViewB.DataSource = ds.Tables[0];
            }
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            textBook.Clear();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Confirm Data Update", "Updated", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                String Bname = txtBname.Text;
                String Author = txtauthor.Text;
                String Bpublisher = txtpub.Text;
                String Category = txtcat.Text;
                String Adate = txtadate.Text;
                Int64 Quantity = Int64.Parse(txtqnt.Text);

                SqlConnection conn = new SqlConnection();
                conn.ConnectionString = "data source = LAPTOP-77K8A74E; database = librarymanagementsystem ; integrated security = True ";
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;

                cmd.CommandText = "update Book set Bname = '" + Bname + "', Author = '" + Author + "' , Bpublisher = '" + Bpublisher + "' , Category = '" + Category + "' , Adate = '" + Adate + "' ,Quantity = " + Quantity + " where bid = " + rowid + " ";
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

                cmd.CommandText = "delete from Book where Bid = " + rowid + " ";
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);

                MessageBox.Show("Deleted", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
