# ⚙️ Nitro Liquor — API Backend (`NitroLiquor.API`)

API RESTful desarrollada en **ASP.NET Core (.NET 10)** para la gestión integral de una licorera. Da soporte tanto a la tienda en línea (**E-commerce**) como al panel administrativo, inventario y **Punto de Venta (POS)** del proyecto **Nitro Liquor**, utilizando **SQL Server** con **Entity Framework Core**, autenticación mediante **JWT** y almacenamiento de imágenes en **Cloudinary**.

---

## ✨ Características Principales

* **Autenticación y Autorización (JWT + Roles):** Registro de clientes, inicio de sesión con contraseñas encriptadas mediante **BCrypt**, emisión de tokens JWT (vigencia de 8 horas) y control de acceso por roles (`ADMIN`, `Trabajador`, Cliente).
* **Gestión de Catálogo e Imágenes:** CRUD completo de productos, categorías, impuestos y proveedores, con carga y optimización automática de imágenes (máx. 800×800 px) en **Cloudinary**, además de consulta paginada y con filtros (`PagedResponse<T>`).
* **Operaciones Transaccionales:** Uso de transacciones en base de datos (`BeginTransactionAsync` / `RollbackAsync`) para garantizar la integridad del inventario en:
  * **Checkout E-commerce:** Registro de orden, descuento de stock y almacenamiento del *snapshot* de la dirección de envío (`movement_address_detail`).
  * **Ventas POS y Movimientos (Kardex):** Registro inmutable de ventas, compras y auditorías con ajuste automático de stock y devolución de inventario al cancelar pedidos.
  * **Órdenes a Proveedores:** Ingreso de mercancía con incremento automático de existencias y registro en el historial de movimientos.
* **Inteligencia de Negocio y Abastecimiento:**
  * **Dashboard Analítico:** Ventas del mes, total de órdenes, día de mayor venta, producto estrella, producto más costoso, alertas de stock y comparativa diaria de los últimos 7 días.
  * **Pedido Sugerido:** Cálculo automático de unidades a reponer para productos cuyo stock está por debajo del mínimo configurado.
* **Documentación Interactiva:** Integración con **OpenAPI** y **Scalar** (tema *DeepSpace*) en entorno de desarrollo.
* **Manejo Global de Errores:** Middleware centralizado (`ExceptionMiddleware`) para capturar excepciones no controladas y responder en formato JSON estándar.

---

## 🛠️ Stack Tecnológico

* **Framework:** ASP.NET Core Web API — **.NET 10.0**
* **ORM y Base de Datos:** Entity Framework Core 10 + **SQL Server**
* **Seguridad:** `Microsoft.AspNetCore.Authentication.JwtBearer` y `BCrypt.Net-Next`
* **Mapeo de Objetos:** AutoMapper 16
* **Almacenamiento Multimedia:** Cloudinary (`CloudinaryDotNet`)
* **Documentación API:** `Microsoft.AspNetCore.OpenApi` + `Scalar.AspNetCore`

---

## 📂 Estructura del Proyecto

```text
NitroLiquor.API/
├── Controllers/        # 17 controladores REST organizados por dominio
├── DTOs/               # Objetos de transferencia (Request / Response) por módulo
├── Helpers/            # PagedResponse<T> para respuestas paginadas
├── Middlewares/        # ExceptionMiddleware (manejo global de errores)
├── Models/             # Entidades de EF Core y BusinessManagementNitroContext
├── Profiles/           # MappingProfile.cs (configuración de AutoMapper)
├── Properties/         # launchSettings.json (puertos locales)
├── Services/           # Interfaces e implementaciones de la lógica de negocio
├── Program.cs          # Configuración de servicios, JWT, CORS, Scalar y pipeline
└── appsettings.json    # Configuración de conexión, JWT y Cloudinary
```

---

## 🔗 Módulos y Endpoints Principales

