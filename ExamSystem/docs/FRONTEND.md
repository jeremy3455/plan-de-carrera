# Exam System Frontend - Documentación

## Descripción General

Sistema de gestión de exámenes en línea construido con **Angular 21**. Permite la administración, aplicación y monitoreo de exámenes de forma segura con autenticación OTP.

---

## Tecnologías

| Tecnología | Versión |
|---|---|
| Angular | ^21.2.0 |
| Angular Material | ^21.2.8 |
| Angular CDK | ^21.2.8 |
| RxJS | ~7.8.0 |
| TypeScript | ~5.9.2 |
| Prettier | ^3.8.1 |
| Vitest | ^4.0.8 |

---

## Estructura del Proyecto

```
exam-system-frontend/
├── src/
│   ├── index.html                    # HTML raíz
│   ├── main.ts                      # Bootstrapping de la aplicación
│   ├── main.component.ts           # Componente raíz ( bootstrapping)
│   ├── styles.scss                 # Estilos globales
│   ├── environments/
│   │   └── environments.ts         # Configuración de desarrollo
│   │
│   └── app/
│       ├── app-module.ts           # Módulo principal
│       ├── app-routing-module.ts  # Ruteo principal
│       ├── app.component.ts      # Componente raíz
│       ├── app.spec.ts          # Tests del componente raíz
│       │
│       ├── auth/                  # Módulo de autenticación
│       │   ├── auth-module.ts
│       │   ├── auth-routing-module.ts
│       │   └── components/
│       │       ├── login/
│       │       │   ├── login.component.ts
│       │       │   └── login.spec.ts
│       │       └── verify-otp/
│       │           ├── verify-otp.component.ts
│       │           └── verify-otp.spec.ts
│       │
│       ├── exam/                   # Módulo de exámenes (estudiantes)
│       │   ├── exam-module.ts
│       │   ├── exam-routing-module.ts
│       │   └── components/
│       │       ├── exam-list/
│       │       │   └── exam-list.component.ts
│       │       └── exam-detail/
│       │           ├── exam-detail.ts
│       │           └── exam-detail.spec.ts
│       │
│       ├── admin/                  # Módulo de administración
│       │   ├── admin-module.ts
│       │   ├── admin-routing-module.ts
│       │   └── components/
│       │       ├── create-exam/
│       │       │   └── create-exam.component.ts
│       │       ├── question-manager/
│       │       │   └── question-manager.ts
│       │       └── exam-monitor/
│       │           ├── exam-monitor.ts
│       │           └── exam-monitor.spec.ts
│       │
│       ├── core/                   # Servicios, guards e interceptors
│       │   ├── core-module.ts
│       │   ├── services/
│       │   │   ├── auth.service.ts    # Autenticación y sesión
│       │   │   ├── exam.service.ts    # Operaciones de exámenes
│       │   │   ├── admin.service.ts # Funciones de administrador
│       │   │   └── toast.service.ts # Notificaciones toast
│       │   ├── guards/
│       │   │   ├── auth-guard.ts    # Requiere autenticación
│       │   │   └── admin-guard.ts  # Requiere rol Admin
│       │   └── interceptors/
│       │       ├── jwt-interceptor.ts
│       │       └── jwt-interceptor.spec.ts
│       │
│       └── shared/                 # Componentes compartidos
│           ├── shared-module.ts
│           └── components/
│               └── toast-notification/
│                   ├── toast-notification.component.ts
│                   └── toast-notification.spec.ts
│
├── angular.json                    # Configuración de Angular CLI
├── tsconfig.json                   # Configuración de TypeScript
├── package.json                   # Dependencias del proyecto
├── README.md                      # Documentación básica
└── docs/
    └── FRONTEND.md              # Documentación completa
```

---

## Rutas de la Aplicación

### Rutas Principales (`app-routing-module.ts`)

| Ruta | Módulo | Guard | Descripción |
|---|---|---|---|
| `/` | Redirect | - | Redirige a `/auth/login` |
| `/auth` | AuthModule | - | Login y verificación OTP |
| `/exam` | ExamModule | AuthGuard | Portal de exámenes |
| `/admin` | AdminModule | AuthGuard, AdminGuard | Panel de administración |
| `**` | Redirect | - | Wildcard → `/auth/login` |

