using AutoMapper;
using FluentValidation;
using MediatR;
using OnionArcApp.Application.Base;
using OnionArcApp.Application.Features.Products.Commands;
using OnionArcApp.Application.Interfaces.PersistenceContracts;
using OnionArcApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionArcApp.Application.Features.Products.Handlers
{
    internal class CreateProductCommandHandler(IRepository<Product> _repository, IMapper _mapper,
                                               IUnitOfWork _unitOfWork, IValidator<Product> _validator) : IRequestHandler<CreateProductCommand, BaseResult<object>>
    {
        public async Task<BaseResult<object>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var product = _mapper.Map<Product>(request);
            var validationResult = await _validator.ValidateAsync(product);

            if (!validationResult.IsValid)
            {
                return BaseResult<object>.Fail(validationResult.Errors);
            }

            await _repository.CreateAsync(product);
            await _unitOfWork.SaveChangesAsync();

            return BaseResult<object>.Success();

        }
    }
}
