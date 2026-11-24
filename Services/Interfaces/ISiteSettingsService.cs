using ElearningMvc.Common;
using ElearningMvc.Models.Entities;

namespace ElearningMvc.Services.Interfaces;

public interface ISiteSettingsService
{
    Task<SiteSetting> GetAsync(CancellationToken ct = default);
    Task<OperationResult> UpdateAsync(SiteSettingVM model, CancellationToken ct = default);
}
