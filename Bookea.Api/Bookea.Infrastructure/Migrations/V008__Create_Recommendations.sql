CREATE TABLE Bookea.Recommendations (
    Id          INT             IDENTITY(1,1) PRIMARY KEY,
    UserId      NVARCHAR(450)   NOT NULL,
    BookId      INT             NOT NULL,
    Score       DECIMAL(5,4)    NOT NULL,
    Reason      NVARCHAR(300)   NULL,
    CreatedAt   DATETIME2(7)    NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT FK_Recommendations_Users FOREIGN KEY (UserId) REFERENCES Bookea.AspNetUsers(Id) ON DELETE CASCADE,
    CONSTRAINT FK_Recommendations_Books FOREIGN KEY (BookId) REFERENCES Bookea.Books(Id) ON DELETE CASCADE,
    CONSTRAINT UQ_Recommendations_UserBook UNIQUE (UserId, BookId)
);

CREATE INDEX IX_Recommendations_UserId_Score ON Bookea.Recommendations (UserId, Score DESC);
