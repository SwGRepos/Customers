namespace Customers.Models
{
    public class RequestB
    {
        public int Id { get; set; }
        public int RequestDepartment { get; set; }
        public string RequestDescription { get; set; }
        public int RequestedBy { get; set; }
        public short Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public int AssignedTo { get; set; }
    }
}
