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