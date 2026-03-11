using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Good_Book_Library_Management_System
{
    public partial class Issue_books : Form
    {
        public Issue_books()
        {
            InitializeComponent();
        }

        private void Issue_books_Load(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection();
            conn.ConnectionString = "data source = LAPTOP-77K8A74E; database = librarymanagementsystem ; integrated security = True ";
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = conn;
            conn.Open();

            cmd = new SqlCommand("select Bname from Book", conn);
            SqlDataReader rdr = cmd.ExecuteReader();

            while (rdr.Read())
            {
                for (int i = 0; i < rdr.FieldCount; i++)
                {
                    comboBoxbooks.Items.Add(rdr.GetString(i));
                }
            }
            rdr.Close();
            conn.Close();
        }
        int count;
        private void btnsrch_Click(object sender, EventArgs e)
        {
            if (textBox2.Text != "")
            {
                String NIC = textBox2.Text;
                SqlConnection conn = new SqlConnection();
                conn.ConnectionString = "data source = LAPTOP-77K8A74E; database = librarymanagementsystem ; integrated security = True ";
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;

                cmd.CommandText = "select * from Members where NIC = '" +NIC  + "'";
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);

                //---------------------------------------------
                //code to count how many books has been issued on this relavent member
                cmd.CommandText = "select count(Mem_NIC) from IRBook where Mem_NIC = '"+ NIC +"'and book_return_date is null"; 
                SqlDataAdapter da1 = new SqlDataAdapter(cmd);
                DataSet ds1 = new DataSet();
                da1.Fill(ds1);

                count = int.Parse(ds1.Tables[0].Rows[0][0].ToString());
                    
                //---------------------------------------------

                if (ds.Tables[0].Rows.Count != 0)
                {
                    txtname.Text = ds.Tables[0].Rows[0][1].ToString();
                    txtcon.Text = ds.Tables[0].Rows[0][3].ToString();
                    txtemail.Text = ds.Tables[0].Rows[0][4].ToString();
                }
                else
                {
                    txtname.Clear();
                    txtcon.Clear();
                    txtemail.Clear();

                    MessageBox.Show("Invalid Input", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }

        private void btnissue_Click(object sender, EventArgs e)
        {
            if(txtname.Text !="")
            {
                if (comboBoxbooks.SelectedIndex != -1 && count <= 3)
                {
                    Int64 Mem_NIC = Int64.Parse(textBox2.Text);
                    String Mem_Name = txtname.Text;
                    Int64 Mem_contact = Int64.Parse(txtcon.Text);
                    String Mem_email = txtemail.Text;
                    String Book_name = comboBoxbooks.Text;
                    String book_issue_date = dateTimePicker1.Text;

                    String NIC = textBox2.Text;
                    SqlConnection conn = new SqlConnection();
                    conn.ConnectionString = "data source = LAPTOP-77K8A74E; database = librarymanagementsystem ; integrated security = True ";
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = conn;
                    conn.Open();

                    cmd.CommandText = "insert into IRBook (Mem_NIC,Mem_name,Mem_contact,Mem_email,Book_name,book_issue_date) values (" + Mem_NIC + ",'" + Mem_Name + "'," + Mem_contact + ",'" + Mem_email + "','" + Book_name + "','" + book_issue_date + "')";
                    cmd.ExecuteNonQuery();
                    conn.Close();

                    MessageBox.Show("Book Issued", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Select Book. OR Max books issued", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnexit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnfresh_Click(object sender, EventArgs e)
        {
            textBox2.Clear();
            txtname.Clear();
            txtcon.Clear();
            txtemail.Clear();
            
        }
    }
}
