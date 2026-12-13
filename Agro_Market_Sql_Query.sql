CREATE DATABASE AgroMarketDB;
GO

USE AgroMarketDB;
GO

CREATE TABLE Farm (
    FarmID INT IDENTITY(1,1) PRIMARY KEY,
    FarmName NVARCHAR(100) NOT NULL,
    Region NVARCHAR(50) NOT NULL,
    OwnerName NVARCHAR(100) NOT NULL
);
GO


CREATE TABLE Buyer (
    BuyerID INT IDENTITY(1,1) PRIMARY KEY,
    BusinessName NVARCHAR(100) NOT NULL,
    ContactEmail NVARCHAR(100) NOT NULL,
    City NVARCHAR(50) NOT NULL
);
GO


CREATE TABLE Produce (
    ProduceID INT IDENTITY(1,1) PRIMARY KEY,
    FarmID INT NOT NULL,
    CropName NVARCHAR(80) NOT NULL,
    QuantityKg DECIMAL(10,2) NOT NULL,
    PricePerKg DECIMAL(10,2) NOT NULL,
    HarvestDate DATE NOT NULL,
    BestBeforeDate DATE NOT NULL,

    CONSTRAINT FK_Produce_Farm
        FOREIGN KEY (FarmID)
        REFERENCES Farm(FarmID),

    CONSTRAINT CHK_Produce_Quantity
        CHECK (QuantityKg >= 0)
);
GO

CREATE TABLE [Order] (
    OrderID INT IDENTITY(1,1) PRIMARY KEY,
    BuyerID INT NOT NULL,
    OrderDate DATE NOT NULL,
    Status NVARCHAR(20) NOT NULL
        CONSTRAINT DF_Order_Status DEFAULT 'Placed',
    TotalAmount DECIMAL(10,2) NOT NULL,

    CONSTRAINT FK_Order_Buyer
        FOREIGN KEY (BuyerID)
        REFERENCES Buyer(BuyerID)
);
GO


CREATE TABLE OrderItem (
    OrderItemID INT IDENTITY(1,1) PRIMARY KEY,
    OrderID INT NOT NULL,
    ProduceID INT NOT NULL,
    QuantityKg DECIMAL(10,2) NOT NULL,

    CONSTRAINT FK_OrderItem_Order
        FOREIGN KEY (OrderID)
        REFERENCES [Order](OrderID),

    CONSTRAINT FK_OrderItem_Produce
        FOREIGN KEY (ProduceID)
        REFERENCES Produce(ProduceID),

    CONSTRAINT CHK_OrderItem_Quantity
        CHECK (QuantityKg > 0)
);
GO

CREATE TABLE DeliveryRoute (
    RouteID INT IDENTITY(1,1) PRIMARY KEY,
    FarmID INT NOT NULL,
    BuyerID INT NOT NULL,
    DistanceKm DECIMAL(8,2) NOT NULL,
    EstimatedHours DECIMAL(5,2) NOT NULL,

    CONSTRAINT FK_DeliveryRoute_Farm
        FOREIGN KEY (FarmID)
        REFERENCES Farm(FarmID),

    CONSTRAINT FK_DeliveryRoute_Buyer
        FOREIGN KEY (BuyerID)
        REFERENCES Buyer(BuyerID)
);
GO



INSERT INTO Farm (FarmName, Region, OwnerName)
VALUES
(N'Green Valley Farm', N'Coimbatore', N'Ramesh Kumar'),
(N'Sunrise Organic Farm', N'Erode', N'Suresh'),
(N'Golden Harvest Farm', N'Salem', N'Karthik'),
(N'Fresh Fields Farm', N'Tiruppur', N'Arun'),
(N'Nature Fresh Farm', N'Madurai', N'Prakash'),
(N'River Side Farm', N'Thanjavur', N'Vijay'),
(N'Royal Agro Farm', N'Tiruchirappalli', N'Murugan'),
(N'Green Earth Farm', N'Dindigul', N'Ravi'),
(N'Pure Harvest Farm', N'Namakkal', N'Senthil'),
(N'Organic Roots Farm', N'Karur', N'Bala'),
(N'Happy Crops Farm', N'Chennai', N'Ganesh'),
(N'Golden Roots Farm', N'Vellore', N'Kumar'),
(N'Fresh Basket Farm', N'Krishnagiri', N'Mohan'),
(N'Nature Land Farm', N'Nilgiris', N'Rajesh'),
(N'Green Garden Farm', N'Tirunelveli', N'Siva'),
(N'Blue Sky Farm', N'Tenkasi', N'Kannan'),
(N'Vegetable World Farm', N'Villupuram', N'Raja'),
(N'Agro Paradise Farm', N'Cuddalore', N'Baskar'),
(N'Farm Fresh Estate', N'Thoothukudi', N'Anand'),
(N'Healthy Soil Farm', N'Perambalur', N'Dinesh');



