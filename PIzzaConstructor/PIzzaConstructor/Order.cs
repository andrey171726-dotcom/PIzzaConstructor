using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PIzzaConstructor
{
    public class Order
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? ScheduledTime { get; set; }
        public string Comment { get; set; }

        public decimal TotalPrice => Items.Sum(i => i.Price);
    }
}
