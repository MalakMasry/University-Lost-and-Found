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

-- ============================================================================
-- MODULE B: ITEMS, REPORTING & SEARCH QUERIES (Owner: Member 3)
-- ============================================================================
-- TODO [Member 3 - Q3.1]: Transactional submission of Lost or Found report (INSERT Item -> INSERT Report -> EXEC sp_LogAction)
-- TODO [Member 3 - Q3.2]: Student "My Reports" query (UNION of Lost_Item_Report and Found_Item_Report joined with Category & Location)
-- TODO [Member 3 - Q3.3]: Browse all items (JOIN Item + Category + Location + Reports) with multi-condition WHERE filters and LIKE keyword search
-- TODO [Member 3 - Q3.4]: View full single report details, update report status, and Admin delete report
-- TODO [Member 3 - R3.1]: Report - Lost vs. Found items count per month
-- TODO [Member 3 - R3.2]: Report - Reports breakdown by status (Pending / Approved / Rejected)
-- TODO [Member 3 - R3.3]: Report - Top students with the most submitted reports
-- TODO [Member 3 - R3.4]: Report - Average duration a report stays in Pending status
-- TODO [Member 3 - R3.5]: Report - Most frequent loss locations (Building / Room)
-- TODO [Member 3 - R3.6]: Report - Items remaining Unclaimed for over 30 days

-- ============================================================================
-- MODULE C: CLAIMS, STAFF REVIEW, HANDOVER & AUDIT QUERIES (Owner: Member 4)
-- ============================================================================
-- TODO [Member 4 - Q4.1]: Submit Claim_Request with proof (INSERT) and view Student "My Claims" (SELECT joined with Item/Report)
-- TODO [Member 4 - Q4.2]: Staff Review Queue (SELECT Pending Lost Reports, Found Reports, and Claim Requests joined with Student & Item)
-- TODO [Member 4 - Q4.3]: Staff Approve/Reject decision (UPDATE Status + Staff_UID on report/claim + EXEC sp_LogAction)
-- TODO [Member 4 - Q4.4]: Transactional Handover recording (INSERT Handover_Report + UPDATE Item Status to 'Claimed' + EXEC sp_LogAction)
-- TODO [Member 4 - Q4.5]: View Handover History (with date filter) and System Audit Logs (filtered by User and Date)
-- TODO [Member 4 - R4.1]: Report - Claims count per status
-- TODO [Member 4 - R4.2]: Report - Completed handovers per month
-- TODO [Member 4 - R4.3]: Report - Approval rate per staff member
-- TODO [Member 4 - R4.4]: Report - Admin activity summary from Audit_Log