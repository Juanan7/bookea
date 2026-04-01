CREATE TABLE Bookea.ReadingChallenges (
    Id          INT             IDENTITY(1,1) PRIMARY KEY,
    UserId      NVARCHAR(450)   NOT NULL,
    Year        SMALLINT        NOT NULL,
    GoalBooks   INT             NOT NULL,
    CreatedAt   DATETIME2(7)    NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt   DATETIME2(7)    NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT FK_ReadingChallenges_Users FOREIGN KEY (UserId) REFERENCES Bookea.AspNetUsers(Id) ON DELETE CASCADE,
    CONSTRAINT UQ_ReadingChallenges_UserYear UNIQUE (UserId, Year),
    CONSTRAINT CK_ReadingChallenges_Goal CHECK (GoalBooks > 0)
);

CREATE INDEX IX_ReadingChallenges_UserId ON Bookea.ReadingChallenges (UserId);
