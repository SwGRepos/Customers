using Customers.Models;
using System.ComponentModel.DataAnnotations;

namespace Customers.Data.Models
{
    public class Request
    {
        [Key]
        public int Id { get; set; }
        public int RequestDepartment { get; set; }
        public string RequestDescription { get; set; }
        public int RequestedBy { get; set; }
        public short Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public int AssignedTo { get; set; }

        public static explicit operator Request(RequestB v)
        {
            throw new NotImplementedException();
        }
    }
}
