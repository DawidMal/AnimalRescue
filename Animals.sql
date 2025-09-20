USE [master]
GO
/****** Object:  Database [CustomerSupplierOrder]    Script Date: 2022/10/17 19:34:33 ******/
CREATE DATABASE [Animals]
 CONTAINMENT = NONE
 ON  PRIMARY 
( NAME = N'CustomerSupplierOrder', FILENAME = N'C:\Users\user\Dawid2(SSD)\INF 272\HW2.1\Animals.mdf' , SIZE = 8192KB , MAXSIZE = UNLIMITED, FILEGROWTH = 65536KB )
 LOG ON 
( NAME = N'CustomerSupplierOrder_log', FILENAME = N'C:\Users\user\Dawid2(SSD)\INF 272\HW2.1\Animals_log.ldf' , SIZE = 73728KB , MAXSIZE = 2048GB , FILEGROWTH = 65536KB )
 With CATALOG_COLLATION = DATABASE_DEFAULT
GO
ALTER DATABASE [Animals] SET COMPATIBILITY_LEVEL = 150
GO
CREATE TABLE Adopters (
     
	[adopterId] [int] IDENTITY(1,1)PRIMARY KEY,
    AdopterFull VARCHAR(255) NOT NULL,
    AdopterPhone varchar(100)
    
);
CREATE TABLE Animals (
[animalID] [int] IDENTITY(1,1)PRIMARY KEY,
    
    animalName VARCHAR(255) NOT NULL,
    animalLocation VARCHAR(255),
    animalImage VARCHAR(255),
    animalStory TEXT,
    animalGender VARCHAR(10),
    animalAge INT,
    animalWeight DECIMAL(5, 2),
    animalAdoptionStatus VARCHAR(20),
	animalBreed varchar(100), 
	posterID INT
	
);
INSERT INTO Animals( animalName, animalLocation, animalImage, animalStory, animalGender, animalAge, animalWeight, animalAdoptionStatus,animalBreed , posterID)
VALUES ( 'Dog1', 'Shelter A', 'dog.jpg', 'A friendly dog looking for a forever home.', 'Male', 3, 20.5, 'Available' , 'Jack Russel', 1 );

-- Insert a cat
INSERT INTO Animals( animalName, animalLocation, animalImage, animalStory, animalGender, animalAge, animalWeight, animalAdoptionStatus , animalBreed , posterID)
VALUES ( 'Cat1', 'Shelter B', 'cat.jpg', 'A playful cat searching for a loving family.', 'Female', 2, 10.2, 'Available ','Jack Russel', 1 );

INSERT INTO Animals ( animalName, animalLocation, animalImage, animalStory, animalGender, animalAge, animalWeight, animalAdoptionStatus, animalBreed , posterID)
VALUES ( 'Bird', 'Shelter C', 'bird.jpg', 'A colorful bird that loves to sing.', 'Male', 1, 0.5, 'Unavailable' , 'parrot' , 1);


INSERT INTO Animals( animalName, animalLocation, animalImage, animalStory, animalGender, animalAge, animalWeight, animalAdoptionStatus, animalbreed , posterID)
VALUES ( 'Sheldon', 'Shelter C', 'bird.jpg', 'A colorful bird that loves to sing.', 'Male', 1, 0.5, 'Unavailable', 'dove' , 1);

CREATE TABLE AdoptionRecord (
    adoptionId INT IDENTITY(1,1) PRIMARY KEY ,
    adopterId INT,
    animalId INT,
    adoptionDate DATE,
    FOREIGN KEY (adopterId) REFERENCES Adopters(adopterId),
    FOREIGN KEY (animalId) REFERENCES Animals (animalID)
);
INSERT INTO Adopters ( AdopterFull, AdopterPhone)
VALUES ('John Doe', '082 555 8920');

INSERT INTO AdoptionRecord ( adopterId, animalId, adoptionDate)
VALUES (1, 3, '2023/09/09');

INSERT INTO AdoptionRecord ( adopterId, animalId, adoptionDate)
VALUES (1, 4, '2023/09/09');





CREATE TABLE Poster (
    id INT PRIMARY KEY IDENTITY(1,1),
    posterName VARCHAR(255),
    posterSurname VARCHAR(255)
);

ALTER TABLE Animals
ADD CONSTRAINT FK_Animals_Poster
FOREIGN KEY (posterID)
REFERENCES Poster(id);

INSERT INTO Poster ( posterName, posterSurname )
VALUES ( 'Bob', 'Doe');
CREATE TABLE Donations (
    currentAmount DECIMAL(10, 2) , -- 
    endAmount DECIMAL(10, 2) --
);
INSERT INTO Donations (currentAmount, endAmount)
VALUES (10000.00, 100000.00);

ALTER TABLE Animals
ADD type VARCHAR(255);

ALTER TABLE donations
ADD DonationsID INT PRIMARY KEY IDENTITY(1,1);