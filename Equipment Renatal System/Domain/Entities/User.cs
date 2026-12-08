using Equipment_Renatal_System.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Equipment_Renatal_System.Domain.Entities
{
    public  class User:BaseEntities
    {
        public string  FisrtName { get; set; }
        public string LastName { get; set; }
        public string UserName { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Password{ get; set; }
        public UserRole Role { get; set; }



    }
}
