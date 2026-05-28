using System.Collections.Generic;
using System.Linq;
using BCrypt.Net;
using HW2.DAL;

namespace HW2.Models
{
    public class User
    {
        public int Id1 { get; set; }
        public string Name1 { get; set; }
        public string Email1 { get; set; }
        public string Password1 { get; set; }
        public bool Active1 { get; set; } = true;

        public User() { }

        public bool Register()
        {
            DBservices db = new DBservices();

            if (db.GetUserByEmail(this.Email1) != null)
            {
                return false;
            }

            this.Password1 = BCrypt.Net.BCrypt.HashPassword(this.Password1);

            int newId = db.InsertUser(this);
            if (newId > 0)
            {
                this.Id1 = newId;
                return true;
            }
            return false;
        }

        public static User Login(string email, string password)
        {
            DBservices db = new DBservices();
            User user = db.GetUserByEmail(email);

            if (user != null && BCrypt.Net.BCrypt.Verify(password, user.Password1))
            {
                return user;
            }
            return null;
        }
    }
}