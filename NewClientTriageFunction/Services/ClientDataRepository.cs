using Microsoft.Extensions.Logging;
using NewClientTriageFunction.Data;

namespace NewClientTriageFunction.Services;

public class ClientDataRepository(TriageDbContext? db, ILogger<ClientDataRepository> logger)
{
    public async Task SaveAsync(ClientData record)
    {
        if (db is null)
        {
            logger.LogWarning("No database configured — skipping save.");
            return;
        }

        db.ClientData.Add(record);
        await db.SaveChangesAsync();
    }
}
