namespace Clean_arch.Api.ViewModels.Products
{
    public static class ProductLinkGenerator
    {
        private static string ProductUrl = "https://localhost:7067/Product";

        public static ProductViewModel AddLinks (this ProductViewModel model)
        {
            var links = new List<LinkViewModel> ()
            {
                new LinkViewModel(ProductUrl, "update_product", HttpMethod.Put.Method),
                new LinkViewModel($"{ProductUrl}/{model.Id}", "delete_product", HttpMethod.Delete.Method),
            };
            model.Links.AddRange(links);
            return model;
        }

        public static List<ProductViewModel> AddLinks(this List<ProductViewModel> model)
        {
            if (model == null)
            {
                return null;
            }
            model.ForEach(item =>
            {
                var links = new List<LinkViewModel>()
                {
                new LinkViewModel(ProductUrl, "update_product", HttpMethod.Put.Method),
                new LinkViewModel($"{ProductUrl}/{item.Id}", "delete_product", HttpMethod.Delete.Method),
                new LinkViewModel($"{ProductUrl}/{item.Id}", "self", HttpMethod.Get.Method),
                };

                item.Links.AddRange(links);
            });
            
            return model;
        }
    }
}
