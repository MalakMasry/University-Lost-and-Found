USE LostAndFoundDB
GO

INSERT INTO Category (Category_Name, Category_Desc) VALUES
(N'Electronics',   N'Phones, laptops, tablets, chargers, headphones, calculators'),
(N'Bags',          N'Backpacks, handbags, laptop bags, pencil cases'),
(N'Wallets & Cards', N'Wallets, student ID cards, bank cards, cash holders'),
(N'Keys',          N'House keys, car keys, locker keys, keychains'),
(N'Clothing',      N'Jackets, hoodies, scarves, hats, gloves'),
(N'Books & Stationery', N'Textbooks, notebooks, pens, folders, lab coats'),
(N'Accessories',   N'Watches, glasses, jewelry, umbrellas'),
(N'Water Bottles & Containers', N'Water bottles, lunch boxes, flasks'),
(N'Sports Equipment', N'Balls, rackets, gym bags, sports shoes'),
(N'Documents',     N'Papers, certificates, printed forms, ID copies'),
(N'Other',         N'Items that do not fit any other category');
GO

INSERT INTO Location (Building, [Floor], Zone, Room_number) VALUES
('Academic Building', 'G', 'B', '7'),
('Academic Building', 'G', 'C', '13'),
('Academic Building', 'G', 'D', '2'),
('Academic Building', 'G', 'E', '19'),
('Academic Building', 'F', 'B', '11'),
('Academic Building', 'F', 'C', '4'),
('Academic Building', 'F', 'D', '16'),
('Academic Building', 'F', 'E', '9'),
('Academic Building', 'F', 'B', '20'),
('Academic Building', 'S', 'C', '6'),
('Academic Building', 'S', 'D', '14'),
('Academic Building', 'S', 'E', '1'),
('Academic Building', 'S', 'B', '17'),
('Academic Building', 'S', 'C', '10'),
('Helmy Building', 'G', 'B', '15'),
('Helmy Building', 'G', 'C', '3'),
('Helmy Building', 'G', 'D', '18'),
('Helmy Building', 'G', 'E', '8'),
('Helmy Building', 'F', 'B', '12'),
('Helmy Building', 'F', 'C', '5'),
('Helmy Building', 'F', 'D', '19'),
('Helmy Building', 'F', 'E', '1'),
('Helmy Building', 'F', 'B', '14'),
('Helmy Building', 'S', 'C', '8'),
('Helmy Building', 'S', 'D', '20'),
('Helmy Building', 'S', 'E', '3'),
('Helmy Building', 'S', 'B', '16'),
('Helmy Building', 'S', 'D', '11');
GO

SET XACT_ABORT ON;
BEGIN TRANSACTION;

DECLARE @pw NVARCHAR(255) = CONVERT(NVARCHAR(255), HASHBYTES('SHA2_256', N'Test@1234'), 2);

