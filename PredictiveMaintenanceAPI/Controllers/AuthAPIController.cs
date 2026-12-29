using AutoMapper;
using PredictiveMaintenanceAPI.Service.IService;
using PredictiveMaintenanceDataAccess.Data;
using PredictiveMaintenanceModels;
using PredictiveMaintenanceModels.Dto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace PredictiveMaintenanceAPI.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthAPIController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly IAuthService _authService;
        protected ResponseDto _response;
        private readonly IMapper _mapper;

        public AuthAPIController(IAuthService authService,ApplicationDbContext db, IMapper mapper)
        {
            _authService = authService;
            _response = new ResponseDto();
            _db = db;
            _mapper = mapper;
        }
    

        [HttpGet("GetApplicationUsers")]
        public ResponseDto GetApplicationUsers()
        {
            IEnumerable<ApplicationUser> users = _db.ApplicationUsers;
            _response.Result= _mapper.Map<IEnumerable<ApplicationUserDto>>(users);
            return _response;
        }

        [HttpGet("GetApplicationUsers/{id}")]
        public ResponseDto GetApplicationUsers(string id)
        {

            ApplicationUser user = _db.ApplicationUsers.First(i=>i.Id==id);
            _response.Result = _mapper.Map<ApplicationUserDto>(user);
            return _response;
        }


        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto model)
        {
            var loginResponse = await _authService.Login(model);
            if (loginResponse.User == null)
            {
                _response.IsSuccess = false;
                _response.Message = "Username or password is incorrect";
                return BadRequest(_response);
            }

            _response.Result = loginResponse;
            return Ok(_response);
        }

     


    }
}
