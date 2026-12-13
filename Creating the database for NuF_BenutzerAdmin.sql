USE [NuF_BenutzerAdmin];
GO

CREATE TABLE Mitgliedschaftstypen (
    Mitgliedschaftstyp NVARCHAR (100) CONSTRAINT PK_Mitgliedschaftstyp PRIMARY KEY,
    Beschreibung     NVARCHAR (1000) NULL,
    Reihenfolge      INT NOT NULL
);

INSERT INTO Mitgliedschaftstypen (Mitgliedschaftstyp, Beschreibung, Reihenfolge)
VALUES  ('Keine Mitgliedschaft', 'Standard für neu Benutzer', 1),
        ('Reguläre Mitgliedschaft', 'Reguläre Mitgliedschaft', 2),
        ('Jugend Mitgliedschaft', 'Jugend Mitgliedschaft', 3),
        ('Fördermitgliedschaft', 'Fördermitgliedschaft', 4),
        ('Vorstand', 'Verantwortlich Mitgliedschaft', 5);

-- drop table Mitgliedschaftstypen
-- SELECT * FROM Mitgliedschaftstypen ORDER BY Reihenfolge; 


CREATE TABLE Benutzer (
--  BenutzerId            INT             IDENTITY (1, 1) CONSTRAINT PK_BenutzerId PRIMARY KEY,
    Vorname            NVARCHAR (100)  CONSTRAINT VornameIstPflicht NOT NULL,
    Nachname           NVARCHAR (100)  CONSTRAINT NachnameIstPflicht NOT NULL,
    TokenID            NVARCHAR (100)  NULL,
    Email              NVARCHAR (100)  DEFAULT 'k.A.' NOT NULL,
    Newsletter         BIT             DEFAULT 0 NOT NULL,
    Telefon            NVARCHAR (100)  DEFAULT 'k.A.' NOT NULL,
    PLZ                VARCHAR (5)     DEFAULT 'k.A.' NOT NULL,
    Startdatum         DATE            CONSTRAINT Startdatum DEFAULT (GETDATE()) NOT NULL,
    Notizen            NVARCHAR (1000) NULL,
    Mitgliedschaftstyp NVARCHAR (100)  CONSTRAINT MitgliedschaftstypIstPflicht DEFAULT 'Keine Mitgliedschaft' NOT NULL,
    CONSTRAINT BenutzerMitgliedschaftstypMussExistieren FOREIGN KEY (Mitgliedschaftstyp) 
        REFERENCES Mitgliedschaftstypen (Mitgliedschaftstyp) ON UPDATE CASCADE,
    LetzterBesuch      DATE NULL,
    AboEndDatum        DATE NULL,
    Kreditpunkte       INT             DEFAULT 0 NOT NULL,
    CONSTRAINT VornameUndNachnameMussenEindeutig PRIMARY KEY (Vorname, Nachname)
);
-- Ensure a token is only used once!
CREATE UNIQUE NONCLUSTERED INDEX TokenIDMussEindeutigSein
ON Benutzer (TokenID)
WHERE TokenID IS NOT NULL;
/*
INSERT INTO Benutzer (Vorname, Nachname)
VALUES               ('Fred', 'Blogs'),
                     ('Suzy', 'Braun');
-- drop table Benutzer
SELECT * FROM Benutzer; 
*/


CREATE TABLE Geräte (
    Gerätename           NVARCHAR (100)  CONSTRAINT GerätenameMussEindeutig PRIMARY KEY,
    Beschreibung         NVARCHAR (1000) DEFAULT 'k.A.' NOT NULL,
    Einweisungspflicht   NVARCHAR (10)   DEFAULT 'Ja' NOT NULL,
    Verantwortliche      NVARCHAR (100)  DEFAULT 'k.A.' NOT NULL,
    ESP32Adresse         NVARCHAR (45) NULL
);
-- Ensure each access point has a unique IP address
CREATE UNIQUE NONCLUSTERED INDEX ESP32AdresseMussEindeutig 
ON Geräte(ESP32Adresse)
WHERE ESP32Adresse IS NOT NULL;