### Rutas de Autenticación (`auth-routing-module.ts`)

| Ruta | Componente | Descripción |
|---|---|---|
| `/auth/login` | LoginComponent | Formulario de login |
| `/auth/verify-otp` | VerifyOtpComponent | Verificación de código OTP |

### Rutas de Exámenes (`exam-routing-module.ts`)

| Ruta | Componente | Descripción |
|---|---|---|
| `/exam` | ExamListComponent | Lista de exámenes disponibles |
| `/exam/:id` | ExamDetail | Detalle y ejecución de un examen |

### Rutas de Administración (`admin-routing-module.ts`)

| Ruta | Componente | Descripción |
|---|---|---|
| `/admin` | Redirect | Redirige a `/admin/questions` |
| `/admin/create` | CreateExamComponent | Crear nuevo examen |
| `/admin/questions` | QuestionManager | CRUD de preguntas |
| `/admin/monitor` | ExamMonitor | Monitoreo en tiempo real |

---

## Servicios y Endpoints

> **Nota**: Todos los endpoints del backend usan minúsculas en el nombre del controlador (auth, exam, admin).

### AuthService (`core/services/auth.service.ts`)

| Método | Descripción | Endpoint |
|---|---|---|
| `login(email, password)` | Inicia sesión, redirige a OTP | `POST /api/auth/login` |
| `verifyOtp(email, code)` | Verifica OTP y almacena token | `POST /api/auth/verify-otp` |
| `resendOtp(email)` | Reenvía código OTP | `POST /api/auth/resend-otp` |
| `logout()` | Elimina token y redirige al login | - |
| `isAdmin()` | Verifica si el usuario tiene rol Admin | - |
| `getToken()` | Obtiene el token del localStorage | - |
| `getCurrentUser()` | Obtiene los datos del usuario del token | - |

**Request/Response:**
```typescript
// login() - POST /api/auth/login
// Request: { email: string, password: string }
// Response: { requiresOtp: boolean, userName: string, email: string }

// verifyOtp() - POST /api/auth/verify-otp
// Request: { email: string, code: string }
// Response: { token: string }

// resendOtp() - POST /api/auth/resend-otp
// Request: { email: string }
// Response: { message: string }
```

### ExamService (`core/services/exam.service.ts`)

| Método | Descripción | Endpoint |
|---|---|---|
| `getExams()` | Obtiene lista de exámenes activos | `GET /api/exam` |
| `getExamById(id)` | Obtiene un examen con sus preguntas | `GET /api/exam/{id}` |
| `startExam(examId)` | Inicia una sesión de examen | `POST /api/exam/{id}/start` |
| `submitExam(dto)` | Envía respuestas y obtiene resultado | `POST /api/exam/submit` |

**Request/Response:**
```typescript
// getExams() - GET /api/exam
// Response: [{ examId, title, description, timeLimitMin, topicName }]

// getExamById() - GET /api/exam/{id}
// Response: { examId, title, timeLimitMin, questions: [...] }

// startExam() - POST /api/exam/{id}/start
// Response: { sessionId: number }

// submitExam() - POST /api/exam/submit
// Request: { sessionId: number, userId: number, answers: [...] }
// Response: { totalScore, maxScore, percentage, isPassed, message }
```

### AdminService (`core/services/admin.service.ts`)

| Método | Descripción | Endpoint |
|---|---|---|
| `createExam(dto)` | Crea un nuevo examen | `POST /api/admin/exams` |
| `addQuestion(dto)` | Agrega pregunta a un examen | `POST /api/admin/questions` |
| `deleteQuestion(questionId)` | Elimina una pregunta | `DELETE /api/admin/questions/{questionId}` |
| `getQuestions(examId)` | Obtiene preguntas de un examen | `GET /api/exam/{examId}` |
| `getMonitoring(examId)` | Obtiene datos de monitoreo | `GET /api/admin/monitoring/{examId}` |

