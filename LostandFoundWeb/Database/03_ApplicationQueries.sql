USE LostAndFoundDB;
GO

-- Login --
DECLARE @Email    NVARCHAR(100) = N'a-ahmed.hassan@zewailcity.edu.eg';
DECLARE @Password NVARCHAR(255) = N'Test@1234';

SELECT U.UID, U.FName, U.LName, U.Email,
       CASE WHEN A.UID  IS NOT NULL THEN 'Admin'
            WHEN SF.UID IS NOT NULL THEN 'Staff'
            WHEN ST.UID IS NOT NULL THEN 'Student' END AS Role,
       ST.SID
FROM [User] U
LEFT JOIN Admin   A  ON A.UID  = U.UID
LEFT JOIN Staff   SF ON SF.UID = U.UID
LEFT JOIN Student ST ON ST.UID = U.UID
WHERE U.Email = @Email
  AND U.[Password] = CONVERT(NVARCHAR(255), HASHBYTES('SHA2_256', @Password), 2);
GO

-- Sign up --
DECLARE @Email    NVARCHAR(100) = N's-test.user@zewailcity.edu.eg';
DECLARE @Password NVARCHAR(255) = N'Test@1234';
DECLARE @FName    NVARCHAR(50)  = N'Test';
DECLARE @LName    NVARCHAR(50)  = N'User';
DECLARE @Phone    NVARCHAR(20)  = N'01000000000';
DECLARE @SID      INT           = 202699999;
DECLARE @Major    NVARCHAR(100) = N'DSAI';

SET XACT_ABORT ON;
BEGIN TRANSACTION;

INSERT INTO [User] (Email, [Password], FName, LName, Phone_Number)
VALUES (@Email, CONVERT(NVARCHAR(255), HASHBYTES('SHA2_256', @Password), 2),
        @FName, @LName, @Phone);

INSERT INTO Student (SID, Major, UID)
VALUES (@SID, @Major, SCOPE_IDENTITY());

SELECT U.UID, U.Email, S.SID, S.Major
FROM [User] U INNER JOIN Student S ON S.UID = U.UID
WHERE U.Email = @Email;

ROLLBACK TRANSACTION;
GO

-- Change password --
DECLARE @UID         INT           = 2001;
DECLARE @OldPassword NVARCHAR(255) = N'Test@1234';
DECLARE @NewPassword NVARCHAR(255) = N'NewPass@5678';

SET XACT_ABORT ON;
BEGIN TRANSACTION;

UPDATE [User]
SET [Password] = CONVERT(NVARCHAR(255), HASHBYTES('SHA2_256', @NewPassword), 2)
WHERE UID = @UID
  AND [Password] = CONVERT(NVARCHAR(255), HASHBYTES('SHA2_256', @OldPassword), 2);

SELECT @@ROWCOUNT AS RowsChanged;

ROLLBACK TRANSACTION;
GO

-- Statistic: items by category --
SELECT C.Category_Name, COUNT(I.IID) AS ItemCount
FROM Category C
LEFT JOIN Item I ON I.CID = C.CID
GROUP BY C.Category_Name
ORDER BY ItemCount DESC;
GO

-- Statistic: reports by location --
SELECT L.Building, L.[Floor], L.Zone, L.Room_number, COUNT(*) AS ReportCount
FROM (SELECT LID FROM Lost_item_report
      UNION ALL
      SELECT LID FROM Found_item_report) R
INNER JOIN Location L ON L.LID = R.LID
GROUP BY L.Building, L.[Floor], L.Zone, L.Room_number
ORDER BY ReportCount DESC;
GO

-- Statistic: claims by status and approval rate --
SELECT [Status], COUNT(*) AS Total
FROM Claim_request
GROUP BY [Status];

SELECT CAST(100.0 * SUM(CASE WHEN [Status] = 'Approved' THEN 1 ELSE 0 END)
            / NULLIF(SUM(CASE WHEN [Status] IN ('Approved', 'Rejected') THEN 1 ELSE 0 END), 0)
            AS DECIMAL(5,2)) AS ApprovalRatePercent
FROM Claim_request;
GO

-- Statistic: lost vs found counts --
SELECT 'Lost'  AS ReportType, COUNT(*) AS Total FROM Lost_item_report
UNION ALL
SELECT 'Found' AS ReportType, COUNT(*) AS Total FROM Found_item_report;
GO

