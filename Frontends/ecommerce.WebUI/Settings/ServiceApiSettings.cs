namespace ecommerce.WebUI.Settings
{
    public class ServiceApiSettings
    {
        public string OcelotUrl { get; set; }
        public string IdentityServerUrl { get; set; }
        public ServiceApi Catalog {  get; set; }
        public ServiceApi Image {  get; set; }
        public ServiceApi Message { get; set; }

    }

    public class ServiceApi
    {
        public string Path { get; set; }
    }
}
