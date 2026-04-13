using GHAssessment.Core.Entities;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System;

namespace GHAssessment.Web.Models;

public class EventCreateViewModel
{
    [Required(ErrorMessage = "Başlık zorunludur.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tarih zorunludur.")]
    public DateTime Date { get; set; } = DateTime.Now;

    [Required(ErrorMessage = "Yer bilgisi zorunludur.")]
    public string Location { get; set; } = string.Empty;

    [Required(ErrorMessage = "Detaylar zorunludur.")]
    public string Details { get; set; } = string.Empty;

    public List<ParticipantSelectionItem> AvailableParticipants { get; set; } = new List<ParticipantSelectionItem>();
}

public class ParticipantSelectionItem
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public bool IsSelected { get; set; }
}
