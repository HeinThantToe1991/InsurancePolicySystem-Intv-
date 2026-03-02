using Insurance.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Insurance.Application.Interfaces
{
    public interface IPolicyRepository
    {
        Task AddAsync(Policy policy);
    }
}
