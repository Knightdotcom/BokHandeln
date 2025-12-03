using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BokHandeln.Model
{
    public partial class Publisher
    {
        public int PublisherId { get; set; }

        public string PublisherName { get; set; } = null!;

        public string Country { get; set; } = null!;

        public virtual ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
