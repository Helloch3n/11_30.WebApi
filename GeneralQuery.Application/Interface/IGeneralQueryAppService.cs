using GeneralQuery.Application.Dtos;

namespace GeneralQuery.Application.Interface
{
    public interface IGeneralQueryAppService
    {
        public Task<List<GeneralQueryTypeDto>> GetAllTypeAsync();
        public Task<List<GeneralQueryActionDto>> GetActionByTypeIdAsync(Guid typeId);
        public Task AddAction(GeneralQueryActionDto generalQueryActionDto);
        public Task<List<GeneralQueryFieldDto>> GetFieldByActionIdAsync(Guid actionId);
        public Task AddField(GeneralQueryFieldDto generalQueryFieldDto);
        public Task<List<Dictionary<string, object>>> ErpQueryAsync(string columns, string table, string orderby, string filter);
    }
}
