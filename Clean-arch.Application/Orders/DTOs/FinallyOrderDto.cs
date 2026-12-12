using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clean_arch.Application.Orders.DTOs
{
    public class FinallyOrderDto
    {
        public FinallyOrderDto(long id)
        {
            Id = id;
        }

        public long Id { get; set; }

    }
}
