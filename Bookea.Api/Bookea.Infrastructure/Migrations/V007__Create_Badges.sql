CREATE TABLE Bookea.Badges (
    Id          INT             IDENTITY(1,1) PRIMARY KEY,
    Code        NVARCHAR(100)   NOT NULL UNIQUE,
    Name        NVARCHAR(200)   NOT NULL,
    Description NVARCHAR(500)   NOT NULL,
    IconUrl     NVARCHAR(500)   NULL,
    Tier        TINYINT         NOT NULL DEFAULT 1,
    CreatedAt   DATETIME2(7)    NOT NULL DEFAULT GETUTCDATE()
);

CREATE TABLE Bookea.UserBadges (
    UserId      NVARCHAR(450)   NOT NULL,
    BadgeId     INT             NOT NULL,
    EarnedAt    DATETIME2(7)    NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT PK_UserBadges PRIMARY KEY (UserId, BadgeId),
    CONSTRAINT FK_UserBadges_Users  FOREIGN KEY (UserId)   REFERENCES Bookea.AspNetUsers(Id) ON DELETE CASCADE,
    CONSTRAINT FK_UserBadges_Badges FOREIGN KEY (BadgeId)  REFERENCES Bookea.Badges(Id)
);

CREATE INDEX IX_UserBadges_UserId ON Bookea.UserBadges (UserId);
