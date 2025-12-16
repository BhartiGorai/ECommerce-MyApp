using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerce_MyApp.Domain.Entities
{
    [Table("USERS")]
    public class Users
    {
        [Key]
        [Column("ID")]
        public int ID { get; set; }

        [Column("USERNAME")]
        public string USERNAME { get; set; }

        [Column("EMAIL")]
        public string EMAIL { get; set; }

        [Column("GENDER")]
        public string GENDER { get; set; }

        [Column("PASSWORD")]
        public string PASSWORD { get; set; }

        [Column("ROLE")]
        public string ROLE { get; set; }

        [Column("ISVERIFIED")]
        public int ISVERIFIED { get; set; }
    }
}
