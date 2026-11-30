CREATE TABLE [dbo].[PublishingVideos] (
    [Id] uniqueidentifier NOT NULL,
    [Title] nvarchar(150) NOT NULL,
    [Sha256] nvarchar(64) NOT NULL,
    [FileSize] bigint NOT NULL,
    [created_at] datetime2(7) NOT NULL CONSTRAINT [DF_PublishingVideos_created_at] DEFAULT (SYSUTCDATETIME()),
    [updated_at] datetime2(7) NULL,
    [deleted_at] datetime2(7) NULL,
    [created_by] int NULL,
    [updated_by] int NULL,
    [deleted_by] int NULL,
    CONSTRAINT [PK_PublishingVideos] PRIMARY KEY ([Id]),
    CONSTRAINT [IX_PublishingVideos_Sha256] UNIQUE ([Sha256])
);

CREATE TABLE [dbo].[PublishingJobs] (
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
    [created_at] datetime2(7) NOT NULL CONSTRAINT [DF_PublishingJobs_created_at] DEFAULT (SYSUTCDATETIME()),
    [updated_at] datetime2(7) NULL,
    [deleted_at] datetime2(7) NULL,
    [created_by] int NULL,
    [updated_by] int NULL,
    [deleted_by] int NULL,
    CONSTRAINT [PK_PublishingJobs] PRIMARY KEY ([Id]),
    CONSTRAINT [IX_PublishingJobs_VideoId_AccountId] UNIQUE ([VideoId], [AccountId])
);

CREATE TABLE [dbo].[SocialAnalyticsSnapshots] (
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
    [created_at] datetime2(7) NOT NULL CONSTRAINT [DF_SocialAnalyticsSnapshots_created_at] DEFAULT (SYSUTCDATETIME()),
    [updated_at] datetime2(7) NULL,
    [deleted_at] datetime2(7) NULL,
    [created_by] int NULL,
    [updated_by] int NULL,
    [deleted_by] int NULL,
    CONSTRAINT [PK_SocialAnalyticsSnapshots] PRIMARY KEY ([Id])
);
