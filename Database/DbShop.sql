USE master;
GO

IF DB_ID(N'ClothingStore') IS NOT NULL
BEGIN
    ALTER DATABASE ClothingStore SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE ClothingStore;
END
GO

CREATE DATABASE ClothingStore;
GO

USE ClothingStore;
GO

-- 1. Роли
CREATE TABLE Roles
(
    RoleID INT IDENTITY(1,1) PRIMARY KEY,
    RoleName NVARCHAR(50) NOT NULL UNIQUE
);

-- 2. Пользователи
CREATE TABLE Users
(
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Login NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash VARBINARY(32) NOT NULL,
    FullName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100),
    Phone NVARCHAR(20),
    RoleID INT NOT NULL,
    CreatedAt DATETIME2 DEFAULT SYSDATETIME(),

    FOREIGN KEY (RoleID) REFERENCES Roles(RoleID)
);

-- 3. Категории
CREATE TABLE Categories
(
    CategoryID INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(100) NOT NULL UNIQUE,
    Description NVARCHAR(255)
);

-- 4. Товары
CREATE TABLE Products
(
    ProductID INT IDENTITY(1,1) PRIMARY KEY,
    ProductName NVARCHAR(150) NOT NULL,
    Description NVARCHAR(MAX),
    Price DECIMAL(10,2) NOT NULL CHECK (Price >= 0),
    ImagePath NVARCHAR(500),
    CategoryID INT NOT NULL,
    IsActive BIT DEFAULT 1,
    CreatedAt DATETIME2 DEFAULT SYSDATETIME(),

    FOREIGN KEY (CategoryID) REFERENCES Categories(CategoryID)
);

-- 5. Размеры
CREATE TABLE Sizes
(
    SizeID INT IDENTITY(1,1) PRIMARY KEY,
    SizeName NVARCHAR(20) NOT NULL UNIQUE
);

-- 6. Цвета
CREATE TABLE Colors
(
    ColorID INT IDENTITY(1,1) PRIMARY KEY,
    ColorName NVARCHAR(50) NOT NULL UNIQUE
);

-- 7. Варианты товаров
CREATE TABLE ProductVariants
(
    VariantID INT IDENTITY(1,1) PRIMARY KEY,
    ProductID INT NOT NULL,
    SizeID INT NOT NULL,
    ColorID INT NOT NULL,
    StockQuantity INT NOT NULL DEFAULT 0 CHECK (StockQuantity >= 0),

    FOREIGN KEY (ProductID) REFERENCES Products(ProductID),
    FOREIGN KEY (SizeID) REFERENCES Sizes(SizeID),
    FOREIGN KEY (ColorID) REFERENCES Colors(ColorID),

    UNIQUE (ProductID, SizeID, ColorID)
);

-- 8. Заказы
CREATE TABLE Orders
(
    OrderID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL,
    OrderDate DATETIME2 DEFAULT SYSDATETIME(),
    TotalAmount DECIMAL(10,2) NOT NULL DEFAULT 0,
    Status NVARCHAR(50) NOT NULL DEFAULT N'Новый',

    FOREIGN KEY (UserID) REFERENCES Users(UserID)
);

-- 9. Состав заказов
CREATE TABLE OrderItems
(
    OrderItemID INT IDENTITY(1,1) PRIMARY KEY,
    OrderID INT NOT NULL,
    VariantID INT NOT NULL,
    Quantity INT NOT NULL CHECK (Quantity > 0),
    UnitPrice DECIMAL(10,2) NOT NULL,

    FOREIGN KEY (OrderID) REFERENCES Orders(OrderID),
    FOREIGN KEY (VariantID) REFERENCES ProductVariants(VariantID)
);
GO

-- РОЛИ
INSERT INTO Roles (RoleName)
VALUES
(N'Администратор'),
(N'Пользователь');

-- ПОЛЬЗОВАТЕЛИ
-- Пароли хранятся в виде SHA-256 хеша.
INSERT INTO Users (Login, PasswordHash, FullName, Email, Phone, RoleID)
VALUES
(
    N'admin',
    HASHBYTES('SHA2_256', CONVERT(VARBINARY(MAX), N'Admin123!')),
    N'Администратор магазина',
    N'admin@clothingstore.local',
    N'+70000000001',
    1
),
(
    N'user',
    HASHBYTES('SHA2_256', CONVERT(VARBINARY(MAX), N'User123!')),
    N'Тестовый пользователь',
    N'user@clothingstore.local',
    N'+70000000002',
    2
);