INSERT INTO Buyer (BusinessName, ContactEmail, City)
VALUES
(N'Fresh Mart', N'freshmart@gmail.com', N'Coimbatore'),
(N'Green Basket', N'greenbasket@gmail.com', N'Chennai'),
(N'Organic Stores', N'organicstores@gmail.com', N'Erode'),
(N'City Supermarket', N'citysupermarket@gmail.com', N'Salem'),
(N'Nature Foods', N'naturefoods@gmail.com', N'Madurai'),
(N'Farm Direct', N'farmdirect@gmail.com', N'Tiruppur'),
(N'Healthy Choice', N'healthychoice@gmail.com', N'Tiruchirappalli'),
(N'Agro Retailers', N'agroretailers@gmail.com', N'Karur'),
(N'Fresh Corner', N'freshcorner@gmail.com', N'Dindigul'),
(N'Green Grocery', N'greengrocery@gmail.com', N'Namakkal'),
(N'Daily Needs', N'dailyneeds@gmail.com', N'Chennai'),
(N'Food World', N'foodworld@gmail.com', N'Vellore'),
(N'Vegetable Hub', N'vegetablehub@gmail.com', N'Krishnagiri'),
(N'Organic Market', N'organicmarket@gmail.com', N'Nilgiris'),
(N'Farm Basket', N'farmbasket@gmail.com', N'Tirunelveli'),
(N'Fresh Choice', N'freshchoice@gmail.com', N'Tenkasi'),
(N'Agro Mart', N'agromart@gmail.com', N'Villupuram'),
(N'Green Super Store', N'greensuperstore@gmail.com', N'Cuddalore'),
(N'Natural Foods', N'naturalfoods@gmail.com', N'Thoothukudi'),
(N'Premium Groceries', N'premiumgroceries@gmail.com', N'Perambalur');

