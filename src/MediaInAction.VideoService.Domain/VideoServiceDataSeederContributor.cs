using System;
using System.Threading.Tasks;
using MediaInAction.VideoService.Enums;
using MediaInAction.VideoService.SeriesNs;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;

namespace MediaInAction.VideoService;

public class VideoServiceDataSeederContributor
    : IDataSeedContributor, ITransientDependency
{
    private readonly IRepository<Series, Guid> _seriesRepository;

    public VideoServiceDataSeederContributor(IRepository<Series, Guid> seriesRepository)
    {
        _seriesRepository = seriesRepository;
    }

    public async Task SeedAsync(DataSeedContext context)
    {
        if (await _seriesRepository.GetCountAsync() <= 0)
        {
            await _seriesRepository.InsertAsync(
                new Series
                {
                    Name = "1984",
                    FirstAiredYear = 1984,
                    MediaStatus = MediaStatus.New,
                },
                autoSave: true
            );

            await _seriesRepository.InsertAsync(
                new Series
                {
                    Name = "The Hitchhiker's Guide to the Galaxy",
                    MediaStatus = MediaStatus.New,
                },
                autoSave: true
            );
        }
    }
}