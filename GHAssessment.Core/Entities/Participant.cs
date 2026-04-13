using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GHAssessment.Core.Entities;

public class Participant : BaseEntity
{
    [Required(ErrorMessage = "Lütfen isim giriniz.")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Lütfen soyisim giriniz.")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "E-posta alanı zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    public string Email { get; set; } = string.Empty;

    public bool Status { get; set; }
    
    public ICollection<Event> Events { get; set; } = new List<Event>();
}
