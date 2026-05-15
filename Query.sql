
---form user type
create table UserType (
TypeId int identity primary key,
TypeName varchar(10) unique not null
);

---user Deatils
create table UserDetails(
	UserID int identity primary key,
    UserName varchar(20) unique not null,
	UserEmail varchar(50) unique not null,
    UserPassword varchar(20) not null,
	TypeId int references UserType(TypeId) on delete cascade not null
	)
	select * from UserDetails

---category
create table Category(
	categoryId int identity primary key,
	categoryName varchar(20) unique not null
	)
	

--product Table
create table Product (
	ProdID int identity primary key,
	ProdName varchar(50) not null,
	ProdPrice int not null check(ProdPrice>0),
    ProdImg varchar(200) not null,
	ProdDsc varchar(250) not null,
	ProdQty int not null check(ProdQty>0),
	categoryId int references Category(categoryId) on delete cascade not null
	 )

	 select * from Product
---Bill Table
create table Bill(
	BillID int identity primary key,
	UserID int references UserDetails(UserID) on delete cascade not null
	)

---Bill Details
create table BillDetails(
	BillDetailsID int identity primary key,
	BillID int references Bill(BillID) on delete cascade not null,
	ProdID int references Product(ProdID) on delete cascade not null,
	BillQty int not null check(BillQty>0),
	BillAmt int not null check(BillAmt>0)
	);
	 
	 select * from BillDetails

	 ----Cart

create table Cart(
	CartID int identity primary key,
	UserID int references UserDetails(UserID) on delete cascade,
	ProdID int references Product(ProdID) on delete cascade not null,
	CartQty int not null check(CartQty>0),
	Price int not null check(Price>0)
	)
	--Drop table Cart
	select * from Cart
	SELECT *
FROM Product
WHERE ProdID IN (
    SELECT MAX(ProdID)
    FROM Product
    GROUP BY categoryId
);
SELECT MIN(ProdID) FROM Product GROUP BY categoryId
Select c.*,UserEmail from Cart c Inner Join UserDetails u on c.UserID=u.UserID