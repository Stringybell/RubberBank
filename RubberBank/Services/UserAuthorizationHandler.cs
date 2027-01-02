namespace RubberBank.Services;

public class UserAuthorizationHandler (ILogger<UserAuthorizationHandler> logger,RubberBankDatabaseHandler databaseHandler)
{
    public async Task<bool> IsAuthorized(
        long? telegramUserId,
        int mLvl = 4,
        CancellationToken cancellationToken = default )
    {
        if (telegramUserId is null)
        {
            logger.LogError("TelegramUserID is null");
            return false;
        }
        var authorized = await databaseHandler.UserAuthorization( 
            telegramUserId.Value ,mLvl: 4,dbType: RubberBankDatabaseType.Users, cancellationToken: cancellationToken
            ) ;

        if (!authorized)
        {
            logger.LogWarning("Unauthorized access attempt from ID: {UserId} (required level >= {mLvl})",
                telegramUserId.Value, mLvl);
        }
        return authorized;
    }
    
}

