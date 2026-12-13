using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using SRMS.Core.Bases;
using SRMS.Core.Features.ApplicationUser.Commands.Models;
using SRMS.Core.Resources;
using SRMS.Data.DTOs;
using SRMS.Data.Entities.Identity;
using SRMS.Service.Abstracts;

namespace SRMS.Core.Features.ApplicationUser.Commands.Handlers
{
    public class UserCommandHandler : ResponseHandler,
        IRequestHandler<AddUserCommand, Response<string>>,
        IRequestHandler<EditUserCommand, Response<string>>,
        IRequestHandler<DeleteUserCommand, Response<string>>,
        IRequestHandler<ChangeUserPasswordCommand, Response<string>>
    {

        #region Fields
        private readonly IMapper _mapper;
        private readonly IStringLocalizer<SharedResources> _sharedResources;
        private readonly UserManager<User> _userManager;
        private readonly IHttpContextAccessor _httpContextAccessor;
        //private readonly IEmailsService _emailsService;
        private readonly IApplicationUserService _applicationUserService;
        #endregion

        #region Constructors
        public UserCommandHandler(IStringLocalizer<SharedResources> stringLocalizer,
                                  IMapper mapper,
                                  UserManager<User> userManager,
                                  IHttpContextAccessor httpContextAccessor,
                                  //IEmailsService emailsService,
                                  IApplicationUserService applicationUserService) : base(stringLocalizer)
        {
            _mapper = mapper;
            _sharedResources = stringLocalizer;
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
            //_emailsService = emailsService;
            _applicationUserService = applicationUserService;
        }


        #endregion

        #region Handle Functions

        public async Task<Response<string>> Handle(AddUserCommand request, CancellationToken cancellationToken)
        {
            var identityUser = _mapper.Map<UserDTOs>(request);
            //Create
            var createResult = await _applicationUserService.AddAsync(identityUser);
            switch (createResult)
            {
                case "EmailIsExist": return BadRequest<string>(_sharedResources[SharedResourcesKeys.EmailIsExist]);
                case "UserNameIsExist": return BadRequest<string>(_sharedResources[SharedResourcesKeys.UserNameIsExist]);
                case "ErrorInCreateUser": return BadRequest<string>(_sharedResources[SharedResourcesKeys.FaildToAddUser]);
                case "Failed": return BadRequest<string>(_sharedResources[SharedResourcesKeys.TryToRegisterAgain]);

                case "Success": return Success<string>(new List<string>());
                default: return BadRequest<string>(createResult);
            }
        }

        public async Task<Response<string>> Handle(EditUserCommand request, CancellationToken cancellationToken)
        {
            //check if user is exist
            var oldUser = await _userManager.FindByIdAsync(request.Id.ToString());
            //if Not Exist notfound
            if (oldUser == null) return NotFound<string>();
            //if username is Exist
            var userByUserName = await _userManager.Users.FirstOrDefaultAsync(x => x.UserName == request.UserName && x.Id != request.Id);
            //username is Exist
            if (userByUserName != null) return BadRequest<string>(_sharedResources[SharedResourcesKeys.UserNameIsExist]);

            if (oldUser.SystemUser != "Party")
            {
                var newUser = _mapper.Map(request, oldUser);
                var result = await _userManager.UpdateAsync(newUser);
                if (!result.Succeeded) return BadRequest<string>(_sharedResources[SharedResourcesKeys.UpdateFailed]);
                return Updated<string>((string)_sharedResources[SharedResourcesKeys.Updated]);
            }

            var updateResult = await _applicationUserService.EditAsync(new UserDTOs
            {
                id = request.Id,
                UserName = request.UserName,
                Email = request.Email ?? oldUser.Email!,
                Phone = request.PhoneNumber,
                FirstName = request.FirstName,
                MiddleName = request.MiddleName,
                LastName = request.LastName,
                City = request.City,
                Street = request.Street,
                ApartmentNumber = request.ApartmentNumber,
                UserType = oldUser.SystemUser,
                PartyTypePos = "Supplier"
            });
            if (updateResult != "Success") return BadRequest<string>(_sharedResources[SharedResourcesKeys.UpdateFailed]);
            //message
            return Updated<string>((string)_sharedResources[SharedResourcesKeys.Updated]);
        }

        public async Task<Response<string>> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
            //check if user is exist
            var user = await _userManager.FindByIdAsync(request.Id.ToString());
            //if Not Exist notfound
            if (user == null) return NotFound<string>();
            if (user.SystemUser != "Party")
            {
                var result = await _userManager.DeleteAsync(user);
                if (!result.Succeeded) return BadRequest<string>(_sharedResources[SharedResourcesKeys.DeletedFailed]);
                return Deleted<string>((string)_sharedResources[SharedResourcesKeys.Deleted]);
            }
            var deleteResult = await _applicationUserService.DeleteAsync(user.Id);
            if (deleteResult != "Success") return BadRequest<string>(_sharedResources[SharedResourcesKeys.DeletedFailed]);
            return Deleted<string>((string)_sharedResources[SharedResourcesKeys.Deleted]);
        }

        public async Task<Response<string>> Handle(ChangeUserPasswordCommand request, CancellationToken cancellationToken)
        {
            //get user
            //check if user is exist
            var user = await _userManager.FindByIdAsync(request.Id.ToString());
            //if Not Exist notfound
            if (user == null) return NotFound<string>();

            //Change User Password
            //var currentPassword = _userManager.Pass
            //var result = await _userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);

            var user1 = await _userManager.HasPasswordAsync(user);
            var resultr = await _userManager.RemovePasswordAsync(user);
            var resulta = await _userManager.AddPasswordAsync(user, request.NewPassword);

            //result
            if (!resultr.Succeeded & !resulta.Succeeded) return BadRequest<string>(resultr.Errors.FirstOrDefault()!.Description + resulta.Errors.FirstOrDefault()!.Description);
            return Updated<string>((string)_sharedResources[SharedResourcesKeys.Success]);
        }
        #endregion
    }
}
