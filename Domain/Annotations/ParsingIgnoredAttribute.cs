using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Annotations
{
    [AttributeUsage(AttributeTargets.Property)]
    public class ParsingIgnoredAttribute : Attribute
    {
    }
}
