-- ============================================================================
-- MOCK DATA INSERTION SCRIPT (Execute strictly in order to avoid FK errors)
-- ============================================================================

-- ----------------------------------------------------------------------------
-- SECTION 1: ACCOUNTS & CATALOG SEED DATA (Owner: Member 2 - Run First)
-- ----------------------------------------------------------------------------
-- TODO [Member 2]: Insert 10-12 realistic categories into Category (Electronics, Documents/IDs, Bags, Clothing, Keys, Books, etc.)
-- TODO [Member 2]: Insert 30-40 realistic university rooms/buildings into Location (Building, Floor, Zone, Room_num)
-- TODO [Member 2]: Insert 40-45 users into [User] with realistic names, @zewailcity.edu.eg emails, Egyptian phone numbers, and pre-hashed passwords
-- TODO [Member 2]: Insert ~30 matching rows into Student (varied majors)
-- TODO [Member 2]: Insert ~8-10 matching rows into Staff (varied departments)
-- TODO [Member 2]: Insert ~2-3 matching rows into Admin (different admin levels)

-- ----------------------------------------------------------------------------
-- SECTION 2: ITEMS & LOST/FOUND REPORTS SEED DATA (Owner: Member 3 - Run Second)
-- ----------------------------------------------------------------------------
-- TODO [Member 3]: Insert 70-80+ realistic items into Item (1 per report, linked to valid CID, mix of 'Unclaimed' and 'Claimed')
-- TODO [Member 3]: Insert 35-40 rows into Lost_Item_Report (spread across students, locations, months, and statuses: Pending/Approved/Rejected)
-- TODO [Member 3]: Insert 35-40 rows into Found_Item_Report (linked to remaining IIDs, with holding locations and varied statuses)

-- ----------------------------------------------------------------------------
-- SECTION 3: CLAIMS, HANDOVERS & AUDIT LOG SEED DATA (Owner: Member 4 - Run Third)
-- ----------------------------------------------------------------------------
-- TODO [Member 4]: Insert 30-35 rows into Claim_Request (mixed Pending/Approved/Rejected statuses + realistic ownership proof text)
-- TODO [Member 4]: Insert 15-20 rows into Handover_Report (1 handover record for each 'Approved' Claim_Request)
-- TODO [Member 4]: Insert 40+ rows into Audit_Log (recording sample logins, report submissions, reviews, and handovers)