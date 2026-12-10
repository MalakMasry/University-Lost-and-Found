USE master;
GO

IF DB_ID(N'LostAndFoundDB') IS NOT NULL
BEGIN
    ALTER DATABASE LostAndFoundDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE LostAndFoundDB;
END
GO

CREATE DATABASE LostAndFoundDB;
GO

USE LostAndFoundDB;
GO

CREATE TABLE [User] (
    UID          INT IDENTITY(1,1) PRIMARY KEY,
    Email        NVARCHAR(100) NOT NULL UNIQUE,
    [Password]   NVARCHAR(255) NOT NULL,
    FName        NVARCHAR(50)  NOT NULL,
    LName        NVARCHAR(50)  NOT NULL,
    Phone_Number NVARCHAR(20)  NULL
);

CREATE TABLE Student (
    SID   INT PRIMARY KEY,
    Major NVARCHAR(100) NULL,
    UID   INT NOT NULL UNIQUE,
    CONSTRAINT FK_Student_User FOREIGN KEY (UID) REFERENCES [User](UID)
        ON DELETE CASCADE
);

CREATE TABLE Admin (
    UID         INT PRIMARY KEY,
    Admin_Level NVARCHAR(30) NOT NULL,
    CONSTRAINT FK_Admin_User FOREIGN KEY (UID) REFERENCES [User](UID)
        ON DELETE CASCADE
);

CREATE TABLE Staff (
    UID        INT PRIMARY KEY,
    Department NVARCHAR(100) NULL,
    CONSTRAINT FK_Staff_User FOREIGN KEY (UID) REFERENCES [User](UID)
        ON DELETE CASCADE
);

CREATE TABLE Category (
    CID           INT IDENTITY(1,1) PRIMARY KEY,
    Category_Name NVARCHAR(50)  NOT NULL UNIQUE,
    Category_Desc NVARCHAR(255) NULL
);

CREATE TABLE Location (
    LID         INT IDENTITY(1,1) PRIMARY KEY,
    Building    NVARCHAR(50) NOT NULL,
    [Floor]     CHAR(1)      NULL,
    Zone        NVARCHAR(50) NULL,
    Room_number NVARCHAR(20) NULL,
    CONSTRAINT CK_Location_Floor CHECK ([Floor] IN ('G', 'F', 'S'))
);

CREATE TABLE Item (
    IID       INT IDENTITY(1,1) PRIMARY KEY,
    Item_Name NVARCHAR(100) NOT NULL,
    Item_Desc NVARCHAR(500) NULL,
    [Status]  NVARCHAR(20)  NOT NULL DEFAULT 'Unclaimed',
    CID       INT NOT NULL,
    CONSTRAINT CK_Item_Status CHECK ([Status] IN ('Unclaimed', 'Claimed')),
    CONSTRAINT FK_Item_Category FOREIGN KEY (CID) REFERENCES Category(CID)
);

CREATE TABLE Audit_log (
    ALID   INT IDENTITY(1,1) PRIMARY KEY,
    [Date] DATE NOT NULL DEFAULT CAST(GETDATE() AS DATE),
    [Time] TIME NOT NULL DEFAULT CAST(GETDATE() AS TIME(0))
);

CREATE TABLE Lost_item_report (
    LRID        INT IDENTITY(1,1) PRIMARY KEY,
    [Time]      TIME          NOT NULL,
    [Date]      DATE          NOT NULL,
    [Status]    NVARCHAR(20)  NOT NULL DEFAULT 'Pending',
    Description NVARCHAR(500) NULL,
    SID         INT NULL,
    Admin_UID   INT NULL,
    Staff_UID   INT NULL,
    LID         INT NOT NULL,
    ALID        INT NULL,
    IID         INT NOT NULL,
    CONSTRAINT CK_LostReport_Status CHECK ([Status] IN ('Pending', 'Approved', 'Rejected')),
    CONSTRAINT FK_LostReport_Student  FOREIGN KEY (SID)       REFERENCES Student(SID),
    CONSTRAINT FK_LostReport_Admin    FOREIGN KEY (Admin_UID) REFERENCES Admin(UID),
    CONSTRAINT FK_LostReport_Staff    FOREIGN KEY (Staff_UID) REFERENCES Staff(UID),
    CONSTRAINT FK_LostReport_Location FOREIGN KEY (LID)       REFERENCES Location(LID),
    CONSTRAINT FK_LostReport_Audit    FOREIGN KEY (ALID)      REFERENCES Audit_log(ALID),
    CONSTRAINT FK_LostReport_Item     FOREIGN KEY (IID)       REFERENCES Item(IID)
);

