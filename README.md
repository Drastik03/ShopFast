# ShopFastEcommerce Backend 🛍️⚙️

API RESTful moderna y robusta para e-commerce construida con ASP.NET 9. ShopFastEcommerce Backend proporciona funcionalidades completas de tienda online incluyendo gestión de productos, carrito de compras, lista de favoritos, procesamiento de pagos con Stripe y más.

**Versión del Proyecto:** ASP.NET 9  
**Base de Datos:** SQL Server  
**Cache:** Redis  
**Documentación API:** Swagger/OpenAPI

---

## 📋 Características

- ✨ API RESTful moderna con ASP.NET 9
- 🛒 Gestión completa de carrito de compras
- ❤️ Sistema de lista de favoritos
- 💳 Integración con Stripe para pagos
- 🗄️ SQL Server como base de datos
- ⚡ Redis para caché y sesiones
- 📚 Documentación automática con Swagger/OpenAPI
- 🔐 Autenticación y autorización
- 📊 Gestión de pedidos y productos
- ✅ Validaciones robustas
- 🔄 Manejo de errores y excepciones

---

## 🚀 Primeros Pasos

### Requisitos Previos

- .NET 9 SDK o superior
- SQL Server 2019 o superior
- Redis Server
- Visual Studio 2022 o Visual Studio Code
- Postman o Insomnia (opcional, para pruebas)

### Instalación

1. **Clona el repositorio:**
```bash
git clone <url-del-repositorio>
cd ShopFastEcommerce.Backend
```

2. **Restaura las dependencias:**
```bash
dotnet restore
```

3. **Configura appsettings.json** (Lee la sección de configuración abajo)

4. **Aplica las migraciones de base de datos:**
```bash
dotnet ef database update
```

5. **Inicia el servidor:**
```bash
dotnet run
```

El servidor estará disponible en: `https://localhost:5001` o `http://localhost:5000`

---

## ⚙️ Configuración - appsettings.json

**IMPORTANTE:** Debes completar todos los valores en `appsettings.json` antes de ejecutar la aplicación.

### Archivo de Configuración Template

