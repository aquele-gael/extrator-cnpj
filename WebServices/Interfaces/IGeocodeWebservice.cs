using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebServices.Models.Geolocation;

namespace WebServices.Interfaces
{
    public interface IGeocodeWebservice
    {
        public List<EnderecoResponse> ConsultarEnderecos(List<EnderecoRequest> enderecos);
    }
}
