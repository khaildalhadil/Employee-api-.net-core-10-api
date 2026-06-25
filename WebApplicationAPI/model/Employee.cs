namespace WebApplicationAPI.model
{
    public class Employee
    {
        public String Id { get; set; } = string.Empty;
        public String Name { get; set; } = string.Empty;
        public String Address { get; set; } = string.Empty;


        public override string ToString()
        {
            return $"Id {Id}, Name: {Name}, Address: {Address}";
        }
           
    }
}