SET IDENTITY_INSERT [User] ON;
INSERT INTO [User] (UID, Email, [Password], FName, LName, Phone_Number) VALUES
(1001, N'a-ahmed.hassan@zewailcity.edu.eg', @pw, N'Ahmed', N'Hassan', N'01010000001'),
(1002, N'a-mona.fathy@zewailcity.edu.eg', @pw, N'Mona', N'Fathy', N'01010000002'),
(1003, N'a-karim.adel@zewailcity.edu.eg', @pw, N'Karim', N'Adel', N'01010000003'),
(4001, N'hossam.ali@zewailcity.edu.eg', @pw, N'Hossam', N'Ali', N'01120000001'),
(4002, N'nadia.samir@zewailcity.edu.eg', @pw, N'Nadia', N'Samir', N'01120000002'),
(4003, N'tarek.mostafa@zewailcity.edu.eg', @pw, N'Tarek', N'Mostafa', N'01120000003'),
(4004, N'salma.ibrahim@zewailcity.edu.eg', @pw, N'Salma', N'Ibrahim', N'01120000004'),
(4005, N'omar.khalil@zewailcity.edu.eg', @pw, N'Omar', N'Khalil', N'01120000005'),
(4006, N'dina.mahmoud@zewailcity.edu.eg', @pw, N'Dina', N'Mahmoud', N'01120000006'),
(4007, N'youssef.nabil@zewailcity.edu.eg', @pw, N'Youssef', N'Nabil', N'01120000007'),
(4008, N'hala.gamal@zewailcity.edu.eg', @pw, N'Hala', N'Gamal', N'01120000008'),
(4009, N'mahmoud.reda@zewailcity.edu.eg', @pw, N'Mahmoud', N'Reda', N'01120000009'),
(4010, N'rania.saad@zewailcity.edu.eg', @pw, N'Rania', N'Saad', N'01120000010'),
(4011, N'walid.farouk@zewailcity.edu.eg', @pw, N'Walid', N'Farouk', N'01120000011'),
(4012, N'heba.essam@zewailcity.edu.eg', @pw, N'Heba', N'Essam', N'01120000012'),
(2001, N's-omar.tamer@zewailcity.edu.eg', @pw, N'Omar', N'Tamer', N'01230000001'),
(2002, N's-laila.ashraf@zewailcity.edu.eg', @pw, N'Laila', N'Ashraf', N'01230000002'),
(2003, N's-mostafa.yehia@zewailcity.edu.eg', @pw, N'Mostafa', N'Yehia', N'01230000003'),
(2004, N's-farida.hany@zewailcity.edu.eg', @pw, N'Farida', N'Hany', N'01230000004'),
(2005, N's-ali.samy@zewailcity.edu.eg', @pw, N'Ali', N'Samy', N'01230000005'),
(2006, N's-nour.emad@zewailcity.edu.eg', @pw, N'Nour', N'Emad', N'01230000006'),
(2007, N's-jana.wael@zewailcity.edu.eg', @pw, N'Jana', N'Wael', N'01230000007'),
(2008, N's-adham.sherif@zewailcity.edu.eg', @pw, N'Adham', N'Sherif', N'01230000008'),
(2009, N's-salma.tarek@zewailcity.edu.eg', @pw, N'Salma', N'Tarek', N'01230000009'),
(2010, N's-zeyad.mohsen@zewailcity.edu.eg', @pw, N'Zeyad', N'Mohsen', N'01230000010'),
(2011, N's-mariam.osama@zewailcity.edu.eg', @pw, N'Mariam', N'Osama', N'01230000011'),
(2012, N's-malak.elsharkawy@zewailcity.edu.eg', @pw, N'Malak', N'Elsharkawy', N'01230000012'),
(2013, N's-hamza.ayman@zewailcity.edu.eg', @pw, N'Hamza', N'Ayman', N'01230000013'),
(2014, N's-habiba.magdy@zewailcity.edu.eg', @pw, N'Habiba', N'Magdy', N'01230000014'),
(2015, N's-seif.ehab@zewailcity.edu.eg', @pw, N'Seif', N'Ehab', N'01230000015'),
(2016, N's-reem.khaled@zewailcity.edu.eg', @pw, N'Reem', N'Khaled', N'01230000016'),
(2017, N's-yara.hossam@zewailcity.edu.eg', @pw, N'Yara', N'Hossam', N'01230000017'),
(2018, N's-belal.anwar@zewailcity.edu.eg', @pw, N'Belal', N'Anwar', N'01230000018'),
(2019, N's-malika.fouad@zewailcity.edu.eg', @pw, N'Malika', N'Fouad', N'01230000019'),
(2020, N's-kareem.zaki@zewailcity.edu.eg', @pw, N'Kareem', N'Zaki', N'01230000020'),
(2021, N's-aya.medhat@zewailcity.edu.eg', @pw, N'Aya', N'Medhat', N'01230000021'),
(2022, N's-ziad.maher@zewailcity.edu.eg', @pw, N'Ziad', N'Maher', N'01230000022'),
(2023, N's-lina.sabry@zewailcity.edu.eg', @pw, N'Lina', N'Sabry', N'01230000023'),
(2024, N's-malak.masry@zewailcity.edu.eg', @pw, N'Malak', N'Nabil', N'01230000024'),
(2025, N's-abdelrahman.nasr@zewailcity.edu.eg', @pw, N'Abdelrahman', N'Nasr', N'01230000025'),
(2026, N's-judy.ramy@zewailcity.edu.eg', @pw, N'Judy', N'Ramy', N'01230000026'),
(2027, N's-marwan.lotfy@zewailcity.edu.eg', @pw, N'Marwan', N'Lotfy', N'01230000027'),
(2028, N's-hana.ismail@zewailcity.edu.eg', @pw, N'Hana', N'Ismail', N'01230000028'),
(2029, N's-tamer.wagdy@zewailcity.edu.eg', @pw, N'Tamer', N'Wagdy', N'01230000029'),
(2030, N's-nour.hegab@zewailcity.edu.eg', @pw, N'Nour', N'Walid', N'01230000030'),
(2031, N's-sara.mansour@zewailcity.edu.eg', @pw, N'Sara', N'Hassan', N'01230000031');
SET IDENTITY_INSERT [User] OFF;

