using System;
using BusinessLayer;
using Xunit;
using Entity;
namespace CarShowroomApp
{
    public class UnitTesting
    {
        [Fact]
        public void AddCustomer_EnterNameIsEqualOrNot()
        {
            var TestNumberType = new Customer();
            TestNumberType.Name = "sankar";
            Assert.Equal("sankar", TestNumberType.Name);
        }


        [Theory]
        [InlineData("gopal", 1, 1234567890, "kkd", "AUDI-A1")]
        [InlineData("sunil", 2, 1234567890, "kkd", "AUDI-A1")]
        [InlineData("syam", 2, 1234567890, "kkd", "AUDI-A1")]

        public void AddCustomer_EnterValidData_ReturnTrue(string name, int userid, int mobile, string address, string selectedcar)
        {
            var TestNumberType = new ShowroomLogic();
            var result = TestNumberType.AddCustomer(name, userid, mobile, address, selectedcar);
            Assert.Equal(true, result);
        }



        [Theory]
        [InlineData("Sankar1", "1ss", 1234567890, "kkd", "AUDI-A1")]
        [InlineData("Mani1", "2ss", 1234567890, "kkd", "AUDI-A1")]

        public void AddCustomer_EnterUserIdAsString_ThrowExpection(string name, object userid, int mobile, string address, string selectedcar)
        {
            var TestNumberType = new ShowroomLogic();
            var result = Assert.Throws<Exception>(() => TestNumberType.AddCustomer(name, userid, mobile, address, selectedcar));
        }


        [Theory]
        [InlineData("Anil", 45, "12OOOOOO77", "kkd", "AUDI-A1")]
        [InlineData("hemanth", 65, "123456789o", "kkd", "AUDI-A1")]

        public void AddCustomer_EnterMobileAsString_ThrowExpection(string name, int userid, object mobile, string address, string selectedcar)
        {
            var TestNumberType = new ShowroomLogic();
            var result = Assert.Throws<Exception>(() => TestNumberType.AddCustomer(name, userid, mobile, address, selectedcar));
        }

        //RemoveCustomer

        [Theory]
        [InlineData("Sankar")]
        [InlineData("Mani")]
        [InlineData("SaiRam")]
        public void RemoveCustomer_EnterWorngCustomerName_ThrowExpection(string Name)
        {
            var TestNumberType = new ShowroomLogic();
            var result = Assert.Throws<Exception>(() => TestNumberType.RemoveCustomer(Name));
            Assert.Equal("Entered Customer Name is not in your DataBase so We can't remove custmoer", result.Message);
        }


        [Theory]
        [InlineData("sankar")]
        [InlineData("vijaya")]
        [InlineData("sai")]
        public void RemoveCustomer_EnterValidName_ReturnTrue(string Name)
        {
            var TestNumberType = new ShowroomLogic();
            var result = TestNumberType.RemoveCustomer(Name);
            Assert.Equal(true, result);

        }

        //FindCustomer

        [Theory]
        [InlineData("Sankar")]
        [InlineData("Ram")]
        [InlineData("Mani")]
        public void FindCustomer_EnterNameNotInList_ThrowExpection(string Name)
        {
            var TestNumberType = new ShowroomLogic();
            var result = Assert.Throws<Exception>(() => TestNumberType.FindCustomer(Name));

        }


        [Theory]
        [InlineData("vijaya")]
        [InlineData("sai")]
        [InlineData("sankar")]
        public void FindCustomer_EnterValidName_ReturnTrue(string Name)
        {
            var TestNumberType = new ShowroomLogic();
            var result = TestNumberType.FindCustomer(Name);
            Assert.Equal(true, result);

        }

    }
}