CREATE TABLE Found_item_report (
    FRID        INT IDENTITY(1,1) PRIMARY KEY,
    [Time]      TIME          NOT NULL,
    [Date]      DATE          NOT NULL,
    [Status]    NVARCHAR(20)  NOT NULL DEFAULT 'Pending',
    Description NVARCHAR(500) NULL,
    SID         INT NULL,
    Admin_UID   INT NULL,
    Staff_UID   INT NULL,
    LID         INT NOT NULL,
    ALID        INT NULL,
    IID         INT NOT NULL,
    CONSTRAINT CK_FoundReport_Status CHECK ([Status] IN ('Pending', 'Approved', 'Rejected')),
    CONSTRAINT FK_FoundReport_Student  FOREIGN KEY (SID)       REFERENCES Student(SID),
    CONSTRAINT FK_FoundReport_Admin    FOREIGN KEY (Admin_UID) REFERENCES Admin(UID),
    CONSTRAINT FK_FoundReport_Staff    FOREIGN KEY (Staff_UID) REFERENCES Staff(UID),
    CONSTRAINT FK_FoundReport_Location FOREIGN KEY (LID)       REFERENCES Location(LID),
    CONSTRAINT FK_FoundReport_Audit    FOREIGN KEY (ALID)      REFERENCES Audit_log(ALID),
    CONSTRAINT FK_FoundReport_Item     FOREIGN KEY (IID)       REFERENCES Item(IID)
 );

CREATE TABLE Claim_request (
    CRID      INT IDENTITY(1,1) PRIMARY KEY,
    [Time]    TIME          NOT NULL,
    [Date]    DATE          NOT NULL,
    [Status]  NVARCHAR(20)  NOT NULL DEFAULT 'Pending',
    Proof     NVARCHAR(500) NOT NULL,
    SID       INT NOT NULL,
    Staff_UID INT NULL,
    ALID      INT NULL,
    FRID      INT NOT NULL,
    LRID      INT NULL,
    HID       INT NULL,
    CONSTRAINT CK_Claim_Status CHECK ([Status] IN ('Pending', 'Approved', 'Rejected')),
    CONSTRAINT FK_Claim_Student FOREIGN KEY (SID)       REFERENCES Student(SID),
    CONSTRAINT FK_Claim_Staff   FOREIGN KEY (Staff_UID) REFERENCES Staff(UID),
    CONSTRAINT FK_Claim_Audit   FOREIGN KEY (ALID)      REFERENCES Audit_log(ALID),
    CONSTRAINT FK_Claim_Found   FOREIGN KEY (FRID)      REFERENCES Found_item_report(FRID),
    CONSTRAINT FK_Claim_Lost    FOREIGN KEY (LRID)      REFERENCES Lost_item_report(LRID)
);

CREATE TABLE Handover_report (
    HID    INT IDENTITY(1,1) PRIMARY KEY,
    [Date] DATE NOT NULL,
    [Time] TIME NOT NULL,
    ALID   INT NULL,
    CRID   INT NOT NULL,
    CONSTRAINT FK_Handover_Audit FOREIGN KEY (ALID) REFERENCES Audit_log(ALID),
    CONSTRAINT FK_Handover_Claim FOREIGN KEY (CRID) REFERENCES Claim_request(CRID)
);

ALTER TABLE Claim_request
    ADD CONSTRAINT FK_Claim_Handover FOREIGN KEY (HID) REFERENCES Handover_report(HID);
GO


