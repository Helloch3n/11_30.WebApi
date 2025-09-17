using _11_30.Application.Dtos;
using _11_30.Application.Interface;
using _11_30.WebApi.Dto;
using Microsoft.AspNetCore.Mvc;

namespace _11_30.WebApi.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class LxController : ControllerBase
    {
        private readonly ILxAppService _lxAppService;

        public LxController(ILxAppService lxAppService)
        {
            _lxAppService = lxAppService;
        }

        [HttpPost()]
        public async Task<ApiResponse> AutoAnswersAsync(LxAnswerDto lxAnswerDto)
        {
            try
            {
                var userName = lxAnswerDto.UserName;
                var passWord = lxAnswerDto.PassWord;
                var roundNum = lxAnswerDto.RoundNum;
                var questionNum = lxAnswerDto.QuestionNum;
                var questionBankId = lxAnswerDto.QuestionBankId;
                var xPath = lxAnswerDto.XPath;
                await _lxAppService.LxAutoAnswerAsync(userName, passWord, roundNum, questionNum, questionBankId, xPath);
                return ApiResponse.Success();
            }
            catch (Exception ex)
            {
                return ApiResponse.Fail(ex.Message);
            }

        }
    }
}
