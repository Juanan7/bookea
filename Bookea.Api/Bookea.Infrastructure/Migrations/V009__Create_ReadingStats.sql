CREATE TABLE Bookea.ReadingStats (
    UserId              NVARCHAR(450)   NOT NULL PRIMARY KEY,
    TotalBooksRead      INT             NOT NULL DEFAULT 0,
    TotalPagesRead      INT             NOT NULL DEFAULT 0,
    TotalReviews        INT             NOT NULL DEFAULT 0,
    AverageRating       DECIMAL(3,2)    NULL,
    CurrentStreak       INT             NOT NULL DEFAULT 0,
    LongestStreak       INT             NOT NULL DEFAULT 0,
    FavoriteGenre       NVARCHAR(100)   NULL,
    BooksThisYear       INT             NOT NULL DEFAULT 0,
    BooksThisMonth      INT             NOT NULL DEFAULT 0,
    LastCalculatedAt    DATETIME2(7)    NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT FK_ReadingStats_Users FOREIGN KEY (UserId) REFERENCES Bookea.AspNetUsers(Id) ON DELETE CASCADE
);
