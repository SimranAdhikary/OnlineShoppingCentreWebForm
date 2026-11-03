using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OnlineShoppingCentreWebForm.Models
{
    public class ErrorViewModel
    {
        public string RequestId { get; set; } = string.Empty;

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}