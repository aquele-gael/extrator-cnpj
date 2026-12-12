using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Domain.Exceptions;

using HotChocolate;

namespace Domain.DataFilter
{
    [GraphQLDescription("Opções de filtragem para estabelecimento. Deve ser passado ao menos um filtro Principal, mas não é possível passar filtros principais conflitantes (Ex.: Duas opções de filtragem por cerca geográfica)")]
    public class EstabelecimentoFilter
    {
        [GraphQLDescription("(Principal: CnpjBasico) Opções de filtragem de estabelecimento pelos dados do cadastro geral da empresa")]
        public EmpresaFilter? Empresa { get; set; }
        [GraphQLDescription("(Principal) Cnpj completo do estabelecimento (14 dígitos)")]
        public string? Cnpj { get; set; }
        [GraphQLDescription("(Principal) Cerca geográfica com os vértices definidos por uma lista de coordenadas")]
        public CercaPoligonoFilter? CercaPoligono { get; set; }
        [GraphQLDescription("(Principal) Cerca geográfica em forma de círculo a partir de um ponto de origem")]
        public CercaRaioFilter? CercaRaio { get; set; }
        [GraphQLDescription("Opções de filtragem pelos CNAEs primário e secundários do estabelecimento")]
        public CnaeFilter? Cnaes { get; set; }

        public EstabelecimentoFilter(EmpresaFilter? empresa, string? cnpj, CercaPoligonoFilter? cercaPoligono, CercaRaioFilter? cercaRaio, CnaeFilter? cnaes)
        {
            Empresa = empresa;
            Cnpj = cnpj;
            CercaPoligono = cercaPoligono;
            CercaRaio = cercaRaio;
            Cnaes = cnaes;

            if (string.IsNullOrEmpty(cnpj) && empresa == null && cercaPoligono == null && cercaRaio == null)
            {
                throw new DomainException("É necessário pelo menos um filtro principal para listagem dos estabelecimentos", "Filtro Insuficiente");
            }

            if (cercaPoligono != null && cercaRaio != null)
            {
                throw new DomainException("Mais de um filtro geográfico foi passado", "Filtros conflitantes");
            }

            if (!string.IsNullOrEmpty(cnpj) && !string.IsNullOrEmpty(empresa?.CnpjBasico))
            {
                throw new DomainException("Mais de um filtro por cnpj foi passado", "Filtros conflitantes");
            }

            if (!string.IsNullOrEmpty(cnpj) && (cnpj.Length != 14 || cnpj.Any(c => !char.IsDigit(c))))
            {
                throw new DomainException("Cnpj inválido. Necessário ter 14 digitos e apenas números", "cnpj invalido");
            }
        }
    }
}
