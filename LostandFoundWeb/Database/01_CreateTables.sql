-- ============================================================================
-- MASTER SCHEMA & STORED PROCEDURES SCRIPT (CSAI 202 - Lost & Found System)
-- ============================================================================

-- TODO [Member 2]: Create database LostAndFoundDB and switch context (USE LostAndFoundDB)

-- ----------------------------------------------------------------------------
-- SECTION 1: LOOKUP & ACCOUNT TABLES (Owner: Member 2)
-- ----------------------------------------------------------------------------
-- TODO [Member 2]: Create Category table (CID PK, Category_name UNIQUE, Category_desc)
-- TODO [Member 2]: Create Location table (LID PK, Building, Floor, Zone, Room_num)
-- TODO [Member 2]: Create [User] table (UID PK, First_name, Last_name, Email UNIQUE, Password VARCHAR(255), Phone_number)
-- TODO [Member 2]: Create Student subtype table (UID PK/FK -> User, SID UNIQUE, Major)
-- TODO [Member 2]: Create Staff subtype table (UID PK/FK -> User, Department)
-- TODO [Member 2]: Create Admin subtype table (UID PK/FK -> User, Admin_level)

-- ----------------------------------------------------------------------------
-- SECTION 2: ITEM & REPORTING TABLES (Owner: Member 3)
-- ----------------------------------------------------------------------------
-- TODO [Member 3]: Create Item table (IID PK, Item_name, Item_desc, Status CHECK ('Unclaimed','Claimed'), CID FK -> Category)
-- TODO [Member 3]: Create Lost_Item_Report table (LRID PK, Date, Time, Status CHECK ('Pending','Approved','Rejected'), Description, Student_UID FK, Staff_UID FK, Admin_UID FK, LID FK, IID UNIQUE FK)
-- TODO [Member 3]: Create Found_Item_Report table (FRID PK, Date, Time, Status CHECK ('Pending','Approved','Rejected'), Description, Holding_Location, Student_UID FK, Staff_UID FK, Admin_UID FK, LID FK, IID UNIQUE FK)

-- ----------------------------------------------------------------------------
-- SECTION 3: CLAIMS, HANDOVER & AUDIT TABLES (Owner: Member 4)
-- ----------------------------------------------------------------------------
-- TODO [Member 4]: Create Claim_Request table (CRID PK, Proof, Date, Time, Status CHECK ('Pending','Approved','Rejected'), User_UID FK, Staff_UID FK, FRID FK, LRID FK; omit HID to avoid circular FK)
-- TODO [Member 4]: Create Handover_Report table (HID PK, Date, Time, CRID UNIQUE FK -> Claim_Request, Staff_UID FK -> Staff)
-- TODO [Member 4]: Create Audit_Log table (ALID PK, Action_Desc, Date, Time, User_UID FK, LRID FK, FRID FK, CRID FK, HID FK)

-- ----------------------------------------------------------------------------
-- SECTION 4: SHARED AUDIT LOGGING MECHANISM (Owner: Member 4)
-- ----------------------------------------------------------------------------
-- TODO [Member 4]: Create stored procedure sp_LogAction (or triggers) to insert into Audit_Log whenever Members 2, 3, or 4 modify data