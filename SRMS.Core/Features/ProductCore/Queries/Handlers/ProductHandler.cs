using AutoMapper;
using MediatR;
using Microsoft.Extensions.Localization;
using SRMS.Core.Bases;
using SRMS.Core.Features.ApplicationUser.Queries.Results;
using SRMS.Core.Features.ProductCore.Queries.Models;
using SRMS.Core.Features.ProductCore.Queries.Results;
using SRMS.Core.Features.UnitMeasure.Quaries.Models;
using SRMS.Core.Features.UnitMeasure.Quaries.Results;
using SRMS.Core.Resources;
using SRMS.Core.Wrappers;
using SRMS.Data.Entities;
using SRMS.Data.Entities.Identity;
using SRMS.Infrustructure.Abstracts;
using SRMS.Service.Abstracts;
using SRMS.Service.Implementations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace SRMS.Core.Features.ProductCore.Queries.Handlers
{
    public class ProductHandler: ResponseHandler,
        IRequestHandler<GetProductPaginationQuery, PaginatedResult<GetProductByDepartmentResponse>>,
        IRequestHandler<GetProductByDepartmentQuery,Response<GetProductByDepartmentResponse>>


        {

            #region Fields
            private readonly IProductService _productService;
            private readonly IMapper _mapper;
            private readonly IStringLocalizer<SharedResources> _sharedResources;
            #endregion

            #region Constructor
            public ProductHandler(
                IProductService productService,
                IMapper mapper,
                IStringLocalizer<SharedResources> stringLocalizer)
                : base(stringLocalizer)
            {
            _productService = productService;
                _mapper = mapper;
                _sharedResources = stringLocalizer;
            }
        #endregion

        #region Handle Functions




        public async Task<PaginatedResult<GetProductByDepartmentResponse>> Handle(
            GetProductPaginationQuery request,
            CancellationToken cancellationToken)
        {
            var query = _productService.GetUOMQueryable();

            var result = await _mapper
                .ProjectTo<GetProductByDepartmentResponse>(query)
                .ToPaginatedListAsync(request.PageNumber, request.PageSize);

            return result;
        }
        public async Task<Response<GetProductByDepartmentResponse>> Handle(GetProductByDepartmentQuery request, CancellationToken cancellationToken)
            {
            List<Product> result = await _productService.GetProductByDepartment(request.Id);
            List<GetProductByDepartmentResponse> list = _mapper.Map<List<GetProductByDepartmentResponse>>(result);

            return Success<GetProductByDepartmentResponse>(list);
        }

   





        #endregion

    }
    }




