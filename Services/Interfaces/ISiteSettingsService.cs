using ElearningMvc.Common;
using ElearningMvc.Models.Entities;
using ElearningMvc.Models.InputModels;

namespace ElearningMvc.Services.Interfaces;

public interface ISiteSettingsService
{
    Task<SiteSetting> GetAsync(CancellationToken ct = default);
    Task<OperationResult> UpdateAsync(SiteSettingInputModel model, CancellationToken ct = default);
}
