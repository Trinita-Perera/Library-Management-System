using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Good_Book_Library_Management_System
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void addBooksToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You Sure You Want To Exit?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void addBooksToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Add_Books AddB = new Add_Books();
            AddB.Show();
        }

        private void updateBooksToolStripMenuItem_Click(object sender, EventArgs e)
        {
            View_Books ViewB = new View_Books();
            ViewB.Show();
        }

        private void addMembersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Add_Members Addm = new Add_Members();
            Addm.Show();
        }

        private void viewMembersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            View_Members viewm = new View_Members();
            viewm.Show();

        }

        private void issueBooksToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Issue_books ib = new Issue_books();
            ib.Show();
        }

        private void returnBooksToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Return_Books rb = new Return_Books();
            rb.Show();
        }

        private void issuedBooksToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }
    }
}
