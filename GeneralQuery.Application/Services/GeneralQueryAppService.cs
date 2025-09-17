using GeneralQuery.Application.Dtos;
using GeneralQuery.Application.Interface;
using GeneralQuery.Domain;
using GeneralQuery.Domain.Repositories;
using GeneralQuery.Infrastructure.External.SOA;

namespace GeneralQuery.Application.Services
{
    public class GeneralQueryAppService : IGeneralQueryAppService
    {
        private readonly IGeneralQueryTypeRepository _queryTypeRep;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IErpService _erpService;


        public GeneralQueryAppService(IGeneralQueryTypeRepository generalQueryTypeRepository, IUnitOfWork unitOfWork, IErpService erpService)
        {
            _queryTypeRep = generalQueryTypeRepository;
            _unitOfWork = unitOfWork;
            _erpService = erpService;
        }

        public async Task AddAction(GeneralQueryActionDto generalQueryActionDto)
        {
            var dbQueryType = await _queryTypeRep.GetByIdAsync(generalQueryActionDto.GeneralQueryTypeId);
            dbQueryType.AddAction(generalQueryActionDto.Name, generalQueryActionDto.Description);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task AddField(GeneralQueryFieldDto generalQueryFieldDto)
        {
            var dbAction = await _queryTypeRep.GetActionByIdAsync(generalQueryFieldDto.GeneralQueryActionId);
            dbAction.AddField(generalQueryFieldDto.Name, generalQueryFieldDto.Description);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<List<GeneralQueryActionDto>> GetActionByTypeIdAsync(Guid typeId)
        {
            var dbQueryAction = await _queryTypeRep.GetActionsByTypeIdAsync(typeId);
            var dtoQueryAction = dbQueryAction.Select(o => new GeneralQueryActionDto
            {
                Id = o.Id,
                Name = o.Name,
                Description = o.Description,
                GeneralQueryTypeId = o.GeneralQueryTypeId

            }).ToList();
            return dtoQueryAction;
        }

        public async Task<List<GeneralQueryTypeDto>> GetAllTypeAsync()
        {
            var dbQueryTypes = await _queryTypeRep.GetAllAsync();
            var dtoQueryTypes = dbQueryTypes.Select(e => new GeneralQueryTypeDto
            {
                Id = e.Id,
                Name = e.Name,
                Url = e.Url,
            }).ToList();
            return dtoQueryTypes;
        }

        public async Task<List<GeneralQueryFieldDto>> GetFieldByActionIdAsync(Guid actionId)
        {
            var dbQueryField = await _queryTypeRep.GetFieldsByActionIdAsync(actionId);
            var dtoQueryField = dbQueryField.Select(o => new GeneralQueryFieldDto
            {
                id = o.Id,
                Name = o.Name,
                Description = o.Description,
                GeneralQueryActionId = o.GeneralQueryActionId

            }).ToList();
            return dtoQueryField;
        }
        public async Task<List<Dictionary<string, object>>> ErpQueryAsync(string columns, string table, string orderby, string filter)
        {
            //调用ERP中间表
            var result = await _erpService.GetDataFromErpAsync(columns, table, filter, orderby);
            //XML转List<Dictionary<string, object>>
            List<Dictionary<string, object>> dataList = await _erpService.XmlToListDic(result);
            return dataList;
        }

    }
}
