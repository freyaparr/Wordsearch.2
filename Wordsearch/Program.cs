using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Data.OleDb;

namespace Wordsearch
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Login login = new Login();
            login.Show();
            Application.Run();
        }

        public static bool IsFormShowing(Type formType)
        {
            // Check if a form of the specified type is already showing
            foreach (Form form in Application.OpenForms)
            {
                if (form.GetType() == formType)
                {
                    return true;
                }
            }
            return false;
        }

        public static string GenerateShortUuid()
        {
            // Define the length of the generated hex string
            int length = 8;

            // Define the characters that can be used in the random string
            string characters = "0123456789abcdef";

            // Initialize a StringBuilder to store the result
            StringBuilder result = new StringBuilder();

            // Initialize a random number generator
            Random random = new Random();

            // Loop n times to generate an n-character string
            for (int i = 0; i < length; i++)
            {
                // Generate a random index to pick a character from the set
                int randomIndex = random.Next(characters.Length);

                // Append the randomly selected character to the result string
                result.Append(characters[randomIndex]);
            }

            // Return the final 8-character random string
            return result.ToString();
        }
        public static string GenerateSaltAsString()
        {
            // Generate a random salt
            byte[] salt = GenerateSalt();

            // Convert the byte array to a Base64-encoded string
            string saltAsString = Convert.ToBase64String(salt);

            return saltAsString;
        }

        private static byte[] GenerateSalt()
        {
            // Create a secure random number generator
            using (System.Security.Cryptography.RNGCryptoServiceProvider rng = new System.Security.Cryptography.RNGCryptoServiceProvider())
            {
                byte[] salt = new byte[32]; // 32 bytes or more for a good salt
                rng.GetBytes(salt);
                return salt;
            }
        }
        public static string HashPassword(string password, string salt)
        {
            // Convert the salt from string to byte array
            byte[] saltBytes = Convert.FromBase64String(salt);

            // Iterations should be chosen based on the hardware and computational resources available
            int iterations = 10000; // You can adjust this value based on your requirements

            using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(password, saltBytes, iterations))
            {
                byte[] hash = pbkdf2.GetBytes(32); // 32 bytes for a 256-bit key

                // Combine the salt and hash and convert to Base64 for storage
                byte[] hashWithSalt = new byte[saltBytes.Length + hash.Length];
                Array.Copy(saltBytes, 0, hashWithSalt, 0, saltBytes.Length);
                Array.Copy(hash, 0, hashWithSalt, saltBytes.Length, hash.Length);

                return Convert.ToBase64String(hashWithSalt);
            }
        }
        public static bool IsValidEmail(string email)
        {
            // Define a regular expression pattern for a simple email validation.
            string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";

            // Create a Regex object with the specified pattern.
            Regex regex = new Regex(pattern);

            // Use the IsMatch method to check if the email matches the pattern.
            return regex.IsMatch(email);
        }
        public static bool EmailExists(string email)
        {
            clsDBConnector dbConnector = new clsDBConnector();
            dbConnector.Connect();

            // Use parameterized query to avoid SQL injection
            string cmdStr = "SELECT COUNT(*) FROM [user] WHERE email = @Email";

            using (OleDbCommand cmd = new OleDbCommand(cmdStr, dbConnector.conn))
            {
                // Add the email parameter
                cmd.Parameters.AddWithValue("@Email", email);

                // ExecuteScalar returns the count of rows with the specified email address
                int count = Convert.ToInt32(cmd.ExecuteScalar());

                // Return true if count is greater than 0, indicating the email exists
                return count > 0;
            }
        }

        public static OleDbDataReader GetUserByEmail(string email)
        {
            clsDBConnector dbConnector = new clsDBConnector();
            dbConnector.Connect();

            // Use parameterized query to avoid SQL injection
            string cmdStr = "SELECT * FROM [user] WHERE email = @Email";

            using (OleDbCommand cmd = new OleDbCommand(cmdStr, dbConnector.conn))
            {
                // Add the email parameter
                cmd.Parameters.AddWithValue("@Email", email);

                return cmd.ExecuteReader();
            }
        }
    }
}

