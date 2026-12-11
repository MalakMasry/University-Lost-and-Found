USE LostAndFoundDB;

INSERT INTO Item (Item_Name, Item_Desc, CID)
VALUES (N'Blue pen', N'Blue ink pen with a silver clip', 6);

INSERT INTO Lost_item_report ([Time], [Date], Description, SID, LID, IID)
SELECT '10:00', '2026-12-10', N'Blue ink pen with a silver clip', 202600710, 1, MAX(IID)
FROM Item;

INSERT INTO Item (Item_Name, Item_Desc, CID)
VALUES (N'Black belt', N'Black leather belt', 7);

INSERT INTO Found_item_report ([Time], [Date], Description, SID, LID, IID)
SELECT '10:00', '2026-12-10', N'Black leather belt', 202600710, 1, MAX(IID)
FROM Item;

INSERT INTO Claim_request ([Time], [Date], Proof, SID, FRID)
VALUES ('11:00', '2026-12-10', N'My initials are written on the back', 202600710, 5);

SELECT 'Lost report' AS RequestType, I.Item_Name, R.[Date], R.[Status]
FROM Lost_item_report R INNER JOIN Item I ON R.IID = I.IID
WHERE R.SID = 202600710
UNION
SELECT 'Found report' AS RequestType, I.Item_Name, R.[Date], R.[Status]
FROM Found_item_report R INNER JOIN Item I ON R.IID = I.IID
WHERE R.SID = 202600710
UNION
SELECT 'Claim' AS RequestType, I.Item_Name, C.[Date], C.[Status]
FROM Claim_request C
INNER JOIN Found_item_report F ON C.FRID = F.FRID
INNER JOIN Item I ON F.IID = I.IID
WHERE C.SID = 202600710
ORDER BY [Date] DESC;

SELECT COUNT(*) AS LostReports  FROM Lost_item_report  WHERE SID = 202600710;
SELECT COUNT(*) AS FoundReports FROM Found_item_report WHERE SID = 202600710;
SELECT COUNT(*) AS Claims       FROM Claim_request     WHERE SID = 202600710;

SELECT I.Item_Name, C.[Date] AS ClaimDate, H.[Date] AS HandoverDate
FROM Claim_request C
INNER JOIN Found_item_report F ON C.FRID = F.FRID
INNER JOIN Item I ON F.IID = I.IID
LEFT OUTER JOIN Handover_report H ON H.CRID = C.CRID
WHERE C.SID = 202600710 AND C.[Status] = 'Approved'
ORDER BY C.[Date] DESC;

--------------------------------------------------------------------------------------------------------------------------

SELECT U.UID, U.FName, U.LName, U.Email, U.Phone_Number, S.SID, S.Major
FROM [User] AS U INNER JOIN Student AS S ON U.UID = S.UID;

SELECT U.UID, U.FName, U.LName, U.Email, U.Phone_Number, ST.Department
FROM [User] AS U INNER JOIN Staff AS ST ON U.UID = ST.UID;

INSERT INTO [User] (Email, [Password], FName, LName, Phone_Number)
VALUES (N's-test.student@zewailcity.edu.eg', N'Test@1234', N'Test', N'Student', N'01299999999');

INSERT INTO Student (SID, Major, UID)
VALUES (202599999, N'DSAI',
        (SELECT UID FROM [User] WHERE Email = N's-test.student@zewailcity.edu.eg'));

INSERT INTO [User] (Email, [Password], FName, LName, Phone_Number)
VALUES (N'test.staff@zewailcity.edu.eg', N'Test@1234', N'Test', N'Staff', N'01188888888');

INSERT INTO Staff (UID, Department)
VALUES ((SELECT UID FROM [User] WHERE Email = N'test.staff@zewailcity.edu.eg'),
        N'Security Office');

UPDATE [User]
SET FName = N'NewName', LName = N'NewLast', Phone_Number = N'01277777777'
WHERE Email = N's-test.student@zewailcity.edu.eg';

UPDATE Student
SET Major = N'SWD'
WHERE SID = 202599999;

UPDATE Staff
SET Department = N'Library'
WHERE UID = (SELECT UID FROM [User] WHERE Email = N'test.staff@zewailcity.edu.eg');

DELETE FROM [User] WHERE Email = N's-test.student@zewailcity.edu.eg';
DELETE FROM [User] WHERE Email = N'test.staff@zewailcity.edu.eg';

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

SELECT LID, Building, [Floor], Zone, Room_number
FROM Location
ORDER BY Building, [Floor], Zone;

INSERT INTO Location (Building, [Floor], Zone, Room_number)
VALUES (N'Helmy Building', 'G', 'B', '99');

UPDATE Location
SET Zone = 'C', Room_number = '98'
WHERE Building = N'Helmy Building' AND Room_number = '99';

DELETE FROM Location
WHERE Building = N'Helmy Building' AND Room_number = '98';

SELECT ALID, [Date], [Time]
FROM Audit_log
ORDER BY [Date] DESC, [Time] DESC;
GO