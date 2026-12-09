USE LostAndFoundDB;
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
(N'Main Building',      0, N'Entrance',  N'Lobby'),
(N'Main Building',      0, N'Security',  N'Gate 1'),
(N'Main Building',      1, N'Classrooms', N'101'),
(N'Main Building',      1, N'Classrooms', N'102'),
(N'Main Building',      1, N'Classrooms', N'103'),
(N'Main Building',      2, N'Classrooms', N'201'),
(N'Main Building',      2, N'Classrooms', N'202'),
(N'Main Building',      2, N'Lecture Halls', N'Hall A'),
(N'Main Building',      3, N'Lecture Halls', N'Hall B'),
(N'Science Building',   0, N'Entrance',  N'Lobby'),
(N'Science Building',   1, N'Labs',      N'Lab 1'),
(N'Science Building',   1, N'Labs',      N'Lab 2'),
(N'Science Building',   2, N'Labs',      N'Lab 3'),
(N'Science Building',   2, N'Offices',   N'Office 210'),
(N'Computer Science Building', 0, N'Entrance', N'Lobby'),
(N'Computer Science Building', 1, N'Computer Labs', N'CS Lab 1'),
(N'Computer Science Building', 1, N'Computer Labs', N'CS Lab 2'),
(N'Computer Science Building', 2, N'Classrooms', N'CS 201'),
(N'Library',            0, N'Reading Area', N'Main Hall'),
(N'Library',            1, N'Study Rooms', N'Study Room 1'),
(N'Library',            1, N'Study Rooms', N'Study Room 2'),
(N'Library',            2, N'Quiet Zone', N'Quiet Room'),
(N'Cafeteria',          0, N'Dining Area', N'Main Hall'),
(N'Cafeteria',          0, N'Outdoor',    N'Terrace'),
(N'Sports Complex',     0, N'Gym',        N'Gym'),
(N'Sports Complex',     0, N'Courts',     N'Court 1'),
(N'Student Affairs',    1, N'Offices',    N'Office 105'),
(N'Parking',            0, N'Outdoor',    N'Lot A');
GO

