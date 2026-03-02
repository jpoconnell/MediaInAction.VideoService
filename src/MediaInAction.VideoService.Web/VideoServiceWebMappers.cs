using Riok.Mapperly.Abstractions;
using Volo.Abp.Mapperly;
using MediaInAction.VideoService.Books;

namespace MediaInAction.VideoService.Web;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class VideoServiceWebMappers : MapperBase<BookDto, CreateUpdateBookDto>
{
    public override partial CreateUpdateBookDto Map(BookDto source);

    public override partial void Map(BookDto source, CreateUpdateBookDto destination);
}