INSERT INTO Produce
(FarmID, CropName, QuantityKg, PricePerKg, HarvestDate, BestBeforeDate)
VALUES
(1, N'Tomato', 525.00, 32.00, '2026-10-31', '2026-11-30'),
(2, N'Potato', 550.00, 28.00, '2026-10-30', '2026-11-29'),
(3, N'Onion', 575.00, 35.00, '2026-10-29', '2026-11-28'),
(4, N'Carrot', 600.00, 40.00, '2026-10-28', '2026-11-27'),
(5, N'Rice', 625.00, 55.00, '2026-10-27', '2026-11-26'),
(6, N'Wheat', 650.00, 42.00, '2026-10-26', '2026-11-25'),
(7, N'Banana', 675.00, 30.00, '2026-10-25', '2026-11-24'),
(8, N'Mango', 700.00, 65.00, '2026-10-24', '2026-11-23'),
(9, N'Spinach', 725.00, 25.00, '2026-10-23', '2026-11-02'),
(10, N'Beans', 750.00, 48.00, '2026-10-22', '2026-11-01'),
(11, N'Tomato', 775.00, 34.00, '2026-10-21', '2026-11-20'),
(12, N'Potato', 800.00, 30.00, '2026-11-01', '2026-12-01'),
(13, N'Onion', 825.00, 37.00, '2026-10-31', '2026-11-30'),
(14, N'Carrot', 850.00, 42.00, '2026-10-30', '2026-11-29'),
(15, N'Rice', 875.00, 57.00, '2026-10-29', '2026-11-28'),
(16, N'Wheat', 900.00, 44.00, '2026-10-28', '2026-11-27'),
(17, N'Banana', 925.00, 32.00, '2026-10-27', '2026-11-26'),
(18, N'Mango', 950.00, 67.00, '2026-10-26', '2026-11-25'),
(19, N'Spinach', 975.00, 27.00, '2026-10-25', '2026-11-04'),
(20, N'Beans', 1000.00, 50.00, '2026-10-24', '2026-11-03'),
(1, N'Tomato', 1025.00, 36.00, '2026-10-23', '2026-11-22'),
(2, N'Potato', 1050.00, 32.00, '2026-10-22', '2026-11-21'),
(3, N'Onion', 1075.00, 39.00, '2026-10-21', '2026-11-20'),
(4, N'Carrot', 1100.00, 44.00, '2026-11-01', '2026-12-01'),
(5, N'Rice', 1125.00, 59.00, '2026-10-31', '2026-11-30'),
(6, N'Wheat', 1150.00, 46.00, '2026-10-30', '2026-11-29'),
(7, N'Banana', 1175.00, 34.00, '2026-10-29', '2026-11-28'),
(8, N'Mango', 1200.00, 69.00, '2026-10-28', '2026-11-27'),
(9, N'Spinach', 1225.00, 29.00, '2026-10-27', '2026-11-06'),
(10, N'Beans', 1250.00, 52.00, '2026-10-26', '2026-11-05'),
(11, N'Tomato', 1275.00, 38.00, '2026-10-25', '2026-11-24'),
(12, N'Potato', 1300.00, 34.00, '2026-10-24', '2026-11-23'),
(13, N'Onion', 1325.00, 41.00, '2026-10-23', '2026-11-22'),
(14, N'Carrot', 1350.00, 46.00, '2026-10-22', '2026-11-21'),
(15, N'Rice', 1375.00, 61.00, '2026-10-21', '2026-11-20'),
(16, N'Wheat', 1400.00, 48.00, '2026-11-01', '2026-12-01'),
(17, N'Banana', 1425.00, 36.00, '2026-10-31', '2026-11-30'),
(18, N'Mango', 1450.00, 71.00, '2026-10-30', '2026-11-29'),
(19, N'Spinach', 1475.00, 31.00, '2026-10-29', '2026-11-08'),
(20, N'Beans', 1500.00, 54.00, '2026-10-28', '2026-11-07'),
(1, N'Tomato', 1525.00, 40.00, '2026-10-27', '2026-11-26'),
(2, N'Potato', 1550.00, 36.00, '2026-10-26', '2026-11-25'),
(3, N'Onion', 1575.00, 43.00, '2026-10-25', '2026-11-24'),
(4, N'Carrot', 1600.00, 48.00, '2026-10-24', '2026-11-23'),
(5, N'Rice', 1625.00, 63.00, '2026-10-23', '2026-11-22'),
(6, N'Wheat', 1650.00, 50.00, '2026-10-22', '2026-11-21'),
(7, N'Banana', 1675.00, 38.00, '2026-10-21', '2026-11-20'),
(8, N'Mango', 1700.00, 73.00, '2026-11-01', '2026-12-01'),
(9, N'Spinach', 1725.00, 33.00, '2026-10-31', '2026-11-10'),
(10, N'Beans', 1750.00, 56.00, '2026-10-30', '2026-11-09');



