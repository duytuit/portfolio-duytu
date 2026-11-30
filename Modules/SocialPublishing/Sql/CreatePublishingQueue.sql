SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    IF OBJECT_ID(N'[social].[SocialAccounts]', N'U') IS NULL
        THROW 50001, 'Install the Social Publishing platform and account tables first.', 1;

    IF OBJECT_ID(N'[social].[PublishingVideos]', N'U') IS NULL
    BEGIN
        CREATE TABLE [social].[PublishingVideos] (
            [Id] uniqueidentifier NOT NULL,
            [Title] nvarchar(150) NOT NULL,
            [Sha256] nvarchar(64) NOT NULL,
            [FileSize] bigint NOT NULL,
            [CreatedAt] datetimeoffset NOT NULL,
            CONSTRAINT [PK_PublishingVideos] PRIMARY KEY ([Id]),
            CONSTRAINT [IX_PublishingVideos_Sha256] UNIQUE ([Sha256])
        );
    END;

    IF OBJECT_ID(N'[social].[PublishingJobs]', N'U') IS NULL
    BEGIN
        CREATE TABLE [social].[PublishingJobs] (
            [Id] bigint IDENTITY(1, 1) NOT NULL,
            [VideoId] uniqueidentifier NOT NULL,
            [AccountId] int NOT NULL,
            [PlatformId] int NOT NULL,
            [PresetId] int NULL,
            [Caption] nvarchar(max) NOT NULL,
            [ScheduledAt] datetimeoffset NOT NULL,
            [Status] int NOT NULL,
            [PublishedAt] datetimeoffset NULL,
            [PostUrl] nvarchar(1000) NULL,
            [Version] rowversion NOT NULL,
            CONSTRAINT [PK_PublishingJobs] PRIMARY KEY ([Id]),
            CONSTRAINT [IX_PublishingJobs_VideoId_AccountId] UNIQUE ([VideoId], [AccountId])
        );

        CREATE INDEX [IX_PublishingJobs_Status_ScheduledAt] ON [social].[PublishingJobs] ([Status], [ScheduledAt]);
        CREATE INDEX [IX_PublishingJobs_ScheduledAt] ON [social].[PublishingJobs] ([ScheduledAt]);
        CREATE INDEX [IX_PublishingJobs_PlatformId] ON [social].[PublishingJobs] ([PlatformId]);
        CREATE INDEX [IX_PublishingJobs_AccountId] ON [social].[PublishingJobs] ([AccountId]);
    END;

    IF OBJECT_ID(N'[social].[SocialAnalyticsSnapshots]', N'U') IS NULL
    BEGIN
        CREATE TABLE [social].[SocialAnalyticsSnapshots] (
            [Id] bigint IDENTITY(1, 1) NOT NULL,
            [JobId] bigint NOT NULL,
            [CapturedAt] datetimeoffset NOT NULL,
            [Source] nvarchar(250) NOT NULL,
            [Views] bigint NULL,
            [Likes] bigint NULL,
            [Comments] bigint NULL,
            [Shares] bigint NULL,
            [Saves] bigint NULL,
            [Clicks] bigint NULL,
            [Orders] bigint NULL,
            CONSTRAINT [PK_SocialAnalyticsSnapshots] PRIMARY KEY ([Id])
        );
        CREATE INDEX [IX_SocialAnalyticsSnapshots_JobId_CapturedAt]
            ON [social].[SocialAnalyticsSnapshots] ([JobId], [CapturedAt]);
    END;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
