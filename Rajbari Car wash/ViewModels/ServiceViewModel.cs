namespace RajbariCarWash.ViewModels
{
    public class ServiceViewModel
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public List<string> Features { get; set; } = new();
        public string? ImageUrl { get; set; }
    }

    public class ServicesPageViewModel
    {
        public List<ServiceViewModel> Services { get; set; } = new();
    }
}
