namespace MinimalApiMongo.Models
{
    public class JWT_KEYS
    {
        public string keys { get; set; }
        public string User { get; set; }
        public DateTime Create { get; set; }
        public DateTime Expire { get; set; }
    }
}
