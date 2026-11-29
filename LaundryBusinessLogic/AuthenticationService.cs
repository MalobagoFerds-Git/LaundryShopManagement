namespace LaundryBusinessLogic
{
    public class AuthenticationService
    {
        public bool LoginAdmin(string username, string password)
        {
            return username == "admin" && password == "admin123";
        }
    }
}