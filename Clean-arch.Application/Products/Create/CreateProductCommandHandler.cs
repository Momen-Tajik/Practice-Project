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

        public CreateProductCommandHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public  Task Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var product = new Product(request.Name,request.Description,request.Price);
            var validator = new CreateProductCommandValidator();
            var checker = validator.Validate(request);
            if (!checker.IsValid)
                throw new InvalidDomainDataException(checker.Errors[0].ToString());
            _productRepository.AddAsync(product);
            _productRepository.SaveChangesAsync();

            return Task.CompletedTask;

        }
    }
}
