using Riok.Mapperly.Abstractions;
using Volo.Abp.Mapperly;
using MediaInAction.VideoService.SeriesNs;
using MediaInAction.VideoService.SeriesNs.Dtos;

namespace MediaInAction.VideoService;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class VideoServiceBookToBookDtoMapper : MapperBase<Series, SeriesDto>
{
    public override partial SeriesDto Map(Series source);

    public override partial void Map(Series source, SeriesDto destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class VideoServiceCreateUpdateBookDtoToBookMapper : MapperBase<CreateUpdateSeriesDto, Series>
{
    public override partial Series Map(CreateUpdateSeriesDto source);

    public override partial void Map(CreateUpdateSeriesDto source, Series destination);
}
