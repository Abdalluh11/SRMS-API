using AutoMapper;
using MediatR;
using Microsoft.Extensions.Localization;
using SRMS.Core.Bases;
using SRMS.Core.Features.ProductCore.Commands.Models;
using SRMS.Core.Features.ProductSizeCore.Commands.Models;
using SRMS.Core.Resources;
using SRMS.Data.Entities;
using SRMS.Service.Abstracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Features.ProductSizeCore.Commands.Handler
{
    public class ProductSizeCommandHandler(IStringLocalizer<SharedResources> stringLocalizer,
                                       IMapper mapper,
                                       IProductSizeService productSizeService) : ResponseHandler(stringLocalizer),
                                                                             IRequestHandler<AddProductSizeCommand, Response<string>>
    {

        #region Field
        private readonly IStringLocalizer<SharedResources> _stringLocalizer = stringLocalizer;
        private readonly IProductSizeService _productSizeService = productSizeService;
        private readonly IMapper _mapper = mapper;

        #endregion

        public async Task<Response<string>> Handle(AddProductSizeCommand request, CancellationToken cancellationToken)
        {
            ProductSize productSize = new ProductSize()
            {
               SizeName = request.SizeName,
               QuantityInUnit = request.QuantityInUnit,
               BasePrice = request.BasePrice ,
               CostOfGoods = request.CostOfGoods ,
               Description = request.Description,
               ProductId =  request.ProductId
            };

            var createResult = await _productSizeService.AddAsync(productSize);
            switch (createResult)
            {
                case "Success": return Success<string>(new List<string>());
                default: return BadRequest<string>(Message: createResult);
            }

        }

    }
}
