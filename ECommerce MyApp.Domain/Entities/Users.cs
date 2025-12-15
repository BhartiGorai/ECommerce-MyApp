using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce_MyApp.Domain.Entities
{
    public class Users
    {
        public int? ID { get; set; }
        public string? USERNAME { get; set; }
        public string? EMAIL { get; set; }
        public string? PASSWORD { get; set; }
        public string? ROLE { get; set; }
        public int? ISVERIFIED { get; set; }
        public string? PHONE { get; set; }
        public string? ADDRESS { get; set; }
        public DateTime? DATEOFBIRTH { get; set; }
        public string? PROFILEIMAGE { get; set; }
        public string? GENDER { get; set; }
    }
}
