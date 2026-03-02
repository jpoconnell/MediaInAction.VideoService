using Microsoft.AspNetCore.Builder;
using MediaInAction.VideoService;
using Volo.Abp.AspNetCore.TestBase;

var builder = WebApplication.CreateBuilder();
builder.Environment.ContentRootPath = GetWebProjectContentRootPathHelper.Get("MediaInAction.VideoService.Web.csproj"); 
await builder.RunAbpModuleAsync<VideoServiceWebTestModule>(applicationName: "MediaInAction.VideoService.Web");

public partial class Program
{
}
