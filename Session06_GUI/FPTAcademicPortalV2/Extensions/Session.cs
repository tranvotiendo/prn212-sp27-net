namespace Extensions
{
    public class Session
    {
        public static bool CheckLogin(string user, string pass)
        {
            if ((user == "admin" || user == "tiendo") && pass == "123456")
            {
                return true;
            }
            return false;
        }
    }
}
