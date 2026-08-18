using AutoMapper;
using MediatR;
using Microsoft.Extensions.Localization;
using SRMS.Core.Bases;
using SRMS.Core.Features.ProductCore.Commands.Models;
using SRMS.Core.Resources;
using SRMS.Data.Entities;
using SRMS.Service.Abstracts;
using SRMS.Service.Implementations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Features.ProductCore.Commands.Handlers
{
    public class ProductCommandHandler(IStringLocalizer<SharedResources> stringLocalizer,
                                        IMapper mapper,
                                        IProductService productService    ) : ResponseHandler(stringLocalizer),
                                                                              IRequestHandler<AddProductCommand, Response<string>>
    {

        #region Field
        private readonly IStringLocalizer<SharedResources> _stringLocalizer = stringLocalizer;
        private readonly IProductService _productService = productService;
        private readonly IMapper _mapper = mapper;

        #endregion

        public async Task<Response<string>> Handle(AddProductCommand request, CancellationToken cancellationToken)
        {
            Product product = new Product()
            {
                Description = request.Description,
                Name = request.Name,
                KitchenDepartmentId = request.KitchenDepartmentId,
                ImageUrl = request.ImageUrl ?? string.Empty
            };
            var createResult = await _productService.AddAsync(product);
            switch (createResult)
            {
                case "Success": return Success<string>(new List<string>());
                default: return BadRequest<string>(Message: createResult);
            }

        }


    }
}
