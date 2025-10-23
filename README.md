# 📝 Notes App - JWT Authentication & Security

Una aplicación completa de notas con sistema de autenticación JWT, desarrollada para aprender conceptos fundamentales de seguridad web.

## 🏗️ Arquitectura del Proyecto

```
Login/
├── backend/           # BFF (Backend For Frontend) - .NET Core
│   └── NotesBFF/      # API con JWT, ASP.NET Identity
└── frontend/          # Angular SPA
    └── notes-app/     # Cliente con AuthGuard y gestión JWT
```

## 🚀 Tecnologías Utilizadas

### Backend (.NET Core BFF)
- **.NET 9** - Framework principal
- **ASP.NET Core Web API** - API REST
- **ASP.NET Identity** - Gestión de usuarios
- **Entity Framework Core** - ORM con InMemory DB
- **JWT Bearer Authentication** - Tokens de acceso
- **Swagger/OpenAPI** - Documentación de API

### Frontend (Angular)
- **Angular 20+** - Framework SPA
- **TypeScript** - Lenguaje tipado
- **Reactive Forms** - Formularios reactivos
- **Route Guards** - Protección de rutas
- **HTTP Interceptors** - Manejo automático de JWT
- **Standalone Components** - Arquitectura moderna

## 🔐 Características de Seguridad

### ✅ Autenticación JWT
- Tokens seguros con expiración
- Claims personalizados (email, nombre, roles)
- Validación automática en cada request

### ✅ Guards de Rutas (AuthGuard)
- Protección automática de rutas privadas
- Redirección a login si no autenticado
- Verificación de tokens expirados

### ✅ Almacenamiento Seguro
- Tokens en localStorage con validación
- Limpieza automática en logout
- Verificación de expiración

### ✅ Endpoints Protegidos
- Decorador `[Authorize]` en controladores
- Middleware de autenticación
- Validación de tokens en cada request

### ✅ Hash de Contraseñas
- ASP.NET Identity con BCrypt
- Configuración de políticas de contraseñas
- Validación segura de credenciales

### ✅ Seguridad HTTP
- Headers de seguridad (X-Frame-Options, CSP)
- CORS configurado para frontend
- HTTPS en producción

## 🛠️ Instalación y Configuración

### Prerrequisitos
- **.NET SDK 9.0+**
- **Node.js 18+**
- **npm o yarn**

### 1. Clonar el Repositorio
```bash
git clone <repository-url>
cd Login
```

### 2. Configurar Backend
```bash
cd backend/NotesBFF
dotnet restore
dotnet build
```

### 3. Configurar Frontend
```bash
cd frontend/notes-app
npm install
npm run build
```

## 🚀 Ejecución

### Backend (Puerto 7117)
```bash
cd backend/NotesBFF
dotnet run
```
La API estará disponible en: `https://localhost:7117`
Swagger UI en: `https://localhost:7117` (raíz)

### Frontend (Puerto 4200)
```bash
cd frontend/notes-app
ng serve
```
La aplicación estará disponible en: `http://localhost:4200`

## 📚 API Endpoints

### 🔐 Autenticación
```http
POST /api/auth/register    # Registro de usuario
POST /api/auth/login       # Inicio de sesión
POST /api/auth/refresh     # Validación de token
```

### 📝 Notas (Requieren Autenticación)
```http
GET    /api/notes          # Listar notas del usuario
GET    /api/notes/{id}     # Obtener nota específica
POST   /api/notes          # Crear nueva nota
PUT    /api/notes/{id}     # Actualizar nota
DELETE /api/notes/{id}     # Eliminar nota
```

### 🏥 Salud
```http
GET /health                # Estado del servicio
```

## 🎯 Flujo de Autenticación

1. **Registro/Login** → Usuario envía credenciales
2. **Validación** → Backend verifica con ASP.NET Identity
3. **JWT Generation** → Se genera token con claims
4. **Storage** → Frontend guarda token en localStorage
5. **Interceptor** → Automáticamente añade token a requests
6. **Authorization** → Backend valida token en endpoints protegidos
7. **Guard Protection** → Frontend protege rutas privadas

## 🏛️ Patrones de Arquitectura

### BFF (Backend For Frontend)
- API optimizada para el cliente Angular
- Agregación de datos específica para la UI
- Manejo centralizado de autenticación

### Claims-Based Authentication
- Información del usuario en el token
- Autorización basada en claims
- Escalable para roles y permisos

### Guard Pattern
- Protección declarativa de rutas
- Lógica de autorización centralizada
- Navegación condicional

## 🧪 Testing

### Backend
```bash
cd backend/NotesBFF
dotnet test
```

### Frontend
```bash
cd frontend/notes-app
ng test
```

## 📖 Conceptos de Aprendizaje

### 🔒 Seguridad
- **JWT (JSON Web Tokens)** - Autenticación stateless
- **Claims** - Información embebida en tokens
- **Hash de contraseñas** - Almacenamiento seguro
- **CORS** - Control de acceso entre dominios
- **Headers de seguridad** - Protección contra ataques

### 🏗️ Arquitectura
- **BFF Pattern** - Backend optimizado para frontend
- **Route Guards** - Protección de navegación
- **HTTP Interceptors** - Middleware de cliente
- **Dependency Injection** - Inversión de control

### 🎨 Frontend
- **Reactive Forms** - Formularios tipados y validados
- **Standalone Components** - Arquitectura modular
- **Services** - Lógica de negocio compartida
- **Guards** - Protección de rutas

## 🚀 Próximos Pasos

### Mejoras de Seguridad
- [ ] Refresh Tokens
- [ ] Rate Limiting
- [ ] Password Reset
- [ ] Two-Factor Authentication

### Funcionalidades
- [ ] Categorías de notas
- [ ] Compartir notas
- [ ] Búsqueda y filtros
- [ ] Temas/personalización

### DevOps
- [ ] Docker containers
- [ ] CI/CD pipeline
- [ ] Base de datos real (PostgreSQL/SQL Server)
- [ ] Logging estructurado

## 📝 Notas de Desarrollo

- **Base de datos**: InMemory para desarrollo/demo
- **HTTPS**: Configurado para producción
- **Logging**: Console logger habilitado
- **CORS**: Configurado para localhost:4200

## 👥 Contribución

Este es un proyecto educativo. Las contribuciones son bienvenidas para:
- Mejoras de seguridad
- Nuevas funcionalidades
- Optimizaciones de rendimiento
- Documentación

## 📄 Licencia

MIT License - Ver archivo LICENSE para detalles.

---

**Desarrollado con ❤️ para aprender JWT, Guards, Claims y patrones de seguridad modernos.**