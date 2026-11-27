DROP DATABASE IF EXISTS ski_vakantieDB;
CREATE DATABASE ski_vakantieDB;
USE ski_vakantieDB;

DROP TABLE IF EXISTS Dagprogramma, Maaltijden, huuruitrusting, Groepsleden, Pistes;
DROP TABLE IF EXISTS moeilijkheidsgraad, skivakantie, ski_ervaring;

CREATE TABLE ski_ervaring (
    id INT AUTO_INCREMENT PRIMARY KEY,
    niveau VARCHAR(50) not null
);

CREATE TABLE skivakantie (
    id INT AUTO_INCREMENT PRIMARY KEY,
    Titel VARCHAR(20) NOT NULL,
    startdatum DATE NOT NULL,
    eindatum DATE NOT NULL
);


CREATE TABLE Groepsleden (
    id INT AUTO_INCREMENT PRIMARY KEY,
    naam VARCHAR(100) NOT NULL,
    Familienaam varchar(100) not null,
    geboortejaar INT NOT NULL,
    ski_ervaring INT NOT NULL,
    CONSTRAINT fk_Groepsleden_ski_ervaring FOREIGN KEY (ski_ervaring) REFERENCES ski_ervaring(id)
);

CREATE TABLE moeilijkheidsgraad
(
id int auto_increment primary key,
moeilijkheidsgraad varchar(50) NOT NULL
);

CREATE TABLE Pistes (
    id INT AUTO_INCREMENT PRIMARY KEY,
    naam VARCHAR(100) NOT NULL,
    length INT NOT NULL, 
    moeilijkheidsgraadId int NOT NULL,
    constraint fk_Pistes_moeilijkheidsgraad foreign key (moeilijkheidsgraadId) references moeilijkheidsgraad(id)
);

CREATE TABLE huuruitrusting (
    id INT AUTO_INCREMENT PRIMARY KEY,
    GroepslidID INT NOT NULL,
    uitrusting VARCHAR(100) NOT NULL,
		huurprijs DECIMAL(10,2) NOT NULL,
		CONSTRAINT fk_huuruitrusting_Groepsleden FOREIGN KEY (GroepslidID) REFERENCES Groepsleden(id)
	);

	CREATE TABLE Maaltijden (
		ID INT AUTO_INCREMENT PRIMARY KEY,
		skivakantieId INT NOT NULL,
		maaltijdType VARCHAR(50) NOT NULL,
		gerecht VARCHAR(100) NOT NULL,
		CONSTRAINT fk_Maaltijden_skivakantie FOREIGN KEY (skivakantieId) REFERENCES skivakantie(id)
	);

	CREATE TABLE Dagprogramma (
		ID INT AUTO_INCREMENT PRIMARY KEY,
		skivakantieID INT NOT NULL,
		groepslid INT NOT NULL,
		tijdstip TIME NOT NULL,
		activiteit VARCHAR(100) NOT NULL,
		beschrijving TEXT NULL,
		CONSTRAINT fk_Dagprogramma_skivakantie FOREIGN KEY (skivakantieID) REFERENCES skivakantie(ID),
		CONSTRAINT fk_Dagprogramma_Groepsleden FOREIGN KEY (groepslid) REFERENCES Groepsleden(ID)
	);

	INSERT INTO skivakantie (Titel, startdatum, eindatum) VALUES
	('Alpen Avontuur', '2025-01-10', '2025-01-17'),
	('Zwitserse Sneeuw', '2025-02-01', '2025-02-08'),
	('Franse Pistes', '2025-03-05', '2025-03-12'),
	('Oostenrijkse Bergen', '2025-04-15', '2025-04-22');

	INSERT INTO ski_ervaring (niveau) VALUES
	('Beginner'),
	('Gemiddeld'),
	('Gevorderd');

	INSERT INTO moeilijkheidsgraad(moeilijkheidsgraad)
	values
	('Makkelijk'),
	('Gemiddeld'),
	('Moeilijk')
	;

	INSERT INTO Groepsleden (naam, familienaam,geboortejaar, ski_ervaring) 
	VALUES 
	('Cedric', 'Coussement', 1992,1),
	('Piet',' Pieters', 1990, 2),
	('Marie',' Verstappen', 1972, 3),
	('Anna',' de Boer', 1980, 2),
	('Bram ','Janssen', 1993, 1),
	('Clara',' van Veen', 1978, 2),
	('Daan',' Meijer', 1997, 3),
	('Eva',' van den Berg', 2000,1),
	('Femke',' Visser', 2005, 2),
	('Gijs',' Bakker', 1995, 2)
	;

	INSERT INTO Pistes (naam, length, moeilijkheidsgraadId) 
	VALUES 
	('Blauwe Piste', 2000,1 ),
	('Rode Piste', 3500, 2),
	('Zwarte Piste', 1500, 1),
	('Groene Piste', 1000, 1),
	('Gele Piste', 2500, 3),
	('Oranje Piste', 1800, 1),
	('Paarse Piste', 2200, 3),
	('Witte Piste', 3000, 3),
	('Bruine Piste', 1200, 2),
	('Roze Piste', 2400, 1);
    
