Create database EmployeeAttendanceDB



create table Employees
(
    EmployeeId int primary key identity(1,1),
    [Name] varchar(100) NOT NULL,
    Email varchar(100) NOT NULL,
    Department varchar(100) NOT NULL
)




create table Attendance
(
    AttendanceId int primary key identity(1,1),
    EmployeeId int foreign key references Employees(EmployeeId) NOT NULL,
    AttendanceDate date NOT NULL,
    CheckIn time NOT NULL,
    CheckOut time NOT NULL,
)


select * from Employees
select * from Attendance