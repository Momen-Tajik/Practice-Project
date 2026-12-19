using Clean_arch.Domain.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clean_arch.Application.Products.Create
{
    public class CreateProductCommand:IRequest<Guid>
    {
        public CreateProductCommand(string name, string description, Money price)
        {
            Name = name;
            Description = description;
            Price = price;
        }

        public string Name { get; set; }
        public string Description { get; set; }
        public Money Price { get; set; }
    }
}
