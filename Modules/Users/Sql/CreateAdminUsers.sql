CREATE TABLE [dbo].[AdminUsers] (
    [Id] int IDENTITY(1, 1) NOT NULL,
    [Username] nvarchar(64) NOT NULL,
    [NormalizedUsername] nvarchar(64) NOT NULL,
    [PasswordHash] nvarchar(512) NOT NULL,
    [Role] nvarchar(32) NOT NULL,
    [IsActive] bit NOT NULL,
    [created_at] datetime2(7) NOT NULL CONSTRAINT [DF_AdminUsers_created_at] DEFAULT (SYSUTCDATETIME()),
    [updated_at] datetime2(7) NULL,
    [deleted_at] datetime2(7) NULL,
    [created_by] int NULL,
    [updated_by] int NULL,
    [deleted_by] int NULL,
    CONSTRAINT [PK_AdminUsers] PRIMARY KEY ([Id]),
    CONSTRAINT [IX_AdminUsers_NormalizedUsername] UNIQUE ([NormalizedUsername])
);
