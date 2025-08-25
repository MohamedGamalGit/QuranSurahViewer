using System.ComponentModel.DataAnnotations;

namespace ForTest.Data.Models
{
    public class Project
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
