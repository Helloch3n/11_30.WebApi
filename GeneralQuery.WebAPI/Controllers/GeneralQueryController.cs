using GeneralQuery.Application.Dtos;
using GeneralQuery.Application.Interface;
using Microsoft.AspNetCore.Mvc;

namespace GeneralQuery.WebApi.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class GeneralQueryController : ControllerBase
    {
        private readonly IGeneralQueryAppService _gqAppService;

        public GeneralQueryController(IGeneralQueryAppService gqAppService)
        {
            _gqAppService = gqAppService;
        }

        [HttpPost]
        public async Task<ApiResponse<List<Dictionary<string, object>>>> ErpQueryAsync(ApiResponse<ErpQueryDto> apiResponse)
        {
            string columns = apiResponse.Data.Columns;
            string table = apiResponse.Data.Table;
            string orderby = apiResponse.Data.Orderby;
            string filter = apiResponse.Data.Filter;
            //调用ERP查询
            var dataList = await _gqAppService.ErpQueryAsync(columns, table, orderby, filter);
            //返回结果
            var response = new ApiResponse<List<Dictionary<string, object>>>() { Code = 200, Message = "", Data = dataList };
            return response;
        }
    }
}
