namespace ApartamentosRenta.Models;

public class AgenteFoto
{
    public int AgenteId { get; set; }

    public byte[] Data { get; set; } = [];

    public string ContentType { get; set; } = "image/jpeg";

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public Agente Agente { get; set; } = null!;
}