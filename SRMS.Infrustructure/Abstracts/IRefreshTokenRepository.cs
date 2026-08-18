using SRMS.Data.Entities.Identity;
using SRMS.Infrustructure.InfrustructureBases;

namespace SRMS.Infrustructure.Abstracts
{
    public interface IRefreshTokenRepository : IGenericRepositoryAsync<UserRefreshToken>
    {

    }
}
