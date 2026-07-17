# Exam System Backend - Documentación

## Descripción General

Sistema de gestión de exámenes en línea construido con **.NET 10** y **C#**. Implementa una arquitectura limpia (Clean Architecture) con autenticación JWT y verificación OTP por correo electrónico.

---

## Tecnologías

| Tecnología | Versión |
|---|---|
| .NET | 10.0 |
| C# | 12.0 |
| Entity Framework Core | 9.0 |
| SQL Server | - |
| Swagger/OpenAPI | - |
| System.IdentityModel.Tokens.Jwt | - |

---

## Estructura del Proyecto

```
src/
├── ExamSystem.API/                    # Capa de presentación (Controllers)
│   ├── Controllers/
│   │   ├── AuthController.cs          # Endpoints de autenticación
│   │   ├── ExamController.cs          # Endpoints de exámenes
│   │   └── AdminController.cs         # Endpoints de administración
│   ├── Program.cs                     # Configuración de servicios y middleware
│   └── ExamSystem.API.csproj
│
├── ExamSystem.Application/             # Capa de aplicación (Use Cases)
│   ├── DTOs/
│   │   ├── LoginResultDto.cs
│   │   ├── CreateExamDto.cs
│   │   ├── CreateQuestionDto.cs
│   │   ├── ExamDto.cs
│   │   ├── ExamDetailDto.cs
│   │   ├── ExamResultDto.cs
│   │   ├── ExamSessionSummaryDto.cs
│   │   ├── SubmitExamDto.cs
│   │   ├── AnswerOptionDto.cs
│   │   └── QuestionDto.cs
│   ├── Ports/
│   │   ├── In/                        # Interfaces de entrada
│   │   │   ├── IAuthUseCase.cs
│   │   │   ├── IExamUseCase.cs
│   │   │   └── IAdminUseCase.cs
│   │   └── Out/                       # Interfaces de salida
│   │       ├── IUserRepository.cs
│   │       ├── IExamRepository.cs
│   │       ├── IExamSessionRepository.cs
│   │       ├── IOtpRepository.cs
│   │       ├── IJwtService.cs
│   │       ├── IEmailService.cs
│   │       └── IPasswordService.cs
│   └── UseCases/
│       ├── Auth/
│       │   └── LoginUseCase.cs
│       ├── Exams/
│       │   └── ExamUseCase.cs
│       └── Admin/
│           └── AdminUseCase.cs
│
├── ExamSystem.Domain/                 # Capa de dominio (Entities)
│   ├── Entities/
│   │   ├── User.cs
│   │   ├── UserRole.cs
│   │   ├── Role.cs
│   │   ├── Exam.cs
│   │   ├── Question.cs
│   │   ├── AnswerOption.cs
│   │   ├── ExamSession.cs
│   │   ├── ExamSessionAnswer.cs
│   │   ├── ExamResult.cs
│   │   ├── OtpCode.cs
│   │   ├── Topic.cs
│   │   ├── ProctorEvent.cs
│   │   └── ProctorRecording.cs
│   ├── Enums/
│   │   ├── QuestionType.cs
│   │   └── SessionStatus.cs
│   └── Exceptions/
│       └── DomainException.cs
│
└── ExamSystem.Infrastructure/         # Capa de infraestructura
    ├── Persistence/
    │   ├── Context/
    │   │   └── AppDbContext.cs
    │   ├── Repositories/
    │   │   ├── UserRepository.cs
    │   │   ├── ExamRepository.cs
    │   │   ├── ExamSessionRepository.cs
    │   │   └── OtpRepository.cs
    │   └── Configurations/            # Entity Framework Configurations
    ├── Security/
    │   ├── JwtService.cs
    │   └── PasswordService.cs
    └── Email/
        └── EmailService.cs
```

---

## API Endpoints

### Autenticación (`AuthController.cs`)

| Método | Endpoint | Descripción | Request Body |
|---|---|---|---|
| POST | `/api/auth/login` | Inicia sesión, envía OTP | `{ email, password }` |
| POST | `/api/auth/verify-otp` | Verifica OTP y devuelve JWT | `{ email, code }` |
| POST | `/api/auth/resend-otp` | Reenvía código OTP | `{ email }` |

### Exámenes (`ExamController.cs`) - Requiere Autenticación

