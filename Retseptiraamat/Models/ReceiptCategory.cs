using System;
using System.Collections.Generic;
using System.Text;

namespace Retseptiraamat.Models
{
    public class ReceiptCategory : List<Retsept>
    {
        public string Title { get; set; }
        public ReceiptCategory(string name, IEnumerable<Retsept> items) : base(items)
        {
            Title = name;
        }
    }
}
