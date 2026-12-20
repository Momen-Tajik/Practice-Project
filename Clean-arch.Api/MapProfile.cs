using AutoMapper;
using Clean_arch.Api.ViewModels.Products;
using Clean_arch.Query.Models.Products;

namespace Clean_arch.Api
{
    public class MapProfile:Profile
    {
        public MapProfile()
        {
            CreateMap<ProductQueryModel, ProductViewModel>().ReverseMap();
        }
    }
}
