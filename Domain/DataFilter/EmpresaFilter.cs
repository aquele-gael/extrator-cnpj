using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Domain.Exceptions;

using HotChocolate;

namespace Domain.DataFilter
{
    [GraphQLDescription("Opções de filtragem com base nos dados presentes na empresa")]
    public class EmpresaFilter
    {
        [GraphQLDescription("Primeiros 8 dígitos do CNPJ, atribuídos ao cadastro geral da empresa")]
        public string CnpjBasico { get; set; }

        public EmpresaFilter(string cnpjBasico)
        {
            CnpjBasico = cnpjBasico;

            if (string.IsNullOrEmpty(cnpjBasico) || cnpjBasico.Length != 8 || cnpjBasico.Any(c => !char.IsDigit(c)))
            {
                throw new DomainException("Cnpj básico inválido. Deve conter 8 dígitos e apenas números", "cnpj basico inválido");
            }
        }
    }
}
