using MediaInAction.VideoService.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace MediaInAction.VideoService.Permissions;

public class VideoServicePermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(VideoServicePermissions.GroupName);

        var booksPermission = myGroup.AddPermission(VideoServicePermissions.Books.Default, L("Permission:Books"));
        booksPermission.AddChild(VideoServicePermissions.Books.Create, L("Permission:Books.Create"));
        booksPermission.AddChild(VideoServicePermissions.Books.Edit, L("Permission:Books.Edit"));
        booksPermission.AddChild(VideoServicePermissions.Books.Delete, L("Permission:Books.Delete"));
        //Define your own permissions here. Example:
        //myGroup.AddPermission(VideoServicePermissions.MyPermission1, L("Permission:MyPermission1"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<VideoServiceResource>(name);
    }
}
