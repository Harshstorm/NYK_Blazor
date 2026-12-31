using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Models.Masters
{
    public class Colors: AuditableEntity
    {
        public Guid? Id { get; set; }

        public string? ColorCode { get; set; }

        public string? ColorName { get; set; }

        public string? Remarks { get; set; }

    }
}
