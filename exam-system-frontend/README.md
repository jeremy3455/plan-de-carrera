# Exam System Frontend

Sistema de gestión de exámenes en línea construido con **Angular 21** y **Angular Material**.

## Requisitos Previos

- Node.js 18+
- npm 9+
- .NET 8 SDK (para el backend)

## Instalación

```bash
npm install
```

## Desarrollo

### Iniciar solo el frontend

```bash
npm start
```

El frontend estará disponible en `http://localhost:4200`

### Iniciar backend y frontend juntos

```bash
npm run dev
```

O usando PowerShell:

```powershell
.\start-projects.ps1
```

## Documentación Completa

Ver `docs/FRONTEND.md` para documentación detallada del proyecto.

## Scripts Disponibles

| Comando | Descripción |
|---|---|
| `npm start` | Inicia servidor de desarrollo |
| `npm run build` | Compila para producción |
| `npm run test` | Ejecuta pruebas unitarias |
| `npm run dev` | Inicia frontend y backend |