-- Statistic: handovers per month
SELECT FORMAT([Date], 'yyyy-MM') AS [Month], COUNT(*) AS Handovers
FROM Handover_report
GROUP BY FORMAT([Date], 'yyyy-MM')
ORDER BY [Month];
GO

-- Submit Lost Report --
INSERT INTO Item (Item_Name, Item_Desc, CID)
VALUES (N'Blue pen', N'Blue ink pen with a silver clip', 6);

INSERT INTO Lost_item_report ([Time], [Date], Description, SID, LID, IID)
SELECT '10:00', '2026-12-10', N'Blue ink pen with a silver clip', 202600710, 1, MAX(IID)
FROM Item;
GO


-- Submit Found Report --
INSERT INTO Item (Item_Name, Item_Desc, CID)
VALUES (N'Black belt', N'Black leather belt', 7);

INSERT INTO Found_item_report ([Time], [Date], Description, SID, LID, IID)
SELECT '10:00', '2026-12-10', N'Black leather belt', 202600710, 1, MAX(IID)
FROM Item;
GO


-- Submit Claim Request --
INSERT INTO Claim_request ([Time], [Date], Proof, SID, FRID)
VALUES ('11:00', '2026-12-10', N'My initials are written on the back', 202600710, 5);
GO


-- My Requests --
SELECT 'Lost report' AS RequestType, I.Item_Name, R.[Date], R.[Status]
FROM Lost_item_report R Inner Join Item I ON R.IID = I.IID
WHERE R.SID = 202600710
UNION
SELECT 'Found report' AS RequestType, I.Item_Name, R.[Date], R.[Status]
FROM Found_item_report R Inner Join Item I ON R.IID = I.IID
WHERE R.SID = 202600710
UNION
SELECT 'Claim' AS RequestType, I.Item_Name, C.[Date], C.[Status]
FROM Claim_request C
Inner Join Found_item_report F ON C.FRID = F.FRID
Inner Join Item I ON F.IID = I.IID
WHERE C.SID = 202600710
ORDER BY [Date] DESC;
GO


-- Requests submitted --
SELECT COUNT(*) AS LostReports  FROM Lost_item_report  WHERE SID = 202600710;
SELECT COUNT(*) AS FoundReports FROM Found_item_report WHERE SID = 202600710;
SELECT COUNT(*) AS Claims       FROM Claim_request     WHERE SID = 202600710;

-- Items claimed --
SELECT I.Item_Name, C.[Date] AS ClaimDate, H.[Date] AS HandoverDate
FROM Claim_request C
Inner Join Found_item_report F ON C.FRID = F.FRID
Inner Join Item I ON F.IID = I.IID
LEFT OUTER JOIN Handover_report H ON H.CRID = C.CRID
WHERE C.SID = 202600710 And C.[Status] = 'Approved'
ORDER BY C.[Date] DESC;
GO

-- Browse approved found items --
Select F.FRID, I.Item_Name, CT.Category_Name, L.Building, L.[Floor], L.Zone, L.Room_number, F.[Date], I.[Status]
From Found_item_report F
Inner Join Item I On F.IID = I.IID
Inner Join Category CT On I.CID = CT.CID
Inner Join Location L On F.LID = L.LID
Where F.[Status] = 'Approved'
Order By F.[Date] Desc;

-- Browse approved lost items --
Select R.LRID, I.Item_Name, CT.Category_Name, L.Building, L.[Floor], L.Zone, L.Room_number, R.[Date], I.[Status]
From Lost_item_report R
Inner Join Item I On R.IID = I.IID
Inner Join Category CT On I.CID = CT.CID
Inner Join Location L On R.LID = L.LID
Where R.[Status] = 'Approved'
Order By R.[Date] Desc;

-- Filter found items by category, location and status --
Select F.FRID, I.Item_Name, CT.Category_Name, L.Building, F.[Date], I.[Status]
From Found_item_report F
Inner Join Item I On F.IID = I.IID
Inner Join Category CT On I.CID = CT.CID
Inner Join Location L On F.LID = L.LID
Where F.[Status] = 'Approved'
 And CT.CID = 1
 And L.LID = 1
 And I.[Status] = 'Unclaimed'
Order By F.[Date] Desc;
GO

