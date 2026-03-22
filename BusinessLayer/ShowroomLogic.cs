using System;
using Entity;
using Interefaces;

namespace BusinessLayer
{
    public class ShowroomLogic : ILeadable
    {
        private static List<Car> carList = new List<Car>()
        {
            new Car() {  Name = "BMW-X3", Color="Red",Id=1,Year=2001,Price=1200000,Availability=Enum.GetName(typeof(CarShowroomApp.Enums.Availabilitys),1)},
            new Car() {  Name = "AUDI-A1", Color="yellow",Id=2,Year=2012,Price=1020000,Availability=Enum.GetName(typeof(CarShowroomApp.Enums.Availabilitys),2)},
            new Car() {  Name = "AUDI-A2", Color="Red",Id=3,Year=2020,Price=400000,Availability=Enum.GetName(typeof(CarShowroomApp.Enums.Availabilitys),3)},
            new Car() {  Name = "AUDI-A3", Color="black",Id=4,Year=2022,Price=800000,Availability=Enum.GetName(typeof(CarShowroomApp.Enums.Availabilitys),4)},
            new Car() {  Name = "AUDI-A4", Color="white",Id=5,Year=2023,Price=900000,Availability=Enum.GetName(typeof(CarShowroomApp.Enums.Availabilitys),2)},
            new Car() {  Name = "BMW-X6", Color="Red",Id=6,Year=2020,Price=2300000,Availability=Enum.GetName(typeof(CarShowroomApp.Enums.Availabilitys),1)},
            new Car() {  Name = "Tata-Punch", Color="black",Id=7,Year=2021,Price=200000,Availability=Enum.GetName(typeof(CarShowroomApp.Enums.Availabilitys),1)},
            new Car() {  Name = "Hyundai Aura", Color="white",Id=8,Year=2001,Price=2200000,Availability=Enum.GetName(typeof(CarShowroomApp.Enums.Availabilitys),1)},
            new Car() {  Name = "Hyundai i20", Color="Red",Id=9,Year=2011,Price=220000,Availability=Enum.GetName(typeof(CarShowroomApp.Enums.Availabilitys),2)},
            new Car() {  Name = "BMW-X5", Color="green",Id=10,Year=2014,Price=500000,Availability=Enum.GetName(typeof(CarShowroomApp.Enums.Availabilitys),1)}
        };

        private static List<Customer> customerList = new List<Customer>()
        {
            new Customer() {  Name="sankar",Userid=0,Mobile=991245552,Address="kkd",Carid=10,Availability="Available"},
            new Customer() {  Name="vijaya",Userid=1,Mobile=665245552,Address="kkd",Carid=9,Availability="Ordered"},
            new Customer() {  Name="sai",Userid=2,Mobile=123455552,Address="kkd",Carid=7,Availability="Available"}
        };

        public List<Car> GetcarList()
        {
            return carList;
        }

        public bool AddCustomer(string name, object userid, object mobile, string address, string checkName = "BMW-X5")
        {
            Customer addCustomer = new Customer();
            addCustomer.Name = name;
            try
            {
                addCustomer.Userid = Convert.ToInt32(userid);
                addCustomer.Mobile = Convert.ToInt32(mobile);
            }
            catch (Exception e)
            {
                throw new Exception("you Entered invalid input instead of number please check and retry ");
            }
            addCustomer.Address = address;
            bool VerifyCarName = false;
            for (int i = 0; i < carList.Count; i++)
            {
                if (carList[i].Name == checkName)
                {
                    VerifyCarName = true;
                }
            }
            if (VerifyCarName == false)
            {
                throw new Exception("Entered Car Name is not in the CARS LIST");
            }
            addCustomer.Carid = GetCarIdByName(checkName);
            addCustomer.Availability = GetCarAvailability(checkName);
            customerList.Add(addCustomer);
            return true;
        }
        public bool RemoveCustomer(string customerName)
        {
            bool VerifyUserName = false;

            for (int i = 0; i < customerList.Count; i++)
            {
                if (customerName == customerList[i].Name)
                {
                    customerList.Remove(customerList[i]);
                    return true;
                }
            }
            if (VerifyUserName == false)
            {
                throw new Exception("Entered Customer Name is not in your DataBase so We can't remove custmoer");
            }
            return false;
        }

        public int GetCarIdByName(string carName)
        {
            for (int i = 0; i < carList.Count; i++)
            {
                if (carList[i].Name == carName)
                {
                    return carList[i].Id;
                }
            }
            return 0;
        }
        public string GetCarAvailability(string carName)
        {
            for (int i = 0; i < carList.Count; i++)
            {
                if (carList[i].Name == carName)
                {
                    return carList[i].Availability;
                }
            }
            return "";
        }

        public bool FindCustomer(string customerNameToFind)
        {
            int cheakNum = 0;
            bool VerifyFindName = false;
            if (int.TryParse(customerNameToFind, out cheakNum))
            {
                cheakNum = Convert.ToInt32(customerNameToFind);
                for (int i = 0; i < customerList.Count; i++)
                {
                    if (customerList[i].Mobile == cheakNum)
                    {
                        Console.WriteLine("Customer Name: {0}", customerList[i].Name);
                        Console.WriteLine("Customer ID: {0}", customerList[i].Userid);
                        Console.WriteLine("Customer Mobile: {0}", customerList[i].Mobile);
                        Console.WriteLine("Customer Address: {0}", customerList[i].Address);
                        Console.WriteLine("Customer Selected Car ID: {0}", customerList[i].Carid);
                        Console.WriteLine("Customer Selected Car ID: {0}", customerList[i].Availability);
                        return true;
                    }
                }
            }
            else
            {
                for (int i = 0; i < customerList.Count; i++)
                {
                    if (customerList[i].Name == customerNameToFind)
                    {
                        Console.WriteLine("Customer Name: {0}", customerList[i].Name);
                        Console.WriteLine("Customer ID: {0}", customerList[i].Userid);
                        Console.WriteLine("Customer Mobile: {0}", customerList[i].Mobile);
                        Console.WriteLine("Customer Address: {0}", customerList[i].Address);
                        Console.WriteLine("Customer Selected Car ID: {0}", customerList[i].Carid);
                        Console.WriteLine("Customer Selected Car ID: {0}", customerList[i].Availability);
                        return true;
                    }
                }
            }
            if (VerifyFindName == false)
            {
                throw new Exception("Entered users Name is not found in your DataBase Please try with another name");
            }
            return false;
        }
    }
}