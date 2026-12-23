using LooseBrass.Core;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Web.Models.Configs;
using SPTarkov.Server.Web.Services;

namespace LooseBrass.Web;

/// <summary>
/// Registers Loose Brass in SPT's built-in Server Information Center <c>/configs</c> Mods tab,
/// routing reads, comment-preserving <c>config.user.jsonc</c> saves, and atomic live runtime swaps
/// through <see cref="LooseBrassConfigService"/> using per-request isolated snapshots.
/// </summary>
[Injectable(InjectionType.Singleton)]
public sealed class LooseBrassConfigEditorProvider(LooseBrassConfigService configService) : IConfigEditorConfigProvider
{
    public IEnumerable<ConfigEditorConfigRegistration> GetConfigs()
    {
        LooseBrassConfig registrationSnapshot = configService.CreateRuntimeRawSnapshot();

        yield return new ConfigEditorConfigRegistration
        {
            Id = LooseBrassConstants.SicConfigEditorId,
            DisplayName = LooseBrassConstants.SicConfigEditorDisplayName,
            RuntimeConfig = registrationSnapshot,
            RuntimeType = typeof(LooseBrassConfig),
            FileName = ConfigLoader.UserConfigFileName,
            LoadFromDiskAsync = _ => ValueTask.FromResult<object?>(configService.LoadEffectiveRawConfig()),
            SaveToDiskAsync = (configObj, _) =>
            {
                if (configObj is LooseBrassConfig edited)
                {
                    configService.SaveToDiskOnly(edited, includeCustomBlock: true);
                }

                return ValueTask.CompletedTask;
            },
            ApplyToRuntimeAsync = (configObj, _) =>
            {
                if (configObj is LooseBrassConfig edited)
                {
                    LooseBrassConfig applied = configService.ApplyToRuntimeOnly(edited);
                    LooseBrassConfigService.CopyRawConfigFields(applied, registrationSnapshot);
                }

                return ValueTask.CompletedTask;
            }
        };
    }
}