INSERT INTO [Order] (BuyerID, OrderDate, Status, TotalAmount)
VALUES
(1, '2026-10-31', N'Placed', 0.00),
(2, '2026-10-30', N'Confirmed', 0.00),
(3, '2026-10-29', N'Pending', 0.00),
(4, '2026-10-28', N'Delivered', 0.00),
(5, '2026-10-27', N'Placed', 0.00),
(6, '2026-10-26', N'Confirmed', 0.00),
(7, '2026-10-25', N'Pending', 0.00),
(8, '2026-10-24', N'Delivered', 0.00),
(9, '2026-10-23', N'Placed', 0.00),
(10, '2026-10-22', N'Confirmed', 0.00),
(11, '2026-10-21', N'Pending', 0.00),
(12, '2026-10-20', N'Delivered', 0.00),
(13, '2026-10-19', N'Placed', 0.00),
(14, '2026-10-18', N'Confirmed', 0.00),
(15, '2026-10-17', N'Pending', 0.00),
(16, '2026-10-16', N'Delivered', 0.00),
(17, '2026-10-15', N'Placed', 0.00),
(18, '2026-10-14', N'Confirmed', 0.00),
(19, '2026-10-13', N'Pending', 0.00),
(20, '2026-10-12', N'Delivered', 0.00),
(1, '2026-10-11', N'Placed', 0.00),
(2, '2026-10-10', N'Confirmed', 0.00),
(3, '2026-10-09', N'Pending', 0.00),
(4, '2026-10-08', N'Delivered', 0.00),
(5, '2026-10-07', N'Placed', 0.00),
(6, '2026-10-06', N'Confirmed', 0.00),
(7, '2026-10-05', N'Pending', 0.00),
(8, '2026-10-04', N'Delivered', 0.00),
(9, '2026-10-03', N'Placed', 0.00),
(10, '2026-11-01', N'Confirmed', 0.00),
(11, '2026-10-31', N'Pending', 0.00),
(12, '2026-10-30', N'Delivered', 0.00),
(13, '2026-10-29', N'Placed', 0.00),
(14, '2026-10-28', N'Confirmed', 0.00),
(15, '2026-10-27', N'Pending', 0.00),
(16, '2026-10-26', N'Delivered', 0.00),
(17, '2026-10-25', N'Placed', 0.00),
(18, '2026-10-24', N'Confirmed', 0.00),
(19, '2026-10-23', N'Pending', 0.00),
(20, '2026-10-22', N'Delivered', 0.00),
(1, '2026-10-21', N'Placed', 0.00),
(2, '2026-10-20', N'Confirmed', 0.00),
(3, '2026-10-19', N'Pending', 0.00),
(4, '2026-10-18', N'Delivered', 0.00),
(5, '2026-10-17', N'Placed', 0.00),
(6, '2026-10-16', N'Confirmed', 0.00),
(7, '2026-10-15', N'Pending', 0.00),
(8, '2026-10-14', N'Delivered', 0.00),
(9, '2026-10-13', N'Placed', 0.00),
(10, '2026-10-12', N'Confirmed', 0.00),
(11, '2026-10-11', N'Pending', 0.00),
(12, '2026-10-10', N'Delivered', 0.00),
(13, '2026-10-09', N'Placed', 0.00),
(14, '2026-10-08', N'Confirmed', 0.00),
(15, '2026-10-07', N'Pending', 0.00),
(16, '2026-10-06', N'Delivered', 0.00),
(17, '2026-10-05', N'Placed', 0.00),
(18, '2026-10-04', N'Confirmed', 0.00),
(19, '2026-10-03', N'Pending', 0.00),
(20, '2026-11-01', N'Delivered', 0.00),
(1, '2026-10-31', N'Placed', 0.00),
(2, '2026-10-30', N'Confirmed', 0.00),
(3, '2026-10-29', N'Pending', 0.00),
(4, '2026-10-28', N'Delivered', 0.00),
(5, '2026-10-27', N'Placed', 0.00),
(6, '2026-10-26', N'Confirmed', 0.00),
(7, '2026-10-25', N'Pending', 0.00),
(8, '2026-10-24', N'Delivered', 0.00),
(9, '2026-10-23', N'Placed', 0.00),
(10, '2026-10-22', N'Confirmed', 0.00),
(11, '2026-10-21', N'Pending', 0.00),
(12, '2026-10-20', N'Delivered', 0.00),
(13, '2026-10-19', N'Placed', 0.00),
(14, '2026-10-18', N'Confirmed', 0.00),
(15, '2026-10-17', N'Pending', 0.00),
(16, '2026-10-16', N'Delivered', 0.00),
(17, '2026-10-15', N'Placed', 0.00),
(18, '2026-10-14', N'Confirmed', 0.00),
(19, '2026-10-13', N'Pending', 0.00),
(20, '2026-10-12', N'Delivered', 0.00),
(1, '2026-10-11', N'Placed', 0.00),
(2, '2026-10-10', N'Confirmed', 0.00),
(3, '2026-10-09', N'Pending', 0.00),
(4, '2026-10-08', N'Delivered', 0.00),
(5, '2026-10-07', N'Placed', 0.00),
(6, '2026-10-06', N'Confirmed', 0.00),
(7, '2026-10-05', N'Pending', 0.00),
(8, '2026-10-04', N'Delivered', 0.00),
(9, '2026-10-03', N'Placed', 0.00),
(10, '2026-11-01', N'Confirmed', 0.00),
(11, '2026-10-31', N'Pending', 0.00),
(12, '2026-10-30', N'Delivered', 0.00),
(13, '2026-10-29', N'Placed', 0.00),
(14, '2026-10-28', N'Confirmed', 0.00),
(15, '2026-10-27', N'Pending', 0.00),
(16, '2026-10-26', N'Delivered', 0.00),
(17, '2026-10-25', N'Placed', 0.00),
(18, '2026-10-24', N'Confirmed', 0.00),
(19, '2026-10-23', N'Pending', 0.00),
(20, '2026-10-22', N'Delivered', 0.00);



