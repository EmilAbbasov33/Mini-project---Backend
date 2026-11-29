using System.Linq.Expressions;
using ElearningMvc.Models.Entities;

namespace ElearningMvc.Services;

/// <summary>When a restriction counts as in force and how an account's state is derived from it.</summary>
public static class RestrictionRules
{
    public static Expression<Func<AccountRestriction, bool>> ActiveAt(DateTime nowUtc) =>
        r => r.LiftedAt == null && (r.Type == RestrictionType.Ban || r.Until > nowUtc);

    public static bool IsActive(AccountRestriction restriction, DateTime nowUtc) =>
        restriction.LiftedAt == null &&
        (restriction.Type == RestrictionType.Ban || restriction.Until > nowUtc);

    /// <summary>
    /// An admin restriction wins; otherwise a running Identity lockout means too many wrong passwords.
    /// </summary>
    public static (AccountState State, DateTime? Until) Resolve(
        AccountRestriction? active, DateTimeOffset? lockoutEnd, DateTime nowUtc)
    {
        if (active != null)
        {
            return active.Type == RestrictionType.Ban ? (AccountState.Banned, null) : (AccountState.Frozen, active.Until);
        }

        if (lockoutEnd.HasValue && lockoutEnd.Value > nowUtc)
        {
            return (AccountState.AutoLocked, lockoutEnd.Value.UtcDateTime);
        }

        return (AccountState.Active, null);
    }
}