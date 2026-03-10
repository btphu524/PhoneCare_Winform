namespace PhoneCareAPI.Models.DB
{
    public class Developer
    {
        public int DevId { get; set; }

        public string DevName { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string Phone { get; set; } = null!;
    }
}
