using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11_30.Application.Dtos
{
    public record EJiaDto(string PassWord, string UserName, DateTime StartDate, DateTime EndDate, string NewsType)
    {
    }
}
