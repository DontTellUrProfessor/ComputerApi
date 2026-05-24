public interface IPcService
{
    Task<IEnumerable<PcListDto>> GetAllAsync();
    Task<PcComponentsDto?> GetByIdWithComponentsAsync(int id);
    Task<PcListDto> CreateAsync(PcRequestDto dto);
    Task<bool> UpdateAsync(int id, PcRequestDto dto);
    Task<bool> DeleteAsync(int id);
}