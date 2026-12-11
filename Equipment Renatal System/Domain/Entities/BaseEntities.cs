using System;
using System.Collections.Generic;
using System.Text;

namespace Equipment_Renatal_System.Domain.Entities
{
    public  class BaseEntities
    {
        public Guid Id { get; init; } = Guid.NewGuid();
    }
}