-- КАТЕГОРИИ
INSERT INTO Categories (CategoryName, Description)
VALUES
(N'Джинсы', N'Джинсы и одежда из денима'),
(N'Футболки', N'Футболки разных фасонов'),
(N'Шорты', N'Повседневные шорты'),
(N'Кроссовки', N'Спортивная и повседневная обувь'),
(N'Аксессуары', N'Шарфы и другие аксессуары');

-- РАЗМЕРЫ
INSERT INTO Sizes (SizeName)
VALUES
(N'XS'), (N'S'), (N'M'), (N'L'), (N'XL'),
(N'40'), (N'41'), (N'42'), (N'43'), (N'44'),
(N'One Size');

-- ЦВЕТА
INSERT INTO Colors (ColorName)
VALUES
(N'Чёрный'),
(N'Белый'),
(N'Серый'),
(N'Синий'),
(N'Голубой'),
(N'Красный'),
(N'Разноцветный');

GO

-- ТОВАРЫ
INSERT INTO Products
(ProductName, Description, Price, ImagePath, CategoryID)
VALUES

(N'Узкие джинсы',
 N'Узкие джинсы повседневного стиля.',
 3490,
 N'C:\Users\intet\OneDrive\Desktop\ShopOut\Uzkie.jpg',
 1),

(N'Брбр патапим футболка',
 N'Футболка с оригинальным принтом.',
 1990,
 N'C:\Users\intet\OneDrive\Desktop\ShopOut\brbr.jpg',
 2),

(N'Футболка курсед',
 N'Футболка с необычным дизайном.',
 2190,
 N'C:\Users\intet\OneDrive\Desktop\ShopOut\zxc.png',
 2),

(N'Футболка оверсайз',
 N'Свободная футболка оверсайз.',
 2290,
 N'C:\Users\intet\OneDrive\Desktop\ShopOut\pedik.jpg',
 2),

(N'Футболка дрипчик',
 N'Футболка в уличном стиле.',
 2390,
 N'C:\Users\intet\OneDrive\Desktop\ShopOut\drip.webp',
 2),

(N'Смешные шорты утка',
 N'Шорты с забавным дизайном.',
 1790,
 N'C:\Users\intet\OneDrive\Desktop\ShopOut\ytka.jpeg',
 3),

(N'Футболка оверсайз шуМИХА',
 N'Свободная футболка с оригинальным принтом.',
 2490,
 N'C:\Users\intet\OneDrive\Desktop\ShopOut\shu7m.jpg',
 2),

(N'Кроссовки мокрые',
 N'Повседневные кроссовки.',
 5990,
 N'C:\Users\intet\OneDrive\Desktop\ShopOut\kross.jpg',
 4),

(N'Кроссовки дрипчик',
 N'Кроссовки в уличном стиле.',
 6490,
 N'C:\Users\intet\OneDrive\Desktop\ShopOut\drippp.jpg',
 4),

(N'Шарф Эдгара из Бравл Старс',
 N'Шарф по мотивам персонажа Эдгара.',
 1490,
 N'C:\Users\intet\OneDrive\Desktop\ShopOut\edgar.jpg',
 5);

GO

-- ВАРИАНТЫ ТОВАРОВ

DECLARE @Black INT = (SELECT SizeID FROM Sizes WHERE SizeName = N'XS');

-- Получаем ID размеров
DECLARE @S INT = (SELECT SizeID FROM Sizes WHERE SizeName = N'S');
DECLARE @M INT = (SELECT SizeID FROM Sizes WHERE SizeName = N'M');
DECLARE @L INT = (SELECT SizeID FROM Sizes WHERE SizeName = N'L');
DECLARE @XL INT = (SELECT SizeID FROM Sizes WHERE SizeName = N'XL');

DECLARE @40 INT = (SELECT SizeID FROM Sizes WHERE SizeName = N'40');
DECLARE @41 INT = (SELECT SizeID FROM Sizes WHERE SizeName = N'41');
DECLARE @42 INT = (SELECT SizeID FROM Sizes WHERE SizeName = N'42');
DECLARE @43 INT = (SELECT SizeID FROM Sizes WHERE SizeName = N'43');
DECLARE @44 INT = (SELECT SizeID FROM Sizes WHERE SizeName = N'44');
DECLARE @One INT = (SELECT SizeID FROM Sizes WHERE SizeName = N'One Size');

-- Цвета
DECLARE @CBlack INT = (SELECT ColorID FROM Colors WHERE ColorName = N'Чёрный');
DECLARE @CWhite INT = (SELECT ColorID FROM Colors WHERE ColorName = N'Белый');
DECLARE @CGrey INT = (SELECT ColorID FROM Colors WHERE ColorName = N'Серый');
DECLARE @CBlue INT = (SELECT ColorID FROM Colors WHERE ColorName = N'Синий');
DECLARE @CMulti INT = (SELECT ColorID FROM Colors WHERE ColorName = N'Разноцветный');

