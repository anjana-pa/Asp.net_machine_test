# Asp.net_machine_test
Student Registration App
A simple ASP.NET Core MVC application to manage students and their qualifications using MySQL. It supports authentication, dynamic addition of student qualifications, and secure password storage using BCrypt.
Login Credentials
Usename : admin
Password : admin123
________________________________________
Features
•	User login and logout with cookie-based authentication
•	Add, view, and manage students
•	Add multiple qualifications per student dynamically
•	Form validation for mandatory fields
•	Passwords securely hashed with BCrypt
•	Auto-generated Student IDs (optional)
________________________________________
Technologies Used
•	ASP.NET Core 7.0 MVC
•	Entity Framework Core
•	MySQL
•	C#
•	jQuery & Bootstrap
•	BCrypt.Net for password hashing
________________________________________
Prerequisites
•	.NET 7 SDK
•	MySQL Server
•	IDE: Visual Studio 2022 / VS Code
________________________________________
 Configure database
Edit appsettings.json with your MySQL credentials:
"ConnectionStrings": {
  "DefaultConnection": "server=localhost;database=StudentDB;user=root;password=yourpassword;"
}
Replace yourpassword with your MySQL root password.
________________________________________
Install EF Core tools (if not installed)
dotnet tool install --global dotnet-ef
________________________________________
 Create the database and apply migrations
dotnet ef migrations add InitialCreate
dotnet ef database update
This will create Students, Qualifications, and Users tables.
________________________________________
Add initial admin user (for login)
You can add a user manually using MySQL:
INSERT INTO Users (Username, PasswordHash)
VALUES ('admin', '2a$12$EXAMPLEHASHEDPASSWORD');
Replace $2a$12$EXAMPLEHASHEDPASSWORD with a BCrypt hashed password.
You can generate one in C# like:
var hashed = BCrypt.Net.BCrypt.HashPassword("admin123"); // password is 'admin123'
Console.WriteLine(hashed);
________________________________________
 Run the application
dotnet run
Navigate to: https://localhost:5001
•	Login using the credentials you added (Username: admin, Password: admin123)
•	After login, go to Students → Add Student to add students with qualifications
________________________________________
Usage
1.	Login: /Account/Login
2.	Add Students: /Students/Create
3.	Add multiple qualifications dynamically by clicking “Add Qualification”
4.	View Students: /Students/Index
________________________________________
Database Schema
Students Table
Column	Type	Description
Id	int	Primary key
StudentId	string	Auto-generated student code
FirstName	string	Required
LastName	string	Optional
Age	int	Required
DOB	Date	Required
Gender	string	Required
Email	string	Required
Phone	string	Required
Username	string	Optional
PasswordHash	string	BCrypt hashed password
Qualifications Table
Column	Type	Description
Id	int	Primary key
Course	string	Required
University	string	Optional
Year	int	Required
Percentage	decimal	Optional
StudentId	int	Foreign key → Students(Id)
Users Table
Column	Type	Description
Id	int	Primary key
Username	string	Login username
PasswordHash	string	BCrypt hashed password
________________________________________
Authentication
•	Cookie-based authentication using Microsoft.AspNetCore.Authentication.Cookies
•	Login required to access student list ([Authorize] attribute on StudentsController)
•	Logout supported via /Account/Logout

