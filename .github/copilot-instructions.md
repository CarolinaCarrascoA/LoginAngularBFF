# Notas App - Autenticación y Seguridad

Este proyecto es una aplicación de notas con sistema completo de autenticación JWT, desarrollada para aprender conceptos de seguridad web.

## Estructura del Proyecto
- `backend/` - API .NET Core con JWT y ASP.NET Identity
- `frontend/` - Aplicación Angular con AuthGuard y gestión de tokens

## Tecnologías
- **Backend**: .NET 8, ASP.NET Core, JWT, Entity Framework, ASP.NET Identity
- **Frontend**: Angular 17+, TypeScript, JWT handling, Route Guards
- **Seguridad**: BCrypt, Claims-based auth, CORS, Token validation

## Características de Aprendizaje
✅ Autenticación JWT
✅ Registro y login de usuarios
✅ Guards de rutas (AuthGuard)
✅ Almacenamiento seguro de tokens
✅ Endpoints protegidos con [Authorize]
✅ Hash de contraseñas
✅ Manejo de claims y roles
✅ Middleware de seguridad