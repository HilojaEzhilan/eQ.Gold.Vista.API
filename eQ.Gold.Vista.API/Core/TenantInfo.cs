namespace eQ.Gold.Vista.API.Core
{
    public class TenantInfo
    {
        public int TenantId { get; set; }
        public string TenantName { get; set; } = string.Empty;
        public string TenantUrl { get; set; } = string.Empty;
        public string DatabaseName { get; set; } = string.Empty;
        public string DatabaseServer { get; set; } = string.Empty;
        public string DatabaseUser { get; set; } = string.Empty;
        public string DatabasePassword { get; set; } = string.Empty;
        public bool IsActive { get; set; }

        public bool HasValidDatabaseDetails() => !string.IsNullOrWhiteSpace(DatabaseName) && !string.IsNullOrWhiteSpace(DatabaseServer) && !string.IsNullOrWhiteSpace(DatabaseUser) && !string.IsNullOrWhiteSpace(DatabasePassword);
    }
}