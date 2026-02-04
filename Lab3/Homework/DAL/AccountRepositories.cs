using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class AccountRepository
    {
        private readonly AppDbContext _context;

        public AccountRepository()
        {
            _context = new AppDbContext();
        }

        public Account GetByUsernamePassword(string username, string password)
        {
            return _context.Accounts
                .FirstOrDefault(a => a.Username == username && a.Password == password);
        }
    }
}
