namespace GraphQLClient.DataAccess.Model
{
    public class Client
    {
        public int ClientId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public List<Waylist> Waylists { get; set; } = new();
    }
}
