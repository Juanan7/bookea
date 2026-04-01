CREATE TABLE Bookea.UserFollows (
    FollowerId  NVARCHAR(450)   NOT NULL,
    FolloweeId  NVARCHAR(450)   NOT NULL,
    CreatedAt   DATETIME2(7)    NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT PK_UserFollows PRIMARY KEY (FollowerId, FolloweeId),
    CONSTRAINT FK_UserFollows_Follower FOREIGN KEY (FollowerId) REFERENCES Bookea.AspNetUsers(Id),
    CONSTRAINT FK_UserFollows_Followee FOREIGN KEY (FolloweeId) REFERENCES Bookea.AspNetUsers(Id),
    CONSTRAINT CK_UserFollows_NoSelf  CHECK (FollowerId <> FolloweeId)
);

CREATE INDEX IX_UserFollows_FolloweeId ON Bookea.UserFollows (FolloweeId);