INSERT INTO OrderItem (OrderID, ProduceID, QuantityKg)
VALUES
(1, 7, 2.00),
(2, 14, 3.00),
(3, 21, 4.00),
(4, 28, 5.00),
(5, 35, 6.00),
(6, 42, 7.00),
(7, 49, 8.00),
(8, 6, 9.00),
(9, 13, 10.00),
(10, 20, 1.00),
(11, 27, 2.00),
(12, 34, 3.00),
(13, 41, 4.00),
(14, 48, 5.00),
(15, 5, 6.00),
(16, 12, 7.00),
(17, 19, 8.00),
(18, 26, 9.00),
(19, 33, 10.00),
(20, 40, 1.00),
(21, 47, 2.00),
(22, 4, 3.00),
(23, 11, 4.00),
(24, 18, 5.00),
(25, 25, 6.00),
(26, 32, 7.00),
(27, 39, 8.00),
(28, 46, 9.00),
(29, 3, 10.00),
(30, 10, 1.00),
(31, 17, 2.00),
(32, 24, 3.00),
(33, 31, 4.00),
(34, 38, 5.00),
(35, 45, 6.00),
(36, 2, 7.00),
(37, 9, 8.00),
(38, 16, 9.00),
(39, 23, 10.00),
(40, 30, 1.00),
(41, 37, 2.00),
(42, 44, 3.00),
(43, 1, 4.00),
(44, 8, 5.00),
(45, 15, 6.00),
(46, 22, 7.00),
(47, 29, 8.00),
(48, 36, 9.00),
(49, 43, 10.00),
(50, 50, 1.00),
(51, 7, 2.00),
(52, 14, 3.00),
(53, 21, 4.00),
(54, 28, 5.00),
(55, 35, 6.00),
(56, 42, 7.00),
(57, 49, 8.00),
(58, 6, 9.00),
(59, 13, 10.00),
(60, 20, 1.00),
(61, 27, 2.00),
(62, 34, 3.00),
(63, 41, 4.00),
(64, 48, 5.00),
(65, 5, 6.00),
(66, 12, 7.00),
(67, 19, 8.00),
(68, 26, 9.00),
(69, 33, 10.00),
(70, 40, 1.00),
(71, 47, 2.00),
(72, 4, 3.00),
(73, 11, 4.00),
(74, 18, 5.00),
(75, 25, 6.00),
(76, 32, 7.00),
(77, 39, 8.00),
(78, 46, 9.00),
(79, 3, 10.00),
(80, 10, 1.00),
(81, 17, 2.00),
(82, 24, 3.00),
(83, 31, 4.00),
(84, 38, 5.00),
(85, 45, 6.00),
(86, 2, 7.00),
(87, 9, 8.00),
(88, 16, 9.00),
(89, 23, 10.00),
(90, 30, 1.00),
(91, 37, 2.00),
(92, 44, 3.00),
(93, 1, 4.00),
(94, 8, 5.00),
(95, 15, 6.00),
(96, 22, 7.00),
(97, 29, 8.00),
(98, 36, 9.00),
(99, 43, 10.00),
(100, 50, 1.00),
(1, 7, 2.00),
(2, 14, 3.00),
(3, 21, 4.00),
(4, 28, 5.00),
(5, 35, 6.00),
(6, 42, 7.00),
(7, 49, 8.00),
(8, 6, 9.00),
(9, 13, 10.00),
(10, 20, 1.00),
(11, 27, 2.00),
(12, 34, 3.00),
(13, 41, 4.00),
(14, 48, 5.00),
(15, 5, 6.00),
(16, 12, 7.00),
(17, 19, 8.00),
(18, 26, 9.00),
(19, 33, 10.00),
(20, 40, 1.00),
(21, 47, 2.00),
(22, 4, 3.00),
(23, 11, 4.00),
(24, 18, 5.00),
(25, 25, 6.00),
(26, 32, 7.00),
(27, 39, 8.00),
(28, 46, 9.00),
(29, 3, 10.00),
(30, 10, 1.00),
(31, 17, 2.00),
(32, 24, 3.00),
(33, 31, 4.00),
(34, 38, 5.00),
(35, 45, 6.00),
(36, 2, 7.00),
(37, 9, 8.00),
(38, 16, 9.00),
(39, 23, 10.00),
(40, 30, 1.00),
(41, 37, 2.00),
(42, 44, 3.00),
(43, 1, 4.00),
(44, 8, 5.00),
(45, 15, 6.00),
(46, 22, 7.00),
(47, 29, 8.00),
(48, 36, 9.00),
(49, 43, 10.00),
(50, 50, 1.00),
(51, 7, 2.00),
(52, 14, 3.00),
(53, 21, 4.00),
(54, 28, 5.00),
(55, 35, 6.00),
(56, 42, 7.00),
(57, 49, 8.00),
(58, 6, 9.00),
(59, 13, 10.00),
(60, 20, 1.00),
(61, 27, 2.00),
(62, 34, 3.00),
(63, 41, 4.00),
(64, 48, 5.00),
(65, 5, 6.00),
(66, 12, 7.00),
(67, 19, 8.00),
(68, 26, 9.00),
(69, 33, 10.00),
(70, 40, 1.00),
(71, 47, 2.00),
(72, 4, 3.00),
(73, 11, 4.00),
(74, 18, 5.00),
(75, 25, 6.00),
(76, 32, 7.00),
(77, 39, 8.00),
(78, 46, 9.00),
(79, 3, 10.00),
(80, 10, 1.00),
(81, 17, 2.00),
(82, 24, 3.00),
(83, 31, 4.00),
(84, 38, 5.00),
(85, 45, 6.00),
(86, 2, 7.00),
(87, 9, 8.00),
(88, 16, 9.00),
(89, 23, 10.00),
(90, 30, 1.00),
(91, 37, 2.00),
(92, 44, 3.00),
(93, 1, 4.00),
(94, 8, 5.00),
(95, 15, 6.00),
(96, 22, 7.00),
(97, 29, 8.00),
(98, 36, 9.00),
(99, 43, 10.00),
(100, 50, 1.00),
(1, 7, 2.00),
(2, 14, 3.00),
(3, 21, 4.00),
(4, 28, 5.00),
(5, 35, 6.00),
(6, 42, 7.00),
(7, 49, 8.00),
(8, 6, 9.00),
(9, 13, 10.00),
(10, 20, 1.00),
(11, 27, 2.00),
(12, 34, 3.00),
(13, 41, 4.00),
(14, 48, 5.00),
(15, 5, 6.00),
(16, 12, 7.00),
(17, 19, 8.00),
(18, 26, 9.00),
(19, 33, 10.00),
(20, 40, 1.00);


