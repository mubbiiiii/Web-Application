using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EprojectWebApplication.Models
{
    public class mdl_postadd
    {
        public int id { get; set; }
        public string Title { get; set; }

        public string Price { get; set; }

        public string Image { get; set; }

        public string Contact { get; set; }

        public string Location { get; set; }

        public string Description { get; set; }

        public string Category { get; set; }

        public int Bedroom { get; set; }

        public int Bathroom { get; set; }

        public int Sqft { get; set; }


        public string UploadedBy { get; set; }



    }
       
}