namespace ElearningMvc.Services.Interfaces;

public interface IAccountService
{
    Task<(bool Succeeded, IEnumerable<string> Errors)> RegisterAsync(RegisterVM model);
    Task<OperationResult> LoginAsync(LoginVM model);
    Task<ProfileVM?> GetProfileAsync(string userId);
    Task<OperationResult> UpdateProfileAsync(string userId, ProfileVM model);
    Task<OperationResult> ChangePasswordAsync(string userId, ChangePasswordVM model);
    Task<OperationResult> SendRequestAsync(string userId, SupportRequestVM model);
    Task LogoutAsync();
}
