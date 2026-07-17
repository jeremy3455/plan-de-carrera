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
    ├── FRONTEND.md              # Documentación completa (este archivo)
    └── BACKEND.md              # Documentación del backend
```

---

## Integración con Backend

El frontend se comunica con el backend (`.NET 10`) mediante API REST. La configuración de endpoints está en `src/environments/environments.ts`:

```typescript
export const environment = {
  production: false,
  apiUrl: 'http://localhost:5000/api'
};
```

### Endpoints del Backend

| Método | Endpoint | Descripción | Frontend Service |
|---|---|---|---|
| POST | `/api/auth/login` | Inicia sesión, envía OTP | `AuthService.login()` |
| POST | `/api/auth/verify-otp` | Verifica OTP y devuelve JWT | `AuthService.verifyOtp()` |
| GET | `/api/exam` | Lista exámenes activos | `ExamService.getExams()` |
| GET | `/api/exam/{examId}` | Obtiene examen con preguntas | `ExamService.getExamById()` |
| POST | `/api/exam/{examId}/start` | Inicia sesión de examen | `ExamService.startExam()` |
| POST | `/api/exam/submit` | Envía respuestas | `ExamService.submitExam()` |
| POST | `/api/admin/exams` | Crea examen (Admin) | `AdminService.createExam()` |
| POST | `/api/admin/questions` | Agrega pregunta (Admin) | `AdminService.addQuestion()` |
| GET | `/api/admin/monitoring/{examId}` | Monitoreo (Admin) | `AdminService.getMonitoring()` |

**Nota**: Las preguntas se obtienen via `GET /api/exam/{examId}` noHay endpoint separado para `getQuestions`.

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

## Servicios

### AuthService (`core/services/auth.service.ts`)

| Método | Descripción | Endpoint |
|---|---|---|
| `login(email, password)` | Inicia sesión, redirige a OTP | `POST /api/auth/login` |
| `verifyOtp(email, code)` | Verifica OTP y almacena token | `POST /api/auth/verify-otp` |
| `logout()` | Elimina token y redirige al login | - |
| `isAdmin()` | Verifica si el usuario tiene rol Admin | - |

### ExamService (`core/services/exam.service.ts`)

| Método | Descripción | Endpoint |
|---|---|---|
| `getExams()` | Obtiene lista de exámenes | `GET /api/exam` |
| `getExamById(id)` | Obtiene examen con preguntas | `GET /api/exam/{id}` |
| `startExam(id)` | Inicia sesión, devuelve sessionId | `POST /api/exam/{id}/start` |
| `submitExam(dto)` | Envía respuestas del examen | `POST /api/exam/submit` |

**DTO SubmitExamDto (enviado al backend)**:
```typescript
{
  sessionId: number,
  userId: number,
  answers: {
    questionId: number,
    selectedOptionId: number | null,
    openTextAnswer: string | null
  }[]
}
```

### AdminService (`core/services/admin.service.ts`)

| Método | Descripción | Endpoint |
|---|---|---|
| `createExam(dto)` | Crea un nuevo examen | `POST /api/admin/exams` |
| `addQuestion(dto)` | Agrega/edita pregunta | `POST /api/admin/questions` |
| `getQuestions(examId)` | Obtiene preguntas del examen | `GET /api/exam/{examId}` |
| `deleteQuestion(id)` | Elimina una pregunta | No implementado en backend |
| `getMonitoring(examId)` | Obtiene datos de monitoreo | `GET /api/admin/monitoring/{id}` |

### ToastService (`core/services/toast.service.ts`)

| Método | Descripción |
|---|---|---|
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
- Al login exitoso, almacena `pendingEmail` y redirige a verificación OTP

### VerifyOtpComponent (Auth)
- Formulario de código de 6 dígitos
- Al verificar exitosamente:
  - Si es Admin → redirige a `/admin`
  - Si es estudiante → redirige a `/exam`

### ExamListComponent (Exam)
- Muestra exámenes disponibles en formato grid
- Cada tarjeta muestra: tema, tiempo límite, título, descripción
- Botón para comenzar examen que navega al detalle

### ExamDetail (Exam)
- **Pantalla introductoria**: info del examen, reglas, puntos totales
- **Temporizador**: countdown que envía automáticamente al agotar el tiempo
- **Tipos de pregunta**:
  - `MultipleChoice`:Seleccionar opción por ID
  - `TrueFalse`: Boolean
  - `OpenText`: Texto libre
  - `Selection`: Selección única
- **Navegación**: selector de preguntas con indicadores visuales (respondidas en verde)
- **Barra de progreso** y contador de preguntas
- **Pantalla de resultados**: puntuación, correctas/incorrectas, porcentaje

**Correcciones realizadas (Mayo 2026)**:
- Ahora guarda `sessionId` devuelto por `startExam()`
- Usa `selectedOptionId` (no índice) en las respuestas
- Envía `userId` decodificado del JWT en el submit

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
- **Tipos**: MultipleChoice, TrueFalse, OpenText, Selection
- **Acciones**: agregar, editar y eliminar preguntas
- **Auto-apertura**: al redirigir desde CreateExam, abre automáticamente el formulario para el nuevo examen

**Nota**: La obtención de preguntas se hace via `ExamService.getExamById()` ya que el backend no tiene `GET /api/admin/questions/{id}`.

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
1. Usuario ingresa email + password → /auth/login
2. Backend responde con email pendiente → /auth/verify-otp
3. Usuario ingresa código OTP de 6 dígitos
4. Backend valida y devuelve JWT token
5. Token almacenado en localStorage
6. Redirección según rol:
   - Admin → /admin
   - Estudiante → /exam
```

### Estructura del JWT

```json
{
  "http://schemas.microsoft.com/ws/2008/06/identity/claims/nameidentifier": "1",
  "email": "user@example.com",
  "name": "John Doe",
  "role": "Admin",
  "exp": 1234567890
}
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

> El backend se espera corriendo en `localhost:5000`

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

---

## Notas de Desarrollo

### Estado Actual (Mayo 2026)

**Correcciones realizadas**:

1. **AdminService.getQuestions()**: Cambiado endpoint de `/api/admin/questions/{id}` a `/api/exam/{id}` ya que el backend no provee este endpoint. Se obtiene las preguntas desde el ExamDetailDto.

2. **ExamDetail**:
   - Ahora guarda `sessionId` devuelto por `startExam()`
   - Usa `selectedOptionId` (AnswerOptionId) en lugar de índice para opciones
   - Envía `userId` decodificado del JWT en el SubmitExamDto
   - Agregados métodos辅助: `getSelectedOption()`, `hasAnswer()`, `getAnswerText()`

3. **Templates**: Actualizados para usar los nuevos métodos y mostrar correctamente las respuestas seleccionadas

**Pendientes**:
- El backend no tiene `DELETE /api/admin/questions/{id}` para eliminar preguntas
- El backend no tiene `PUT /api/admin/questions/{id}` para actualizar preguntas

### Código OTP
- El código OTP está hardcodeado como `"123456"` para facilitar pruebas en desarrollo
- El envío de email está deshabilitado debido a restricciones de red corporativa