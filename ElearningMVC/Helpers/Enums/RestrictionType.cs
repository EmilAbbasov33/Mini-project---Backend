namespace ElearningMvc.Helpers.Enums;

/// <summary>How an admin restricted an account.</summary>
public enum RestrictionType
{
    /// <summary>Temporary: the account opens again by itself on a given date.</summary>
    Freeze = 1,

    /// <summary>Permanent until an admin lifts it.</summary>
    Ban = 2
}