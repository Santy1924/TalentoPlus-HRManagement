# TalentoPlus - HR Management System

[![GitHub](https://img.shields.io/badge/GitHub-Repository-blue?logo=github)](https://github.com/Santy1924/TalentoPlus-HRManagement)

Sistema completo de gestión de recursos humanos con aplicación web MVC y REST API.

**Repositorio:** [https://github.com/Santy1924/TalentoPlus-HRManagement](https://github.com/Santy1924/TalentoPlus-HRManagement)

## 🚀 Características

### Aplicación Web (MVC)
- Dashboard con estadísticas de empleados
- Gestión CRUD de empleados y departamentos
- Importación masiva desde Excel
- Generación de informes con IA (Gemini)
- Autenticación con ASP.NET Identity

### REST API
- **Endpoints Públicos:**
  - `GET /api/departments` - Listar departamentos
  - `POST /api/employees/register` - Autoregistro con email de bienvenida
  - `POST /api/auth/login` - Login con JWT

- **Endpoints Protegidos (JWT):**
  - `GET /api/employees/me` - Información del empleado
  - `GET /api/employees/me/cv` - Descargar CV en PDF

## 🧪 Pruebas Automatizadas

El proyecto incluye pruebas unitarias e de integración:

```bash
# Ejecutar todas las pruebas
dotnet test

# Solo pruebas unitarias
dotnet test --filter "Category=Unit"

# Solo pruebas de integración
dotnet test --filter "Category=Integration"
```

**Pruebas implementadas:**
- ✅ 3 pruebas unitarias (AuthService)
- ✅ 4 pruebas de integración (API endpoints)

## 🐳 Docker

### Requisitos Previos
- Docker y Docker Compose instalados
- Archivo `.env` configurado (ver `.env.example`)

### Configuración

1. Copiar el archivo de ejemplo:
```bash
cp .env.example .env
```

2. Editar `.env` con tus credenciales reales:
```bash
# Actualizar DATABASE_URL, SMTP_USERNAME, SMTP_PASSWORD, etc.
nano .env
```

### Ejecución con Docker Compose

```bash
# Construir y ejecutar todos los servicios
docker-compose up --build

# Ejecutar en segundo plano
docker-compose up -d

# Ver logs
docker-compose logs -f

# Detener servicios
docker-compose down
```

### Acceso a los Servicios

- **Web MVC:** http://localhost:5000
- **REST API:** http://localhost:5001
- **Swagger API:** http://localhost:5001/swagger

## 📦 Instalación Local (sin Docker)

### Requisitos
- .NET 8.0 SDK
- PostgreSQL 15+

### Pasos

1. Clonar el repositorio
```bash
git clone https://github.com/Santy1924/TalentoPlus-HRManagement.git
cd TalentoPlus-HRManagement
```

2. Configurar variables de entorno
```bash
cp .env.example .env
# Editar .env con tus credenciales
```

3. Aplicar migraciones
```bash
cd TalentoPlus.Web
dotnet ef database update
```

4. Ejecutar aplicación web
```bash
cd TalentoPlus.Web
dotnet run
```

5. Ejecutar API (en otra terminal)
```bash
cd TalentoPlus.Api
dotnet run
```

## 🔐 Variables de Entorno

Todas las configuraciones sensibles se manejan mediante variables de entorno:

| Variable | Descripción |
|----------|-------------|
| `DATABASE_URL` | Cadena de conexión a PostgreSQL |
| `JWT_SECRET_KEY` | Clave secreta para JWT (mín. 32 caracteres) |
| `JWT_ISSUER` | Emisor del token JWT |
| `JWT_AUDIENCE` | Audiencia del token JWT |
| `SMTP_HOST` | Servidor SMTP (ej: smtp.gmail.com) |
| `SMTP_PORT` | Puerto SMTP (587 para TLS) |
| `SMTP_USERNAME` | Usuario SMTP |
| `SMTP_PASSWORD` | Contraseña SMTP (App Password para Gmail) |
| `GEMINI_API_KEY` | API Key de Google Gemini |

## 📚 Estructura del Proyecto

```
TalentoPlus-HRManagement/
├── TalentoPlus.Web/          # Aplicación MVC
│   ├── Controllers/
│   ├── Views/
│   ├── Data/
│   ├── Services/
│   └── Dockerfile
├── TalentoPlus.Api/          # REST API
│   ├── Controllers/
│   ├── DTOs/
│   ├── Services/
│   └── Dockerfile
├── TalentoPlus.Tests/        # Pruebas
│   ├── Unit/
│   └── Integration/
├── docker-compose.yml
├── .env.example
└── README.md
```

## 🛠️ Tecnologías

- **Backend:** ASP.NET Core 8.0 (MVC + Web API)
- **Base de Datos:** PostgreSQL 15
- **ORM:** Entity Framework Core
- **Autenticación:** ASP.NET Identity + JWT
- **Email:** MailKit (SMTP)
- **PDF:** QuestPDF
- **IA:** Google Gemini API
- **Testing:** xUnit, Moq
- **Containerización:** Docker, Docker Compose

## 📝 Licencia

Este proyecto es parte de un ejercicio académico.

## 👥 Autor

Santiago José - TalentoPlus HR Management System