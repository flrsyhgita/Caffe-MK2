using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace AplikasiCafe1
{
    internal class sqlquery
    {
        public static string CreateTableUsers = @"
            CREATE TABLE users(
                id INT IDENTITY(1,1) PRIMARY KEY,
                username VARCHAR(100) NOT NULL UNIQUE,
                password VARCHAR(255) NOT NULL,
                role VARCHAR(50) NOT NULL,
                date_insert DATETIME DEFAULT GETDATE()
            );
        ";
        public static string CreateTableCategories = @"
            CREATE TABLE categories(
                id INT IDENTITY(1,1),
                name VARCHAR(100) NOT NULL UNIQUE,
                date_insert DATE NULL
            );
        ";


        public static string CreateTableProducts = @"
            CREATE TABLE products(
                id INT IDENTITY(1,1) PRIMARY KEY,
                product_id VARCHAR(MAX) NULL,
                name VARCHAR(200) NOT NULL,
                category VARCHAR(MAX) NULL,
                price FLOAT,
                quantity INT NOT NULL,
                date_insert DATE NULL
                image VARCHAR(MAX) NULL
            );
        ";

        public static string CreateTableOrders = @"
            CREATE TABLE orders(
                id INT IDENTITY(1,1) PRIMARY KEY,
                order_id VARCHAR(100) NOT NULL UNIQUE,
                total_price DECIMAL(18,2) NOT NULL,
                date_insert DATETIME DEFAULT GETDATE()
            );
        ";

        public static string CreateTableOrderItems = @"
            CREATE TABLE order_items(
                id INT IDENTITY(1,1) PRIMARY KEY,
                order_id VARCHAR(100) NOT NULL,
                product_id VARCHAR(100) NOT NULL,
                quantity INT NOT NULL,
                price DECIMAL(18,2) NOT NULL
            );
        ";
    }
}
