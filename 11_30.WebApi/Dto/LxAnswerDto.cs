namespace _11_30.WebApi.Dto
{
    public record LxAnswerDto(string UserName, string PassWord, int RoundNum, int QuestionNum, Guid QuestionBankId, string XPath);

}
