create database ZelisTrainingDB;
use ZelisTrainingDB;

CREATE TABLE Employee (
    EmpId INT PRIMARY KEY,
    EmpName VARCHAR(100),
    Designation VARCHAR(50),
    Email VARCHAR(100),
    Phone CHAR(10)
);

CREATE TABLE Technology (
    TechnologyId INT PRIMARY KEY,
    TechName VARCHAR(100),
    TechLevel VARCHAR(10) CHECK (TechLevel IN ('B', 'I', 'A')),
    Duration INT CHECK (Duration > 0)
);

CREATE TABLE Trainer (
    TrainerId INT PRIMARY KEY,
    TrainerName VARCHAR(100),
    TrainerType CHAR(1) CHECK (TrainerType IN ('I', 'E')),
    Email VARCHAR(100),
    Phone CHAR(10)
);

CREATE TABLE Training (
    TrainingId INT PRIMARY KEY,
    TrainerId INT REFERENCES Trainer(TrainerId),
    TechnologyId INT REFERENCES Technology(TechnologyId),
    StartDate DATE,
    EndDate DATE,
    CHECK (EndDate >= StartDate)
);

CREATE TABLE Trainee (
    TrainingId INT REFERENCES Training(TrainingId),
    EmpId INT REFERENCES Employee(EmpId),
    Status CHAR(1) CHECK (Status IN ('C', 'N')),
    PRIMARY KEY (TrainingId, EmpId),
);
