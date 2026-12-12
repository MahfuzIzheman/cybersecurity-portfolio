namespace _MZ_Shop.Models
{
    public class OrderInformation
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public DateTime DeliveryDate { get; set; }

        public int AddUserId { get; set; }    
        public AddUser AddUser { get; set; }
    }

}
