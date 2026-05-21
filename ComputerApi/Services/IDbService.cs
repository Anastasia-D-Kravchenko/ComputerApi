using ComputerApi.DTOs;

namespace ComputerApi.Services;

public interface IDbService
{
    Task<IEnumerable<PcListDto>> GetAllPcsAsync();
    Task<PcWithComponentsDto> GetPcWithComponentsByIdAsync(int id);
    Task<PcListDto> AddPcAsync(CreatePcDto dto);
    Task UpdatePcAsync(int id, UpdatePcDto dto);
    Task RemovePcByIdAsync(int id);
}
