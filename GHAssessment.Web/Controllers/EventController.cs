using GHAssessment.Core.Entities;
using GHAssessment.Core.Services;
using GHAssessment.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace GHAssessment.Web.Controllers;

public class EventController : Controller
{
    private readonly IEventService _eventService;
    private readonly IService<Participant> _participantService;

    public EventController(IEventService eventService, IService<Participant> participantService)
    {
        _eventService = eventService;
        _participantService = participantService;
    }

    public async Task<IActionResult> Index(string? search)
    {
        var events = await _eventService.GetAllEventsAsync();

        if (!string.IsNullOrWhiteSpace(search))
        {
            events = events
                .Where(e => e.Title.StartsWith(search, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        ViewBag.Search = search;
        return View(events);
    }

    public async Task<IActionResult> Details(int id)
    {
        var evt = await _eventService.GetEventWithParticipantsAsync(id);
        if (evt == null) return NotFound();
        
        ViewBag.AllParticipants = await _participantService.GetAllAsync();
        return View(evt);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateEvent(int id, string title, DateTime date, string location, string details)
    {
        var evt = await _eventService.GetEventWithParticipantsAsync(id);
        if (evt == null) return Json(new { success = false, message = "Etkinlik bulunamadı." });

        if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(location) || string.IsNullOrWhiteSpace(details))
        {
            return Json(new { success = false, message = "Lütfen tüm etkinlik bilgilerini eksiksiz girin." });
        }

        if (date < System.DateTime.Now)
        {
            return Json(new { success = false, message = "Tarih geçmiş olamaz." });
        }

        evt.Title = title.Trim();
        evt.Date = date;
        evt.Location = location.Trim();
        evt.Details = details.Trim();

        await _eventService.UpdateAsync(evt);

        return Json(new
        {
            success = true,
            title = evt.Title,
            date = evt.Date.ToString("dd MMM yyyy HH:mm"),
            location = evt.Location,
            details = evt.Details
        });
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var participants = await _participantService.GetAllAsync();
        var model = new EventCreateViewModel
        {
            AvailableParticipants = participants.Select(p => new ParticipantSelectionItem
            {
                Id = p.Id,
                FullName = $"{p.FirstName} {p.LastName}",
                IsSelected = false
            }).ToList()
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EventCreateViewModel model)
    {
        if (model.Date < System.DateTime.Now)
        {
            ModelState.AddModelError("Date", "Girilen tarih geçmiş bir zamana ait olamaz. Lütfen gelecek bir tarih giriniz.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var newEvent = new Event
        {
            Title = model.Title,
            Date = model.Date,
            Location = model.Location,
            Details = model.Details,
            Participants = new List<Participant>()
        };

        var selectedIds = model.AvailableParticipants.Where(x => x.IsSelected).Select(x => x.Id).ToList();
        foreach (var id in selectedIds)
        {
            var p = await _participantService.GetByIdAsync(id);
            if(p != null) newEvent.Participants.Add(p);
        }

        await _eventService.AddAsync(newEvent);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> RemoveParticipant(int eventId, int participantId)
    {
        var evt = await _eventService.GetEventWithParticipantsAsync(eventId);
        if (evt == null) return Json(new { success = false, message = "Etkinlik bulunamadı." });

        var participant = evt.Participants.FirstOrDefault(p => p.Id == participantId);
        if (participant != null)
        {
            evt.Participants.Remove(participant);
            await _eventService.UpdateAsync(evt);
            return Json(new { success = true });
        }

        return Json(new { success = false, message = "Katılımcı zaten yok." });
    }

    [HttpPost]
    public async Task<IActionResult> AddParticipant(int eventId, int participantId)
    {
         var evt = await _eventService.GetEventWithParticipantsAsync(eventId);
         if (evt == null) return Json(new { success = false, message = "Etkinlik bulunamadı." });

         if (evt.Participants.Any(p => p.Id == participantId))
         {
             return Json(new { success = false, message = "Katılımcı zaten etkinliğe kayıtlı." });
         }

         var p = await _participantService.GetByIdAsync(participantId);
         if(p == null) return Json(new { success = false, message = "Katılımcı bulunamadı." });

         evt.Participants.Add(p);
         await _eventService.UpdateAsync(evt);

         return Json(new { success = true, participantName = $"{p.FirstName} {p.LastName}", pId = p.Id, email = p.Email });
    }
}