INSERT INTO Admin (UID, Admin_Level) VALUES
(1001, N'Super Admin'),
(1002, N'Admin'),
(1003, N'Moderator');

INSERT INTO Staff (UID, Department) VALUES
(4001, N'Security Office'),
(4002, N'Student Affairs'),
(4003, N'IT Services'),
(4004, N'Library'),
(4005, N'Facilities'),
(4006, N'Registrar'),
(4007, N'Security Office'),
(4008, N'Student Affairs'),
(4009, N'IT Services'),
(4010, N'Library'),
(4011, N'Facilities'),
(4012, N'Registrar');

INSERT INTO Student (SID, Major, UID) VALUES
(202500451, N'DSAI', 2001),
(202600710, N'SWD', 2002),
(202408039, N'IT', 2003),
(202315694, N'BMS', 2004),
(202500751, N'NANENG', 2005),
(202417964, N'ENV', 2006),
(202610987, N'CIE', 2007),
(202300782, N'REE', 2008),
(202608954, N'DSAI', 2009),
(202514062, N'SWD', 2010),
(202310327, N'IT', 2011),
(202500745, N'SWD', 2012),
(202419375, N'BMS', 2013),
(202600123, N'NANENG', 2014),
(202301150, N'ENV', 2015),
(202509354, N'CIE', 2016),
(202414023, N'REE', 2017),
(202500890, N'DSAI', 2018),
(202610795, N'SWD', 2019),
(202300645, N'IT', 2020),
(202502040, N'BMS', 2021),
(202513591, N'NANENG', 2022),
(202404022, N'ENV', 2023),
(202505022, N'DSAI', 2024),
(202606023, N'CIE', 2025),
(202310302, N'REE', 2026),
(202501793, N'DSAI', 2027),
(202505931, N'SWD', 2028),
(202508941, N'IT', 2029),
(202505179, N'SWD', 2030),
(202505093, N'SWD', 2031);

COMMIT TRANSACTION;
GO


