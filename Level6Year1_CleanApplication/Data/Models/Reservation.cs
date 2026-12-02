using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Level6Year1_CleanApplication.Data.Models
{
    public class Reservation
    {
        public int Id { get; set; }
        public string ReservedBy { get; set; } = string.Empty;
        public DateTime ReservedAt { get; set; }

        public int BookId { get; set; }
        public Book Book { get; set; } = null!;
    }
}
