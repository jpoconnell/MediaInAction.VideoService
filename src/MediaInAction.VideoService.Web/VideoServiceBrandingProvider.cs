using Volo.Abp.Ui.Branding;
using Volo.Abp.DependencyInjection;
using Microsoft.Extensions.Localization;
using MediaInAction.VideoService.Localization;

namespace MediaInAction.VideoService.Web;

[Dependency(ReplaceServices = true)]
public class VideoServiceBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<VideoServiceResource> _localizer;

    public VideoServiceBrandingProvider(IStringLocalizer<VideoServiceResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