INSERT INTO Geräte (Gerätename, Beschreibung, Einweisungspflicht, Verantwortliche)
VALUES          ('Formatkreissäge', 'Megga Ding!', 'Ja', 'Alex'),
                ('Bandsäge', 'Sexy neu Bandsäger', 'Ja', 'Alex'),
                ('Hobelmaschine', 'Leider nur 40 cm breit', 'Ja', 'Benedikt'),
                ('Drechselbank', 'Alt aber noch gut!', 'Ja', 'Peter'),
                ('Frästisch', 'Nur mit vorsicht zu genießen', 'Ja', 'Peter'),
                ('Shaper', 'Traummaschine', 'Ja', 'Geronimo'),
                ('3D-Drücker', 'Die Zukunft von heute', 'Ja', 'Geronimo'),
                ('Lasercutter', 'Schneiden wie die Profis', 'Ja', 'Geronimo'),
                ('Drehmaschine', 'Für Metal-Fanatiker', 'Ja', 'Horst'),
                ('Fräsmaschine', 'Fräsmaschine für die Großen', 'Ja', 'Horst'),
                ('Bügelbandsäge', 'Schneiden leicht gemacht', 'Ja', 'Horst'),
                ('Schweißgerät', 'Lass die Funken sprühen!', 'Ja', 'Horst'),
                ('Räumlichkeit', 'Anwesenheit in den Workshops', 'Ja', 'Scout'),
                ('Sonstiges', 'Vorgesehen für die Erfassung zusätzlicher Kostenelemente', 'Nein', 'Scout');
-- drop table Geräte
-- SELECT * FROM Geräte; 


CREATE TABLE Geräteschulung (
    Vorname        NVARCHAR (100) CONSTRAINT VornameIstPflicht NOT NULL,
    Nachname       NVARCHAR (100) CONSTRAINT NachnameIstPflicht NOT NULL,
    Gerätename     NVARCHAR (100) CONSTRAINT GerätenameIstPflicht NOT NULL,
    Schulungsdatum DATE           DEFAULT (GETDATE()) NOT NULL,
    Ausbilder      NVARCHAR (100) DEFAULT 'k.A.' NOT NULL,
    CONSTRAINT GeräteschulungBenutzerMussExistieren FOREIGN KEY (Vorname, Nachname) 
        REFERENCES Benutzer (Vorname, Nachname) ON UPDATE CASCADE,
    CONSTRAINT GeräteschulungGerätenameMussExistieren FOREIGN KEY (Gerätename) 
        REFERENCES Geräte (Gerätename) ON UPDATE CASCADE,
    CONSTRAINT GeräteschulungBenutzerUndGerätMussenEindeutig PRIMARY KEY (Vorname, Nachname, Gerätename)
);
/*
INSERT INTO Geräteschulung (Vorname, Nachname, Gerätename, Ausbilder)
VALUES                       ('Fred', 'Blogs', 'Bandsäge', 'Alex');
-- drop table Geräteschulung
SELECT * FROM Geräteschulung; 
*/


CREATE TABLE Gebühren (
    Gebührname      NVARCHAR (100)  CONSTRAINT GebürenNameMussenEindeutig PRIMARY KEY,
    Gerätename      NVARCHAR (100)  CONSTRAINT GerätenameIstPflicht NOT NULL,
    Beschreibung    NVARCHAR (1000) NULL,
    Kostenwert      DECIMAL (10,2)  NOT NULL,
    Kostenintervall INT             NOT NULL,
    CONSTRAINT GebührenGerätenameMussExistieren FOREIGN KEY (Gerätename) 
        REFERENCES Geräte (Gerätename) ON UPDATE CASCADE
);

