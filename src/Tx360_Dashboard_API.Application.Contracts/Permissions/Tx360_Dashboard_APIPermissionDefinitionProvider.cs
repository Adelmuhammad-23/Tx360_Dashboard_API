using Tx360_Dashboard_API.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace Tx360_Dashboard_API.Permissions;

public class Tx360_Dashboard_APIPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(Tx360_Dashboard_APIPermissions.GroupName);
        //Define your own permissions here. Example:
        //myGroup.AddPermission(Tx360_Dashboard_APIPermissions.MyPermission1, L("Permission:MyPermission1"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<Tx360_Dashboard_APIResource>(name);
    }
}