**Request/Response:**
```typescript
// createExam() - POST /api/admin/exams
// Request: { topicId, title, description, timeLimitMin, passingScore }
// Response: { examId, title, description, timeLimitMin }

// addQuestion() - POST /api/admin/questions
// Request: { examId, questionText, questionType, points, options: [...] }
// Response: { questionId, questionText, questionType, points, orderIndex }

// getMonitoring() - GET /api/admin/monitoring/{examId}
// Response: [{ sessionId, userName, status, percentage, isPassed, suspiciousEvents, startedAt }]
```

> **Nota**: No existen endpoints para obtener/editar/eliminar preguntas individualmente. El flujo actual es: crear examen → agregar preguntas mediante `addQuestion`. Para modificar, se debe reconstruir el examen.

### ToastService (`core/services/toast.service.ts`)

| Método | Descripción |
|---|---|
| `success(message)` | Muestra notificación de éxito |
| `error(message)` | Muestra notificación de error |
| `info(message)` | Muestra notificación informativa |
| `warning(message)` | Muestra notificación de advertencia |

---

## Guards

### AuthGuard (`core/guards/auth-guard.ts`)
- Verifica la existencia del token en `localStorage`
- Redirige a `/auth/login` si no hay token

### AdminGuard (`core/guards/admin-guard.ts`)
- Verifica token y decodifica el payload JWT
- Comprueba que el rol sea `Admin`
- Redirige a `/exam` si no es administrador

---

## Interceptores

### JwtInterceptor (`core/interceptors/jwt-interceptor.ts`)
- Intercepta todas las peticiones HTTP
- Adjunta el header `Authorization: Bearer <token>` si hay token almacenado

---

## Componentes

### LoginComponent (Auth)
- Formulario reactivo con validación de email y contraseña
- Al login exitoso, almacena `pendingEmail` en localStorage y redirige a verificación OTP

### VerifyOtpComponent (Auth)
- Formulario de código de 6 dígitos (en desarrollo: usar "123456")
- Al verificar exitosamente:
  - Si es Admin → redirige a `/admin`
  - Si es estudiante → redirige a `/exam`
- Botón para reenviar código OTP

### ExamListComponent (Exam)
- Muestra exámenes disponibles en formato grid
- Cada tarjeta muestra: tema, tiempo límite, título, descripción
- Botón para comenzar examen que navega al detalle

### ExamDetail (Exam)
- **Pantalla introductoria**: info del examen, reglas, puntos totales
- **Temporizador**: countdown que envía automáticamente al agotar el tiempo
- **Tipos de pregunta**: Opción múltiple, Verdadero/Falso, Respuesta abierta, Selección
- **Navegación**: selector de preguntas con indicadores visuales (respondidas en verde)
- **Barra de progreso** y contador de preguntas
- **Pantalla de resultados**: puntuación, correctas/incorrectas, porcentaje

### CreateExamComponent (Admin)
- Formulario para crear exámenes con:
  - Título, descripción, selección de tema
  - Tiempo límite (5-240 min) y puntaje mínimo aprobatorio (0-100%)
- Vista previa en tiempo real del examen
- Al crear exitosamente, redirige a QuestionManager con el formulario de pregunta abierto automáticamente

### QuestionManager (Admin)
- **Selector de examen**: chips para elegir qué examen gestionar
- **Lista de preguntas**: muestra todas las preguntas con sus opciones y respuestas correctas
- **Formulario modal**: crear/editar preguntas sin salir de la vista
- **Tipos**: Opción múltiple, Verdadero/Falso, Respuesta abierta, Selección
- **Acciones**: agregar y eliminar preguntas (edición via eliminación + recreación)
- **Auto-apertura**: al redirigir desde CreateExam, abre automáticamente el formulario para el nuevo examen

### ExamMonitor (Admin)
- **Selector de examen** para elegir cuál monitorear
- **Grid de tarjetas** con info de cada estudiante:
  - Nombre, email, avatar con inicial
  - Barra de progreso individual
  - Status con colores dinámicos (en progreso, completado, etc.)
  - Estadísticas: respondidas, tiempo transcurrido, puntaje
- **Auto-refresh** opcional cada 10 segundos

### ToastNotification (Shared)
- Componente para mostrar notificaciones toast
- Tipos: success, error, info, warning
- Animaciones de entrada y salida
- Posicionamiento en esquina superior derecha

---

## Flujo de Autenticación

