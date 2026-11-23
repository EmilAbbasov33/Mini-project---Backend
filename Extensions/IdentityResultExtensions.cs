using ElearningMvc.Common;
using Microsoft.AspNetCore.Identity;

namespace ElearningMvc.Extensions;

public static class IdentityResultExtensions
{
    public static OperationResult ToOperationResult(this IdentityResult result) =>
        result.Succeeded
            ? OperationResult.Success()
            : OperationResult.Failure(string.Join(", ", result.Errors.Select(e => e.Description)));
}