INSERT INTO DeliveryRoute
(FarmID, BuyerID, DistanceKm, EstimatedHours)
VALUES
(1, 3, 15.70, 0.90),
(2, 6, 18.90, 1.05),
(3, 9, 22.10, 1.20),
(4, 12, 25.30, 1.35),
(5, 15, 28.50, 1.50),
(6, 18, 31.70, 1.65),
(7, 1, 34.90, 1.80),
(8, 4, 38.10, 1.95),
(9, 7, 41.30, 2.10),
(10, 10, 44.50, 2.25),
(11, 13, 47.70, 2.40),
(12, 16, 50.90, 2.55),
(13, 19, 54.10, 2.70),
(14, 2, 57.30, 2.85),
(15, 5, 60.50, 3.00),
(16, 8, 63.70, 3.15),
(17, 11, 66.90, 3.30),
(18, 14, 70.10, 3.45),
(19, 17, 73.30, 3.60),
(20, 20, 76.50, 3.75);


UPDATE O
SET TotalAmount = T.Total
FROM [Order] O
INNER JOIN
(
    SELECT
        OI.OrderID,
        SUM(OI.QuantityKg * P.PricePerKg) AS Total
    FROM OrderItem OI
    INNER JOIN Produce P
        ON OI.ProduceID = P.ProduceID
    GROUP BY OI.OrderID
) T
    ON O.OrderID = T.OrderID;


select * from Farm;