| Método | Endpoint | Descripción |
|---|---|---|
| GET | `/api/exam` | Obtiene lista de exámenes activos |
| GET | `/api/exam/{examId}` | Obtiene un examen con sus preguntas |
| POST | `/api/exam/{examId}/start` | Inicia una sesión de examen |
| POST | `/api/exam/submit` | Envía respuestas y obtiene resultado |

### Administración (`AdminController.cs`) - Requiere Rol Admin

| Método | Endpoint | Descripción | Request Body |
|---|---|---|---|
| POST | `/api/admin/exams` | Crea un nuevo examen | `CreateExamDto` |
| POST | `/api/admin/questions` | Agrega pregunta al examen | `CreateQuestionDto` |
| DELETE | `/api/admin/questions/{questionId}` | Elimina una pregunta | - |
| GET | `/api/admin/monitoring/{examId}` | Monitoreo de sesiones | - |

---

## Casos de Uso (Use Cases)

### LoginUseCase (`Auth/LoginUseCase.cs`)

| Método | Descripción |
|---|---|
| `LoginAsync(email, password)` | Valida credenciales, genera y envía OTP |
| `SendOtpAsync(email)` | Genera código OTP (hardcodeado "123456" en desarrollo) y lo envía por email |
| `VerifyOtpAsync(email, code)` | Valida OTP y genera token JWT |

### ExamUseCase (`Exams/ExamUseCase.cs`)

| Método | Descripción |
|---|---|
| `GetActiveExamsAsync()` | Lista exámenes disponibles |
| `GetExamByIdAsync(examId)` | Obtiene examen con preguntas ordenadas |
| `SubmitExamAsync(dto)` | Procesa respuestas, calcula puntaje y resultado |

### AdminUseCase (`Admin/AdminUseCase.cs`)

| Método | Descripción |
|---|---|
| `CreateExamAsync(dto, userId)` | Crea examen con título, descripción, tiempo y puntaje mínimo |
| `AddQuestionAsync(dto)` | Agrega pregunta con opciones y respuesta correcta |
| `GetMonitoringAsync(examId)` | Obtiene resumen de sesiones de un examen |

---

## Entidades de Dominio

### User
- `UserId` (int)
- `FullName` (string)
- `Email` (string)
- `PasswordHash` (string)
- `IsActive` (bool)
- `CreatedAt` (DateTime)
- `UpdatedAt` (DateTime?)
- `UserRoles` (ICollection<UserRole>)

### Role
- `RoleId` (int)
- `DataName` (string)
- `Description` (string)

### UserRole
- `UserRoleId` (int)
- `UserId` (int)
- `RoleId` (int)
- `User` (User)
- `Role` (Role)

### Topic
- `TopicId` (int)
- `NameMateria` (string)

### Exam
- `ExamId` (int)
- `TopicId` (int)
- `Title` (string)
- `Description` (string?)
- `TimeLimitMin` (int) - default 60
- `PassingScore` (decimal) - default 60
- `IsActive` (bool)
- `CreatedByUser` (int)
- `CreatedAt` (DateTime)
- `UpdatedAt` (DateTime?)
- `Topic` (Topic)
- `CreatedBy` (User)
- `Questions` (ICollection<Question>)
- `Sessions` (ICollection<ExamSession>)

### Question
- `QuestionId` (int)
- `ExamId` (int)
- `QuestionText` (string)
- `QuestionType` (QuestionType enum)
- `Points` (decimal)
- `OrderIndex` (int)
- `AnswerOptions` (ICollection<AnswerOption>)

### AnswerOption
- `AnswerOptionId` (int)
- `QuestionId` (int)
- `OptionText` (string)
- `IsCorrect` (bool)
- `OrderIndex` (int)

### QuestionType (Enum)
- `MultipleChoice`
- `TrueFalse`
- `OpenText`
- `Selection`

### ExamSession
- `SessionId` (int)
- `UserId` (int)
- `ExamId` (int)
- `StartedAt` (DateTime)
- `FinishedAt` (DateTime?)
- `Status` (string) - default "InProgress"
- `IpAddress` (string?)
- `UserAgent` (string?)
- `User` (User)
- `Exam` (Exam)
- `Answers` (ICollection<ExamSessionAnswer>)
- `Result` (ExamResult?)
- `ProctorEvents` (ICollection<ProctorEvent>)
- `Recording` (ProctorRecording?)

