

using System.Text;

namespace StudentApi.Utils
{
    public class PasswordEncrypter
    {
        public static String Encrypt(String Password)
        {
            if (Password == null)
            {
                throw new ArgumentNullException("password");
            }
            else
            {
                var plainTextBytes = Encoding.UTF8.GetBytes(Password);
                return Convert.ToBase64String(plainTextBytes);
            }
        }
    }
}
