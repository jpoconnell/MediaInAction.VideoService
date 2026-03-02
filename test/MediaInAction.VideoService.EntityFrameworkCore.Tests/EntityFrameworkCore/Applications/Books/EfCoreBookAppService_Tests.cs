using MediaInAction.VideoService.Books;
using Xunit;

namespace MediaInAction.VideoService.EntityFrameworkCore.Applications.Books;

[Collection(VideoServiceTestConsts.CollectionDefinitionName)]
public class EfCoreBookAppService_Tests : BookAppService_Tests<VideoServiceEntityFrameworkCoreTestModule>
{

}