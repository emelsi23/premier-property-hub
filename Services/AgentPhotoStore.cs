using ApartamentosRenta.Data;
using ApartamentosRenta.Models;
using Microsoft.EntityFrameworkCore;

namespace ApartamentosRenta.Services;

public static class AgentPhotoStore
{
    public static async Task SaveAsync(AppDbContext context, int agentId, byte[] data, string contentType)
    {
        var row = await context.AgenteFotos.FirstOrDefaultAsync(f => f.AgenteId == agentId);
        if (row is null)
        {
            context.AgenteFotos.Add(new AgenteFoto
            {
                AgenteId = agentId,
                Data = data,
                ContentType = contentType,
                UpdatedAt = DateTime.UtcNow
            });
        }
        else
        {
            row.Data = data;
            row.ContentType = contentType;
            row.UpdatedAt = DateTime.UtcNow;
        }
    }
}