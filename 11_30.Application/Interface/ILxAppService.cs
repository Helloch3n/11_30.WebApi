using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11_30.Application.Interface
{
    public interface ILxAppService
    {
        public Task LxAutoAnswerAsync(string userName, string passWord, int roundNum, int questionNum, Guid questionBankId, string xPath);
    }
}
