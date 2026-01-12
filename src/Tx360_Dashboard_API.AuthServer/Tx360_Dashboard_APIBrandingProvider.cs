using Microsoft.Extensions.Localization;
using Tx360_Dashboard_API.Localization;
using Volo.Abp.Ui.Branding;
using Volo.Abp.DependencyInjection;

namespace Tx360_Dashboard_API;

[Dependency(ReplaceServices = true)]
public class Tx360_Dashboard_APIBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<Tx360_Dashboard_APIResource> _localizer;

    public Tx360_Dashboard_APIBrandingProvider(IStringLocalizer<Tx360_Dashboard_APIResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
