Delivery API

API REST desarrollada en C# y .NET para la gestión de un sistema de delivery.
Permite administrar pedidos, clientes, productos y entregas de forma estructurada utilizando una arquitectura limpia.

🚀 Tecnologías utilizadas
.NET 8
ASP.NET Core Web API
Entity Framework Core
SQL Server
Clean Architecture
Swagger / OpenAPI
Dependency Injection
Repository Pattern

📦 Características principales
Gestión de clientes
Gestión de productos
Creación y seguimiento de pedidos
Manejo de entregas
Validación de datos
Arquitectura escalable
API documentada con Swagger

🏗️ Arquitectura del proyecto

El proyecto está estructurado siguiendo principios de Clean Architecture:

Delivery.API
Delivery.Application
Delivery.Domain
Delivery.Infrastructure

Descripción de capas

API
Contiene los controladores y configuración de la aplicación.

Application
Contiene la lógica de negocio, servicios y casos de uso.

Domain
Define las entidades y reglas del negocio.

Infrastructure
Contiene el acceso a datos y la implementación de repositorios.

⚙️ Instalación y ejecución
Clonar el repositorio
git clone https://github.com/daemaro/delivery-api.git
Navegar al proyecto
cd delivery-api
Restaurar paquetes
dotnet restore
Ejecutar la aplicación
dotnet run

🌐 Endpoints principales
Clientes

GET /api/customers
POST /api/customers
PUT /api/customers/{id}
DELETE /api/customers/{id}

Pedidos

GET /api/orders
POST /api/orders
GET /api/orders/{id}

🧪 Pruebas

Puedes probar la API usando:

Swagger
Postman
Thunder Client

URL de Swagger:

https://localhost:5001/swagger

🔒 Seguridad
Validación de modelos
Manejo de excepciones
Buenas prácticas de arquitectura
Autenticación JWT
Roles y permisos
📌 Próximas mejoras
Pruebas unitarias

👨‍💻 Autor

David Martinez
Desarrollador FullStack .NET