### SessionStatus (Enum)
- `InProgress`
- `Completed`
- `Abandoned`
- `TimedOut`

### ExamSessionAnswer
- `SessionAnswerId` (int)
- `SessionId` (int)
- `QuestionId` (int)
- `SelectedOptionId` (int?)
- `OpenTextAnswer` (string?)
- `IsCorrect` (bool?)

### ExamResult
- `ResultId` (int)
- `SessionId` (int)
- `UserId` (int)
- `ExamId` (int)
- `TotalScore` (decimal)
- `MaxScore` (decimal)
- `Percentage` (decimal)
- `IsPassed` (bool)

### OtpCode
- `OtpId` (int)
- `UserId` (int)
- `Code` (string)
- `ExpiresAt` (DateTime)
- `IsUsed` (bool)

### ProctorEvent
- `EventId` (int)
- `SessionId` (int)
- `EventType` (string)
- `Timestamp` (DateTime)
- `Details` (string?)

### ProctorRecording
- `RecordingId` (int)
- `SessionId` (int)
- `StartTime` (DateTime)
- `EndTime` (DateTime?)
- `FilePath` (string?)

---

## DTOs (Data Transfer Objects)

### LoginRequest (Record en Controller)
```csharp
public record LoginRequest(string Email, string Password);
```

### VerifyOtpRequest (Record en Controller)
```csharp
public record VerifyOtpRequest(string Email, string Code);
```

### ResendOtpRequest (Record en Controller)
```csharp
public record ResendOtpRequest(string Email);
```

### LoginResultDto
```csharp
public class LoginResultDto
{
    public bool RequiresOtp { get; set; }
    public string? Token { get; set; }
    public string? UserName { get; set; }
    public string? Email { get; set; }
}
```

### CreateExamDto
```csharp
public class CreateExamDto
{
    public int TopicId { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public int TimeLimitMin { get; set; }
    public decimal PassingScore { get; set; }
}
```

### CreateQuestionDto
```csharp
public class CreateQuestionDto
{
    public int ExamId { get; set; }
    public string QuestionText { get; set; }
    public QuestionType QuestionType { get; set; }
    public decimal Points { get; set; }
    public List<AnswerOptionDto> Options { get; set; }
}
```

### AnswerOptionDto
```csharp
public class AnswerOptionDto
{
    public string OptionText { get; set; }
    public bool IsCorrect { get; set; }
}
```

### SubmitExamDto
```csharp
public class SubmitExamDto
{
    public int SessionId { get; set; }
    public int UserId { get; set; }
    public List<AnswerSubmitDto> Answers { get; set; }
}
```

### AnswerSubmitDto
```csharp
public class AnswerSubmitDto
{
    public int QuestionId { get; set; }
    public int? SelectedOptionId { get; set; }
    public string? OpenTextAnswer { get; set; }
}
```

### ExamDto
```csharp
public class ExamDto
{
    public int ExamId { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public int TimeLimitMin { get; set; }
    public string? TopicName { get; set; }
}
```

### ExamDetailDto
```csharp
public class ExamDetailDto
{
    public int ExamId { get; set; }
    public string Title { get; set; }
    public int TimeLimitMin { get; set; }
    public List<QuestionDto> Questions { get; set; }
}
```

### QuestionDto
```csharp
public class QuestionDto
{
    public int QuestionId { get; set; }
    public string QuestionText { get; set; }
    public string QuestionType { get; set; }
    public decimal Points { get; set; }
    public int OrderIndex { get; set; }
    public List<AnswerOptionDto> Options { get; set; }
}
```

### ExamResultDto
```csharp
public class ExamResultDto
{
    public decimal TotalScore { get; set; }
    public decimal MaxScore { get; set; }
    public decimal Percentage { get; set; }
    public bool IsPassed { get; set; }
    public string Message { get; set; }
}
```

### ExamSessionSummaryDto
```csharp
public class ExamSessionSummaryDto
{
    public int SessionId { get; set; }
    public string UserName { get; set; }
    public string Status { get; set; }
    public decimal? Percentage { get; set; }
    public bool? IsPassed { get; set; }
    public int SuspiciousEvents { get; set; }
    public DateTime StartedAt { get; set; }
}
```

---

## Servicios de Infraestructura

### JwtService
- Genera tokens JWT con claims: `nameidentifier`, `email`, `name`, `role`
- Duración del token: 8 horas
- Configuración en `appsettings.json`: `Jwt:Key`, `Jwt:Issuer`, `Jwt:Audience`

