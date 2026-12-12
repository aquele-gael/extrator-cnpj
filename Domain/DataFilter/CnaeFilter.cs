using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using HotChocolate;

namespace Domain.DataFilter
{
    [GraphQLDescription("Opções de filtragem pelos códigos de atividade econômica")]
    public class CnaeFilter
    {
        [GraphQLDescription("(Opcional) Lista de códigos de CNAE para filtrar os resultados a somente os que estão nessa lista. Busca pelos Cnaes primário e secundários do estabelecimento. Não se aplica aos endpoints de busca de Cnaes")]
        public string[]? Codigos { get; set; }

        [GraphQLDescription("(Opcional) Valor booleano em que decide se o filtro 'Cnaes' pesquisará apenas em cnaes primários (caso false) ou também em cnaes secundários (caso true). O valor padrão é false")]
        public bool Secundario { get; set; }
    }
}
