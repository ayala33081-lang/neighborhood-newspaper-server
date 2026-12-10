using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeighborhoodNewspaper.DTO;

public class NotificationUpdateDto
{
    public bool IsRead { get; set; }
    public DateTime? EmailSentAt { get; set; }
}