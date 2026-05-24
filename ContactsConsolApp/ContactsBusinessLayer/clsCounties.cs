using System.Data;
using System.Net;
using System.Security.Policy;
using ContactsDataAccessLayer;

namespace ContactsBusinessLayer
{
  
    public class clsCounties
    {
        enum enMode
        {
            NewAdd, Update
        };
        enMode Mode;
        public int CountryID { get; set; }

        public string CountryName { get; set; }
        
        public string Code { get; set; }

        public string PhoneCode { get; set; }
        public clsCounties() {
          CountryID = -1;
          CountryName = "";
          Code = "";
          PhoneCode = "";
         Mode = enMode.NewAdd;
        }
        private clsCounties(int countryID, string countryName,string code , string phoneCode)
        {
            CountryID = countryID;
            CountryName = countryName;
            Code = code;
            PhoneCode = phoneCode;
            Mode = enMode.Update;
        }

        public static clsCounties Find(int ID)
           {

           
            string Name = "";
            string Code = "";
            string PhoneCode = "";
            if (clsContactDataAccess.getCountryByID(ID, ref Name ,ref Code , ref PhoneCode))
            {
                return new clsCounties(ID, Name, Code, PhoneCode);
            }
            else
                return null;
        }

        private bool _AddNewCountry()
        {
            CountryID = clsContactDataAccess.AddNewCountry(CountryName , Code , PhoneCode);
            return (CountryID != -1);
        }
        
        private bool _UpdateCountry()
        {
            return clsContactDataAccess.UpdateCountry(CountryID,CountryName ,Code , PhoneCode);
        }

        public static bool DeleteCountry(int ID) {
            return clsContactDataAccess.DeleteCountry(ID);
        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.NewAdd:
                    if (_AddNewCountry())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.Update:
                    return _UpdateCountry();
            }


            return false;
        }

        public static DataTable GetAllCountries()
        {
            return clsContactDataAccess.GetAllCountries();
        }

        public static bool IsCoontryExist(int ID) { 
        
            return clsContactDataAccess.IsCountryExist(ID);
        }
         
      

        public static clsCounties GetCountryByName(string countryName)
        {
            int countryID = -1;
            string Code = "";
            string PhoneCode = "";
            if (clsContactDataAccess.GetCountryByName(countryName,ref countryID , ref Code ,ref PhoneCode))
            {
                return new clsCounties(countryID, countryName ,Code , PhoneCode );
            }
            return null;
        }
        public static bool IsCountryExist(string Name)
        {

            return clsContactDataAccess.IsCountryExist(Name);
        }
    }
}
