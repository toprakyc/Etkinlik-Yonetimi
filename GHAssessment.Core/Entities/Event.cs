using System;
using System.Collections.Generic;

namespace GHAssessment.Core.Entities;

public class Event : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string Location { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;

    public ICollection<Participant> Participants { get; set; } = new List<Participant>();
}
