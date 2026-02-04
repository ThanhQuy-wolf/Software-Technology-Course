using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class AuthService
    {
        private readonly AccountRepository _repo;

        public AuthService()
        {
            _repo = new AccountRepository();
        }

        public Account Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return null;

            return _repo.GetByUsernamePassword(username.Trim(), password);
        }
    }
}
