-- Run this script against the FindField SQLite database.
-- Enable foreign_keys on every connection that uses this database.
-- DateTime values are UTC .NET ticks (sqlite-net's default representation).
PRAGMA foreign_keys = ON;

BEGIN TRANSACTION;

CREATE TABLE IF NOT EXISTS Users (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    DisplayName TEXT NOT NULL CHECK (length(trim(DisplayName)) > 0),
    Email TEXT NOT NULL COLLATE NOCASE CHECK (length(trim(Email)) > 0),
    PasswordHash TEXT NOT NULL CHECK (length(trim(PasswordHash)) > 0),
    -- 1 = Member and 2 = Admin. Guests have no account row.
    Role INTEGER NOT NULL DEFAULT 1 CHECK (Role IN (1, 2)),
    IsBlocked INTEGER NOT NULL DEFAULT 0 CHECK (IsBlocked IN (0, 1))
);

CREATE UNIQUE INDEX IF NOT EXISTS Users_Email ON Users (Email);

CREATE TABLE IF NOT EXISTS Fields (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL CHECK (length(trim(Name)) > 0),
    Address TEXT NOT NULL CHECK (length(trim(Address)) > 0),
    Latitude REAL NOT NULL CHECK (Latitude BETWEEN -90 AND 90),
    Longitude REAL NOT NULL CHECK (Longitude BETWEEN -180 AND 180)
);

CREATE TABLE IF NOT EXISTS Games (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    FieldId INTEGER NOT NULL REFERENCES Fields (Id),
    OrganizerId INTEGER NOT NULL REFERENCES Users (Id),
    StartsAtUtc INTEGER NOT NULL CHECK (StartsAtUtc > 0),
    MinimumAge INTEGER NOT NULL CHECK (MinimumAge >= 0),
    MaximumAge INTEGER NOT NULL CHECK (MaximumAge >= MinimumAge),
    MaxPlayers INTEGER NOT NULL CHECK (MaxPlayers > 0)
);

CREATE INDEX IF NOT EXISTS Games_FieldId ON Games (FieldId);
CREATE INDEX IF NOT EXISTS Games_OrganizerId ON Games (OrganizerId);
CREATE INDEX IF NOT EXISTS Games_StartsAtUtc ON Games (StartsAtUtc);

CREATE TABLE IF NOT EXISTS GameParticipants (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    GameId INTEGER NOT NULL REFERENCES Games (Id) ON DELETE CASCADE,
    UserId INTEGER NOT NULL REFERENCES Users (Id)
);

CREATE UNIQUE INDEX IF NOT EXISTS UX_GameParticipants_GameId_UserId
    ON GameParticipants (GameId, UserId);
CREATE INDEX IF NOT EXISTS GameParticipants_UserId ON GameParticipants (UserId);

CREATE TABLE IF NOT EXISTS FieldCheckIns (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    FieldId INTEGER NOT NULL REFERENCES Fields (Id),
    UserId INTEGER NOT NULL REFERENCES Users (Id),
    CheckedInAtUtc INTEGER NOT NULL CHECK (CheckedInAtUtc > 0)
);

CREATE INDEX IF NOT EXISTS IX_FieldCheckIns_FieldId_CheckedInAtUtc
    ON FieldCheckIns (FieldId, CheckedInAtUtc);
CREATE INDEX IF NOT EXISTS FieldCheckIns_UserId ON FieldCheckIns (UserId);

COMMIT;