### PasswordService
- `HashPassword(password)` → string
- `VerifyPassword(password, hash)` → bool

### EmailService
- `SendOtpEmailAsync(email, code, fullName)` → Envía OTP por correo
- **Nota**: Actualmente deshabilitado (comentado en código) debido a restricciones de red corporativa

---

## Repositorios

### IUserRepository
| Método | Descripción |
|---|---|
| `GetByEmailAsync(email)` | Busca usuario por email |
| `CreateAsync(user)` | Crea nuevo usuario |

### IExamRepository
| Método | Descripción |
|---|---|
| `GetActiveExamsAsync()` | Lista exámenes activos |
| `GetByIdWithQuestionsAsync(id)` | Examen con preguntas y opciones |
| `CreateAsync(exam)` | Crea nuevo examen |
| `UpdateAsync(exam)` | Actualiza examen |

### IExamSessionRepository
| Método | Descripción |
|---|---|
| `GetByIdAsync(id)` | Obtiene sesión por ID |
| `GetByExamIdAsync(examId)` | Lista sesiones de un examen |
| `CreateAsync(session)` | Crea nueva sesión |
| `UpdateAsync(session)` | Actualiza sesión |

### IOtpRepository
| Método | Descripción |
|---|---|
| `CreateAsync(otp)` | Crea código OTP |
| `GetValidOtpAsync(userId, code)` | Obtiene OTP válido y no usado |
| `MarkAsUsedAsync(otpId)` | Marca OTP como usado |

---

## Flujo de Autenticación

```
1. POST /api/auth/login { email, password }
   → Valida credenciales
   → Genera código OTP (hardcodeado "123456" en desarrollo)
   → Intenta enviar por email (comentado actualmente)
   → Devuelve: { requiresOtp: true, userName, email }

2. POST /api/auth/verify-otp { email, code }
   → Valida OTP no expirado y no usado
   → Marca OTP como usado
   → Genera JWT token con roles (duración 8 horas)
   → Devuelve: { token }

3. JWT Token incluye:
   - nameidentifier: UserId
   - email: Email
   - name: FullName
   - role: "Admin" u otro rol según UserRoles

4. POST /api/auth/resend-otp { email }
   → Genera nuevo código OTP
   → Devuelve: { message: "Código enviado" }
```

---

## Configuración (`appsettings.json`)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=ExamSystemDb;Trusted_Connection=True;TrustServerCertificate=True"
  },
  "Jwt": {
    "Key": "SuperSecretKeyForJwtTokenGeneration123!",
    "Issuer": "ExamSystem",
    "Audience": "ExamSystemUsers"
  }
}
```

---

## Configuración de Servicios (`Program.cs`)

### Base de Datos
- SQL Server con Entity Framework Core
- `AppDbContext` configurado con `UseSqlServer`

### Inyección de Dependencias
- **Repositorios**: Scoped
  - `IUserRepository` → `UserRepository`
  - `IExamRepository` → `ExamRepository`
  - `IExamSessionRepository` → `ExamSessionRepository`
  - `IOtpRepository` → `OtpRepository`
- **Servicios**: Scored
  - `IEmailService` → `EmailService`
  - `IJwtService` → `JwtService`
  - `IPasswordService` → `PasswordService`
- **Casos de Uso**: Scoped
  - `IAuthUseCase` → `LoginUseCase`
  - `IExamUseCase` → `ExamUseCase`
  - `IAdminUseCase` → `AdminUseCase`

### Autenticación JWT
- Valida: Issuer, Audience, Lifetime, SigningKey
- Esquema: `JwtBearerDefaults.AuthenticationScheme`

### CORS
- Política: `AllowAngular`
- Origen permitido: `http://localhost:4200`
- Headers y métodos: Any

### Swagger
- Habilitado en desarrollo (`/swagger`)

### Serialización JSON
- Convierte enums a strings (`JsonStringEnumConverter`)

---

## Arquitectura

- **Clean Architecture**: Separación por capas (API → Application → Domain ← Infrastructure)
- **Dependency Injection**: Inyección de interfaces en constructores
- **Repository Pattern**: Abstracción de acceso a datos
- **Use Case Pattern**: Lógica de aplicación encapsulada
- **JWT Authentication**: Tokens portadores para autorización
- **Entity Framework Core**: ORM para persistencia en SQL Server
- **DTOs**: Objetos de transferencia para desacoplar API del dominio

