using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ForTest.Data.Models
{
    public class PTask
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; }
        public DateTime Date { get; set; }
        public bool Status { get; set; }
        public int ProjectId { get; set; }

        [ForeignKey("ProjectId")]
        public Project? Project { get; set; }
    }
    //public class User
    //{
    //    [Key]
    //    public int Id { get; set; }

    //    public string Username { get; set; }

    //    public string PasswordHash { get; set; } // استخدم Hash مش نص صريح

    //    public string Role { get; set; } = "User"; // أو Admin
    //}
}