INSERT INTO Gebühren (Gebührname, Gerätename, Beschreibung, Kostenwert, Kostenintervall)
    VALUES ('Hallenzeit', 'Räumlichkeit', 'Zeit verbrauch in die Hallen: 2,50 Euro pro halbe Stunde', 2.50, 30),
            ('Bandsägen', 'Bandsäge', 'Zeit am Bandsäge: 3,00 Euro pro 5 Minute', 3.00, 5),
            ('Formatkreissägen', 'Formatkreissäge', 'Zeit am Formatkreissäge: 3,00 Euro pro 5 Minuten', 3.00, 5),
            ('Holz fräsen', 'Frästisch', 'Zeit am Frästisch: 3 Euro je 5 Minuten', 3.00, 5),
            ('Holz hobeln', 'Hobelmaschine', 'Zeit am Hobelmaschine: 3 Euro je 5 Minuten', 3.00, 5),
            ('Drechseln', 'Drechselbank', 'Zeit am Drechselbank: 5,00 Euro pro halbe Stunde', 5.00, 30),
            ('3D-Drücken', '3D-Drücker', 'Geschätzte Dauer des Druckauftrags: 1 Euro pro Stunde', 1.00, 60), 
            ('Laserschneiden', 'Lasercutter', 'Zeit am schneiden: 0,80 Euro je Minute', 0.80, 1),
            ('Lasergravieren', 'Lasercutter', 'Zeit am gravieren: 0,50 Euro je Minute', 0.50, 1),
            ('Fräsen mit der Shaper', 'Shaper', 'Zeit im Himmel: 1 Euro je 10 Minuten', 1.00, 10),
            ('Metal drehen', 'Drehmaschine', 'Zeit am drehen: 1 Euro je 5 Minuten', 1.00, 5),
            ('Metal fräsen', 'Fräsmaschine', 'Zeit am fräsen: 1 Euro je 5 Minuten', 1.00, 5),
            ('Metal sägen', 'Bügelbandsäge', 'Zeit am Metal sägen: 1 Euro pro 5 Minuten', 1.00, 5),
            ('Metal schweißen', 'Schweißgerät', 'Zeit am schweißen: 1 Euro je 5 Minuten', 1.00, 5);
-- drop table Gebühren
--select * from Gebühren;


CREATE TABLE Gerätenutzung (
    Vorname         NVARCHAR (100) CONSTRAINT VornameIstPflicht NOT NULL,
    Nachname        NVARCHAR (100) CONSTRAINT NachnameIstPflicht NOT NULL,
    Gerätename      NVARCHAR (100) CONSTRAINT GerätenameIstPflicht NOT NULL,
    Startzeit       DATETIME2      DEFAULT (GETDATE()) NOT NULL,
    Endzeit         DATETIME2      NULL,
    Endkosten       DECIMAL (10,2) NULL,
    Bezahlt         DATETIME2      NULL,
    Zahlungsmethode NVARCHAR (100) NULL,
    Notizen         NVARCHAR (1000) NULL,
    CONSTRAINT GerätenutzungBenutzerMussExistieren FOREIGN KEY (Vorname, Nachname) 
        REFERENCES Benutzer (Vorname, Nachname) ON UPDATE CASCADE,
    CONSTRAINT GerätenutzungGerätenameMussExistieren FOREIGN KEY (Gerätename) 
        REFERENCES Geräte (Gerätename) ON UPDATE CASCADE,
    CONSTRAINT GerätenutzungEinträgeMüssenEindeutig PRIMARY KEY (Vorname, Nachname, Gerätename, Startzeit)
);
/*
insert into Gerätenutzung (Vorname, Nachname, Gerätename)
        values ('Suzy', 'Braun', 'Formatkreissäge');
-- drop table Gerätenutzung
select * from Gerätenutzung;
*/


-- Table for the "Master Token IDs" that provide offline access to devices.
CREATE TABLE MasterToken (
    TokenId NVARCHAR (100) CONSTRAINT TokenIdMussEindeutig PRIMARY KEY, 
    Beschreibung NVARCHAR (250) NULL,
    Aktiv BIT NOT NULL DEFAULT 1,
    Geändert DATETIME2 DEFAULT (GETDATE()) NOT NULL
);


-- Opens the user session at NuF, sets his tokenId 
GO
CREATE PROCEDURE TokenZuordnen 
@FirstName VARCHAR (100), @LastName VARCHAR (100), @TokenId VARCHAR(100)
AS
BEGIN
    UPDATE Benutzer
    SET TokenID = @TokenId
    WHERE Vorname = @FirstName
      AND Nachname = @LastName;
END;
GO

-- execute TokenZuordnen  'Fred', 'Blogs', 123;
-- drop procedure TokenFreigeben
-- select * from Benutzer;


-- Check if the user is permitted to use the device
GO
CREATE PROCEDURE IstBenutzerAufDemGerätZugelassen
@Vorname VARCHAR (100), @Nachname VARCHAR (100), @DeviceName VARCHAR (100)
AS
BEGIN
    SELECT COUNT(*)
    FROM   Geräteschulung
    WHERE  Vorname = @Vorname
       AND Nachname = @Nachname
       AND Gerätename = @DeviceName;
END;
GO

