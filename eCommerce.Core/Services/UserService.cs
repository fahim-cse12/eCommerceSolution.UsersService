using AutoMapper;
using eCommerce.Core.Dto;
using eCommerce.Core.Entities;
using eCommerce.Core.RepositoryContracts;
using eCommerce.Core.ServiceContracts;

namespace eCommerce.Core.Services
{
    internal class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        public UserService(IUserRepository userRepository, IMapper mapper) 
        { 
            _userRepository = userRepository;
            _mapper = mapper;
        }
        public async Task<AuthenticationResponse> Login(LoginRequest loginRequest)
        {
            ApplicationUser? user = await _userRepository.GetUserByEmailAndPassword(loginRequest.Email, loginRequest.Password);

            if (user == null) 
            {
                return null;
            }
            return _mapper.Map<AuthenticationResponse>(user) with { Success = true, Token = "Token" };
           // return new AuthenticationResponse(user.UserId, user.Email, user.UserName, user.Gender, "token", Success: true);
        }

        public async Task<AuthenticationResponse?> Register(RegisterRequest registerRequest)
        {

            //ApplicationUser user = new ApplicationUser()
            //{
            //    Email = registerRequest.Email,
            //    Password = registerRequest.Password,
            //    UserName = registerRequest.UserName,
            //    Gender = registerRequest.Gender.ToString()
            //};

            var user = _mapper.Map<ApplicationUser>(registerRequest);

           ApplicationUser? registerUser = await  _userRepository.AddUser(user);

            if (registerUser == null) 
            {
                return null;
            }
            return _mapper.Map<AuthenticationResponse>(user) with { Success = true, Token = "Token" };
        }
    }
}
