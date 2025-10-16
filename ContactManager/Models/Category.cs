using System.ComponentModel.DataAnnotations;

namespace ContactManager.Models
{
    public class Category
    {
        [Key] public int CategoryId { get; set; }
        [Required, StringLength(40)]
        public string Name { get; set; } = "";
    }
}

