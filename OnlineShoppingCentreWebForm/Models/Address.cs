using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OnlineShoppingCentreWebForm.Models
{
    public class Address : BaseEntity
    {
        public string UserId { get; set; }
        public string Street { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string ZipCode { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;

        public virtual ApplicationUser User { get; set; } = null;
        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}