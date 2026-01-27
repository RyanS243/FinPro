CREATE TABLE LeagueTable (
    TeamName NVARCHAR(100) PRIMARY KEY,
    MatchesPlayed INT DEFAULT 0,
    Wins INT DEFAULT 0,
    Draws INT DEFAULT 0,
    Losses INT DEFAULT 0,
    GoalsFor INT DEFAULT 0,
    GoalsAgainst INT DEFAULT 0,
    Points INT DEFAULT 0
);

CREATE TABLE GameSettings (
    SettingKey NVARCHAR(100) PRIMARY KEY,
    Value NVARCHAR(500)
);

CREATE TABLE Fixtures (
    FixtureID INT IDENTITY(1,1) PRIMARY KEY,
    HomeTeam NVARCHAR(100),
    AwayTeam NVARCHAR(100),
    Matchday INT,
    Result NVARCHAR(10) DEFAULT 'TBD'
);

CREATE TABLE ReverseFixtures (
    FixtureID INT IDENTITY(1,1) PRIMARY KEY,
    HomeTeam NVARCHAR(100),
    AwayTeam NVARCHAR(100),
    Matchday INT,
    Result NVARCHAR(10) DEFAULT 'TBD'
);

-- Create Goalscorers table if it doesn't exist
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Goalscorers' AND xtype='U')
CREATE TABLE Goalscorers (
    GoalID INT IDENTITY(1,1) PRIMARY KEY,
    FixtureID INT,
    TeamName NVARCHAR(100),
    PlayerName NVARCHAR(100),
    Goals INT,
    Matchday INT
);

-- Create an index for better performance
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name='IX_Goalscorers_PlayerName')
CREATE INDEX IX_Goalscorers_PlayerName ON Goalscorers(PlayerName);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name='IX_Goalscorers_Matchday')
CREATE INDEX IX_Goalscorers_Matchday ON Goalscorers(Matchday);

CREATE TABLE AppSettings (
    CurrentMatchweek INT NOT NULL DEFAULT 1
);
