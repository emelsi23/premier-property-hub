using Microsoft.AspNetCore.Hosting;

namespace ApartamentosRenta.Services;

/// <summary>
/// User uploads (agents, properties, furniture). On Render, set UPLOADS_ROOT to a persistent disk mount
/// so deploys do not erase files (default is wwwroot/uploads inside the container).
/// </summary>
public sealed class UploadStoragePaths(IWebHostEnvironment environment)
{
    public string RootDirectory
    {
        get
        {
            var configured = Environment.GetEnvironmentVariable("UPLOADS_ROOT")?.Trim();
            if (!string.IsNullOrEmpty(configured))
            {
                return configured;
            }

            return Path.Combine(environment.WebRootPath, "uploads");
        }
    }

    public bool UsesPersistentRoot =>
        !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("UPLOADS_ROOT"));

    public string AgentsDirectory => Path.Combine(RootDirectory, "agents");

    public string PropertiesDirectory => Path.Combine(RootDirectory, "properties");

    public string FurnitureDirectory => Path.Combine(RootDirectory, "furniture");
}