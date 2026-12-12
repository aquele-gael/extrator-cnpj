using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Domain.Entities;

namespace Domain.Repository
{
    public interface IEstabelecimentoMaintenanceRepository
    {
        IEnumerable<Estabelecimento> ListarSemConsultadoGeolocation(int quantMaxstring, string? uf, string? codigoMunicipio);
        void SalvarGeolocation(IEnumerable<Estabelecimento> resultados);
        int ResetarConsultadoGeolocation();
        int VerificarAlteracoesEndereco();
    }
}
