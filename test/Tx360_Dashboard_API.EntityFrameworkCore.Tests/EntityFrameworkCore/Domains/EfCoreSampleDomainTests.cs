using Tx360_Dashboard_API.Samples;
using Xunit;

namespace Tx360_Dashboard_API.EntityFrameworkCore.Domains;

[Collection(Tx360_Dashboard_APITestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<Tx360_Dashboard_APIEntityFrameworkCoreTestModule>
{

}
