namespace ElearningMvc.Helpers.Enums;

/// <summary>What an account can currently do, as shown in the admin user list.</summary>
public enum AccountState
{
    Active = 0,
    Frozen = 1,
    Banned = 2,

    /// <summary>Locked by Identity itself after too many wrong passwords (not by an admin).</summary>
    AutoLocked = 3
}