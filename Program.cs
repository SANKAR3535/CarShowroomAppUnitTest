using System;
using System.Collections.Generic;
using System.Text;
using Entity;
using BusinessLayer;

namespace CarShowroomApp
{
    public static class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine();
            Console.WriteLine("Welcome to Carwale");
            List<string> carNameList = new List<string>();
            ShowroomLogic showroomLogic = new ShowroomLogic();
            List<Car> carList = showroomLogic.GetcarList();
            Console.WriteLine();
            int userEnterValue = 10;
            try
            {
                try
                {
                    while (userEnterValue != 0)
                    {
                        Console.WriteLine(" 1 for Add a new Customer \n 2 for remove the Customer \n 3 for search for Customer \n 0 for exit");
                        Console.WriteLine();
                        string? val;
                        val = Console.ReadLine();
                        userEnterValue = Convert.ToInt32(val);
                        if (userEnterValue == 1)
                        {
                            try
                            {
                                Console.WriteLine("Enter a Customer name");
                                string Name = Console.ReadLine();
                                int userid;
                                int mobile;
                                try
                                {
                                    Console.WriteLine("Enter the user Id");
                                    int Userid = Convert.ToInt32(Console.ReadLine());
                                    userid = Userid;
                                    Console.WriteLine("Enter the your mobile number");
                                    int Mobile = Convert.ToInt32(Console.ReadLine());
                                    mobile = Mobile;
                                }
                                catch (Exception e)
                                {
                                    throw new Exception("you Entered invalid input instead of number please check and retry ");
                                }
                                Console.WriteLine("Enter the your Address");
                                string Address = Console.ReadLine();
                                Console.WriteLine("CARS NAMES LIST");
                                for (int i = 0; i < carList.Count; i++)
                                {
                                    carNameList.Add(carList[i].Name);
                                }
                                carNameList.Sort();
                                for (int i = 0; i < carNameList.Count; i++)
                                {
                                    Console.WriteLine(carNameList[i]);
                                }
                                Console.WriteLine("Enter a Car Name");
                                string? checkName = Console.ReadLine();
                                showroomLogic.AddCustomer(Name, userid, mobile, Address, checkName);
                                Console.WriteLine();
                            }
                            catch (Exception ex) { Console.WriteLine(ex.Message); }
                        }
                        else if (userEnterValue == 2)
                        {
                            Console.WriteLine("Please the  Name you Want to Remove");
                            string? customerName;
                            customerName = Console.ReadLine();
                            try
                            {
                                showroomLogic.RemoveCustomer(customerName);
                                Console.WriteLine();
                            }
                            catch (Exception ex) { Console.WriteLine(ex.Message); }
                        }
                        else if (userEnterValue == 3)
                        {
                            Console.WriteLine("Search Customer details by either enter Customer Name or Mobile number");
                            string? customerNameToFind;
                            customerNameToFind = Console.ReadLine();
                            try
                            {
                                showroomLogic.FindCustomer(customerNameToFind);
                                Console.WriteLine();
                            }
                            catch (Exception ex) { Console.WriteLine(ex.Message); }
                        }
                        else
                        {
                            Console.WriteLine("Please enter number between 1 to 3 and 0 for exit only");
                            Console.WriteLine();
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("you Entered invalid input instead of number please check and retry ");
                }
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            Console.WriteLine("Thanks For Visiting the Carwale \n Have a Nice Day");
            Console.WriteLine();
        }
    }
}