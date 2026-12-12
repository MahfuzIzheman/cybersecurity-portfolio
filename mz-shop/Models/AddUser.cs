namespace _MZ_Shop.Models
{
    public class AddUser
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public ICollection<OrderInformation> Orders { get; set; } 
    }

}
