using TudoInclusoApi.DTOs.Responses;
using TudoInclusoApi.Models;

namespace TudoInclusoApi.Mappings;

public static class UserMappings
{
    public static UserResponse ToResponse(this User user) => new(
        user.Id, user.Name, user.Email, user.Phone, user.Role,
        user.ZipCode, user.Address, user.City, user.State, user.CreatedAt);
}
