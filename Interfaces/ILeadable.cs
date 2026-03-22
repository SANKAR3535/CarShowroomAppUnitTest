namespace Interefaces
{
    public interface ILeadable
    {
        bool AddCustomer(string name, object userid, object mobile, string address, string checkName = "BMW-X5");
        bool RemoveCustomer(string removedetails);
        bool FindCustomer(string SearchDetails);
    }
}