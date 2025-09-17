using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeneralQuery.Application.Dtos
{
    public class GeneralQueryActionDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public Guid GeneralQueryTypeId { get; set; }
    }
}
