using AuthenticationApi.Application.DTOs;
using AuthenticationApi.Application.Interface;
using AuthenticationApi.Domain.Entites;
using eCommerce.SharedLibrary.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace AuthenticationApi.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController(IUser userInterface) : ControllerBase
    {

        [HttpPost("Register")]
        public async Task<ActionResult<Response>> Regiester(AppUserDTO appUser)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var result = await userInterface.Register(appUser);
            return result.flag ? Ok(result):
            BadRequest(Request);
        }

        [HttpPost("login")]

        public async Task<ActionResult<Response>> Login(LoginDTO loginDTO)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var result = await userInterface.Login(loginDTO);
            return result.flag ? Ok(result) :
            BadRequest(Request);
        }

        [HttpGet("{id:int}")]

        public async Task<ActionResult<Response>> GetUser(int id)
        {
            if (id <= 0) return BadRequest("Invaild Id");

            var user = await userInterface.GetUser(id);
            return user.Id>0 ? Ok(user) :
             NotFound(Request);
        }



    }
}
