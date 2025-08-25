using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ForTest.Data.Models
{
    public class SurahQuran
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        [Column(TypeName = "nvarchar(MAX)")]
        public string Content { get; set; }
    }
}
