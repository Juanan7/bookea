CREATE TABLE Bookea.Books (
    Id              INT             IDENTITY(1,1) PRIMARY KEY,
    ExternalId      NVARCHAR(100)   NOT NULL,
    ExternalSource  NVARCHAR(50)    NOT NULL,
    Title           NVARCHAR(500)   NOT NULL,
    Subtitle        NVARCHAR(500)   NULL,
    Authors         NVARCHAR(1000)  NOT NULL,
    Publisher       NVARCHAR(300)   NULL,
    PublishedDate   NVARCHAR(20)    NULL,
    Description     NVARCHAR(MAX)   NULL,
    PageCount       INT             NULL,
    Categories      NVARCHAR(1000)  NULL,
    Language        NVARCHAR(10)    NULL,
    ThumbnailUrl    NVARCHAR(500)   NULL,
    Isbn10          NVARCHAR(20)    NULL,
    Isbn13          NVARCHAR(20)    NULL,
    AverageRating   DECIMAL(3,2)    NULL,
    RatingsCount    INT             NOT NULL DEFAULT 0,
    CreatedAt       DATETIME2(7)    NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt       DATETIME2(7)    NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT UQ_Books_ExternalId UNIQUE (ExternalId, ExternalSource)
);

CREATE INDEX IX_Books_Title      ON Bookea.Books (Title);
CREATE INDEX IX_Books_Isbn13     ON Bookea.Books (Isbn13) WHERE Isbn13 IS NOT NULL;
CREATE INDEX IX_Books_Language   ON Bookea.Books (Language);
