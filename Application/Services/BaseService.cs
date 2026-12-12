using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public abstract class BaseService
    {
        protected IMapper mapper;

        public BaseService(MapperConfigProvider provider)
        {
            mapper = provider.Config.CreateMapper();
        }
    }
}
