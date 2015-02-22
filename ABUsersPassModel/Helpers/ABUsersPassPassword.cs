#region License
// Copyright (c) 2015 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Linq;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace AB.UsersPass.Model.Helpers
{
    public class ABUsersPassPassword
    {
        /// <summary>
        /// Hashing algorithms used to verify one-way-hashed passwords, es SHA256, SHA1, MD5
        /// </summary>
        private const string HashingAlgorithm = "SHA256";

        /// <summary>
        /// Salt value size
        /// </summary>
        private const int SaltValueSize = 4;
        
        /// <summary>
        /// Check if a password has valid format
        /// </summary>
        /// <param name="password"></param>
        /// <param name="passwordRepeat"></param>
        /// <param name="errors"></param>
        /// <returns></returns>
        public static bool IsPasswordValid(string password, string passwordRepeat, ref string[] errors)
        {
            bool ret = true;

            if (String.IsNullOrEmpty(password) || String.IsNullOrEmpty(passwordRepeat))
            {
                errors = errors.Concat(new string[] { "Password could not be empty." }).ToArray();
                return false;
            }

            try
            {
                //1 digit
                //1 upper case
                //1 lower case
                //at least 6 characters
                if (!Regex.Match(password, @"^(?=(.*\d){1})(?=.*[a-z])(?=.*[A-Z]).{6,}$").Success)
                {
                    ret = false;
                    errors = errors.Concat(new string[] { "Password must contain at least 1 numbers (0-9), 1 upper case letter (A-Z), 1 lower case letter (A-Z) and must be 6 characters long at least." }).ToArray();
                }
            }
            catch
            {
                ret = false;
                errors = errors.Concat(new string[] { "Password validation error." }).ToArray();
            }

            if (ret)
            {
                if (password != passwordRepeat)
                {
                    errors = errors.Concat(new string[] { "Password does not match." }).ToArray();
                    return false;
                }
            }

            return ret;

        }

        /// <summary>
        /// Check if a password has valid format
        /// </summary>
        /// <param name="password"></param>
        /// <param name="errors"></param>
        /// <returns></returns>
        public static bool IsPasswordValid(string password, ref string[] errors)
        {
            return IsPasswordValid(password, password, ref errors);
        }

        /// <summary>
        /// Build an hashed password
        /// </summary>
        /// <param name="password"></param>
        /// <param name="passwordRepeat"></param>
        /// <returns></returns>
        public static string BuildPassHash(string password, string passwordRepeat)
        {
            string ret = null;
            string[] errors = new string[] { };
            if (IsPasswordValid(password, passwordRepeat, ref errors))
            {
                ret = ABUsersPassPassword.HashPassword(password);
            }
            return ret;
        }

        /// <summary>
        /// Build an hashed password
        /// </summary>
        /// <param name="password"></param>
        /// <returns></returns>
        public static string BuildPassHash(string password)
        {
            return BuildPassHash(password, password);
        }

        /// <summary>
        /// Verify an hashed password
        /// </summary>
        /// <param name="password"></param>
        /// <param name="storedPassword"></param>
        /// <returns></returns>
        public static bool VerifyHashedPassword(string password, string storedPassword, HashAlgorithm hashAlgorithm)
        {
            int saltLength = SaltValueSize * UnicodeEncoding.CharSize;

            if (string.IsNullOrEmpty(storedPassword) || string.IsNullOrEmpty(password) || storedPassword.Length < saltLength)
                return false;

            //strip the salt value off the front of the stored password.
            string saltValue = storedPassword.Substring(0, saltLength);

            //very password hashing the new one
            HashAlgorithm hash = HashAlgorithm.Create(HashingAlgorithm);
            string hashedPassword = HashPassword(password, saltValue, hash);
            if (storedPassword.Equals(hashedPassword, StringComparison.Ordinal))
                return true;
            
            return false;
        }

        /// <summary>
        /// Verify an hashed password
        /// </summary>
        /// <param name="password"></param>
        /// <param name="storedPassword"></param>
        /// <returns></returns>
        public static bool VerifyHashedPassword(string password, string storedPassword)
        {
            return VerifyHashedPassword(password, storedPassword, HashAlgorithm.Create(HashingAlgorithm));
        }
        
        /// <summary>
        /// Hash a password
        /// </summary>
        /// <param name="password"></param>
        /// <param name="saltValue"></param>
        /// <param name="hashAlgorithm"></param>
        /// <returns></returns>
        public static string HashPassword(string password, string saltValue, HashAlgorithm hashAlgorithm)
        {
            UnicodeEncoding unicodeEncoding = new UnicodeEncoding();

            if (password != null && hashAlgorithm != null && unicodeEncoding != null && saltValue != null)
            {
                byte[] binarySaltValue = new byte[SaltValueSize];
                for (int i = 0; i < SaltValueSize; i++)
                    binarySaltValue[i] = byte.Parse(saltValue.Substring(i*2, 2), System.Globalization.NumberStyles.HexNumber, CultureInfo.InvariantCulture.NumberFormat);

                byte[] valueToHash = new byte[SaltValueSize + unicodeEncoding.GetByteCount(password)];
                byte[] binaryPassword = unicodeEncoding.GetBytes(password);

                // Copy the salt value and the password to the hash buffer
                binarySaltValue.CopyTo(valueToHash, 0);
                binaryPassword.CopyTo(valueToHash, SaltValueSize);

                byte[] hashValue = hashAlgorithm.ComputeHash(valueToHash);

                // The hashed password is the salt plus the hash value (as a string).
                string hashedPassword = saltValue;
                foreach (byte hexdigit in hashValue)
                    hashedPassword += hexdigit.ToString("X2", CultureInfo.InvariantCulture.NumberFormat);
                
                return hashedPassword;
            }

            return null;
        }

        /// <summary>
        /// Hash a password
        /// </summary>
        /// <param name="password"></param>
        /// <param name="hashAlgorithm"></param>
        /// <returns></returns>
        public static string HashPassword(string password, HashAlgorithm hashAlgorithm)
        {
            return HashPassword(password, null, hashAlgorithm);
        }

        /// <summary>
        /// Hash a password
        /// </summary>
        /// <param name="password"></param>
        /// <param name="saltValue"></param>
        /// <returns></returns>
        public static string HashPassword(string password, string saltValue)
        {
            return HashPassword(password, saltValue, HashAlgorithm.Create(HashingAlgorithm));
        }

        /// <summary>
        /// Hash a password
        /// </summary>
        /// <param name="password"></param>
        /// <returns></returns>
        public static string HashPassword(string password)
        {
            return HashPassword(password, GenerateSaltValue(), HashAlgorithm.Create(HashingAlgorithm));
        }

        /// <summary>
        /// Generate a random salt value
        /// </summary>
        /// <returns></returns>
        private static string GenerateSaltValue()
        {
            UnicodeEncoding unicodeEncoding = new UnicodeEncoding();
            if (unicodeEncoding != null)
            {
                Random random = new Random(unchecked((int)DateTime.Now.Ticks));
                if (random != null)
                {
                    byte[] saltValue = new byte[SaltValueSize];
                    random.NextBytes(saltValue);
                    string salt = "";
                    foreach (byte hexdigit in saltValue)
                        salt += hexdigit.ToString("X2", CultureInfo.InvariantCulture.NumberFormat);
                    return salt;
                }
            }
            return null;
        }
    }
}
