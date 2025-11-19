using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DemoApp2025Autumn.Shared
{
    public class Person
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public string Id { get; set; }

        [Required]
        [MaxLength(20)]
        public string Name { get; set; } = string.Empty;
        [EmailAddress]
        public string EmailAddress { get; set; }
        
        [Range(typeof(DateOnly), "1990-01-01","2000-12-31")]
        public DateOnly Birthday { get; set; }
        
        public virtual List<Item> Items { get; set; }
    }
}