Copia y completa el siguiente archivo `appsettings.json` en la raíz del proyecto:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning",
      "Microsoft.EntityFrameworkCore": "Information"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "DefaultConnection": "Server=TU_SERVIDOR;Database=ShopFastEcommerce;User Id=tu_usuario;Password=tu_contraseña;Encrypt=true;TrustServerCertificate=true;Connection Timeout=30;",
    "RedisConnection": "localhost:6379"
  },
  "JwtSettings": {
    "Secret": "tu_clave_secreta_muy_larga_y_segura_aqui_minimo_32_caracteres",
    "Issuer": "ShopFastEcommerce",
    "Audience": "ShopFastEcommerceUsers",
    "ExpirationMinutes": 60
  },
  "StripeSettings": {
    "SecretKey": "sk_test_tu_clave_secreta_stripe",
    "PublishableKey": "pk_test_tu_clave_publica_stripe",
    "WebhookSecret": "whsec_tu_webhook_secret_stripe"
  },
  "EmailSettings": {
    "SmtpServer": "smtp.gmail.com",
    "SmtpPort": 587,
    "SenderEmail": "tu_email@gmail.com",
    "SenderPassword": "tu_contraseña_de_aplicacion",
    "FromName": "ShopFastEcommerce"
  },
  "AppSettings": {
    "ApiUrl": "https://localhost:5001",
    "ClientUrl": "http://localhost:4200",
    "MaxUploadFileSize": 5242880,
    "AllowedFileExtensions": [ "jpg", "jpeg", "png", "gif", "webp" ]
  },
  "Cors": {
    "AllowedOrigins": [ "http://localhost:4200", "http://localhost:3000" ],
    "AllowedMethods": [ "GET", "POST", "PUT", "DELETE", "PATCH", "OPTIONS" ],
    "AllowedHeaders": [ "Content-Type", "Authorization" ]
  },
  "Redis": {
    "Enabled": true,
    "DefaultExpiration": 3600
  }
}
```

### Descripción de Configuraciones

| Sección | Parámetro | Descripción | Ejemplo |
|---------|-----------|-------------|---------|
| **ConnectionStrings** | DefaultConnection | Cadena de conexión a SQL Server | `Server=localhost;Database=ShopFastEcommerce;...` |
| **ConnectionStrings** | RedisConnection | Conexión a Redis | `localhost:6379` |
| **JwtSettings** | Secret | Clave secreta para JWT (mín. 32 caracteres) | Genera una con: `dotnet user-secrets init` |
| **StripeSettings** | SecretKey | Clave privada de Stripe (sk_test_...) | Obtén en: https://dashboard.stripe.com |
| **StripeSettings** | PublishableKey | Clave pública de Stripe (pk_test_...) | Obtén en: https://dashboard.stripe.com |
| **StripeSettings** | WebhookSecret | Secret del webhook de Stripe | Obtén en: https://dashboard.stripe.com |
| **EmailSettings** | SmtpServer | Servidor SMTP | smtp.gmail.com |
| **EmailSettings** | SenderPassword | Contraseña de aplicación (no la cuenta) | Genera en: https://myaccount.google.com/apppasswords |
| **AppSettings** | ApiUrl | URL de la API | https://localhost:5001 |
| **AppSettings** | ClientUrl | URL del cliente Angular | http://localhost:4200 |
| **Cors** | AllowedOrigins | Orígenes permitidos | http://localhost:4200 |

---

## 💻 Estructura del Proyecto

```
ShopFastEcommerce.Backend/
├── Program.cs                          # Punto de entrada
├── appsettings.json                    # ⚠️ CONFIGURAR ESTO
├── appsettings.Development.json        # Configuración de desarrollo
│
├── Controllers/                        # Controladores de API
│   ├── ProductsController.cs
│   ├── CartController.cs
│   ├── FavoritesController.cs
│   ├── OrdersController.cs
│   ├── PaymentsController.cs
│   ├── AuthController.cs
│   └── ...
│
├── Services/                           # Lógica de negocio
│   ├── ProductService.cs
│   ├── CartService.cs
│   ├── OrderService.cs
│   ├── PaymentService.cs
│   ├── StripeService.cs
│   ├── EmailService.cs
│   └── ...
│
├── Data/                               # Contexto y migraciones EF Core
│   ├── ApplicationDbContext.cs
│   ├── Migrations/
│   └── Seeders/
│
├── Models/                             # Modelos de datos
│   ├── Product.cs
│   ├── Cart.cs
│   ├── CartItem.cs
│   ├── Order.cs
│   ├── OrderItem.cs
│   ├── Favorite.cs
│   ├── User.cs
│   └── ...
│
├── DTOs/                               # Data Transfer Objects
│   ├── ProductDto.cs
│   ├── CartDto.cs
│   ├── OrderDto.cs
│   ├── PaymentDto.cs
│   └── ...
│
├── Middleware/                         # Middleware personalizado
│   ├── ErrorHandlingMiddleware.cs
│   ├── JwtMiddleware.cs
│   └── ...
│
├── Utils/                              # Utilidades
│   ├── PaginationHelper.cs
│   ├── ValidationHelper.cs
│   └── ...
│
└── Properties/
    └── launchSettings.json
```


## 🔐 Integración con Stripe

### Configuración Inicial

1. **Crea una cuenta en Stripe:**
   - Ve a https://dashboard.stripe.com/register
   - Completa el registro

2. **Obtén tus claves:**
   - En Dashboard → Developers → API Keys
   - Copia las claves de prueba (sk_test_... y pk_test_...)
   - Copia el webhook secret

3. **Completa appsettings.json:**
   ```json
   "StripeSettings": {
     "SecretKey": "sk_test_YOUR_SECRET_KEY_HERE",
     "PublishableKey": "pk_test_YOUR_PUBLISHABLE_KEY_HERE",
     "WebhookSecret": "whsec_YOUR_WEBHOOK_SECRET_HERE"
   }
   ```

### Flujo de Pago

1. Cliente agrega productos al carrito
2. Cliente inicia el checkout
3. API crea un Payment Intent con Stripe
4. Frontend captura los datos de tarjeta con Stripe
5. Frontend confirma el pago
6. Webhook de Stripe valida el pago
7. Pedido se crea y se marca como completado

---

## 🗄️ Base de Datos - SQL Server

### Crear Base de Datos

```bash
# Opción 1: Usar migrations de Entity Framework
dotnet ef database update