-- Found item details --
Select F.FRID, F.[Date], F.[Time], F.[Status] AS ReportStatus, F.Description,
       I.Item_Name, I.Item_Desc, I.[Status] AS ItemStatus,
       CT.Category_Name, L.Building, L.[Floor], L.Zone, L.Room_number,
       U.FName AS ReportedBy
From Found_item_report F
Inner Join Item I On F.IID = I.IID
Inner Join Category CT On I.CID = CT.CID
Inner Join Location L On F.LID = L.LID
Left Outer Join Student S On F.SID = S.SID
Left Outer Join [User] U On S.UID = U.UID
Where F.FRID = 1;

-- Lost item details --
Select R.LRID, R.[Date], R.[Time], R.[Status] AS ReportStatus, R.Description,
       I.Item_Name, I.Item_Desc, I.[Status] AS ItemStatus,
       CT.Category_Name, L.Building, L.[Floor], L.Zone, L.Room_number,
       U.FName AS ReportedBy
From Lost_item_report R
Inner Join Item I On R.IID = I.IID
Inner Join Category CT On I.CID = CT.CID
Inner Join Location L On R.LID = L.LID
Left Outer Join Student S On R.SID = S.SID
Left Outer Join [User] U On S.UID = U.UID
Where R.LRID = 1;

-- Claims on a found item --
Select C.CRID, C.[Date], C.[Status]
From Claim_request C
Where C.FRID = 1;
GO


-- Pending found reports --
Select F.FRID, F.[Date], F.Description, I.Item_Name, CT.Category_Name, L.Building
From Found_item_report F
Inner Join Item I On F.IID = I.IID
Inner Join Category CT On I.CID = CT.CID
Inner Join Location L On F.LID = L.LID
Where F.[Status] = 'Pending'
Order By F.[Date];

-- Pending lost reports --
Select R.LRID, R.[Date], R.Description, I.Item_Name, CT.Category_Name, L.Building
From Lost_item_report R
Inner Join Item I On R.IID = I.IID
Inner Join Category CT On I.CID = CT.CID
Inner Join Location L On R.LID = L.LID
Where R.[Status] = 'Pending'
Order By R.[Date];
GO


-- Review Pending Claims --
Select C.CRID, C.[Date], C.Proof, I.Item_Name, U.FName, U.LName, U.Email, U.Phone_Number
From Claim_request C
Inner Join Found_item_report F On C.FRID = F.FRID
Inner Join Item I On F.IID = I.IID
Inner Join Student S On C.SID = S.SID
Inner Join [User] U On S.UID = U.UID
Where C.[Status] = 'Pending'
Order By C.[Date];
GO

-- Approve a claim --
Update Claim_request
Set [Status] = 'Approved', Staff_UID = (Select MIN(UID) From Staff)
Where CRID = 8 And [Status] = 'Pending';

-- Reject a claim --
Update Claim_request
Set [Status] = 'Rejected', Staff_UID = (Select MIN(UID) From Staff)
Where CRID = 9 And [Status] = 'Pending';

-- Approve a found report --
Update Found_item_report
Set [Status] = 'Approved', Staff_UID = (Select MIN(UID) From Staff)
Where FRID = 10 And [Status] = 'Pending';

-- Reject a lost report --
Update Lost_item_report
Set [Status] = 'Rejected', Staff_UID = (Select MIN(UID) From Staff)
Where LRID = 10 And [Status] = 'Pending';
GO


-- Approved claims waiting for handover --
Select C.CRID, I.Item_Name, U.FName, U.LName
From Claim_request C
Inner Join Found_item_report F On C.FRID = F.FRID
Inner Join Item I On F.IID = I.IID
Inner Join Student S On C.SID = S.SID
Inner Join [User] U On S.UID = U.UID
Where C.[Status] = 'Approved' And C.HID IS NULL;

-- Record the handover --
Insert Into Handover_report ([Date], [Time], CRID)
Values (CAST(GETDATE() AS DATE), CAST(GETDATE() AS TIME(0)), 23);

-- Link the handover to the claim --
Update Claim_request
Set HID = (Select HID From Handover_report Where CRID = 23)
Where CRID = 23;

-- Mark the item as claimed --
Update Item
Set [Status] = 'Claimed'
Where IID = (Select F.IID
             From Found_item_report F
             Inner Join Claim_request C On C.FRID = F.FRID
             Where C.CRID = 23);

