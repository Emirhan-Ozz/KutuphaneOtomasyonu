-- Kütüphane Otomasyonu veritabanı: tablolar ve deneme kayıtları.
IF DB_ID(N'KütüphaneDB') IS NULL
    CREATE DATABASE [KütüphaneDB];
GO
USE [KütüphaneDB];
GO
CREATE TABLE Users (
    user_id       INT IDENTITY(1,1) PRIMARY KEY,
    user_name     NVARCHAR(64) NOT NULL UNIQUE,
    user_password VARCHAR(128) NOT NULL,
    is_admin      BIT          NOT NULL DEFAULT 0
);

CREATE TABLE Books (
    book_id      INT IDENTITY(1,1) PRIMARY KEY,
    book_name    NVARCHAR(256) NOT NULL,
    publish_year DATE          NOT NULL,
    author       NVARCHAR(256) NOT NULL,
    borrower_id  INT           NULL REFERENCES Users(user_id),
    borrow_date  DATE          NULL
);
GO
-- Yalnızca yerel deneme için. Şifre ilk girişte kendiliğinden hash'e çevrilir.
INSERT INTO Users (user_name, user_password, is_admin) VALUES (N'admin', '1234', 1);

INSERT INTO Books (book_name, publish_year, author) VALUES
(N'Kürk Mantolu Madonna', '1943-01-01', N'Sabahattin Ali'),
(N'1984', '1949-06-08', N'George Orwell');
GO
