# Estándares Técnicos del Squad

## 1. Introducción

Este documento define los estándares técnicos del squad para el modulo de asistencias vehiculares, como parte de la prueba tecnica asignada.

El objetivo es garantizar:
- Alta calidad de código
- Escalabilidad
- Seguridad
- Mantenibilidad
- Consistencia entre equipos

El desarrollo se basa en:
- Arquitectura de microservicios
- Clean Architecture
- Principios SOLID
- Prácticas DevOps
- Infraestructura en AWS

---

## 2. Convenciones de Código

### 2.1 .NET

#### Arquitectura

Se adopta Clean Architecture con las siguientes capas:

- Domain → entidades y reglas de negocio
- Application → casos de uso
- Infrastructure → persistencia, servicios externos
- API → exposición de endpoints

#### Convenciones de nombres

- Clases: PascalCase → `ProviderService`
- Métodos: PascalCase → `GetAvailableProviders`
- Variables: camelCase → `providerList`
- Interfaces: prefijo `I` → `IProviderRepository`

#### Buenas prácticas

- Uso obligatorio de `async/await`
- Implementación de principios SOLID
- Uso de DTOs (no exponer entidades de dominio)
- Validaciones con FluentValidation
- Logging estructurado con Serilog

#### Manejo de errores

- Middleware global de excepciones
- No exponer detalles internos (stack traces)
- Uso correcto de códigos HTTP

---

### 2.2 React

#### Estructura

/src
  /components
  /pages
  /hooks
  /services
  /models

#### Buenas prácticas

- Componentes funcionales
- Uso de hooks
- Separación de lógica y presentación
- Manejo de estado con React Query o Redux Toolkit

#### Convenciones

- Componentes: PascalCase → `ProviderList`
- Hooks: `useSomething` → `useProviders`
- Archivos: kebab-case

---

### 2.3 Docker

- Uso de imágenes ligeras (alpine)
- Multi-stage builds
- No incluir secretos en imágenes
- Uso de `docker-compose` para desarrollo local
- Versionamiento de imágenes

---

## 3. Estrategia de Ramas (Git)

Se adopta GitFlow simplificado:

- `main` → producción
- `develop` → integración
- `feature/*` → nuevas funcionalidades
- `hotfix/*` → correcciones urgentes

### Flujo de trabajo

1. Crear rama desde `develop`
2. Implementar funcionalidad
3. Crear Pull Request
4. Ejecutar pipeline CI/CD
5. Code review obligatorio
6. Merge a `develop`

---

## 4. Políticas de Code Review

Todo Pull Request debe cumplir:

- Mínimo 1 revisor aprobado
- Pipeline exitoso
- Cobertura de tests adecuada
- Cumplimiento de estándares

### Checklist de revisión

- ¿Cumple principios SOLID?
- ¿Hay validaciones?
- ¿Hay manejo de errores?
- ¿Está desacoplado?
- ¿Tiene pruebas?
- ¿Es legible y mantenible?

---

## 5. CI/CD

Se implementa pipeline con GitHub Actions.

### Etapas

1. Build
2. Tests
3. Lint / análisis de calidad
4. Docker build

### Flujo

En Pull Request:
- Validación de calidad
- Ejecución de pruebas

En merge a main:
- Construcción de imagen Docker
- (Opcional) Push a AWS ECR

---

## 6. Definición de Done (DoD)

Una historia se considera terminada cuando:

- Código implementado
- Tests unitarios creados
- Code review aprobado
- Pipeline exitoso
- Documentación actualizada
- Cumple criterios de aceptación

---

## 7. Manejo de Secretos

- Uso de AWS Secrets Manager
- Nunca hardcodear credenciales
- Variables de entorno en `.env` (local)
- Uso de GitHub Secrets en CI/CD

---

## 8. Arquitectura Base del Squad

El sistema se basa en:

- Microservicios independientes
- API Gateway como punto de entrada
- Comunicación asincrónica (eventos / colas)
- Base de datos por servicio
- Cache Redis
- Observabilidad (logs, métricas)

---

## 9. Control de Deuda Técnica

- Registro en backlog técnico
- Refactorización continua
- Uso de herramientas de análisis (ej: SonarQube)
- Cobertura mínima de pruebas (≥70%)

---

## 10. Herramientas del Equipo

- GitHub (repositorios)
- GitHub Actions (CI/CD)
- Docker
- AWS
- Postman / Swagger
- SonarQube (opcional)

---

## 11. Principios de Desarrollo

El equipo se rige por:

- Clean Code
- SOLID
- DRY (Don’t Repeat Yourself)
- KISS (Keep It Simple)
- YAGNI (You Aren’t Gonna Need It)

---

## 12. Observabilidad y Monitoreo

- Logging estructurado
- Trazabilidad de requests
- Métricas de rendimiento
- Alertas ante fallos críticos

---

## 13. Seguridad

- Autenticación con JWT
- Autorización por roles
- Protección contra OWASP Top 10
- Uso de HTTPS obligatorio
- Validación de inputs

---

## 14. Testing

- Tests unitarios obligatorios
- Al menos 1 test de integración por servicio crítico
- Uso de mocks para dependencias externas

---

## 15. Documentación

- Swagger para APIs
- README por servicio
- Diagramas actualizados (C4)
- Documentación técnica centralizada