| Módulo | Ruta Base | Descripción |
| :--- | :--- | :--- |
| **Autenticación** | `/api/Auth` | `POST /login`, `POST /register` y `POST /seed-admin` (creación inicial de usuario administrador). |
| **Productos** | `/api/Products` | CRUD con soporte `multipart/form-data` para imágenes y `GET /paged` público con filtros. |
| **Categorías** | `/api/Categories` | Gestión de categorías de licores *(Solo ADMIN)*. |
| **Impuestos** | `/api/ProductTaxes` | Gestión de impuestos aplicables a productos *(Solo ADMIN)*. |
| **Proveedores** | `/api/Providers` | Administración de empresas proveedoras *(Solo ADMIN)*. |
| **Checkout** | `/api/Checkout` | `POST /process` para confirmar compras e-commerce con dirección guardada o nueva. |
| **Ventas** | `/api/Sales` | Procesamiento de ventas `POST /pos` y `POST /ecommerce`. |
| **Movimientos** | `/api/Movements` | Historial general, `GET /my-orders`, `GET /ecommerce-orders` y cambio de estado `PUT /{id}/status`. |
| **Órdenes a Proveedores** | `/api/SupplierOrders` | Registro de compras e ingreso de stock al inventario *(Solo ADMIN)*. |
| **Inventario** | `/api/Inventory` | `GET /suggested-order` para consultar reposición sugerida *(Solo ADMIN)*. |
| **Dashboard** | `/api/Dashboard` | `GET /stats` con KPIs, ventas de los últimos 7 días y alertas *(Solo ADMIN)*. |
| **Usuarios y Roles** | `/api/Users`, `/api/Roles` | Administración de cuentas, roles y gestión de perfil propio (`/api/Users/me`). |
| **Direcciones** | `/api/UserAddresses` | Libreta de direcciones de entrega por cliente (`/user/{userId}`). |
| **Envíos y Pagos** | `/api/ShippingMethods`, `/api/PaymentForms` | Configuración de métodos de envío (incluye `/active`) y formas de pago. |

---

## 🚀 Instalación y Configuración Local

### Prerrequisitos

* **.NET 10 SDK** instalado
* **SQL Server** (Express o Developer) con la base de datos `BusinessManagementNitro` creada
* Cuenta gratuita en **Cloudinary** (para carga de imágenes)

### Pasos para ejecutar

1. **Clonar el repositorio:**
   ```bash
   git clone <URL-DE-TU-REPOSITORIO-BACKEND>
   cd NitroLiquor.API
   ```

2. **Configurar `appsettings.json` (o User Secrets):**
   Actualiza la cadena de conexión, la clave secreta de JWT y tus credenciales de Cloudinary:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=<TU_SERVIDOR_SQL>;Database=BusinessManagementNitro;Trusted_Connection=True;TrustServerCertificate=True;"
     },
     "Jwt": {
       "Key": "<TU_CLAVE_SECRETA_MINIMO_32_CARACTERES>",
       "Issuer": "NitroLiquorAPI",
       "Audience": "NitroLiquorFrontend"
     },
     "Cloudinary": {
       "CloudName": "<TU_CLOUD_NAME>",
       "ApiKey": "<TU_API_KEY>",
       "ApiSecret": "<TU_API_SECRET>"
     }
   }
   ```

3. **Restaurar dependencias y ejecutar la API:**
   ```bash
   dotnet restore
   dotnet run --launch-profile https
   ```

4. **Verificar el funcionamiento:**
   * **URL HTTPS:** `https://localhost:7123`
   * **URL HTTP:** `http://localhost:5140`
   * **Documentación interactiva (Scalar):** `https://localhost:7123/scalar/v1`

5. **Crear usuario administrador inicial (opcional):**
   Realiza una petición `POST` a `https://localhost:7123/api/Auth/seed-admin` para generar el rol `ADMIN` y el usuario administrador inicial.

---

## 🔒 Recomendaciones para Producción

* Mover las credenciales de `appsettings.json` (cadena de conexión, clave `Jwt:Key` y secretos de `Cloudinary`) a **variables de entorno** o **User Secrets** antes de publicar el repositorio.
* Restringir la política CORS (`AllowFrontend`) únicamente al dominio oficial del frontend en producción.
* Eliminar o proteger el endpoint `/api/Auth/seed-admin` una vez creado el usuario administrador inicial.