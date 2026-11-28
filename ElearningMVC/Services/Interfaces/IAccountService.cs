namespace ElearningMvc.Services.Interfaces;

public interface IAccountService
{
    Task<(bool Succeeded, IEnumerable<string> Errors)> RegisterAsync(RegisterVM model);
    Task<OperationResult> LoginAsync(LoginVM model);
    Task LogoutAsync();
}
