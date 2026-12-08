create database CompanyDB
go 

use CompanyDB
go

create table Departments(
 DepartmentID int primary key identity(1,1),
 DepartmentName varchar(100) NOT NULL unique,
 Manager varchar(100)
)

create table Employees (
 EmployeeID int primary key identity(1,1),
 EmployeeName varchar(100) not null,
 Salary decimal(10,2),
 DepartmentID INT not null,
 Foreign key (DepartmentID) references Departments(DepartmentID)
)

create table Skills(
 SkillID int primary key Identity(1,1),
 SkillName varchar(50) not null unique
)

create table EmployeeSkills(
 EmployeeID int,
 SkillID int primary key(EmployeeID,SkillID),
 Foreign key(EmployeeID) references Employees(EmployeeID),
 Foreign key(SkillID) references Skills(SkillID)
)

INSERT INTO Departments (DepartmentName, Manager)
VALUES
('IT', 'Suresh'),
('HR', 'Ramesh'),
('Finance', 'Rajesh'),
('Sales', 'Mahesh');

INSERT INTO Employees
(EmployeeName, Salary, DepartmentID)
VALUES
('Rahul', 65000, 1),
('Priya', 45000, 2),
('Arjun', 85000, 1),
('Sneha', 55000, 3),
('Neha', 75000, 1),
('Vikram', 40000, 4),
('Amit', 60000, 3),
('Sara', 48000, 2);

INSERT INTO Skills (SkillName)
VALUES
('C#'),
('SQL'),
('Java'),
('Python'),
('Excel'),
('Accounting'),
('Recruitment');

INSERT INTO EmployeeSkills
(EmployeeID, SkillID)
VALUES
(1, 1),
(1, 2),
(2, 5),
(2, 7),
(3, 3),
(3, 2),
(4, 5),
(4, 6),
(5, 4),
(5, 2);
select * from Departments;
select * from Employees;
select * from Skills;
select * from EmployeeSkills;