-- EXECUTE IstBenutzerAufDemGerätZugelassen 'Fred', 'Blogs', 'Bandsäge';
-- drop PROCEDURE IstBenutzerAufDemGerätZugelassen


-- Insert a record of this user for this device in Gerätenutzung
GO
CREATE PROCEDURE GeräteNutzungStarten 
@TokenId VARCHAR(100), @Device VARCHAR(100)
AS
BEGIN
    INSERT INTO Gerätenutzung (Vorname, Nachname, Gerätename)
    SELECT Vorname, Nachname, @Device
    FROM Benutzer
    WHERE TokenID = @TokenId;
END;
GO

-- execute GeräteNutzungStarten  '123', 'Formatkreissäge';
-- drop PROCEDURE GeräteNutzungStarten
-- select * from Gerätenutzung;


-- Closes an open device usage and calculates the relevant costs for the user
GO
CREATE PROCEDURE GeräteNutzungBeenden 
@TokenID VARCHAR(100), @DeviceName VARCHAR (100)
AS
BEGIN
    UPDATE Gerätenutzung
    SET Endzeit = GETDATE(),
        Endkosten = Kostenwert * (DATEDIFF(MINUTE, Startzeit, GETDATE()) / Kostenintervall)
    FROM Gerätenutzung
    JOIN Gebühren
        ON Gerätenutzung.Gerätename = Gebühren.Gerätename
    JOIN Benutzer
        ON Gerätenutzung.Vorname = Benutzer.Vorname
        AND Gerätenutzung.Nachname = Benutzer.Nachname
    WHERE  TokenID = @TokenID
           AND Gerätenutzung.Gerätename = @DeviceName
           AND Endzeit IS NULL;
END;
GO

-- execute GeräteNutzungBeenden  '123', 'Formatkreissäge';
-- drop PROCEDURE GeräteNutzungBeenden
-- select * from Gerätenutzung;


-- Closes the user session at NuF, clears his tokenId and updates the lastActive timestamp
GO
CREATE PROCEDURE TokenFreigeben 
@TokenId VARCHAR(100)
AS
BEGIN
    UPDATE Benutzer
    SET TokenID = null,
        LetzterBesuch = GETDATE()
    WHERE TokenId = @TokenId;
END;
GO

-- execute TokenFreigeben 123;
-- drop procedure TokenFreigeben
-- select * from Benutzer;


GO
CREATE FUNCTION BenutzerGeräteschulung (@Vorname VARCHAR(100), @Nachname VARCHAR(100))
RETURNS TABLE 
AS
RETURN (
    SELECT Geräte.Gerätename, 
        ISNULL(CASE 
                    WHEN CONVERT(DATE, Schulungsdatum) = '1900-01-01' 
                    THEN '' 
                    ELSE CONVERT(CHAR(10), Schulungsdatum, 104) 
               END, '') as Schulungsdatum,
        ISNULL(Ausbilder, '') as Ausbilder
    FROM Geräte 
    LEFT JOIN Geräteschulung
        ON Geräte.Gerätename = Geräteschulung.Gerätename
        AND Vorname = @Vorname
        AND Nachname = @Nachname
    WHERE Einweisungspflicht = 'Ja'
);
GO
-- drop function BenutzerGeräteschulung;
-- select * from BenutzerGeräteschulung('Fred', 'Blogs');



/* drop the tables
drop table Gerätenutzung;
drop table Gebühren;
drop table Geräteschulung;
drop table Geräte;
drop table Benutzer;
drop table Mitgliedschaftstypen;
drop table MasterToken;
drop procedure IstBenutzerAufDemGerätZugelassen;
drop procedure GerätenutzungStarten;
drop procedure GerätenutzungBeenden;
drop procedure TokenZuordnen;
drop procedure TokenFreigeben;
drop function BenutzerGeräteschulung;
*/


/*
INSERT INTO Gerätenutzung (Vorname, Nachname, Gerätename, Endkosten, Notizen, Endzeit)
VALUES ('Fred', 'Blogs', 'Sonstiges', 123, 'Blah blah', GETDATE());

select * from Geräte
select * from Gerätenutzung
select * from Benutzer
select * from Geräteschulung


SELECT Gerätename, TokenId 
FROM Gerätenutzung 
JOIN Benutzer
    ON Gerätenutzung.Vorname = Benutzer.Vorname
    AND Gerätenutzung.Nachname = Benutzer.Nachname
WHERE Endzeit IS NULL


*/