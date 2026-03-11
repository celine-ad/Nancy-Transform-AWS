namespace Nancy.Demo.Samples
{
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using Nancy.Authentication.Forms;
using Nancy.Security;

    public class UserDatabase : IUserMapper, IUserDatabase
    {
        private readonly List<Tuple<string, string, Guid>> users = new List<Tuple<string, string, Guid>>();

        public UserDatabase()
        {
            users.Add(new Tuple<string, string, Guid>("admin", "password", new Guid("55E1E49E-B7E8-4EEA-8459-7A906AC4D4C0")));
        }

        public ClaimsPrincipal GetUserFromIdentifier(Guid identifier, NancyContext context)
        {
            var userRecord = users.FirstOrDefault(u => u.Item3 == identifier);

            if (userRecord == null)
            {
                return null;
            }

            var claims = new[] { new Claim(ClaimTypes.Name, userRecord.Item1) };
            var identity = new ClaimsIdentity(claims, "Forms");
            return new ClaimsPrincipal(identity);
        }

        public Guid? ValidateUser(string password)
        {
            var userRecord = users.FirstOrDefault(u => u.Item2 == password);

            if (userRecord == null)
            {
                return null;
            }

            return userRecord.Item3;
        }
    }
}
