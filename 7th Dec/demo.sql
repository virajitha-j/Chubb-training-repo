CREATE DATABASE EmployeeDB
GO

USE EmployeeDB
GO

create table Employees(
  EmployeeID INT PRIMARY KEY IDENTITY(1,1),
  EmployeeName VARCHAR(100) NOT NULL,
  Department varchar(50),
  Salary DECIMAL(10,2),
  City varchar(50),
  JoiningDate date
);

insert into Employees(
EmployeeName,Department,Salary,City,JoiningDate)
values
('rahul sharma','IT',65000,'Hyderabad','2024-01-15')

SELECT TOP (1000) [EmployeeID]
      ,[EmployeeName]
      ,[Department]
      ,[Salary]
      ,[City]
      ,[JoiningDate]
  FROM [EmployeeDB].[dbo].[Employees]

SELECT * FROM Employees;

INSERT INTO Employees
(EmployeeName, Department, Salary, City, JoiningDate)
VALUES
('Priya Reddy', 'HR', 45000, 'Bangalore', '2023-06-10'),
('Arjun Kumar', 'IT', 85000, 'Hyderabad', '2022-03-12'),
('Sneha Patel', 'Finance', 55000, 'Mumbai', '2024-02-20'),
('Vikram Singh', 'Sales', 40000, 'Delhi', '2025-01-10'),
('Neha Gupta', 'IT', 75000, 'Bangalore', '2023-07-15'),
('Amit Verma', 'Finance', 60000, 'Mumbai', '2022-11-25'),
('Sara Ahmed', 'HR', 48000, 'Hyderabad', '2024-08-12'),
('Rohit Das', 'Sales', 52000, 'Delhi', '2023-09-18'),
('Anjali Rao', 'IT', 95000, 'Hyderabad', '2021-05-22');

select * from Employees

select EmployeeName,Department from Employees;

select * from Employees where Department='IT' and city='Hyderabad'

update Employees
set salary=5000,
city='Hyderabad' where EmployeeID=2;

delete from Employees where EmployeeID=5;

delete from Employees where city='Delhi';

select * from Employees ;