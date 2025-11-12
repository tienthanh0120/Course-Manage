-- =======================================
-- Tạo Database
-- =======================================
CREATE DATABASE CourseManagerAPI;
GO
USE CourseManagerAPI;
GO

-- =======================================
-- Bảng Subjects (Môn học)
-- =======================================
CREATE TABLE Subjects (
    SubjectId INT IDENTITY(1,1) PRIMARY KEY,
    SubjectName NVARCHAR(200) NOT NULL,
    SubjectCode NVARCHAR(50) UNIQUE NOT NULL,
    NumberOfClass INT DEFAULT 0
);

-- =======================================
-- Bảng Account (Người dùng)
-- UserRole: 1 = Admin, 2 = Teacher, 3 = Student
-- =======================================
CREATE TABLE Account (
    AccountId INT IDENTITY(1,1) PRIMARY KEY,
    AccountName NVARCHAR(100) NOT NULL UNIQUE,
    AccountPassword NVARCHAR(255) NOT NULL,
    UserName NVARCHAR(200) NOT NULL,
    UserPhone NVARCHAR(20),
    Dob DATE,
    NumberOfClass INT DEFAULT 0,
    UserRole INT NOT NULL CHECK(UserRole IN (1,2,3))
);

-- =======================================
-- Bảng Class (Lớp học cho môn học)
-- =======================================
CREATE TABLE Class (
    ClassId INT IDENTITY(1,1) PRIMARY KEY,
    SubjectId INT NOT NULL FOREIGN KEY REFERENCES Subjects(SubjectId),
    ClassCode NVARCHAR(50) UNIQUE NOT NULL,
    Slot INT NOT NULL,                -- số lượng buổi
    ClassEmpty INT,                   -- số chỗ trống
    StartDate DATE,
    EndDate DATE,
    ClassStatus NVARCHAR(50) DEFAULT 'Open' CHECK (ClassStatus IN ('Open','Closed','Cancelled')),
    DaySlot1 NVARCHAR(20),            -- ví dụ: Monday
    DaySlot2 NVARCHAR(20)             -- ví dụ: Wednesday
);

-- =======================================
-- Bảng TeacherAssignment (Giáo viên nhận lớp)
-- để kiểm tra trùng lịch dạy
-- =======================================
CREATE TABLE TeacherAssignment (
    AssignmentId INT IDENTITY(1,1) PRIMARY KEY,
    ClassId INT NOT NULL FOREIGN KEY REFERENCES Class(ClassId),
    TeacherId INT NOT NULL FOREIGN KEY REFERENCES Account(AccountId)
);

-- =======================================
-- Bảng Classdetail (Học viên trong lớp)
-- Quan hệ N-N giữa Account (Student) và Class
-- =======================================
CREATE TABLE Classdetail (
    DetailId INT IDENTITY(1,1) PRIMARY KEY,
    ClassId INT NOT NULL FOREIGN KEY REFERENCES Class(ClassId),
    AccountId INT NOT NULL FOREIGN KEY REFERENCES Account(AccountId),
    CONSTRAINT UQ_Classdetail UNIQUE (ClassId, AccountId)
);

-- =======================================
-- Bảng ClassSession (Các buổi học của 1 lớp)
-- =======================================
CREATE TABLE ClassSession (
    SessionId INT IDENTITY(1,1) PRIMARY KEY,
    ClassId INT NOT NULL FOREIGN KEY REFERENCES Class(ClassId),
    SessionDate DATE NOT NULL,
    StartTime TIME,
    EndTime TIME,
    CONSTRAINT UQ_Session UNIQUE (ClassId, SessionDate, StartTime)
);

-- =======================================
-- Bảng Attendance (Điểm danh)
-- =======================================
CREATE TABLE Attendance (
    AttendanceId INT IDENTITY(1,1) PRIMARY KEY,
    SessionId INT NOT NULL FOREIGN KEY REFERENCES ClassSession(SessionId),
    StudentId INT NOT NULL FOREIGN KEY REFERENCES Account(AccountId),
    Status NVARCHAR(50) CHECK (Status IN ('Present','Absent','Late','Excused')),
    MarkedAt DATETIME DEFAULT GETDATE(),
    CONSTRAINT UQ_Attendance UNIQUE (SessionId, StudentId)
);
-- =======================================
-- Thêm dữ liệu test
-- =======================================

-- Thêm môn học
INSERT INTO Subjects (SubjectName, SubjectCode, NumberOfClass)
VALUES 
(N'Lập trình C# cơ bản', 'PRN212', 1),
(N'Cơ sở dữ liệu', 'DBI202', 1);

-- Thêm tài khoản
INSERT INTO Account (AccountName, AccountPassword, UserName, UserPhone, Dob, NumberOfClass, UserRole)
VALUES
('admin', '123456', N'Quản trị viên', '0901111111', '1990-01-01', 0, 1), -- Admin
('teacher1', '123456', N'Nguyễn Văn Giáo', '0902222222', '1985-05-20', 0, 2), -- Giáo viên
('student1', '123456', N'Lê Văn Học', '0903333333', '2003-09-15', 0, 3), -- Học sinh
('student2', '123456', N'Trần Thị Sinh', '0904444444', '2002-12-25', 0, 3);

-- Thêm lớp học
INSERT INTO Class (SubjectId, ClassCode, Slot, ClassEmpty, StartDate, EndDate, ClassStatus, DaySlot1, DaySlot2)
VALUES
(1, 'PRN212_1', 20, 30, '2025-09-15', '2025-12-15', 'Open', 'Monday', 'Wednesday'),
(2, 'DBI202-B', 10, 25, '2025-09-20', '2025-12-20', 'Open', 'Tuesday', 'Thursday');

-- Gán giáo viên cho lớp
INSERT INTO TeacherAssignment (ClassId, TeacherId)
VALUES
(1, 2), -- teacher1 dạy CSD101-A
(2, 2); -- teacher1 dạy DBI202-B

-- Đăng ký học viên vào lớp
INSERT INTO Classdetail (ClassId, AccountId)
VALUES
(1, 3), -- student1 học lớp CSD101-A
(1, 4), -- student2 học lớp CSD101-A
(2, 3); -- student1 học lớp DBI202-B

-- Thêm buổi học (ClassSession)
INSERT INTO ClassSession (ClassId, SessionDate, StartTime, EndTime)
VALUES
(1, '2025-09-15', '08:00', '10:00'),
(1, '2025-09-17', '08:00', '10:00'),
(2, '2025-09-20', '13:00', '15:00');

-- Điểm danh (Attendance)
INSERT INTO Attendance (SessionId, StudentId, Status)
VALUES
(1, 3, 'Present'), -- student1 đi học buổi 1
(1, 4, 'Absent'),  -- student2 vắng buổi 1
(2, 3, 'Late');    -- student1 đi muộn buổi 2