# Opción 2: Script SQL manual
# Ejecuta el script de creación en SQL Server Management Studio
```

### Tablas Principales

- **Users** - Usuarios del sistema
- **Products** - Catálogo de productos
- **Carts** - Carritos de compra
- **CartItems** - Items en el carrito
- **Orders** - Pedidos realizados
- **OrderItems** - Items de cada pedido
- **Favorites** - Productos marcados como favoritos
- **Payments** - Registros de pagos
- **Reviews** - Comentarios de productos

---

## 💾 Redis - Caché

Redis se utiliza para:
- Caché de productos
- Sesiones de usuario
- Validación de carrito
- Rate limiting

### Comandos Redis Útiles

```bash
# Conectar a Redis
redis-cli

# Ver todas las claves
keys *

# Ver valor de una clave
get "clave"

# Limpiar todo
flushall

# Monitorear en tiempo real
monitor
```

---

## 📚 Swagger/OpenAPI

Accede a la documentación interactiva de la API:

```
https://localhost:5001/swagger
```

Aquí puedes:
- Ver todos los endpoints
- Probar los endpoints directamente
- Ver esquemas de request/response
- Descargar OpenAPI JSON

---

## 🧪 Pruebas y Calidad de Código

### Cobertura de Pruebas

**Estado Actual:** ✅ 40% Cobertura con SonarQube

El proyecto ha sido testado y analizado con SonarQube para garantizar la calidad del código:

- ✅ 40% cobertura de código total
- 📊 Análisis estático de código
- 🔍 Detección de vulnerabilidades
- 📈 Métricas de complejidad

### Ejecutar Pruebas Unitarias

```bash
dotnet test
```

### Ejecutar Pruebas de Integración

```bash
dotnet test --filter Category=Integration
```

### Generar Reporte de Cobertura

```bash
dotnet test /p:CollectCoverage=true /p:CoverageFormat=opencover
```

### Integración con SonarQube

Para ejecutar análisis con SonarQube localmente:

```bash
# 1. Instalar SonarScanner
dotnet tool install --global dotnet-sonarscanner

# 2. Iniciar análisis
dotnet sonarscanner begin /k:"ShopFastEcommerce" /d:sonar.host.url="http://localhost:9000" /d:sonar.login="tu_token_sonarqube"

# 3. Construir el proyecto
dotnet build

# 4. Finalizar análisis
dotnet sonarscanner end /d:sonar.login="tu_token_sonarqube"
```

### Visualizar Reportes

Accede al dashboard de SonarQube:
```
http://localhost:9000/
```

**Métricas Disponibles:**
- 📊 Cobertura de código: 40%
- 🐛 Bugs detectados
- 🔓 Vulnerabilidades
- 💨 Code Smells
- 📈 Duplicación de código
- ⏱️ Deuda técnica

### Plan de Mejora

Objetivos de cobertura por módulo:

| Módulo | Cobertura Actual | Objetivo |
|--------|-----------------|----------|
| **Services** | 40% | 70% |
| **Controllers** | 35% | 60% |
| **Models** | 25% | 50% |
| **Middleware** | 30% | 65% |
| **Utilities** | 45% | 75% |

### Próximos Pasos

- [ ] Aumentar cobertura a 60% en próximas versiones
- [ ] Implementar pruebas para los servicios de Stripe
- [ ] Agregar pruebas de integración de base de datos
- [ ] Mejorar cobertura de middlewares
- [ ] Reducir code smells identificados

---

## 🚀 Compilación y Despliegue

### Compilar para Producción

```bash
dotnet publish -c Release -o ./publish
```

### Desplegar en Azure App Service

```bash
# Login en Azure
az login

# Crear grupo de recursos
az group create --name ShopFast --location eastus

# Crear App Service
az appservice plan create --name ShopFastPlan --resource-group ShopFast --sku B1

