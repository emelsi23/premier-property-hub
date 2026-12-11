using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using ApartamentosRenta.Data;
using ApartamentosRenta.Models;
using ApartamentosRenta.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ApartamentosRenta.Pages.Property;

public class StampsModel(AppDbContext context) : PageModel
{
    private static readonly Regex DataUrlPattern = new(
        @"^data:(image/(?:png|jpeg|webp));base64,(.+)$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public Propiedad Propiedad { get; private set; } = null!;
    public string RenderedTitle { get; private set; } = string.Empty;
    public string RenderedSubtitle { get; private set; } = string.Empty;
    public string RenderedNoticeHtml { get; private set; } = string.Empty;
    public string RenderedBodyHtml { get; private set; } = string.Empty;

    public async Task<IActionResult> OnGetAsync(string slug)
    {
        var propiedad = await LoadPropiedadAsync(slug);
        if (propiedad is null)
        {
            return NotFound();
        }

        ApplyRendered(propiedad);
        return Page();
    }

    public async Task<IActionResult> OnPostSubmitAsync(string slug, [FromBody] StampSealSubmitRequest request)
    {
        if (Request.Headers.XRequestedWith != "XMLHttpRequest")
        {
            return BadRequest();
        }

        var propiedad = await LoadPropiedadAsync(slug);
        if (propiedad is null)
        {
            return NotFound(new { success = false, message = UiText.T("Contract.ErrNotFound") });
        }

        if (string.IsNullOrWhiteSpace(request.ClientName))
        {
            return BadRequest(new { success = false, message = UiText.T("Contract.ErrNameRequired") });
        }

        if (string.IsNullOrWhiteSpace(request.ClientEmail) || !new EmailAddressAttribute().IsValid(request.ClientEmail))
        {
            return BadRequest(new { success = false, message = UiText.T("Contract.ErrEmailInvalid") });
        }

        var action = request.Action?.Trim().ToLowerInvariant();
        if (action is not ("sign" or "changes"))
        {
            return BadRequest(new { success = false, message = UiText.T("Contract.ErrChooseAction") });
        }

        if (!StampSealSettings.TryParseOption(request.PurchaseOption, out var purchaseOption))
        {
            return BadRequest(new { success = false, message = UiText.T("Stamps.ErrSelect") });
        }

        var selectedAmount = StampSealSettings.GetAmount(propiedad, purchaseOption);
        byte[]? signatureBytes = null;
        string? signatureContentType = null;
        var proposedChanges = string.IsNullOrWhiteSpace(request.ProposedChanges)
            ? null
            : request.ProposedChanges.Trim();

        if (action == "sign")
        {
            if (string.IsNullOrWhiteSpace(request.SignatureDataUrl))
            {
                return BadRequest(new { success = false, message = UiText.T("Contract.ErrDraw") });
            }

            var match = DataUrlPattern.Match(request.SignatureDataUrl);
            if (!match.Success)
            {
                return BadRequest(new { success = false, message = UiText.T("Contract.ErrSignatureInvalid") });
            }

            signatureContentType = match.Groups[1].Value;
            try
            {
                signatureBytes = Convert.FromBase64String(match.Groups[2].Value);
            }
            catch
            {
                return BadRequest(new { success = false, message = UiText.T("Contract.ErrSignatureInvalid") });
            }

            if (signatureBytes.Length > 512 * 1024)
            {
                return BadRequest(new { success = false, message = UiText.T("Contract.ErrSignatureLarge") });
            }
        }
        else if (string.IsNullOrWhiteSpace(proposedChanges))
        {
            return BadRequest(new { success = false, message = UiText.T("Contract.ErrDescribe") });
        }

        var submission = new StampSealSubmission
        {
            PropiedadId = propiedad.Id,
            ClientName = request.ClientName.Trim(),
            ClientEmail = request.ClientEmail.Trim(),
            ClientPhone = string.IsNullOrWhiteSpace(request.ClientPhone) ? null : request.ClientPhone.Trim(),
            SubmissionType = action == "sign"
                ? ContractSubmissionType.Signature
                : ContractSubmissionType.ChangeRequest,
            PurchaseOption = purchaseOption,
            SelectedAmount = selectedAmount,
            SignatureImageData = signatureBytes,
            SignatureImageContentType = signatureContentType,
            ProposedChanges = proposedChanges,
            SubmittedAt = DateTime.UtcNow
        };
        context.StampSealSubmissions.Add(submission);
        await context.SaveChangesAsync();

        return new JsonResult(new
        {
            success = true,
            message = action == "sign"
                ? UiText.T("Contract.MsgSignatureOk")
                : UiText.T("Contract.MsgChangesOk")
        });
    }

    private void ApplyRendered(Propiedad propiedad)
    {
        Propiedad = propiedad;
        var (title, subtitle, noticeHtml, bodyHtml) =
            StampSealContractDefaults.ResolveForPublic(propiedad.StampSealContract);

        RenderedTitle = StampSealTemplateRenderer.Render(title, propiedad);
        RenderedSubtitle = StampSealTemplateRenderer.Render(subtitle, propiedad);
        RenderedNoticeHtml = StampSealTemplateRenderer.Render(noticeHtml, propiedad);
        RenderedBodyHtml = StampSealContractDynamicEnricher.Enrich(
            StampSealTemplateRenderer.Render(bodyHtml, propiedad),
            propiedad);
        ViewData["Title"] = RenderedTitle;
    }

    private Task<Propiedad?> LoadPropiedadAsync(string slug) =>
        context.Propiedades
            .Include(p => p.StampSealContract)
            .FirstOrDefaultAsync(p => p.Slug == slug && p.Disponible);
}

public class StampSealSubmitRequest
{
    public string ClientName { get; set; } = string.Empty;
    public string ClientEmail { get; set; } = string.Empty;
    public string? ClientPhone { get; set; }
    public string? Action { get; set; }
    public string? PurchaseOption { get; set; }
    public string? SignatureDataUrl { get; set; }
    public string? ProposedChanges { get; set; }
}
