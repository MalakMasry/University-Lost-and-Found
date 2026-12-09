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
