using Tx360_Dashboard_API.Samples;
using Xunit;

namespace Tx360_Dashboard_API.EntityFrameworkCore.Applications;

[Collection(Tx360_Dashboard_APITestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<Tx360_Dashboard_APIEntityFrameworkCoreTestModule>
{

}
