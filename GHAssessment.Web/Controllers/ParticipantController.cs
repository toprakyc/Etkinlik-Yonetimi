using GHAssessment.Core.Entities;
using GHAssessment.Core.Services;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace GHAssessment.Web.Controllers;

public class ParticipantController : Controller
{
    private readonly IService<Participant> _participantService;

    public ParticipantController(IService<Participant> participantService)
    {
        _participantService = participantService;
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new Participant());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Participant participant)
    {
        if (ModelState.IsValid)
        {
            participant.FirstName = NormalizeName(participant.FirstName);
            participant.LastName = NormalizeName(participant.LastName);

            var allParticipants = await _participantService.GetAllAsync();
            if (allParticipants.Any(p => string.Equals(p.Email, participant.Email, System.StringComparison.OrdinalIgnoreCase)))
            {
                ModelState.AddModelError("Email", "Bu mail adresi sistemde kayıtlıdır.");
                return View(participant);
            }

            await _participantService.AddAsync(participant);
            return RedirectToAction("Index", "Event");
        }
        return View(participant);
    }

    [HttpGet]
    public async Task<IActionResult> GetByIdAjax(int id)
    {
        var participant = await _participantService.GetByIdAsync(id);
        if (participant == null) return NotFound();
        return Json(new { 
            id = participant.Id, 
            firstName = participant.FirstName, 
            lastName = participant.LastName, 
            email = participant.Email, 
            status = participant.Status 
        });
    }

    [HttpPost]
    public async Task<IActionResult> UpdateAjax([FromBody] Participant participant)
    {
        var existing = await _participantService.GetByIdAsync(participant.Id);
        if (existing == null) return Json(new { success = false, message = "Katılımcı bulunamadı." });

        existing.FirstName = NormalizeName(participant.FirstName);
        existing.LastName = NormalizeName(participant.LastName);
        existing.Email = participant.Email;
        existing.Status = participant.Status;

        await _participantService.UpdateAsync(existing);
        return Json(new { success = true, fullName = $"{existing.FirstName} {existing.LastName}" });
    }

    private static string NormalizeName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name)) return string.Empty;

        var textInfo = CultureInfo.GetCultureInfo("tr-TR").TextInfo;
        var lower = name.Trim().ToLowerInvariant();
        return textInfo.ToTitleCase(lower);
    }
}