-- ID товаров
DECLARE @P1 INT = (SELECT ProductID FROM Products WHERE ProductName = N'Узкие джинсы');
DECLARE @P2 INT = (SELECT ProductID FROM Products WHERE ProductName = N'Брбр патапим футболка');
DECLARE @P3 INT = (SELECT ProductID FROM Products WHERE ProductName = N'Футболка курсед');
DECLARE @P4 INT = (SELECT ProductID FROM Products WHERE ProductName = N'Футболка оверсайз');
DECLARE @P5 INT = (SELECT ProductID FROM Products WHERE ProductName = N'Футболка дрипчик');
DECLARE @P6 INT = (SELECT ProductID FROM Products WHERE ProductName = N'Смешные шорты утка');
DECLARE @P7 INT = (SELECT ProductID FROM Products WHERE ProductName = N'Футболка оверсайз шуМИХА');
DECLARE @P8 INT = (SELECT ProductID FROM Products WHERE ProductName = N'Кроссовки мокрые');
DECLARE @P9 INT = (SELECT ProductID FROM Products WHERE ProductName = N'Кроссовки дрипчик');
DECLARE @P10 INT = (SELECT ProductID FROM Products WHERE ProductName = N'Шарф Эдгара из Бравл Старс');

INSERT INTO ProductVariants
(ProductID, SizeID, ColorID, StockQuantity)
VALUES

-- Джинсы
(@P1, @S, @CBlue, 6),
(@P1, @M, @CBlue, 8),
(@P1, @L, @CBlue, 5),
(@P1, @XL, @CBlue, 3),

-- Футболка брбр
(@P2, @S, @CWhite, 7),
(@P2, @M, @CWhite, 10),
(@P2, @L, @CWhite, 8),
(@P2, @XL, @CWhite, 4),

-- Футболка курсед
(@P3, @S, @CBlack, 5),
(@P3, @M, @CBlack, 8),
(@P3, @L, @CBlack, 6),
(@P3, @XL, @CBlack, 3),

-- Оверсайз
(@P4, @S, @CGrey, 5),
(@P4, @M, @CGrey, 9),
(@P4, @L, @CGrey, 8),
(@P4, @XL, @CGrey, 5),

-- Дрипчик
(@P5, @S, @CBlack, 4),
(@P5, @M, @CBlack, 7),
(@P5, @L, @CBlack, 6),
(@P5, @XL, @CBlack, 3),

-- Шорты утка
(@P6, @S, @CMulti, 5),
(@P6, @M, @CMulti, 8),
(@P6, @L, @CMulti, 7),
(@P6, @XL, @CMulti, 4),

-- ШуМИХА
(@P7, @S, @CWhite, 5),
(@P7, @M, @CWhite, 8),
(@P7, @L, @CWhite, 6),
(@P7, @XL, @CWhite, 3),

-- Кроссовки мокрые
(@P8, @40, @CBlack, 2),
(@P8, @41, @CBlack, 4),
(@P8, @42, @CBlack, 5),
(@P8, @43, @CBlack, 3),
(@P8, @44, @CBlack, 2),

-- Кроссовки дрипчик
(@P9, @40, @CGrey, 2),
(@P9, @41, @CGrey, 3),
(@P9, @42, @CGrey, 5),
(@P9, @43, @CGrey, 4),
(@P9, @44, @CGrey, 2),

-- Шарф
(@P10, @One, @CMulti, 12);

GO

-- ТЕСТОВЫЙ ЗАКАЗ
DECLARE @TestUserID INT =
(
    SELECT UserID FROM Users WHERE Login = N'user'
);

DECLARE @TestVariantID INT =
(
    SELECT TOP 1 VariantID
    FROM ProductVariants
    WHERE ProductID =
    (
        SELECT ProductID FROM Products
        WHERE ProductName = N'Футболка оверсайз'
    )
);

INSERT INTO Orders (UserID, TotalAmount, Status)
VALUES (@TestUserID, 2290, N'Завершён');

DECLARE @NewOrderID INT = SCOPE_IDENTITY();

INSERT INTO OrderItems (OrderID, VariantID, Quantity, UnitPrice)
VALUES (@NewOrderID, @TestVariantID, 1, 2290);

GO

-- ПРОВЕРКА СОЗДАНИЯ БАЗЫ
SELECT * FROM Roles;
SELECT * FROM Users;
SELECT * FROM Categories;
SELECT * FROM Products;
SELECT * FROM Sizes;
SELECT * FROM Colors;
SELECT * FROM ProductVariants;
SELECT * FROM Orders;
SELECT * FROM OrderItems;

GO