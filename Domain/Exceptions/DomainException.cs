using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Exceptions
{
    public class DomainException : Exception
    {
        public string Code { get; private set; }

        public DomainException(string message, string code, Exception? inner = null) : base(message, inner)
        {
            Code = code;
        }
    }
}