-- Recent handovers --
Select TOP 10 H.HID, H.[Date], H.[Time], I.Item_Name, U.FName, U.LName
From Handover_report H
Inner Join Claim_request C On H.CRID = C.CRID
Inner Join Found_item_report F On C.FRID = F.FRID
Inner Join Item I On F.IID = I.IID
Inner Join Student S On C.SID = S.SID
Inner Join [User] U On S.UID = U.UID
Order By H.[Date] Desc, H.[Time] Desc;
GO


-- List students --
SELECT U.UID, U.FName, U.LName, U.Email, U.Phone_Number, S.SID, S.Major
FROM [User] AS U INNER JOIN Student AS S ON U.UID = S.UID;

-- List staff --
SELECT U.UID, U.FName, U.LName, U.Email, U.Phone_Number, ST.Department
FROM [User] AS U INNER JOIN Staff AS ST ON U.UID = ST.UID;

-- Add student --
INSERT INTO [User] (Email, [Password], FName, LName, Phone_Number)
VALUES (N's-test.student@zewailcity.edu.eg', CONVERT(NVARCHAR(255), HASHBYTES('SHA2_256', N'Test@1234'), 2), N'Test', N'Student', N'01299999999');

INSERT INTO Student (SID, Major, UID)
VALUES (202599999, N'DSAI',
        (SELECT UID FROM [User] WHERE Email = N's-test.student@zewailcity.edu.eg'));

-- Add staff --
INSERT INTO [User] (Email, [Password], FName, LName, Phone_Number)
VALUES (N'test.staff@zewailcity.edu.eg', CONVERT(NVARCHAR(255), HASHBYTES('SHA2_256', N'Test@1234'), 2), N'Test', N'Staff', N'01188888888');

INSERT INTO Staff (UID, Department)
VALUES ((SELECT UID FROM [User] WHERE Email = N'test.staff@zewailcity.edu.eg'),
        N'Security Office');

-- Add admin --
INSERT INTO [User] (Email, [Password], FName, LName, Phone_Number)
VALUES (N'a-test.admin@zewailcity.edu.eg', CONVERT(NVARCHAR(255), HASHBYTES('SHA2_256', N'Test@1234'), 2), N'Test', N'Admin', N'01099999999');

INSERT INTO Admin (UID, Admin_Level)
VALUES ((SELECT UID FROM [User] WHERE Email = N'a-test.admin@zewailcity.edu.eg'),
        N'Admin');

-- Edit accounts --
UPDATE [User]
SET FName = N'NewName', LName = N'NewLast', Phone_Number = N'01277777777'
WHERE Email = N's-test.student@zewailcity.edu.eg';

UPDATE Student
SET Major = N'SWD'
WHERE SID = 202599999;

UPDATE Staff
SET Department = N'Library'
WHERE UID = (SELECT UID FROM [User] WHERE Email = N'test.staff@zewailcity.edu.eg');

-- Remove accounts --
DELETE FROM [User] WHERE Email = N's-test.student@zewailcity.edu.eg';
DELETE FROM [User] WHERE Email = N'test.staff@zewailcity.edu.eg';
DELETE FROM [User] WHERE Email = N'a-test.admin@zewailcity.edu.eg';
GO


-- Manage Categories --
SELECT CID, Category_Name, Category_Desc
FROM Category
ORDER BY Category_Name;

INSERT INTO Category (Category_Name, Category_Desc)
VALUES (N'Test Category', N'Category for testing');

UPDATE Category
SET Category_Name = N'Test Category 2', Category_Desc = N'Updated description'
WHERE Category_Name = N'Test Category';

DELETE FROM Category
WHERE Category_Name = N'Test Category 2';
GO


-- Manage Locations --
SELECT LID, Building, [Floor], Zone, Room_number
FROM Location
ORDER BY Building, [Floor], Zone;

INSERT INTO Location (Building, [Floor], Zone, Room_number)
VALUES (N'Helmy Building', 'G', 'B', '99');

UPDATE Location
SET Zone = 'C', Room_number = '98'
WHERE Building = N'Helmy Building' And Room_number = '99';

DELETE FROM Location
WHERE Building = N'Helmy Building' And Room_number = '98';
GO


-- Audit Logs --
SELECT ALID, [Date], [Time]
FROM Audit_log
ORDER BY [Date] DESC, [Time] DESC;
GO