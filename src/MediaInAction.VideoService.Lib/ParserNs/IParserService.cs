using System.Threading.Tasks;
using MediaInAction.VideoService.Enums;
using MediaInAction.VideoService.ToBeMappedNs;

namespace MediaInAction.VideoService.ParserNs;

public interface IParserService
{
    Task<MediaType> GetMediaType(ParserDto input);
    Task<ParserDto> MapProcess(ToBeMappedDto toBeMappedDto);
}