INSERT INTO Maaltijden (skivakantieId, maaltijdType, gerecht) 
VALUES 
-- Skivakantie 1: Alpen Avontuur
(1, 'Ontbijt', 'Cornflakes en melk'),
(1, 'Lunch', 'Worstenbroodjes'),
(1, 'Diner', 'Raclette'),

-- Skivakantie 2: Zwitserse Sneeuw
(2, 'Ontbijt', 'Smoothie bowl'),
(2, 'Lunch', 'Wraps met kip'),
(2, 'Diner', 'Rösti met kaas'),

-- Skivakantie 3: Franse Pistes
(3, 'Ontbijt', 'Baguette met kaas'),
(3, 'Lunch', 'Croque monsieur'),
(3, 'Diner', 'Boeuf bourguignon'),

-- Skivakantie 4: Oostenrijkse Bergen
(4, 'Ontbijt', 'Kaiserbroodjes met confituur'),
(4, 'Lunch', 'Knödels met spek'),
(4, 'Diner', 'Schnitzel met friet');

INSERT INTO huuruitrusting (GroepslidID, uitrusting, huurprijs) VALUES
(7, 'Snowboard + helm', 58.00),
(3, 'Langlaufski’s + schoenen', 50.00),
(9, 'Helm + handschoenen', 28.00),
(1, 'Ski’s + helm + bril', 65.00),
(5, 'Sneeuwschoenen', 30.00),
(10, 'Ski-pak + schoenen', 60.00),
(4, 'Volledig ski-pakket', 75.00),
(6, 'Ski’s + stokken', 45.00),
(2, 'Snowboard + bril', 55.00),
(8, 'Ski’s + helm', 48.00);
INSERT INTO Dagprogramma (skivakantieID, groepslid, tijdstip, activiteit, beschrijving) VALUES
-- Alpen Avontuur (ID 1)
(1, 1, '08:00:00', 'Ontbijt', 'Gezamenlijk ontbijt in het hotel'),
(1, 3, '09:30:00', 'Skiles beginners', 'Skiles voor beginners op de blauwe piste'),
(1, 7, '11:00:00', 'Vrije ski', 'Vrije tijd om te skiën'),
(1, 2, '12:30:00', 'Lunch', 'Lunch in de berghut'),
(1, 5, '14:00:00', 'Sneeuwballengevecht', 'Gezellig sneeuwballengevecht voor alle niveaus'),
(1, 4, '16:00:00', 'Apres-ski', 'Gezamenlijke apres-ski in het dorp'),
(1, 6, '19:00:00', 'Diner', 'Gezamenlijk diner in het hotel'),

-- Zwitserse Sneeuw (ID 2)
(2, 8, '07:30:00', 'Vroege ski', 'Vroege ochtendski voor gevorderden'),
(2, 10, '10:00:00', 'Skiles gevorderden', 'Techniekles voor gevorderde skiërs'),
(2, 9, '12:00:00', 'Lunch', 'Lunch met uitzicht op de bergen'),
(2, 2, '13:30:00', 'Skitour', 'Gezamenlijke skitour naar nabijgelegen dorp'),
(2, 4, '16:30:00', 'Wellness', 'Ontspannen in het wellnesscentrum'),

-- Franse Pistes (ID 3)
(3, 3, '09:00:00', 'Off-piste workshop', 'Workshop off-piste skiën voor ervaren skiërs'),
(3, 7, '11:30:00', 'Fotostop', 'Fotomoment bij het beroemde uitzichtpunt'),
(3, 1, '13:00:00', 'Lunch', 'Lunch in het bergrestaurant'),
(3, 5, '15:00:00', 'Sleeën', 'Sleeën voor de minder ervaren skiërs'),
(3, 9, '20:00:00', 'Fondue avond', 'Traditionele kaasfondue avond'),

