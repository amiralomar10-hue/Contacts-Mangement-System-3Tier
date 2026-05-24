using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Contracts;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ContactsBusinessLayer;
using static ContactsBusinessLayer.clsContact;

namespace Contacts_Project_Winform
{

    public partial class Form2 : Form
    {
        ContactsBusinessLayer.clsContact.enMode _mode;
        int _id;
        clsContact _contact;
        public Form2(int ID)
        {
            InitializeComponent();

            _id = ID;
            if (_id == -1)
            {
                _contact = new clsContact();
                _mode = clsContact.enMode.NewAdd;
            }
            else
            {
                _contact = clsContact.Find(_id);
                _mode = clsContact.enMode.Update;
            }
            
           

        }

        private void bSave_Click(object sender, EventArgs e)
        {
            Save(); 
        }


        private void dateTimePicker_ValueChanged(object sender, EventArgs e)
        {

        }
        private void LoadData()
        {
            DataTable dt = clsCounties.GetAllCountries();
           comboBox.DataSource = dt;
            comboBox.DisplayMember = "CountryName";
            comboBox.ValueMember = "CountryID";
            if (_mode == enMode.NewAdd)
            {
                comboBox.SelectedIndex = 0;
            }
        }   
      
        private void FillContactObjectWithInputs()
        {
            _contact.FirstName = tFName.Text;
            _contact.LastName = tLName.Text;
            _contact.Email = tEmail.Text;
            _contact.Phone = tPhone.Text;
            _contact.Address = tAddress.Text;
            if (pictureBox.Image != null)
            {
                _contact.ImagePath = pictureBox.ImageLocation;
            }
            else
            {
                _contact.ImagePath = "";
            }
            _contact.CountryID = comboBox.SelectedIndex;
            _contact.DateOfBirth = dateTimePicker.Value;
        }
        private void AddNewConatact()
        {
          FillContactObjectWithInputs();
            if (_contact.Save())
            {
               
                MessageBox.Show("Data Saved Successfully.");
                _mode = enMode.Update;
                laMode.Text = "Edit Contact ID = " + _contact.ContactID;
                laOutID.Text = _contact.ContactID.ToString();
            }
            else
            {
                MessageBox.Show("Error: Data Is not Saved Successfully.");
            }

        }
        private void UpdateConatact()
        {
            FillContactObjectWithInputs();
            if (_contact.Save())
            {
                MessageBox.Show("Data Saved Successfully.");
            }
            else
            {
                MessageBox.Show("Error: Data Is not Saved Successfully.");
            }
        }

        private bool Save()
        {
            switch(_mode)
            {
                case clsContact.enMode.NewAdd:                    
                    AddNewConatact();
                    return true;
                case clsContact.enMode.Update:
                    UpdateConatact();
                    return true;
            }
            return false;
        }
        private void bClose_Click(object sender, EventArgs e)
        {
            this.Close();
            
        }

        private void LLaSet_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                // Process the selected file
                string selectedFilePath = openFileDialog1.FileName;
                MessageBox.Show("Selected Image is:" + selectedFilePath);

                pictureBox.Load(selectedFilePath);
            }
        }
        private void LLaReove_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            pictureBox.ImageLocation = null;
          LLaRemove.Visible = false;
        }


        private void Form2_Load(object sender, EventArgs e)
        {
            if (_mode == clsContact.enMode.NewAdd)
            {
                laMode.Text = "Add New Contact";
            }
            else
            {
                if (_contact!=null)
                {
                    laMode.Text = $"Edit Contact ID = {_id}";
                    laOutID.Text = _id.ToString();
                    tFName.Text = _contact.FirstName;
                    tLName.Text = _contact.LastName;
                    tEmail.Text = _contact.Email;
                    tPhone.Text = _contact.Phone;
                    tAddress.Text = _contact.Address;
                    comboBox.SelectedValue = _contact.CountryID;
                    dateTimePicker.Value = _contact.DateOfBirth;
                    if (_contact.ImagePath != "")
                    {
                        //pictureBox.Load(_contact.ImagePath);
                    }

                    LLaRemove.Visible = (_contact.ImagePath != "");


                }

            }
            LoadData();
        }
    }
}
