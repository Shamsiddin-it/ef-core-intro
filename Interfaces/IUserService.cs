public interface IUserService
{
    Task<ApiResponse<string>> AddUserAsync(CreateUserDto user);
    Task<ApiResponse<List<UserDto>>> GetUsersAsync();
    Task<ApiResponse<User>> GetUserAsync(int id);
    Task<ApiResponse<string>> UpdateUserAsync(User user);
    Task<ApiResponse<string>> DeleteUserAsync(int id);
}