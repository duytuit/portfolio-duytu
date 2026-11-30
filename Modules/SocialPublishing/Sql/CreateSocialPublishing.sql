IF OBJECT_ID(N'[dbo].[SocialPlatforms]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[SocialPlatforms] (
        [Id] int NOT NULL IDENTITY,
        [PlatformName] nvarchar(80) NOT NULL,
        [PlatformType] nvarchar(40) NOT NULL,
        [ApiBaseUrl] nvarchar(500) NOT NULL,
        [ClientId] nvarchar(256) NOT NULL,
        [RedirectUri] nvarchar(500) NOT NULL,
        [SupportedCapabilities] nvarchar(256) NOT NULL,
        [MaxVideoDuration] int NULL,
        [MaxFileSize] bigint NULL,
        [SupportedAspectRatios] nvarchar(256) NOT NULL,
        [SupportedVideoFormats] nvarchar(256) NOT NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_SocialPlatforms] PRIMARY KEY ([Id]),
        CONSTRAINT [IX_SocialPlatforms_PlatformType] UNIQUE ([PlatformType])
    );
END;

IF OBJECT_ID(N'[dbo].[SocialAccounts]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[SocialAccounts] (
        [Id] int NOT NULL IDENTITY,
        [PlatformId] int NOT NULL,
        [AccountName] nvarchar(100) NOT NULL,
        [Username] nvarchar(100) NOT NULL,
        [ExternalAccountId] nvarchar(128) NOT NULL,
        [ProfileImage] nvarchar(500) NOT NULL,
        [AccountType] nvarchar(40) NOT NULL,
        [PageId] nvarchar(128) NOT NULL,
        [ChannelId] nvarchar(128) NOT NULL,
        [ConnectionType] nvarchar(40) NOT NULL,
        [GrantedScopes] nvarchar(2000) NOT NULL,
        [BrowserProfileId] nvarchar(128) NOT NULL,
        [DailyPostLimit] int NOT NULL,
        [MaxConcurrentJobs] int NOT NULL,
        [Priority] int NOT NULL,
        [IsActive] bit NOT NULL,
        [LoginStatus] nvarchar(40) NOT NULL,
        [LastPublishedAt] datetimeoffset NULL,
        [LastError] nvarchar(1000) NULL,
        CONSTRAINT [PK_SocialAccounts] PRIMARY KEY ([Id]),
        CONSTRAINT [IX_SocialAccounts_PlatformId_Username] UNIQUE ([PlatformId], [Username])
    );
END;

IF OBJECT_ID(N'[dbo].[SocialAccountTokens]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[SocialAccountTokens] (
        [AccountId] int NOT NULL,
        [ProtectedAccessToken] nvarchar(max) NOT NULL,
        [ProtectedRefreshToken] nvarchar(max) NULL,
        [TokenExpiresAt] datetimeoffset NULL,
        CONSTRAINT [PK_SocialAccountTokens] PRIMARY KEY ([AccountId])
    );
END;

IF OBJECT_ID(N'[dbo].[SocialAccountGroups]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[SocialAccountGroups] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(100) NOT NULL,
        CONSTRAINT [PK_SocialAccountGroups] PRIMARY KEY ([Id])
    );
END;

IF OBJECT_ID(N'[dbo].[SocialAccountGroupMembers]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[SocialAccountGroupMembers] (
        [GroupId] int NOT NULL,
        [AccountId] int NOT NULL,
        CONSTRAINT [PK_SocialAccountGroupMembers] PRIMARY KEY ([GroupId], [AccountId])
    );
END;

IF OBJECT_ID(N'[dbo].[PublishingPresets]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[PublishingPresets] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(100) NOT NULL,
        [GroupId] int NULL,
        [AutoPublish] bit NOT NULL,
        [Timing] int NOT NULL,
        [RequireApproval] bit NOT NULL,
        [DailyPostLimit] int NOT NULL,
        [MinimumIntervalMinutes] int NOT NULL,
        [WindowStart] time NULL,
        [WindowEnd] time NULL,
        [TimeZone] nvarchar(128) NOT NULL,
        [RetryLimit] int NOT NULL,
        [Privacy] nvarchar(40) NOT NULL,
        [CommercialDisclosure] bit NOT NULL,
        [AIContentDisclosure] bit NOT NULL,
        [CollectAnalytics] bit NOT NULL,
        [CaptionOverridesJson] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_PublishingPresets] PRIMARY KEY ([Id])
    );
END;

IF OBJECT_ID(N'[dbo].[PublishingPresetAccounts]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[PublishingPresetAccounts] (
        [PresetId] int NOT NULL,
        [AccountId] int NOT NULL,
        CONSTRAINT [PK_PublishingPresetAccounts] PRIMARY KEY ([PresetId], [AccountId])
    );
END;

INSERT INTO [dbo].[SocialPlatforms] (
    [PlatformName], [PlatformType], [ApiBaseUrl], [ClientId], [RedirectUri],
    [SupportedCapabilities], [SupportedAspectRatios], [SupportedVideoFormats], [IsActive]
)
SELECT [Name], [Type], N'', N'', N'', N'Manual', N'', N'', 1
FROM (VALUES
    (N'TikTok', N'tiktok'),
    (N'Facebook Reels', N'facebook-reels'),
    (N'Facebook Fanpage', N'facebook-page'),
    (N'YouTube Shorts', N'youtube'),
    (N'Instagram Reels', N'instagram'),
    (N'Threads', N'threads'),
    (N'X', N'x')
) AS seed ([Name], [Type])
WHERE NOT EXISTS (
    SELECT 1 FROM [dbo].[SocialPlatforms] AS platform WITH (UPDLOCK, HOLDLOCK)
    WHERE platform.[PlatformType] = seed.[Type]
);
