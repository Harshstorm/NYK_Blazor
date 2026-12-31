using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Models.Masters
{
    public class ShippingLine : AuditableEntity
    {

        public string? ShippingLineName { get; set; }
        public string? ShortName { get; set; }
        public string? Remarks { get; set; }
    }

}

