using Tx360_Dashboard_API.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace Tx360_Dashboard_API.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class Tx360_Dashboard_APIController : AbpControllerBase
{
    protected Tx360_Dashboard_APIController()
    {
        LocalizationResource = typeof(Tx360_Dashboard_APIResource);
    }
}
