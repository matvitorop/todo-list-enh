using todo_list_enh.Server.Models.Domain;
using todo_list_enh.Server.Models.DTO.User;

namespace todo_list_enh.Server.Mapping
{
    public static class UserMapper
    {
        public static UserDTO ToDto(this User user) => new()
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            Password = user.Password,
            CreatedAt = user.CreatedAt
        };

        public static User ToEntity(this AddUserDTO dto) => new()
        {
            Username = dto.Username,
            Email = dto.Email,
            Password = dto.Password,
            CreatedAt = dto.CreatedAt
        };
    }
}
