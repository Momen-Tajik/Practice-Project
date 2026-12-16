using Clean_arch.Domain.Products;
using Clean_arch.Domain.Products.Repository;
using Clean_arch.Domain.Shared;
using Clean_arch.Domain.Shared.Exceptions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clean_arch.Application.Products.Create
{
    public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand>
    {
        private readonly IProductRepository _productRepository;
        private readonly IMediator _mediator;

        public CreateProductCommandHandler(IProductRepository productRepository, IMediator mediator)
        {
            _productRepository = productRepository;
            _mediator = mediator;
        }

        public  Task Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var product = new Product(request.Name,request.Description,request.Price);
            _productRepository.AddAsync(product);
            _productRepository.SaveChangesAsync();

            foreach (var _event in product.DomainEvents)
            {
                 _mediator.Publish(_event);
            }

            return Task.CompletedTask;

        }
    }
}
