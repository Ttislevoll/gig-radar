using template.Domain.DTOs;
using template.Domain.Entities;

namespace template.Application.Interfaces;

public interface IAdminService
{
    Task<List<UserDto>> GetAllCustomerUsersAsync();
}