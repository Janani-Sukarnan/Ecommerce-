\# E-Commerce Management System



A full-stack e-commerce application built with \*\*ASP.NET Core Web API\*\*, \*\*Angular\*\*, and \*\*SQL Server\*\*. The system supports customer shopping workflows and administrator operations for products, inventory, and orders.



\## Features



\### Customer

\- Customer registration and login.

\- Browse products and categories.

\- View product information and availability.

\- Add products to the shopping cart.

\- Increase, decrease, and remove cart items.

\- Checkout and place orders.

\- View order history and order status.



\### Administrator

\- Secure admin login and protected routes.

\- View dashboard information.

\- Manage product inventory and adjust stock.

\- View customer orders.

\- Update order statuses.



\## Technology Stack



| Layer | Technologies |

|---|---|

| Backend | ASP.NET Core Web API, .NET 10 |

| Frontend | Angular 21, TypeScript |

| Database | Microsoft SQL Server |

| ORM | Entity Framework Core 10 |

| Authentication | JWT Bearer Authentication |

| Backend Testing | xUnit, Moq, EF Core InMemory |

| Frontend Testing | Angular testing tools, Vitest |

| API Testing | ASP.NET Core integration testing |



\## Project Structure



```text

ECommerceManagementSystem/

│

├── ECommerceManagementSystem.API/

│   ├── Configurations/

│   ├── Controllers/

│   ├── DTOs/

│   ├── Data/

│   ├── Entities/

│   ├── Migrations/

│   ├── Repositories/

│   ├── Services/

│   ├── Program.cs

│   └── appsettings.json

│

├── ECommerceManagementSystem.Client/

│   └── src/

│       └── app/

│           ├── guards/

│           ├── interceptors/

│           ├── models/

│           ├── pages/

│           ├── services/

│           └── shared/

│

├── ECommerceManagementSystem.Tests/

│

└── ECommerceManagementSystem.slnx

```



\## Prerequisites



Install the following before running the application:



\- .NET 10 SDK

\- Node.js and npm

\- Angular CLI

\- Microsoft SQL Server or SQL Server Express

\- SQL Server Management Studio (optional)

\- Entity Framework Core CLI



Install the Angular CLI if it is not already installed:



```bash

npm install -g @angular/cli

```



Install the EF Core CLI if required:



```bash

dotnet tool install --global dotnet-ef

```



\## Database Setup



1\. Start SQL Server or SQL Server Express.

2\. Create a database named `ECommerceDB`, or use the database configured in your connection string.

3\. Configure the backend connection string.



Example SQL Server Express connection string:



```text

Server=.\\SQLEXPRESS;Database=ECommerceDB;Trusted\_Connection=True;TrustServerCertificate=True;

```



4\. Configure the required backend settings:



\- `ConnectionStrings:DefaultConnection`

\- `Jwt:Key`

\- `Jwt:Issuer`

\- `Jwt:Audience`

\- `Admin:Email`

\- `Admin:Password`

\- `Cors:AllowedOrigins`



Use development secrets or environment variables for sensitive values. Do not commit real passwords, JWT keys, or production credentials.



For example, configure local development values with .NET User Secrets:



```powershell

cd ECommerceManagementSystem.API



dotnet user-secrets set "ConnectionStrings:DefaultConnection" "YOUR\_CONNECTION\_STRING"

dotnet user-secrets set "Jwt:Key" "YOUR\_BASE64\_ENCODED\_SECRET\_KEY"

dotnet user-secrets set "Jwt:Issuer" "YOUR\_ISSUER"

dotnet user-secrets set "Jwt:Audience" "YOUR\_AUDIENCE"

dotnet user-secrets set "Admin:Email" "YOUR\_ADMIN\_EMAIL"

dotnet user-secrets set "Admin:Password" "YOUR\_ADMIN\_PASSWORD"

dotnet user-secrets set "Cors:AllowedOrigins:0" "http://localhost:4200"

```



Use a securely generated Base64 JWT key containing at least 32 random bytes.



5\. Apply the Entity Framework Core migrations from the repository root:



```powershell

dotnet ef database update --project .\\ECommerceManagementSystem.API

```



\## Running the Backend



Open a terminal at the repository root:



```powershell

dotnet restore .\\ECommerceManagementSystem.slnx

dotnet build .\\ECommerceManagementSystem.slnx

dotnet run --project .\\ECommerceManagementSystem.API

```



The API uses the configured ASP.NET Core launch profile and URL. Check the terminal output for the actual listening address.



OpenAPI is mapped in the Development environment.



\## Running the Frontend



Open another terminal:



```powershell

cd ECommerceManagementSystem.Client



npm install

ng serve

```



Open the Angular application:



```text

http://localhost:4200

```



Make sure the frontend API service configuration points to the running backend URL and that the backend CORS configuration allows the Angular origin.



\## Running Tests



\### Backend Tests



From the repository root:



```powershell

dotnet test .\\ECommerceManagementSystem.slnx

```



The backend test project includes unit and integration tests covering areas such as:



\- Authentication and token services.

\- Cart operations.

\- Category and product services.

\- Inventory operations.

\- Order processing.

\- Database context behavior.

\- API integration and authorization.



\### Frontend Tests



From the Angular client directory:



```powershell

npm test -- --watch=false

```



\### Frontend Production Build



```powershell

ng build

```



\## Application Workflows



\### Customer Workflow



1\. Register or log in.

2\. Browse products.

3\. Add products to the cart.

4\. Update quantities or remove items.

5\. Proceed to checkout.

6\. Place an order.

7\. View the order in My Orders.

8\. Track order status updates.



\### Administrator Workflow



1\. Log in using administrator credentials.

2\. Access protected admin pages.

3\. View dashboard information.

4\. Review and adjust product inventory.

5\. View customer orders.

6\. Update order statuses.

7\. Verify order updates in the customer order history.



\## Security Notes



\- Authentication uses JWT Bearer tokens.

\- Authorization protects administrator operations.

\- Angular route guards protect restricted frontend routes.

\- API CORS origins are configured explicitly.

\- Keep database credentials, administrator passwords, and JWT secrets out of source control.



\## Repository



GitHub: https://github.com/Janani-Sukarnan/Ecommerce-.git



\## Future Improvements



\- Add payment gateway integration.

\- Improve product search and filtering.

\- Add product reviews and ratings.

\- Add deployment configuration.

\- Expand automated test coverage.



\---



\*\*Project:\*\* E-Commerce Management System  

\*\*Backend:\*\* ASP.NET Core Web API  

\*\*Frontend:\*\* Angular  

\*\*Database:\*\* SQL Server