-- Oostenrijkse Bergen (ID 4)
(4, 6, '08:30:00', 'Gondelrit', 'Gezamenlijke gondelrit naar de top'),
(4, 10, '10:30:00', 'Freeriden', 'Freeride sessie met gids'),
(4, 2, '12:00:00', 'Lunch', 'Lunch in de hoogstgelegen hut van het gebied'),
(4, 8, '14:30:00', 'Snowboard workshop', 'Workshop freestyle snowboarden'),
(4, 4, '18:00:00', 'Diner', 'Gourmet diner in het hotel');

	-- opgave 1
    /*
    Schrijf een view die een nuttig overzicht produceert op basis van gegevens uit
minstens 3 tabellen in je ski-vakantie-database.
    */
    drop view if exists View_Alle_groepsleden_met_Uitrusting_en_ervaring;
	CREATE VIEW  View_Alle_groepsleden_met_Uitrusting_en_ervaring as
	select groepsleden.id, concat(groepsleden.naam,' ',groepsleden.familienaam) as naam,2025-groepsleden.geboorteJaar as leeftijd,ski_ervaring.niveau,huuruitrusting.uitrusting,concat(huuruitrusting.huurprijs,'€')as prijs
	from groepsleden
	join ski_ervaring
	on groepsleden.ski_ervaring=ski_ervaring.id
	join huuruitrusting
	on huuruitrusting.GroepslidID=groepsleden.id
    order by 1;
	;
    select * from View_Alle_groepsleden_met_Uitrusting_en_ervaring;
    /*
    Toont een overzicht van alle groepsleden met hun uitrusten en ervaring
    */
    
    --  opgave 2
    /*
    . Schrijf een stored procedure die op een zinvolle manier gebruik maakt van minstens
1 van de tabellen die je zelf definieerde in Deel 2.

    */
DROP PROCEDURE IF EXISTS zoek_groepsleden_op_ervaringsniveau;
DELIMITER //
CREATE PROCEDURE zoek_groepsleden_op_ervaringsniveau(
IN ervaringsniveau VARCHAR(50))
BEGIN
    SELECT concat(Groepsleden.naam,' ',groepsleden.familienaam)as naam, 2025-Groepsleden.geboortejaar as 'leeftijd', ski_ervaring.niveau
    FROM Groepsleden
    JOIN ski_ervaring 
    ON Groepsleden.ski_ervaring = ski_ervaring.id
    WHERE ski_ervaring.niveau = ervaringsniveau
    ORDER BY 1 ;
END //
DELIMITER ;
CALL zoek_groepsleden_op_ervaringsniveau('Beginner');
/*
Stored procedure dat zoekt op ingevoerde waarde 
Beginner,Gemiddeld,Gevorderd
*/
-- opgave 3 
/*
Schrijf een stored procedure die manipulaties uitvoert op meer dan één tabel in de
database.
*/
DROP PROCEDURE IF EXISTS voeg_groepslid_met_huurtoe;
DELIMITER //

CREATE PROCEDURE voeg_groepslid_met_huurtoe (
    IN p_naam VARCHAR(100),
	IN p_familie_naam VARCHAR(100),
    IN p_geboortejaar INT,
    IN p_ski_ervaring_id INT,
    IN p_uitrusting VARCHAR(100),
    IN p_huurprijs DECIMAL(10,2)
)
BEGIN
    DECLARE EXIT HANDLER FOR SQLEXCEPTION
BEGIN
    ROLLBACK;
    SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT = 'Fout bij het invoegen.';
END;

    START TRANSACTION;


    INSERT INTO Groepsleden (naam,familienaam, geboorteJaar, ski_ervaring)
    VALUES (p_naam,p_familie_naam, p_geboorteJaar, p_ski_ervaring_id);

    INSERT INTO huuruitrusting (GroepslidID, uitrusting, huurprijs)
    VALUES (LAST_INSERT_ID(), p_uitrusting, p_huurprijs);

    COMMIT;
END //

DELIMITER ;


CALL voeg_groepslid_met_huurtoe(
    'Karin ',  -- naam,
    'Van Santvoort',-- familienaam
    1985,                     -- geboortejaar
    3,                      -- ski_ervaring_id
    'Ski’s + helm',         -- uitrusting
    52.50                   -- huurprijs
);


 select * from View_Alle_groepsleden_met_Uitrusting_en_ervaring;

--  opgave 4 
/*
Bedenk een nuttige functie die je als stored function toevoegt aan je databank.
*/
DROP FUNCTION IF EXISTS aantalMaaltijdenPerVakantie;
DELIMITER //
CREATE FUNCTION aantalMaaltijdenPerVakantie(vakantieId INT)
RETURNS INT
DETERMINISTIC
BEGIN
    DECLARE aantal INT;

    SELECT COUNT(*)
    INTO aantal
    FROM Maaltijden
    WHERE skivakantieId = vakantieId;

    RETURN aantal;
END //
DELIMITER ;

SELECT 
  skivakantie.id,
  skivakantie.Titel,
  aantalMaaltijdenPerVakantie(skivakantie.id) AS 'aantal maaltijden'
FROM skivakantie;

/*
Functie die alle maaltijden telt per skivakantie.
*/