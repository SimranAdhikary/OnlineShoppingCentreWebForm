using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OnlineShoppingCentreWebForm.Models
{
    public class Category: BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public bool IsFeatured { get; set; } = false;

        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }
}