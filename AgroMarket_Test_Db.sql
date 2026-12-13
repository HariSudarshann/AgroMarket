CREATE DATABASE AgroMarketDB_Test;
GO

USE AgroMarketDB_Test;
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

