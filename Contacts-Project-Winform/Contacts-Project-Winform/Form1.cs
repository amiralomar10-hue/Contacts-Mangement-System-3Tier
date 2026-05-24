using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ContactsBusinessLayer;
namespace Contacts_Project_Winform
{
    public partial class Form1 : Form
    {
       
        public Form1()                                
        {
            InitializeComponent(); 


        }

        public void RefreshDataGridView()
        {
            dataGridView.DataSource = clsContact.GetAllContacts();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            RefreshDataGridView();
        }

        private void btAddNewContact_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2(-1);
            form2.ShowDialog();
            RefreshDataGridView();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2((int)dataGridView.CurrentRow.Cells[0].Value);
            form2.ShowDialog();
            RefreshDataGridView();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (clsContact.DeleteContact((int)dataGridView.CurrentRow.Cells[0].Value))
            {

                MessageBox.Show("Contact Deleted Successfully.");
                RefreshDataGridView();
            }

            else
                MessageBox.Show("Contact is not deleted.");
        }
    }
}
