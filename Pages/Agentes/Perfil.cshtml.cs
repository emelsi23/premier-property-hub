using ApartamentosRenta.Data;
using ApartamentosRenta.Models;
using ApartamentosRenta.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ApartamentosRenta.Pages.Agentes;

public class PerfilModel(AppDbContext context) : PageModel
{
    public Models.Agente PerfilAgente { get; private set; } = null!;

    public string WhatsAppUrl { get; private set; } = string.Empty;

    public bool HasWhatsAppContact { get; private set; }

    public string PerfilUrl { get; private set; } = string.Empty;

    public IReadOnlyList<string> AreasList { get; private set; } = [];

    public IReadOnlyList<string> IdiomasList { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync(string slug)
    {
        if (string.Equals(slug, "rosaura-esteban-vergara", StringComparison.OrdinalIgnoreCase))
        {
            return RedirectPermanent("/agente/flor-alicia-leon");
        }

        var agente = await context.Agentes
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Slug == slug && a.Activo);

        if (agente is null)
        {
            return NotFound();
        }

        PerfilAgente = agente;
        PerfilUrl = $"{Request.Scheme}://{Request.Host}/agente/{agente.Slug}";
        var contactMessage = UiText.T("Agent.WaMessage", agente.NombreCompleto, PerfilUrl);
        WhatsAppUrl = WhatsAppLinkHelper.BuildAgentContactUrl(
            agente.WhatsAppNumber,
            agente.Telefono,
            contactMessage) ?? string.Empty;
        HasWhatsAppContact = WhatsAppUrl.Length > 0;

        AreasList = SplitCsv(agente.AreasServicio);
        IdiomasList = SplitCsv(agente.Idiomas);
        return Page();
    }

    public static IReadOnlyList<string> SplitCsv(string value) =>
        string.IsNullOrWhiteSpace(value)
            ? []
            : value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    public static string FormatResponseTime(decimal hours) =>
        hours < 1m
            ? UiText.T("Agent.Minutes", Math.Round(hours * 60))
            : hours == 1m
                ? UiText.T("Agent.Hour")
                : UiText.T("Agent.Hours", hours.ToString("0.#"));
}
