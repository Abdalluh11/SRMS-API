using AutoMapper;
using MediatR;
using Microsoft.Extensions.Localization;
using SRMS.Core.Bases;
using SRMS.Core.Features.ProductCore.Queries.Models;
using SRMS.Core.Features.ProductCore.Queries.Results;
using SRMS.Core.Features.ProductSizeCore.Queries.Models;
using SRMS.Core.Features.ProductSizeCore.Queries.Results;
using SRMS.Core.Resources;
using SRMS.Core.Wrappers;
using SRMS.Data.Entities;
using SRMS.Service.Abstracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Features.ProductSizeCore.Queries.Handlers
{
    public class ProductSizeQueryHandler : ResponseHandler,
        IRequestHandler<GetProductSizeByProductIdQuery, Response<ProductSizeResponse>>


    {

        #region Fields
        private readonly IProductSizeService _productSizeService;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer<SharedResources> _sharedResources;
        #endregion

        #region Constructor
        public ProductSizeQueryHandler(
            IProductSizeService productSizeService,
            IMapper mapper,
            IStringLocalizer<SharedResources> stringLocalizer)
            : base(stringLocalizer)
        {
            _productSizeService = productSizeService;
            _mapper = mapper;
            _sharedResources = stringLocalizer;
        }
        #endregion

        #region Handle Functions

        public async Task<Response<ProductSizeResponse>> Handle(GetProductSizeByProductIdQuery request, CancellationToken cancellationToken)
        {
            List<ProductSize> result = await _productSizeService.GetProductSizeByProductId(request.ProductId);
            List<ProductSizeResponse> list = _mapper.Map<List<ProductSizeResponse>>(result);

            return Success<ProductSizeResponse>(list);
        }

        #endregion

    }
}


