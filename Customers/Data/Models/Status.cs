using System.ComponentModel.DataAnnotations;

namespace Customers.Data.Models
{
    public class Status
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }
    }
}
