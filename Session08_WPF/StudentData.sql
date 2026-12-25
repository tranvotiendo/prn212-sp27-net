USE master;
GO

IF DB_ID('StudentManagementDB') IS NOT NULL
BEGIN
    ALTER DATABASE StudentManagementDB
    SET SINGLE_USER WITH ROLLBACK IMMEDIATE;

    DROP DATABASE StudentManagementDB;
END
GO

CREATE DATABASE StudentManagementDB;
GO

USE StudentManagementDB;
GO

CREATE TABLE Students
(
    StudentID VARCHAR(20) PRIMARY KEY,
    StudentName NVARCHAR(100) NOT NULL,
    StudentDOB DATE,
    StudentGender NVARCHAR(10),
    StudentAddress NVARCHAR(200)
);
GO

INSERT INTO Students
(StudentID, StudentName, StudentDOB, StudentGender, StudentAddress)
VALUES
('SE001', 'John Smith', '2004-05-12', 'Male', 'New York, USA'),
('SE002', 'Emily Johnson', '2004-08-20', 'Female', 'Los Angeles, USA'),
('SE003', 'Michael Brown', '2003-11-15', 'Male', 'Chicago, USA'),
('SE004', 'Sophia Williams', '2005-02-25', 'Female', 'Houston, USA'),
('SE005', 'Daniel Davis', '2004-07-10', 'Male', 'San Francisco, USA'),
('SE006', 'Olivia Wilson', '2005-01-18', 'Female', 'Seattle, USA'),
('SE007', 'James Miller', '2003-09-30', 'Male', 'Boston, USA'),
('SE008', 'Isabella Taylor', '2004-12-05', 'Female', 'Miami, USA');

GO

SELECT * FROM Students;
GO

//dotnet ef dbcontext scaffold "Server=(local);uid=sa;pwd=12345;database= StudentManagementDB;TrustServerCertificate=True" Microsoft.EntityFrameworkCore.SqlServer --output-dir Entities --context-dir .\


//dotnet ef dbcontext scaffold "Server=(local);uid=sa;pwd=12345;database= StudentManagementDB;TrustServerCertificate=True" Microsoft.EntityFrameworkCore.SqlServer --output-dir Models
