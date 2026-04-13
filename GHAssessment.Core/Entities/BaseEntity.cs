using System.ComponentModel.DataAnnotations;

namespace GHAssessment.Core.Entities;

public abstract class BaseEntity
{
    [Key]
    public int Id { get; set; }
}
