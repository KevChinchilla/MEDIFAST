# MediFast - Estándar de programación

Cómo está escrito el código del proyecto (objetos, métodos y comentarios).

## 1. Arquitectura y capas
- **MediFast.Web (MVC + Razor):** presentación. No accede a SQL Server; consume la API con `IMediFastApiClient` (HttpClient tipado) y envía el JWT de la cookie HttpOnly.
- **MediFast.API (Web API):** reglas y datos. Flujo: `Controller → Service (cuando hay lógica) → Repository → Dapper → procedimiento almacenado`.
- Todo acceso a datos usa **procedimientos almacenados con Dapper** (`commandType: CommandType.StoredProcedure`). No hay SQL embebido en C#.
- Toda dependencia se registra por **interfaz** en `Program.cs` (inyección de dependencias, ciclo de vida `Scoped`; `Singleton` solo para servicios sin estado como la fábrica de conexiones y las plantillas).

## 2. Nombres
| Elemento | Convención | Ejemplo |
|---|---|---|
| Clases, métodos, propiedades | PascalCase en español | `CitaService`, `ObtenerDetalleAsync` |
| Interfaces | Prefijo `I` | `ICitaRepository` |
| Métodos asíncronos | Sufijo `Async` | `GuardarMedicoAsync` |
| Variables y parámetros | camelCase | `pacienteId`, `nuevaFecha` |
| DTO del API | Sufijo `Dto`, `Request` | `AdminMedicoDto`, `GuardarMedicoRequest` |
| Modelos de vista | Sufijo `ViewModel` | `CitaDetalleViewModel` |
| Procedimientos | `sp_Entidad_Accion` / `sp_Admin_Entidad_Accion` | `sp_Admin_Horario_Guardar` |
| Códigos de error de negocio | `THROW 5MMxx` por módulo | 501xx registro, 504xx agendar, 507xx administración, 508xx citas admin |
| JavaScript | camelCase, un archivo por pantalla o función | `agendar.js`, `MF.confirmar()` |
| Plantillas de correo | Nombre del tipo de notificación | `ConfirmacionCita.html` |

## 3. Comentarios
- Comentarios cortos con `//` solo donde el código no se explica solo.
- `#region` para agrupar acciones en controladores y repositorios grandes.
- En SQL, un comentario corto por sección o procedimiento.
- No se deja código comentado ni `TODO`.

## 4. Validaciones
- Doble validación: **cliente** (DataAnnotations + validación no intrusiva o HTML5 en los modales) y **servidor** (DataAnnotations en el API y reglas en los procedimientos).
- Los textos libres rechazan `<` y `>`; Razor codifica toda salida y JavaScript crea el contenido con `textContent`.
- La identidad del usuario se toma siempre del JWT (`MediFastControllerBase`), nunca del formulario.

## 5. Manejo de errores
- Reglas de negocio: `THROW 50xxx` en el procedimiento → `SqlNegocioExceptionFilter` → HTTP 400 con `{ mensaje, codigo }`.
- Errores inesperados del API: `ErrorLoggingMiddleware` → tabla `RegistroErrores` con `CorrelacionId` → respuesta 500 genérica con el código.
- Errores de la Web: `WebErrorMiddleware` → API `POST /api/errores/web` (clave compartida) → `RegistroErrores` con Aplicacion = WEB → página de error con el código de correlación.
- Un fallo de correo nunca revierte la operación principal.

## 6. Correos
- El contenido vive en `MediFast.API/Templates/Correos/*.html`; asunto y título en `appsettings.json` → `Correos:Tipos`.
- Los controladores y servicios solo envían **datos** (`Dictionary<string, string?>`) al `INotificacionService`.
- Credenciales SMTP y clave JWT: secretos de usuario o variables de entorno, nunca en el repositorio.

## 7. Interfaz
- Bootstrap 5 local, texto base de 16 px (unos 19 px con texto ampliado), controles de al menos 44 px, foco visible, estados con icono y color, mensajes con `role="status"` o `role="alert"`.
- Acciones irreversibles con confirmación (`MF.confirmar`) y botones que se deshabilitan mientras se procesa.
