using Microsoft.EntityFrameworkCore;
using SRMS.Data.Entities;
using SRMS.Infrustructure.Abstracts;
using SRMS.Infrustructure.Context;
using SRMS.Infrustructure.InfrustructureBases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Infrustructure.Repositories
{
    public class UnitOfMeasureRepository : BaseEntityGenericRepositoryAsync<UnitOfMeasure>, IUnitOfMeasureRepository
    {

        #region Fields
        private readonly DbSet<UnitOfMeasure> _unitOfMeasure;
        #endregion

        #region Constructor
        public UnitOfMeasureRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _unitOfMeasure = dbContext.Set<UnitOfMeasure>();
        }






        #endregion
    }
}