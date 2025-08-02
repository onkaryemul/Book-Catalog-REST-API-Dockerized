# 📚 Dockerized Book Catalog REST API Application

A simple, containerized RESTful API for managing a catalog of books, built with ASP.NET Core 8.0. This project features clean architecture, structured logging, and smooth database integration — all easily deployable via Docker Compose.

## 🚀 Features

- ✅ **CRUD Operations**: Create, Read, Update, and Delete books via RESTful endpoints.
- 📝 **Serilog Logging**: Logs to both console and rolling files at logs/log-<date>.txt..
- 🗄️ **Database Initialization**: Automatically ensures the SQL Server database and tables exist on startup.
- 🔍 **Swagger/OpenAPI**: API documentation and testing using Swagger UI.
- 🧩 **Dependency Injection**: Clean architecture with services and interfaces.

## 🛠️ Technologies Used

- **.NET 8.0**
- **ASP.NET Core Web API**
- **Serilog** for logging
- **SQL Server** for database
- **Swagger/OpenAPI** for API documentation
- **Docker & Docker Compose**

### 📘 API Endpoints – BooksController

| HTTP Method | Endpoint                  | Description                     |
|-------------|---------------------------|---------------------------------|
| GET         | `/api/books/get-all-books` | Retrieve all books.             |
| GET         | `/api/books/book/{id}`     | Retrieve a book by its ID.      |
| POST        | `/api/books/add`           | Add a new book.                 |
| PUT         | `/api/books/update/{id}`   | Update an existing book.        |
| DELETE      | `/api/books/delete/{id}`   | Delete a book by its ID.        |

## ⚙️ Setup Instructions

1. **Clone the Repository**:
   
    ```bash
      git clone https://github.com/onkaryemul/Book-Catalog-REST-API-Dockerized.git
    ```
   
   **Move to the project directory**:

    ```bash
       cd Book-Catalog-REST-API-Dockerized
    ```

2. **Configure the Database**:
    - Update the `DefaultConnection` string in `appsettings.json` with your SQL Server connection details.
    - To avoid connection issues between the application and SQL Server when running with Docker, make sure that the following settings in your appsettings.json match those in your docker-compose.yml:
       - Ensure that the values for Server, Database, User ID, and Password in your appsettings.json match the values used in your Docker Compose environment.
       - Use the service name sqlserver as the hostname in the connection string since Docker Compose allows inter-service DNS resolution by service name.

3. **Build and Run the Application**:
   
    ```bash
       docker compose up --build -d
    ```

4. **Access the Swagger UI**:
    - Navigate to `https://localhost:5000/swagger/index.html` to explore and test the API.

5. **Stop the running application**:

    ```bash
       docker compose down
    ```

## 🤝 Contributing

Contributions are welcome! Please open an issue or submit a pull request for any improvements or bug fixes.
