create database joinsdb;
go

use joinsdb;
go

CREATE TABLE Employees (
    EmployeeID INT PRIMARY KEY,
    EmployeeName VARCHAR(100),
    DepartmentID INT,
    Salary DECIMAL(10,2)
);

CREATE TABLE Departments (
    DepartmentID INT PRIMARY KEY,
    DepartmentName VARCHAR(100)
);

INSERT INTO Employees VALUES
(1, 'Rahul', 101, 60000),
(2, 'Priya', 102, 55000),
(3, 'Arjun', 101, 75000),
(4, 'Sneha', 103, 45000),
(5, 'David', NULL, 50000),
(6, 'Kiran', 999, 65000);

INSERT INTO Departments VALUES
(101, 'IT'),
(102, 'HR'),
(103, 'Finance'),
(104, 'Marketing'),
(105, 'Sales');

select e.EmployeeName, d.DepartmentName 
from Employees e 
inner join Departments d
on e.DepartmentID=d.DepartmentID;

select e.EmployeeName, d.DepartmentName 
from Employees e 
left join Departments d
on e.DepartmentID=d.DepartmentID;

select e.EmployeeName, d.DepartmentName 
from Employees e 
right join Departments d
on e.DepartmentID=d.DepartmentID;

select e.EmployeeName, d.DepartmentName 
from Employees e 
full outer join Departments d
on e.DepartmentID=d.DepartmentID;

with HighSalaryEmployees as(
 select EmployeeId, EmployeeName, Salary 
 from Employees
 where Salary > 60000
)
select * from HighSalaryEmployees;


with EmployeeDetails as(
 select e.EmployeeName,e.Salary,d.DepartmentName
 from Employees e
 inner join Departments d
 on e.DepartmentID=d.DepartmentID
)
select * from EmployeeDetails 
where DepartmentName='IT';

create procedure GetAllEmployees
as 
begin
  select * from Employees;
end;
go

exec GetAllEmployees

create procedure GetAllEmployeesByDepartment
 @DepartmentID int
as 
begin
  select * from Employees
  where DepartmentID=@DepartmentID;
end;
go


exec GetAllEmployeesByDepartment 101;

exec GetAllEmployeesByDepartment 102;

create procedure GetAllEmployeesBySalary
 @MinSalary DECIMAl(10,2),
 @MaxSalary decimal(10,2)
as 
begin
  select * from Employees
  where Salary between @MinSalary and @MaxSalary;
end;
go

exec GetAllEmployeesBySalary 60000,75000


create procedure GetHighSalaryEmployees
 @MinSalary DECIMAl(10,2)=50000
as 
begin
  select * from Employees
  where Salary > @MinSalary;
end;
go

exec GetHighSalaryEmployees

exec GetHighSalaryEmployees 70000


create procedure AddEmployees
 @EmployeeID int,
 @EmployeeName varchar(100),
 @Salary DECIMAl(10,2),
 @DepartmentID int
as 
begin
  insert into Employees
   (EmployeeID,EmployeeName,Salary,DepartmentID)
  values
  (@EmployeeID,@EmployeeName,@Salary,@DepartmentID);
end;
go

exec AddEmployees 10,Raj,34000,103


create procedure FindEmployee
   @EmployeeID int
as 
begin
 if exists (
   select 1
   from Employees
   where EmployeeID= @EmployeeID
 )
 begin
  select * 
  from Employees
  where EmployeeID = @EmployeeID
end 
else
begin
 print 'employee not found'
end
end;
go

exec FindEmployee 1;
exec FindEmployee 999;