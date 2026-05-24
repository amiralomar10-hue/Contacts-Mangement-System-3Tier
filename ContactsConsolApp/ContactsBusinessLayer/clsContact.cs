using System;
using System.Data;
using System.Net;
using System.Security.Policy;
using ContactsDataAccessLayer;
namespace ContactsBusinessLayer
{
    public class clsContact
    {
       public enum enMode
        {
            NewAdd, Update
        };
        public enMode Mode;
        public int ContactID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }

        public string Address { get; set; }

        public int CountryID { get; set; }

        public DateTime DateOfBirth { get; set; }

        public string ImagePath { get; set; }

        public clsContact()
        {
            FirstName = "";
            LastName = "";
            Email = "";
            Phone = "";
            Address = "";
            CountryID = -1;
            DateOfBirth = DateTime.Now;
            ImagePath = "";
            Mode = enMode.NewAdd;
        }

        private clsContact(int contactID, string firstName, string lastName, string email, string phone, string address, int countryID, DateTime dateOfBirth, string imagePath)
        {
            ContactID = contactID;
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            Phone = phone;
            Address = address;
            CountryID = countryID;
            DateOfBirth = dateOfBirth;
            ImagePath = imagePath;
            Mode = enMode.Update;
        }

        public static clsContact Find(int ID)
        {

            string firstName = "", lastName = "", email = "", phone = "", address = "";
            DateTime dateOfBirth = DateTime.Now;
            int countryID = -1;
            string image = "";
            if (clsContactDataAccess.getContactInfoByID(ID, ref firstName, ref lastName, ref email, ref phone, ref address, ref dateOfBirth, ref countryID, ref image))
            {
                return new clsContact(ID, firstName, lastName, email, phone, address, countryID, dateOfBirth, image);
            }
            else
                return null;
        }

        private bool _AddNewContact()
        {
            ContactID = clsContactDataAccess.AddNewContact(FirstName, LastName, Email, Phone, Address, CountryID, DateOfBirth, ImagePath);
            return (CountryID != -1);
        }

        private bool _UpdateContact()
        {
            return clsContactDataAccess.UpdateContact(ContactID,FirstName , LastName ,Email , Phone ,Address , CountryID , DateOfBirth ,ImagePath);
        }

        public static bool DeleteContact(int ID) {
            return clsContactDataAccess.DeleteContact(ID);
        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.NewAdd:
                    if (_AddNewContact())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.Update:
                    return _UpdateContact();
            }


            return false;
        }

        public static DataTable GetAllContacts()
        {
            return clsContactDataAccess.GetAllContacts();
        }

        public static bool IsContactExist(int ID) { 
        
            return clsContactDataAccess.IsContactExist(ID);
        }
    }
}
