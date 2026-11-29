namespace ElearningMvc.ViewModels.Accounts;

/// <summary>One request the user sent to the admins, as listed on the profile page.</summary>
public record ProfileRequestVM(int Id, string Subject, DateTime CreatedAt, bool IsRead);