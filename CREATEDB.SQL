-- Create the database
CREATE DATABASE IF NOT EXISTS defect_tracking_system;
USE defect_tracking_system;

-- 1. Roles Table
CREATE TABLE IF NOT EXISTS tblRoles (
    RoleId INT AUTO_INCREMENT PRIMARY KEY,
    RoleName VARCHAR(100),
    Description TEXT,
    EmailId VARCHAR(100)
);

-- Insert sample roles
INSERT INTO tblRoles (RoleName, Description, EmailId)
VALUES ('Administrator', 'Full access to system', 'admin@mail.com');

-- 2. User Accounts Table
CREATE TABLE IF NOT EXISTS tblUsersAccountDetails (
    UserAccountId INT AUTO_INCREMENT PRIMARY KEY,
    FirstName VARCHAR(100),
    LastName VARCHAR(100),
    Gender VARCHAR(10),
    Qualification VARCHAR(100),
    DateOfJoining DATE,
    Designation VARCHAR(100),
    Address TEXT,
    EmailId VARCHAR(100),
    ContactNo VARCHAR(20),
    RoleId INT,
    FOREIGN KEY (RoleId) REFERENCES tblRoles(RoleId)
);

-- Insert sample user
INSERT INTO tblUsersAccountDetails 
(FirstName, LastName, Gender, Qualification, DateOfJoining, Designation, Address, EmailId, ContactNo, RoleId)
VALUES
('Test', 'User', 'Male', 'MCA', '2024-07-01', 'Developer', '123 Main Street', 'testuser@mail.com', '9999999999', 1);

-- 3. Login Table
CREATE TABLE IF NOT EXISTS tblUserLoginDetails (
    UserName VARCHAR(100) PRIMARY KEY,
    UserAccountId INT,
    PassWord VARCHAR(255),
    HintQuestion VARCHAR(255),
    Answer VARCHAR(255),
    RoleId INT,
    FOREIGN KEY (UserAccountId) REFERENCES tblUsersAccountDetails(UserAccountId),
    FOREIGN KEY (RoleId) REFERENCES tblRoles(RoleId)
);

-- Optional sample login
INSERT INTO tblUserLoginDetails 
(UserName, UserAccountId, PassWord, HintQuestion, Answer, RoleId)
VALUES ('testuser', 1, 'test123', 'Your birth place?', 'TestCity', 1);

-- 4. Software Types Table
CREATE TABLE IF NOT EXISTS tblSoftWareTypes (
    SoftWareTypeId INT AUTO_INCREMENT PRIMARY KEY,
    TypeName VARCHAR(100),
    Model VARCHAR(100),
    Description TEXT,
    Remarks TEXT
);

INSERT INTO tblSoftWareTypes (TypeName, Model, Description, Remarks)
VALUES ('Web App', 'MVC', 'ASP.NET Web System', 'None');

-- 5. Software Details Table
CREATE TABLE IF NOT EXISTS tblSoftWareDetails (
    SoftWareId INT AUTO_INCREMENT PRIMARY KEY,
    Title VARCHAR(100),
    NoOfModules INT,
    Description TEXT,
    PlatForm VARCHAR(100),
    Tested BOOLEAN,
    SoftWareTypeId INT,
    DateOfArrived DATE,
    FOREIGN KEY (SoftWareTypeId) REFERENCES tblSoftWareTypes(SoftWareTypeId)
);

INSERT INTO tblSoftWareDetails 
(Title, NoOfModules, Description, PlatForm, Tested, SoftWareTypeId, DateOfArrived)
VALUES ('Bug Tracker', 3, 'Tracks software defects', 'ASP.NET Core', 1, 1, '2024-06-01');

-- 6. Module Details Table
CREATE TABLE IF NOT EXISTS tblModuleDetails (
    ModuleId INT AUTO_INCREMENT PRIMARY KEY,
    Name VARCHAR(100),
    Description TEXT,
    NoOfTasks INT,
    SoftWareId INT,
    Remarks TEXT,
    ModifiedDate DATE,
    FOREIGN KEY (SoftWareId) REFERENCES tblSoftWareDetails(SoftWareId)
);

INSERT INTO tblModuleDetails 
(Name, Description, NoOfTasks, SoftWareId, Remarks, ModifiedDate)
VALUES ('Login Module', 'Handles login/logout', 2, 1, 'N/A', '2024-06-10');

-- 7. Defect Types Table
CREATE TABLE IF NOT EXISTS tblDefectTypes (
    DefectTypeId INT AUTO_INCREMENT PRIMARY KEY,
    DefectTypeName VARCHAR(100),
    TargetEmailId VARCHAR(100),
    Description TEXT,
    ModifiedDate DATE,
    Status VARCHAR(50)
);

INSERT INTO tblDefectTypes 
(DefectTypeName, TargetEmailId, Description, ModifiedDate, Status)
VALUES ('UI Bug', 'admin@mail.com', 'User interface issue', '2024-07-01', 'Active');

-- 8. Defect Details Table
CREATE TABLE IF NOT EXISTS tblDefectDetails (
    DefectId INT AUTO_INCREMENT PRIMARY KEY,
    UserAccountId INT,
    UserName VARCHAR(100),
    MailFrom VARCHAR(100),
    SoftWareId INT,
    ModuleId INT,
    ModuleName VARCHAR(100),
    Description TEXT,
    DefectTypeId INT,
    DefectTypeName VARCHAR(100),
    MailTo VARCHAR(100),
    RoleId INT,
    Status VARCHAR(100),
    SendingDate DATETIME,
    FOREIGN KEY (UserAccountId) REFERENCES tblUsersAccountDetails(UserAccountId),
    FOREIGN KEY (SoftWareId) REFERENCES tblSoftWareDetails(SoftWareId),
    FOREIGN KEY (ModuleId) REFERENCES tblModuleDetails(ModuleId),
    FOREIGN KEY (DefectTypeId) REFERENCES tblDefectTypes(DefectTypeId),
    FOREIGN KEY (RoleId) REFERENCES tblRoles(RoleId)
);

-- 9. Software Assignment Table
CREATE TABLE IF NOT EXISTS tblSoftWareAssign (
    AssignId INT AUTO_INCREMENT PRIMARY KEY,
    EmpId INT,
    Name VARCHAR(100),
    Qualification VARCHAR(100),
    SoftWareId INT,
    ModuleId INT,
    ModuleName VARCHAR(100),
    DateOfAssign DATE,
    FOREIGN KEY (EmpId) REFERENCES tblUsersAccountDetails(UserAccountId),
    FOREIGN KEY (SoftWareId) REFERENCES tblSoftWareDetails(SoftWareId),
    FOREIGN KEY (ModuleId) REFERENCES tblModuleDetails(ModuleId)
);

-- 10. Mail Details Table
CREATE TABLE IF NOT EXISTS tblMailDetails (
    MailNo INT AUTO_INCREMENT PRIMARY KEY,
    DefectId INT,
    UserAccountId INT,
    MailFrom VARCHAR(100),
    MailTo VARCHAR(100),
    Description TEXT,
    Status VARCHAR(50),
    SendingDate DATETIME,
    FOREIGN KEY (DefectId) REFERENCES tblDefectDetails(DefectId),
    FOREIGN KEY (UserAccountId) REFERENCES tblUsersAccountDetails(UserAccountId)
);
