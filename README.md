# URL Shortener Service

A robust and efficient backend service built with .NET for creating and managing shortened URLs. This project demonstrates clean architecture principles, RESTful API design, and modern DevOps practices.

## 🚀 Features
* **Short Link Generation:** Converts long URLs into compact, unique identifiers using a Base62 encoding algorithm.
* **Instant Redirection:** High-performance redirection from short codes to original destination URLs.
* **Analytics:** Basic tracking of click counts for each shortened link.
* **API Documentation:** Fully documented with Swagger/OpenAPI for easy testing and integration.
* **Persistence:** Uses Entity Framework Core with SQL for reliable data storage.

## 🛠 Tech Stack
* **Framework:** .NET 8 / ASP.NET Core
* **Database:** MS SQL Server (or PostgreSQL/MySQL)
* **ORM:** Entity Framework Core
* **Containerization:** Docker & Docker Compose
* **Documentation:** Swagger UI

## 📦 Getting Started

### Prerequisites
* .NET 8 SDK
* Docker (optional, for containerized execution)

### Installation & Run
1. **Clone the repository:**
   ```bash
   git clone [https://github.com/your-username/url-shortener.git](https://github.com/your-username/url-shortener.git)
   cd url-shortener
