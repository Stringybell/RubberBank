using System.Data;
using RubberBank.Services;

namespace Rubberbank.Services;

public class UserAuthorizationHandler (ILogger<TelegramMessageHandler> logger,RubberBankDatabaseHandler databaseHandler)
{
    public async Task<bool> IsAuthorized(
        long? TelegramUserID,
        int mLvl = 4,
        CancellationToken cancellationToken = default )
    {
        if (TelegramUserID is null)
        {
            logger.LogError("TelegramUserID is null");
            return false;
        }
        var authorized = await databaseHandler.UserAuthorization( 
            TelegramUserID.Value, mLvl: 4,dbType: RubberBankDatabaseType.Users, cancellationToken: cancellationToken
            ) ;

        if (!authorized)
        {
            logger.LogWarning("Unauthorized access attempt from ID: {UserId} (required level >= {mLvl})",
                TelegramUserID.Value, mLvl);
        }
        return authorized;
    }
    
}