# Desplegar
dotnet publish -c Release
```

### Desplegar en Docker

```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["ShopFastEcommerce.Backend.csproj", "."]
RUN dotnet restore
COPY . .
RUN dotnet publish -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build /app .
EXPOSE 5000
ENTRYPOINT ["dotnet", "ShopFastEcommerce.Backend.dll"]
```

---

## 🔄 Migraciones Entity Framework Core

### Crear una Nueva Migración

```bash
dotnet ef migrations add NombreMigracion
```

### Aplicar Migraciones

```bash
dotnet ef database update
```

### Revertir Migración

```bash
dotnet ef database update NombreMigracionAnterior
```

### Ver Migraciones Aplicadas

```bash
dotnet ef migrations list
```

---

## 🐛 Solución de Problemas

### Conexión a SQL Server

```
Error: "Login failed for user"
Solución: Verifica las credenciales en appsettings.json
```

### Redis No Conecta

```bash
# Verifica que Redis esté ejecutándose
redis-cli ping
# Respuesta esperada: PONG

# Si no está instalado, descargalo de:
# https://github.com/microsoftarchive/redis/releases
```

### Errores de Stripe

```
Error: "Invalid API Key provided"
Solución: Verifica que hayas copiado correctamente sk_test_... en appsettings.json
```

### Puerto 5000/5001 ya está en uso

```bash
# Especifica otro puerto
dotnet run --launch-profile https
# O modifica launchSettings.json
```

---

## 📋 Variables de Entorno (Alternativa)

Puedes usar variables de entorno en lugar de appsettings.json:

```bash
# Windows
set ConnectionStrings__DefaultConnection="Server=...;"
set StripeSettings__SecretKey="sk_test_..."

# Linux/Mac
export ConnectionStrings__DefaultConnection="Server=...;"
export StripeSettings__SecretKey="sk_test_..."
```

---

## 🔐 Seguridad

### Mejores Prácticas Implementadas

- ✅ Autenticación JWT con tokens seguros
- ✅ CORS configurado correctamente
- ✅ Validación de entrada en todos los endpoints
- ✅ Encriptación de contraseñas con bcrypt
- ✅ HTTPS obligatorio en producción
- ✅ Rate limiting en endpoints sensibles
- ✅ Validación de webhook de Stripe

### Secretos Seguros

```bash
# Usar User Secrets en desarrollo
dotnet user-secrets init
dotnet user-secrets set "StripeSettings:SecretKey" "sk_test_..."
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=...;"
```

---

## 📊 Monitoreo y Logging

### Logs Disponibles

- Application logs en `/logs/`
- SQL Server Query logs
- Redis operation logs
- Stripe webhook logs

### Ver Logs en Tiempo Real

```bash
# Seguir archivo de log
tail -f logs/application.log
```

---

## 🤝 Contribuir

1. Fork del repositorio
2. Crea una rama de características (`git checkout -b feature/nueva-caracteristica`)
3. Commit tus cambios (`git commit -m 'Agregar nueva caracteristica'`)
4. Push a la rama (`git push origin feature/nueva-caracteristica`)
5. Abre un Pull Request

---

## 📞 Soporte Técnico

### Recursos Útiles

- [Documentación ASP.NET 9](https://docs.microsoft.com/en-us/aspnet/core/)
- [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/)
- [Stripe API Documentation](https://stripe.com/docs/api)
- [Redis Documentation](https://redis.io/documentation)
- [SQL Server Documentation](https://docs.microsoft.com/en-us/sql/)

### Contacto

Para reportar bugs o sugerencias, abre un issue en el repositorio.

---

## 📄 Checklist de Configuración

- [ ] Clonar repositorio
- [ ] Restaurar dependencias con `dotnet restore`
- [ ] Completar **appsettings.json** con:
  - [ ] SQL Server connection string
  - [ ] Redis connection string
  - [ ] JWT Secret Key
  - [ ] Stripe Secret Key
  - [ ] Stripe Publishable Key
  - [ ] Stripe Webhook Secret
  - [ ] Email SMTP settings
  - [ ] Cors origins
- [ ] Crear base de datos: `dotnet ef database update`
- [ ] Iniciar servidor: `dotnet run`
- [ ] Acceder a Swagger: `https://localhost:5001/swagger`
- [ ] Probar endpoints básicos

---

**¡Backend listo para funcionar! 🚀**

**Versión:** 1.0.0  
**Runtime:** .NET 9  
**Última Actualización:** 2026  
**Estado:** Desarrollo