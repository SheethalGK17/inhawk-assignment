CREATE DATABASE IF NOT EXISTS sgk24;
USE sgk24;

CREATE TABLE IF NOT EXISTS States (
    StateId INT AUTO_INCREMENT PRIMARY KEY,
    StateName VARCHAR(100) NOT NULL,
    IsActive BIT NOT NULL DEFAULT b'1'
);

CREATE TABLE IF NOT EXISTS Districts (
    DistrictId INT AUTO_INCREMENT PRIMARY KEY,
    StateId INT NOT NULL,
    DistrictName VARCHAR(100) NOT NULL,
    IsActive BIT NOT NULL DEFAULT b'1',
    CONSTRAINT FK_Districts_States FOREIGN KEY (StateId) REFERENCES States(StateId)
);

CREATE TABLE IF NOT EXISTS Languages (
    LanguageId INT AUTO_INCREMENT PRIMARY KEY,
    LanguageName VARCHAR(100) NOT NULL,
    IsActive BIT NOT NULL DEFAULT b'1'
);

CREATE TABLE IF NOT EXISTS Occupations (
    OccupationId INT AUTO_INCREMENT PRIMARY KEY,
    OccupationName VARCHAR(120) NOT NULL,
    RequiresLicense BIT NOT NULL DEFAULT b'0'
);

CREATE TABLE IF NOT EXISTS Persons (
    PersonId INT AUTO_INCREMENT PRIMARY KEY,
    Name VARCHAR(150) NOT NULL,
    Address VARCHAR(255) NOT NULL,
    StateId INT NOT NULL,
    DistrictId INT NOT NULL,
    OccupationId INT NOT NULL,
    HasLicense BIT NOT NULL DEFAULT b'0',
    LicenseNumber VARCHAR(100) NULL,
    DateOfBirth DATE NOT NULL,
    Gender VARCHAR(20) NOT NULL,
    MaritalStatus VARCHAR(20) NOT NULL,
    SpouseName VARCHAR(150) NULL,
    ProfilePhoto VARCHAR(255) NULL,
    IsActive BIT NOT NULL DEFAULT b'1',
    UNIQUE KEY UQ_Person_Name_Dob (Name, DateOfBirth),
    CONSTRAINT FK_Persons_States FOREIGN KEY (StateId) REFERENCES States(StateId),
    CONSTRAINT FK_Persons_Districts FOREIGN KEY (DistrictId) REFERENCES Districts(DistrictId),
    CONSTRAINT FK_Persons_Occupations FOREIGN KEY (OccupationId) REFERENCES Occupations(OccupationId)
);

CREATE TABLE IF NOT EXISTS PersonLanguages (
    PersonId INT NOT NULL,
    LanguageId INT NOT NULL,
    PRIMARY KEY (PersonId, LanguageId),
    CONSTRAINT FK_PersonLanguages_Persons FOREIGN KEY (PersonId) REFERENCES Persons(PersonId) ON DELETE CASCADE,
    CONSTRAINT FK_PersonLanguages_Languages FOREIGN KEY (LanguageId) REFERENCES Languages(LanguageId)
);

INSERT INTO States (StateName, IsActive) VALUES
('Karnataka', b'1'),
('Kerala', b'1'),
('Tamil Nadu', b'1'),
('Maharashtra', b'1'),
('Andhra Pradesh', b'1'),
('Telangana', b'1'),
('Goa', b'1'),
('Rajasthan', b'1');

INSERT INTO Districts (StateId, DistrictName, IsActive) VALUES
(1, 'Bengaluru Urban', b'1'),
(1, 'Mysuru', b'1'),
(2, 'Ernakulam', b'1'),
(2, 'Kozhikode', b'1'),
(3, 'Chennai', b'1'),
(3, 'Coimbatore', b'1'),
(4, 'Mumbai City', b'1'),
(4, 'Pune', b'1'),
(5, 'Visakhapatnam', b'1'),
(5, 'Vijayawada', b'1'),
(6, 'Hyderabad', b'1'),
(6, 'Warangal', b'1'),
(7, 'North Goa', b'1'),
(7, 'South Goa', b'1'),
(8, 'Jaipur', b'1'),
(8, 'Jodhpur', b'1');

INSERT INTO Languages (LanguageName, IsActive) VALUES
('English', b'1'),
('Kannada', b'1'),
('Malayalam', b'1'),
('Tamil', b'1'),
('Hindi', b'1');

INSERT INTO Occupations (OccupationName, RequiresLicense) VALUES
('Student', b'0'),
('Teacher', b'0'),
('Doctor', b'1'),
('Driver', b'1'),
('Engineer', b'0');

INSERT INTO Persons
(Name, Address, StateId, DistrictId, OccupationId, HasLicense, LicenseNumber, DateOfBirth, Gender, MaritalStatus, SpouseName, ProfilePhoto, IsActive)
VALUES
('Asha Nair', '12 MG Road, Bengaluru', 1, 1, 5, b'0', NULL, '1998-03-14', 'Female', 'Single', NULL, NULL, b'1'),
('Rahul Kumar', '25 Sea View Road, Kochi', 2, 3, 3, b'1', 'DOC-2024-1001', '1988-07-21', 'Male', 'Married', 'Anjali Kumar', NULL, b'1');

INSERT INTO PersonLanguages (PersonId, LanguageId) VALUES
(1, 1),
(1, 2),
(2, 1),
(2, 3);
