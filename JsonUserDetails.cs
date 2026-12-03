using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrosswordSolver
{
    // Defines the user fields as stored in the JSON user database
    internal class JsonUserDetails
    {
        public string username { get; set; }
        public string passwordHash { get; set; }
        public int userType { get; set; }
    }
}