---

## Notas de Desarrollo

### Estado Actual (Mayo 2026)
- El código OTP está hardcodeado como `"123456"` para facilitar pruebas en desarrollo
- El envío de email está comentado en `LoginUseCase.SendOtpAsync()` debido a restricciones de red corporativa
- Para producción: generar código aleatorio de 6 dígitos y habilitar envío de email

### Monitoreo y Proctoring
- El sistema soporta registro de eventos de proctoring (`ProctorEvent`)
- Grabaciones de sesiones (`ProctorRecording`)
- Conteo de eventos sospechosos en el dashboard de monitoreo

---

## Integración con Frontend

### URL Base
- **Desarrollo**: `http://localhost:5000`
- **Puerto configurado en**: `src/ExamSystem.API/Properties/launchSettings.json`

### CORS
- Configurado para permitir: `http://localhost:4200` (Angular)
- Headers y métodos permitidos: Any

### Headers Requeridos
- `Content-Type: application/json`
- `Authorization: Bearer <token>` (para endpoints protegidos)

### Endpoints con Response JSON Completo

#### POST /api/auth/login
- **Request**: `{ "email": string, "password": string }`
- **Response éxito**: `{ "requiresOtp": true, "userName": string, "email": string }`
- **Response error**: `{ "message": "Error en el inicio de sesión" }`

#### POST /api/auth/verify-otp
- **Request**: `{ "email": string, "code": string }`
- **Response éxito**: `{ "token": string }`
- **Response error**: `{ "message": "Código inválido o expirado" }`

#### POST /api/auth/resend-otp
- **Request**: `{ "email": string }`
- **Response éxito**: `{ "message": "Código enviado" }`
- **Response error**: `{ "message": "Usuario no encontrado" }`

#### GET /api/exam
- **Auth requerida**: Yes
- **Response**: `[ { "examId": int, "title": string, "description": string, "timeLimitMin": int, "topicName": string } ]`

#### GET /api/exam/{id}
- **Auth requerida**: Yes
- **Response**: `{ "examId": int, "title": string, "timeLimitMin": int, "questions": [...] }`

#### POST /api/exam/{id}/start
- **Auth requerida**: Yes
- **Response**: `{ "sessionId": int }`

#### POST /api/exam/submit
- **Auth requerida**: Yes
- **Request**: `{ "sessionId": int, "userId": int, "answers": [...] }`
- **Response**: `{ "totalScore": decimal, "maxScore": decimal, "percentage": decimal, "isPassed": bool, "message": string }`

#### POST /api/admin/exams
- **Auth requerida**: Yes (rol Admin)
- **Request**: `{ "topicId": int, "title": string, "description": string, "timeLimitMin": int, "passingScore": decimal }`
- **Response**: `{ "examId": int, "title": string, "description": string, "timeLimitMin": int }`

#### POST /api/admin/questions
- **Auth requerida**: Yes (rol Admin)
- **Request**: `{ "examId": int, "questionText": string, "questionType": string, "points": decimal, "options": [...] }`
- **Response**: `{ "questionId": int, "questionText": string, "questionType": string, "points": int, "orderIndex": int }`

#### DELETE /api/admin/questions/{questionId}
- **Auth requerida**: Yes (rol Admin)
- **Response**: `{ "message": "Pregunta eliminada" }`

#### GET /api/admin/monitoring/{examId}
- **Auth requerida**: Yes (rol Admin)
- **Response**: `[ { "sessionId": int, "userName": string, "status": string, "percentage": decimal?, "isPassed": bool?, "suspiciousEvents": int, "startedAt": datetime } ]`

---

## Notas de Desarrollo

### Estado Actual (Mayo 2026)
- El código OTP está hardcodeado como `"123456"` para facilitar pruebas en desarrollo
- El envío de email está comentado en `LoginUseCase.SendOtpAsync()` debido a restricciones de red corporativa
- Para producción: generar código aleatorio de 6 dígitos y habilitar envío de email

### Limitaciones Actuales
- No existen endpoints para obtener/editar/eliminar preguntas individuales via API
- El frontend debe obtener preguntas junto con el examen (GET /api/exam/{id})
- Para modificar una pregunta: eliminarla y crear una nueva