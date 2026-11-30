using GGA1C.Sync.Fonts;
using Xunit;

namespace GGA1C.Sync.EntityFrameworkCore.Applications;

[Collection(SyncTestConsts.CollectionDefinitionName)]
public class EfCoreFontsTests : FontsTests<SyncEntityFrameworkCoreTestModule>
{
}
