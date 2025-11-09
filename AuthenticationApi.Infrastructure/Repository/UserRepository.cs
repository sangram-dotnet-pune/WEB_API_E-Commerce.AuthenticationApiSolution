using AuthenticationApi.Application.DTOs;
using AuthenticationApi.Application.Interface;
using AuthenticationApi.Domain.Entites;
using AuthenticationApi.Infrastructure.Data;
using eCommerce.SharedLibrary.Responses;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AuthenticationApi.Infrastructure.Repository
{
    public class UserRepository(AuthenticationDbContext context,IConfiguration config) : IUser
    {


        private async Task<AppUser> GetUserByEmail(string Email)
        {
            var user=await context.Users.FirstOrDefaultAsync(x => x.Email == Email);

            return user is not null ? user! : null!;
        }
        public async Task<GetUserDTO> GetUser(int userId)
        {
            var user =await context.Users.FindAsync(userId);

            if(user is not null)
            {
                return new GetUserDTO(
                    user.Id,
                    user.Email!,
                    user.Address!,
                    user.TelephoneNumber!,
                    user.Role!
                    );


            }

            return null!;

        }

        public async Task<Response> Login(LoginDTO loginDTO)
        {
           var user= await GetUserByEmail(loginDTO.Email);
            if (user is  null) {
                return new Response(false, "User not found");
            }


            bool verifyPass = BCrypt.Net.BCrypt.Verify(loginDTO.Password, user.Password);

            if (!verifyPass) {

                return new Response(false, "Invaild Creadentials");
            }

            string Gentokan = GenerateToken(user);

            return new Response(true, Gentokan);
        }

        private string GenerateToken(AppUser user)
        {
            var key = Encoding.UTF8.GetBytes(config.GetSection("Authentication:Key").Value!);
            var securitykey = new SymmetricSecurityKey(key);
            var credentials = new SigningCredentials(securitykey, SecurityAlgorithms.HmacSha256);
            var claims = new List<Claim> {
            
             new (ClaimTypes.Name,user.Name!),
             new (ClaimTypes.Email,user.Email!)
            };

            if (!string.IsNullOrEmpty(user.Role)|| !Equals("string",user.Role))
            {
               claims.Add( new(ClaimTypes.Role, user.Role!));
            }

            var token = new JwtSecurityToken(

            issuer: config["Authentication:Issuer"] ,
            audience:config ["Authentication:Audience"] ,
            claims: claims,
            expires: null,
            signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task<Response> Register(AppUserDTO appUserDTO)
        {
            var user = await GetUserByEmail(appUserDTO.Email);

            if (user is not  null) return new Response(false, "you cannot user this email!!");

            var result =  context.Users.Add(
                  new AppUser()
                  {
                      Name = appUserDTO.Name,
                      Email = appUserDTO.Email,
                      Password = BCrypt.Net.BCrypt.HashPassword(appUserDTO.Password),
                      TelephoneNumber = appUserDTO.TelephoneNumber,
                      Address = appUserDTO.Address,
                      Role = appUserDTO.Role
                  }
                 );

            await context.SaveChangesAsync();
            return result.Entity.Id > 0 ? new Response(true, $"user {result.Entity.Name} successfully created") :
                new Response(false, "Error while Creating user");
        }
    }
}
