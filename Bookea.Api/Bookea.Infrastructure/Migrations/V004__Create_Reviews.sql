CREATE TABLE Bookea.Reviews (
    Id          INT             IDENTITY(1,1) PRIMARY KEY,
    UserId      NVARCHAR(450)   NOT NULL,
    BookId      INT             NOT NULL,
    Rating      TINYINT         NOT NULL,
    Body        NVARCHAR(MAX)   NULL,
    Spoiler     BIT             NOT NULL DEFAULT 0,
    LikesCount  INT             NOT NULL DEFAULT 0,
    CreatedAt   DATETIME2(7)    NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt   DATETIME2(7)    NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT FK_Reviews_Users FOREIGN KEY (UserId) REFERENCES Bookea.AspNetUsers(Id) ON DELETE CASCADE,
    CONSTRAINT FK_Reviews_Books FOREIGN KEY (BookId) REFERENCES Bookea.Books(Id) ON DELETE CASCADE,
    CONSTRAINT UQ_Reviews_UserBook UNIQUE (UserId, BookId),
    CONSTRAINT CK_Reviews_Rating CHECK (Rating BETWEEN 1 AND 5)
);

CREATE INDEX IX_Reviews_BookId ON Bookea.Reviews (BookId);
CREATE INDEX IX_Reviews_UserId ON Bookea.Reviews (UserId);

CREATE TABLE Bookea.ReviewLikes (
    ReviewId    INT             NOT NULL,
    UserId      NVARCHAR(450)   NOT NULL,
    CreatedAt   DATETIME2(7)    NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT PK_ReviewLikes PRIMARY KEY (ReviewId, UserId),
    CONSTRAINT FK_ReviewLikes_Reviews FOREIGN KEY (ReviewId) REFERENCES Bookea.Reviews(Id) ON DELETE CASCADE,
    CONSTRAINT FK_ReviewLikes_Users   FOREIGN KEY (UserId)   REFERENCES Bookea.AspNetUsers(Id)
);
