# Dapper

Dapper is a simple micro-ORM used to simplify working with ADO.NET; if you like SQL but dislike the boilerplate of ADO.NET: Dapper is for you!

As a simple example:

``` c#
string region = ...
var customers = connection.Query<Customer>(
    "select * from Customers where Region = @region", // SQL
    new { region } // parameters
    ).AsList();
```

But all the execute/single-row/scalar/async/etc functionality you would expect: is there as extension methods on your `DbConnection`.

See [GitHub](https://github.com/DapperLib/Dapper) for more information and examples.

Sponsors
--------

Dapper was originally developed for and by Stack Overflow, but is F/OSS. Sponsorship is welcome and invited - see the sponsor link at the top of the page.
A huge thanks to everyone (individuals or organisations) who have sponsored Dapper, but a massive thanks in particular to:

- [Dapper Plus](https://dapper-plus.net/) is a major sponsor and is proud to contribute to the development of Dapper ([read more](https://dapperlib.github.io/Dapper/dapperplus))
- [AWS](https://github.com/aws) who sponsored Dapper from Oct 2023 via the [.NET on AWS Open Source Software Fund](https://github.com/aws/dotnet-foss)

[![Dapper Plus logo](https://raw.githubusercontent.com/DapperLib/Dapper/main/docs/dapper-sponsor.png)](https://dapper-plus.net/)






















-- =============================================
-- БАЗА ДАННЫХ: ToyStoreDB
-- ИГРУШКИ - ДЕМОНСТРАЦИОННЫЙ ЭКЗАМЕН
-- =============================================

CREATE DATABASE ToyStoreDB;
GO

USE ToyStoreDB;
GO

-- =============================================
-- 1. ТАБЛИЦА: Roles (Роли пользователей)
-- =============================================
CREATE TABLE Roles (
    RoleID INT IDENTITY(1,1) PRIMARY KEY,
    RoleName NVARCHAR(50) NOT NULL UNIQUE
);

-- =============================================
-- 2. ТАБЛИЦА: Users (Пользователи)
-- =============================================
CREATE TABLE Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Login NVARCHAR(100) NOT NULL UNIQUE,
    Password NVARCHAR(50) NOT NULL,
    RoleID INT NOT NULL,
    FOREIGN KEY (RoleID) REFERENCES Roles(RoleID)
);

-- =============================================
-- 3. ТАБЛИЦА: Categories (Категории товаров)
-- =============================================
CREATE TABLE Categories (
    CategoryID INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(100) NOT NULL UNIQUE
);

-- =============================================
-- 4. ТАБЛИЦА: Suppliers (Поставщики/Производители)
-- =============================================
CREATE TABLE Suppliers (
    SupplierID INT IDENTITY(1,1) PRIMARY KEY,
    SupplierName NVARCHAR(100) NOT NULL UNIQUE
);

-- =============================================
-- 5. ТАБЛИЦА: Products (Товары)
-- =============================================
CREATE TABLE Products (
    ProductID INT IDENTITY(1,1) PRIMARY KEY,
    Article NVARCHAR(50) NOT NULL UNIQUE,
    ProductName NVARCHAR(200) NOT NULL,
    CategoryID INT NOT NULL,
    Description NVARCHAR(MAX),
    SupplierID INT NOT NULL,
    Price DECIMAL(10,2) NOT NULL CHECK (Price >= 0),
    Unit NVARCHAR(20) NOT NULL,
    Quantity INT NOT NULL CHECK (Quantity >= 0),
    Discount INT NOT NULL DEFAULT 0 CHECK (Discount BETWEEN 0 AND 100),
    PhotoPath NVARCHAR(500),
    FOREIGN KEY (CategoryID) REFERENCES Categories(CategoryID),
    FOREIGN KEY (SupplierID) REFERENCES Suppliers(SupplierID)
);

-- =============================================
-- 6. ТАБЛИЦА: PickupPoints (Пункты выдачи)
-- =============================================
CREATE TABLE PickupPoints (
    PointID INT IDENTITY(1,1) PRIMARY KEY,
    Address NVARCHAR(200) NOT NULL UNIQUE
);

-- =============================================
-- 7. ТАБЛИЦА: OrderStatuses (Статусы заказов)
-- =============================================
CREATE TABLE OrderStatuses (
    StatusID INT IDENTITY(1,1) PRIMARY KEY,
    StatusName NVARCHAR(50) NOT NULL UNIQUE
);

-- =============================================
-- 8. ТАБЛИЦА: Orders (Заказы)
-- =============================================
CREATE TABLE Orders (
    OrderID INT IDENTITY(1,1) PRIMARY KEY,
    OrderNumber INT NOT NULL UNIQUE,
    OrderDate DATE NOT NULL,
    DeliveryDate DATE NULL,
    PointID INT NOT NULL,
    UserID INT NOT NULL,
    PickupCode NVARCHAR(50),
    StatusID INT NOT NULL,
    FOREIGN KEY (PointID) REFERENCES PickupPoints(PointID),
    FOREIGN KEY (UserID) REFERENCES Users(UserID),
    FOREIGN KEY (StatusID) REFERENCES OrderStatuses(StatusID)
);

-- =============================================
-- 9. ТАБЛИЦА: OrderItems (Состав заказа)
-- =============================================
CREATE TABLE OrderItems (
    OrderItemID INT IDENTITY(1,1) PRIMARY KEY,
    OrderID INT NOT NULL,
    ProductID INT NOT NULL,
    Quantity INT NOT NULL CHECK (Quantity > 0),
    FOREIGN KEY (OrderID) REFERENCES Orders(OrderID),
    FOREIGN KEY (ProductID) REFERENCES Products(ProductID)
);

-- =============================================
-- ЗАПОЛНЕНИЕ ТАБЛИЦ ДАННЫМИ
-- =============================================

-- 1. Роли
INSERT INTO Roles (RoleName) VALUES 
('Admin'),
('Manager'),
('Client');

-- 2. Статусы заказов
INSERT INTO OrderStatuses (StatusName) VALUES 
('New'),
('Completed');

-- 3. Категории
INSERT INTO Categories (CategoryName) VALUES 
('Play Set'),
('Construction Set'),
('Musical Instrument'),
('Toy Car');

-- 4. Поставщики
INSERT INTO Suppliers (SupplierName) VALUES 
('Pikeshop'),
('Playbig'),
('Knauf'),
('CHILITOY'),
('Vinylon'),
('ABSplastic'),
('BambiniFelici'),
('Junion');

-- 5. Пункты выдачи
INSERT INTO PickupPoints (Address) VALUES 
('420151, Lesnoy, Vishnevaya St, 32'),
('125061, Lesnoy, Podgornaya St, 8'),
('630370, Lesnoy, Shosseynaya St, 24'),
('400562, Lesnoy, Zelenaya St, 32'),
('614510, Lesnoy, Mayakovskogo St, 47'),
('410542, Lesnoy, Svetlaya St, 46'),
('620839, Lesnoy, Tsvetochnaya St, 8'),
('443890, Lesnoy, Kommunisticheskaya St, 1'),
('603379, Lesnoy, Sportivnaya St, 46'),
('603721, Lesnoy, Gogolya St, 41'),
('410172, Lesnoy, Severnaya St, 13'),
('614611, Lesnoy, Molodezhnaya St, 50'),
('454311, Lesnoy, Novaya St, 19'),
('660007, Lesnoy, Oktyabrskaya St, 19'),
('603036, Lesnoy, Sadovaya St, 4'),
('394060, Lesnoy, Frunze St, 43'),
('410661, Lesnoy, Shkolnaya St, 50'),
('625590, Lesnoy, Kommunisticheskaya St, 20'),
('625683, Lesnoy, 8 Marta St'),
('450983, Lesnoy, Komsomolskaya St, 26'),
('394782, Lesnoy, Chekhova St, 3'),
('603002, Lesnoy, Dzerzhinskogo St, 28'),
('450558, Lesnoy, Naberezhnaya St, 30'),
('344288, Lesnoy, Chekhova St, 1'),
('614164, Lesnoy, Stepnaya St, 30'),
('394242, Lesnoy, Kommunisticheskaya St, 43'),
('660540, Lesnoy, Solnechnaya St, 25'),
('125837, Lesnoy, Shosseynaya St, 40'),
('125703, Lesnoy, Partizanskaya St, 49'),
('625283, Lesnoy, Pobedy St, 46'),
('614753, Lesnoy, Polevaya St, 35'),
('426030, Lesnoy, Mayakovskogo St, 44'),
('450375, Lesnoy, Klubnaya St, 44'),
('625560, Lesnoy, Nekrasova St, 12'),
('630201, Lesnoy, Komsomolskaya St, 17'),
('190949, Lesnoy, Michurina St, 26');

-- 6. Пользователи
INSERT INTO Users (FullName, Login, Password, RoleID) VALUES 
('Petr Vorsin', '94d5ous@gmail.com', 'uzWC67', 1),
('Elena Starikova', 'uth4iz@mail.com', '2L6KZG', 1),
('Serafim Odintsov', 'yzls62@outlook.com', 'JlFRCZ', 1),
('Anna Mikhailyuk', '1diph5e@tutanota.com', '8ntwUp', 2),
('Elena Sitdikova', 'tjde7c@yahoo.com', 'YOyhfR', 2),
('Vesenia Nikiforova', 'wpmrc3do@tutanota.com', 'RSbvHv', 2),
('Mikhail Stepanov', '5d4zbu@tutanota.com', 'rwVDh9', 3),
('Petr Vorsin', 'ptec8ym@yahoo.com', 'LdNyos', 3),
('Elena Starikova', '1qz4kw@mail.com', 'gynQMT', 3),
('Ruslan Sazonov', '4np6se@mail.com', 'AtnDjr', 3);

-- 7. Товары
INSERT INTO Products (Article, ProductName, CategoryID, Description, SupplierID, Price, Unit, Quantity, Discount, PhotoPath) VALUES 
('PMEZMH', 'Paw Patrol Car Set', 1, '9 heroes + 9 inertia cars. Great for kids 3+', 1, 1414, 'pcs', 50, 22, 'Images/1.JPG'),
('BPV4MM', 'Harry Potter Owl Constructor', 2, '630 parts, compatible with Lego', 2, 771, 'pcs', 26, 15, 'Images/2.JPG'),
('JVL42J', 'Kids Musical Instruments Set', 3, 'Xylophone, drums, educational toy', 2, 2750, 'pcs', 0, 15, 'Images/3.JPG'),
('F895RB', 'Disco Ball Music Car', 4, 'Light up musical car with disco ball', 3, 368, 'pcs', 7, 6, 'Images/4.JPG'),
('3XBOTN', 'Hot Wheels Loop Cyclone Challenge', 1, 'Metal track with cyclone effect', 3, 3426, 'pcs', 21, 10, 'Images/5.JPG'),
('3L7RCZ', 'Construction Site Play Set', 1, 'Wooden cars with crane, 18 parts', 4, 7400, 'pcs', 0, 15, 'Images/6.JPG'),
('S72AM3', 'Kids Synthesizer with Microphone', 3, '61 keys, rich functionality', 4, 1749, 'pcs', 35, 10, 'Images/7.JPG'),
('2G3280', 'Wooden Construction Site Set', 1, 'Crane Park with cars, 18 items', 5, 1624, 'pcs', 20, 9, 'Images/8.JPG'),
('MIO8YV', 'Interactive Music Toy Remote', 3, 'Teether for babies, 50 sounds', 5, 305, 'pcs', 31, 9, 'Images/9.JPG'),
('UER2QD', 'Science Experiment Kit 14 in 1', 1, '14 experiments for kids', 5, 2506, 'pcs', 27, 8, 'Images/10.JPG');

-- 8. Заказы
INSERT INTO Orders (OrderNumber, OrderDate, DeliveryDate, PointID, UserID, PickupCode, StatusID) VALUES 
(1, '2025-02-27', '2025-04-20', 1, 7, '901', 2),
(2, '2024-09-28', '2025-04-21', 11, 1, '902', 2),
(3, '2025-03-21', '2025-04-22', 2, 2, '903', 2),
(4, '2025-02-20', '2025-04-23', 11, 10, '904', 2),
(5, '2025-03-17', '2025-04-24', 2, 7, '905', 2),
(6, '2025-03-01', '2025-04-25', 15, 1, '906', 2),
(7, '2025-02-28', '2025-04-26', 3, 2, '907', 2),
(8, '2025-03-31', '2025-04-27', 19, 10, '908', 1),
(9, '2025-04-02', '2025-04-28', 5, 2, '909', 1),
(10, '2025-04-03', '2025-04-29', 19, 10, '910', 1);

-- 9. Состав заказов
INSERT INTO OrderItems (OrderID, ProductID, Quantity) VALUES 
(1, (SELECT ProductID FROM Products WHERE Article = 'PMEZMH'), 2),
(1, (SELECT ProductID FROM Products WHERE Article = 'BPV4MM'), 2),
(2, (SELECT ProductID FROM Products WHERE Article = 'JVL42J'), 1),
(2, (SELECT ProductID FROM Products WHERE Article = 'F895RB'), 1),
(3, (SELECT ProductID FROM Products WHERE Article = '3XBOTN'), 10),
(3, (SELECT ProductID FROM Products WHERE Article = '3L7RCZ'), 10),
(4, (SELECT ProductID FROM Products WHERE Article = 'S72AM3'), 5),
(4, (SELECT ProductID FROM Products WHERE Article = '2G3280'), 4),
(5, (SELECT ProductID FROM Products WHERE Article = 'MIO8YV'), 2),
(5, (SELECT ProductID FROM Products WHERE Article = 'UER2QD'), 2),
(6, (SELECT ProductID FROM Products WHERE Article = 'PMEZMH'), 2),
(6, (SELECT ProductID FROM Products WHERE Article = 'BPV4MM'), 2),
(7, (SELECT ProductID FROM Products WHERE Article = 'JVL42J'), 1),
(7, (SELECT ProductID FROM Products WHERE Article = 'F895RB'), 1),
(8, (SELECT ProductID FROM Products WHERE Article = '3XBOTN'), 10),
(8, (SELECT ProductID FROM Products WHERE Article = '3L7RCZ'), 10),
(9, (SELECT ProductID FROM Products WHERE Article = 'S72AM3'), 5),
(9, (SELECT ProductID FROM Products WHERE Article = '2G3280'), 4),
(10, (SELECT ProductID FROM Products WHERE Article = 'MIO8YV'), 2),
(10, (SELECT ProductID FROM Products WHERE Article = 'UER2QD'), 2);

-- =============================================
-- ПРОВЕРКА (раскомментировать после выполнения)
-- =============================================

-- SELECT 'Roles' as TableName, COUNT(*) as Count FROM Roles
-- UNION SELECT 'Users', COUNT(*) FROM Users
-- UNION SELECT 'Categories', COUNT(*) FROM Categories
-- UNION SELECT 'Suppliers', COUNT(*) FROM Suppliers
-- UNION SELECT 'Products', COUNT(*) FROM Products
-- UNION SELECT 'PickupPoints', COUNT(*) FROM PickupPoints
-- UNION SELECT 'OrderStatuses', COUNT(*) FROM OrderStatuses
-- UNION SELECT 'Orders', COUNT(*) FROM Orders
-- UNION SELECT 'OrderItems', COUNT(*) FROM OrderItems;