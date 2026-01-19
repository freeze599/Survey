using Survey2_res.Lib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
//using Survey.Services;
using System;

using System.Windows.Forms;
using Survey;

public class Security
    {
        Repository repo = new Repository(new Survey2());
        public Person AuthenticateUser(string username, string password)
        {
            return repo.GetEntityByFilter<Person>(p => p.UserName == username && p.Password == password );
           
        }

    }

