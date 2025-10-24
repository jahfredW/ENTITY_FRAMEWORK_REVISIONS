using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityFrameworkCore.Domain
{
    public class Coach : BaseDomainModel
    {
        public int Id { get; set; } //PRIMARY KEY 
        public int Name { get; set; } //VARCHAR - NON NULLABLE IN DB
    }
}
