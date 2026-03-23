using AutoMapper;
using Talabat.Core.Entities;
using Talabat.DashBoard.Models;

namespace Talabat.DashBoard.Helpers
{
    public class MapsProfile : Profile
    {
        public MapsProfile()
        {
            CreateMap<Product,ProductViewModel>().ReverseMap();
        }
    }
}
