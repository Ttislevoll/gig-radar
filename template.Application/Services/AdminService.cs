using Microsoft.AspNetCore.Identity;
using template.Application.Interfaces;
using template.Domain.DTOs;
using template.Domain.Entities;
using template.Infrastructure.Interfaces;

namespace template.Application.Services;

public class AdminService(
    IUserRepository userRepository,
    UserManager<User> userManager
) : IAdminService
{
    public async Task<List<UserDto>> GetAllCustomerUsersAsync()
    {
        var users = userRepository.GetAllUsersAsync().Result;

        var result = new List<UserDto>();

        foreach (var user in users)
        {
            var roles = await userManager.GetRolesAsync(user);
            if (!roles.Contains("Admin"))
            {
                result.Add(new UserDto(
                    user.Id,
                    user.Email!,
                    (IReadOnlyList<string>)roles
                ));
            }
        }

        return result;
    }
}