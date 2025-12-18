using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EprojectWebApplication.Models
{
    public class mdl_PrivateSeller
    {
        public int id { get; set; }
        public string Name { get; set; }

        public string Email { get; set; }

        public string Contact { get; set; }

        public string Password { get; set; }

        public string image { get; set; }

        public string Status { get; set; }

    }
}