```
1. Usuario ingresa email + password → POST /api/auth/login
   Request: { email, password }

2. Backend responde:
   - Credenciales válidas: { requiresOtp: true, userName, email }
   - Redirigir a /auth/verify-otp

3. Usuario ingresa código OTP (en desarrollo usar "123456")
   → POST /api/auth/verify-otp
   Request: { email, code }

4. Backend valida y devuelve:
   Response: { token: string }

5. Token almacenado en localStorage (key: "token")

6. JwtInterceptor adjunta token en header:
   Authorization: Bearer <token>

7. Redirección según rol (del JWT payload):
   - Admin → /admin
   - Estudiante → /exam
```

---

## Configuración de Ambiente

### Desarrollo (`environments/environments.ts`)

```typescript
export const environment = {
  production: false,
  apiUrl: 'http://localhost:5000/api'
};
```

> El backend debe estar corriendo en `http://localhost:5000`

---

## Comandos Disponibles

| Comando | Descripción |
|---|---|
| `npm start` | Inicia servidor de desarrollo (`ng serve`) en http://localhost:4200 |
| `npm run build` | Compila para producción |
| `npm run watch` | Compila en modo desarrollo con watch |
| `npm test` | Ejecuta pruebas unitarias con Vitest |
| `npm run ng` | Accede al CLI de Angular |
| `npm run start:frontend` | Inicia solo el frontend Angular |
| `npm run start:backend` | Inicia solo el backend .NET en http://localhost:5000 |
| `npm run dev` | Inicia frontend y backend simultáneamente |

### Script Alternativo (PowerShell)
Ubicación: `C:\Users\USER\OneDrive\Desktop\plan de carrera\start-projects.ps1`

```powershell
# Ejecutar desde PowerShell:
.\start-projects.ps1
```

Este script inicia ambos servicios en paralelo y muestra las URLs de acceso.

---

## Estilos

- **SCSS** como preprocesador
- Componentes con sidebar layout para admin y estudiante
- Formularios con validación visual (clase `.invalid`)
- Alertas de éxito y error (`.success-alert`, `.error-alert`)
- Botones con estados: normal, disabled, loading

---

## Arquitectura

- **Modular**: Separación por feature modules (Auth, Exam, Admin, Core, Shared)
- **Lazy loading**: Todos los módulos de feature se cargan de forma diferida
- **No standalone**: Componentes registrados en NgModules (configuración del proyecto)
- **Reactive Forms**: Todos los formularios usan FormBuilder con validadores
- **JWT**: Autenticación basada en tokens almacenados en localStorage
- **HttpClient**: Comunicación con API REST backend

---

## Notas de Desarrollo (Mayo 2026)

### Código OTP
- En desarrollo, el código OTP está hardcodeado como `"123456"`
- El envío de email está comentado en el backend

### Endpoints
- Todos los endpoints del backend usan **minúsculas** en el nombre del controlador: `/api/auth`, `/api/exam`, `/api/admin`
- Anteriormente había un bug donde el frontend usaba mayúsculas (Auth, Exam, Admin)

### Limitaciones del API Admin
- No existen endpoints para obtener/editar/eliminar preguntas individuales
- Para modificar una pregunta: eliminarla y crear una nueva
- Los datos de preguntas se obtienen junto con el examen (GetExamById)

---

## Testing

El proyecto utiliza **Vitest** como test runner. Los archivos de test tienen la extensión `.spec.ts`.

### Ejecutar Tests

```bash
npm test
```

### Estructura de archivos de test

| Archivo | Ubicación |
|---|---|
| `app.spec.ts` | `src/app/` |
| `login.spec.ts` | `src/app/auth/components/login/` |
| `verify-otp.spec.ts` | `src/app/auth/components/verify-otp/` |
| `exam-detail.spec.ts` | `src/app/exam/components/exam-detail/` |
| `exam-monitor.spec.ts` | `src/app/admin/components/exam-monitor/` |
| `toast-notification.spec.ts` | `src/app/shared/components/toast-notification/` |
| `jwt-interceptor.spec.ts` | `src/app/core/interceptors/` |
| `auth-guard.spec.ts` | `src/app/core/guards/` |
| `admin-guard.spec.ts` | `src/app/core/guards/` |