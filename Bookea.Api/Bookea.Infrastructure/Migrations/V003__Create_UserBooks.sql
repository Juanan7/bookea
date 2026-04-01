CREATE TABLE Bookea.UserBooks (
    Id          INT             IDENTITY(1,1) PRIMARY KEY,
    UserId      NVARCHAR(450)   NOT NULL,
    BookId      INT             NOT NULL,
    Status      TINYINT         NOT NULL,
    StartedAt   DATETIME2(7)    NULL,
    FinishedAt  DATETIME2(7)    NULL,
    CreatedAt   DATETIME2(7)    NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt   DATETIME2(7)    NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT FK_UserBooks_Users FOREIGN KEY (UserId) REFERENCES Bookea.AspNetUsers(Id) ON DELETE CASCADE,
    CONSTRAINT FK_UserBooks_Books FOREIGN KEY (BookId) REFERENCES Bookea.Books(Id) ON DELETE CASCADE,
    CONSTRAINT UQ_UserBooks_UserBook UNIQUE (UserId, BookId)
);

CREATE INDEX IX_UserBooks_UserId_Status ON Bookea.UserBooks (UserId, Status);
CREATE INDEX IX_UserBooks_BookId        ON Bookea.UserBooks (BookId);
