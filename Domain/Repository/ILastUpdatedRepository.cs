using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Repository
{
    public interface ILastUpdatedRepository
    {
        bool IsFileUpToDate(string Name);
        void Reset();
        void SaveFile(string Name);
    }
}