Insert into Claim_request ([Time], [Date], Status, Proof, SID, Staff_UID, FRID) Values
('09:15', '2026-11-02', N'Approved', N'Described the contents and showed a photo of the item', 202500451, 4001, 1),
('10:30', '2026-11-03', N'Approved', N'Student ID card matches the name inside the item', 202600710, 4002, 2),
('11:45', '2026-11-04', N'Approved', N'Serial number matches the purchase receipt', 202408039, 4003, 3),
('13:20', '2026-11-05', N'Approved', N'Described unique marks and stickers on the item', 202315694, 4001, 4),
('14:10', '2026-11-06', N'Rejected', N'Photo of me using the item before the loss date', 202500751, 4002, 5),
('15:40', '2026-11-07', N'Rejected', N'Name and phone number written inside the item', 202417964, 4003, 6),
('16:05', '2026-11-08', N'Rejected', N'Purchase receipt with matching model and color', 202610987, 4001, 7),
('12:25', '2026-11-09', N'Pending',  N'Lock screen verified in front of staff', 202300782, NULL, 8),
('09:15', '2026-11-10', N'Pending',  N'Described the contents and showed a photo of the item', 202608954, NULL, 9),
('10:30', '2026-11-11', N'Pending',  N'Student ID card matches the name inside the item', 202514062, NULL, 10),
('11:45', '2026-11-12', N'Approved', N'Serial number matches the purchase receipt', 202310327, 4002, 11),
('13:20', '2026-11-13', N'Approved', N'Described unique marks and stickers on the item', 202500745, 4003, 12),
('14:10', '2026-11-14', N'Approved', N'Photo of me using the item before the loss date', 202419375, 4001, 13),
('15:40', '2026-11-15', N'Approved', N'Name and phone number written inside the item', 202600123, 4002, 14),
('16:05', '2026-11-16', N'Rejected', N'Purchase receipt with matching model and color', 202301150, 4003, 15),
('12:25', '2026-11-17', N'Rejected', N'Lock screen verified in front of staff', 202509354, 4001, 16),
('09:15', '2026-11-18', N'Rejected', N'Described the contents and showed a photo of the item', 202414023, 4002, 17),
('10:30', '2026-11-19', N'Pending',  N'Student ID card matches the name inside the item', 202500890, NULL, 18),
('11:45', '2026-11-20', N'Pending',  N'Serial number matches the purchase receipt', 202610795, NULL, 19),
('13:20', '2026-11-21', N'Pending',  N'Described unique marks and stickers on the item', 202300645, NULL, 20),
('14:10', '2026-11-22', N'Approved', N'Photo of me using the item before the loss date', 202502040, 4003, 21),
('15:40', '2026-11-23', N'Approved', N'Name and phone number written inside the item', 202513591, 4001, 22),
('16:05', '2026-11-24', N'Approved', N'Purchase receipt with matching model and color', 202500745, 4002, 23),
('12:25', '2026-11-25', N'Approved', N'Lock screen verified in front of staff', 202404022, 4003, 24),
('09:15', '2026-11-26', N'Rejected', N'Described the contents and showed a photo of the item', 202505022, 4001, 25),
('10:30', '2026-11-27', N'Rejected', N'Student ID card matches the name inside the item', 202606023, 4002, 26),
('11:45', '2026-11-28', N'Rejected', N'Serial number matches the purchase receipt', 202310302, 4003, 27),
('13:20', '2026-11-29', N'Pending',  N'Described unique marks and stickers on the item', 202501793, NULL, 28),
('14:10', '2026-11-30', N'Pending',  N'Photo of me using the item before the loss date', 202505931, NULL, 29),
('15:40', '2026-12-01', N'Pending',  N'Name and phone number written inside the item', 202508941, NULL, 30);
GO

Insert into Handover_report ([Date], [Time], CRID) Values
('2026-11-03', '11:00', 1),
('2026-11-04', '11:30', 2),
('2026-11-05', '12:00', 3),
('2026-11-06', '12:30', 4),
('2026-11-13', '13:00', 11),
('2026-11-14', '13:30', 12),
('2026-11-15', '14:00', 13),
('2026-11-16', '14:30', 14),
('2026-11-23', '15:00', 21),
('2026-11-24', '15:30', 22);
GO

Update c
Set c.HID = h.HID
from Claim_request c
Join Handover_repoort h On h.CRID = c.CRID;
GO