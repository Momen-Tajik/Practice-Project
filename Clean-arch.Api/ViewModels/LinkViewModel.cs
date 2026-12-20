namespace Clean_arch.Api.ViewModels
{
    public class LinkViewModel
    {
        public LinkViewModel(string url, string rel, string method)
        {
            Url = url;
            Rel = rel;
            Method = method;
        }

        public string Url { get; private set; }
        public string Rel { get; private set; }
        public string Method { get; private set; }
    }
}
