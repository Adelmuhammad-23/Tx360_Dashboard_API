using System;
using System.Collections.Generic;
using System.Text;
using Tx360_Dashboard_API.Localization;
using Volo.Abp.Application.Services;

namespace Tx360_Dashboard_API;

/* Inherit your application services from this class.
 */
public abstract class Tx360_Dashboard_APIAppService : ApplicationService
{
    protected Tx360_Dashboard_APIAppService()
    {
        LocalizationResource = typeof(Tx360_Dashboard_APIResource);
    }
}
