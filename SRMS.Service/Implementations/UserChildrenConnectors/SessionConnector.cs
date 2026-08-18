using SRMS.Data.DTOs;
using SRMS.Data.Entities;
using SRMS.Infrustructure.Abstracts;
using SRMS.Infrustructure.Repositories;
using SRMS.Service.Abstracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Service.Implementations
{

    // for Create Session 
    //    {
    //  "userName": "Session1",
    //  "email": "Session1@gmail.com",
    //  "password": "Session1@",
    //  "confirmPassword": "Session1@",
    //  "userType": "Session",
    //  "roleName": "Session",
    //  "tableNumber": "SessionHall1_2"
    //}

public class SessionConnector(IFeedbackSourceRepository feedbackSourceRepository, ISessionRepository sessionRepository) : IUserConnector
    {
        private readonly IFeedbackSourceRepository _feedbackSourceRepository = feedbackSourceRepository;
        private readonly ISessionRepository _sessionRepository = sessionRepository;

        public async Task<string> AddAsync(UserDTOs user, int userId)
        {
            Session session = new Session();
            session.Id = userId;
            session.TableNumber = user.TableNumber!;

            // Create the feedback source
            FeedbackSource feedbackSource = new FeedbackSource();
            var result = await _feedbackSourceRepository.AddAsync(feedbackSource);

            if (result == null) return "Failed"; 

            session.FeedbackSourceId = feedbackSource.Id;
            session.Status = true;

            var resultSession = await _sessionRepository.AddAsync(session);

            if (resultSession != null)
            {
                return "Success"; 
            }

            return "Failed";
        }

        public async Task<string> DeleteAsync(int userId)
        {
            var session = await _sessionRepository.GetSessionByUserId(userId);
            if (session == null) return "Failed";
            var trans = _sessionRepository.BeginTransaction();
            try
            {
                await _sessionRepository.DeleteByIdAsync(session!.Id);
                await trans.CommitAsync();
                return "Success";
            }
            catch (Exception)
            {
                await trans.RollbackAsync();
                return "Falied";
            }
        }

   

        public async Task<string> EditAsync(UserDTOs oldUser, UserDTOs newUser)
        {
            var session = await _sessionRepository.GetSessionByUserId((int)oldUser.id!);
            if (session == null) return "Failed";

            session.Status = (bool)newUser.SessionStatus!;
            session.TableNumber = newUser.TableNumber ?? session.TableNumber;
            session.FeedbackSourceId = newUser.FeedbackSourceId ?? session.FeedbackSourceId;

            var result = _sessionRepository.UpdateAsync(session);
            if (result == null) return "Failed";

            return "Success";
        }

        public async Task<UserDTOs> GetByIdAsync(int id)
        {
            UserDTOs user = new UserDTOs();
            var session = await _sessionRepository.GetSessionByUserId(id);

            user.id = session!.Id;
            user.TableNumber = session.TableNumber;
            return user;
        }

        public Task<List<UserDTOs>> GetListAsync(string type)
        {
            throw new NotImplementedException();
        }
    }
}