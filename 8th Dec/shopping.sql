create database ShoppingDB
go

use ShoppingDB
go

create table Customers(
CustomerID int primary key identity(1,1),
CustomerName varchar(100) not null,
Email varchar(50) unique,
city varchar(50)
)

create table Orders(
OrderID int primary key identity(101,1),
CustomerID int,
Foreign key(CustomerID) references Customers(CustomerID),
OrderDate date,
Amount int
)

insert into Customers (CustomerName, Email, City)
values
('Kiran', 'kiran@example.com', 'Hyderabad'),
('Meera', 'meera@example.com', 'Mumbai'),
('David', 'david@example.com', 'Bangalore'),
('Farhan', 'farhan@example.com', 'Delhi'),
('Kavya', 'kavya@example.com', 'Chennai');

insert into Orders (CustomerID, OrderDate, Amount)
values
(1, '2026-12-01', 15000),
(2, '2026-12-02', 8500),
(1, '2026-12-03', 22000),
(3, '2026-12-04', 4500),
(4, '2026-12-05', 12000);

select * from Customers;
select * from Orders;

update Customers set city='Hyderabad' where CustomerID=2;

select * from Customers;