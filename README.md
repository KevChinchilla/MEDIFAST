# MediFast

Sistema de citas médicas. Proyecto del curso SC-701 Programación Avanzada en Web.

- **MediFast.Web**: sitio MVC (lo que ve el usuario).
- **MediFast.API**: Web API con Dapper y procedimientos almacenados.
- **MediFast.Tests**: pruebas unitarias (xUnit).
- **Database**: scripts de SQL Server.

## Cómo correrlo

1. **Base de datos.** En SQL Server Management Studio abrir y ejecutar `Database/01_MediFast_DB.sql`.
   Crea todo (tablas, datos de prueba y procedimientos). Se puede volver a correr sin perder datos.
   - `02_Pruebas.sql` es opcional: prueba los procedimientos y todas las filas deben salir `OK`.
   - `03_Opcional_Usuario_Solo_Ejecucion.sql` solo si quieren conectarse con un usuario SQL en vez de Windows.
2. **Conexión.** Si el servidor no es `localhost`, cambiar `DefaultConnection` en `MediFast.API/appsettings.json`.
3. **Correo (opcional).** Clic derecho a MediFast.API → *Manage User Secrets* y poner:
   ```json
   {
     "Email": {
       "User": "correo@gmail.com",
       "Password": "contraseña de aplicación de Gmail",
       "FromAddress": "correo@gmail.com"
     }
   }
   ```
   Sin esto todo funciona igual, pero las notificaciones quedan como *Fallida* en Auditoría.
4. **Ejecutar.** Abrir `MediFast.slnx`, en *Configure Startup Projects* elegir **MediFast.API** y **MediFast.Web**, y darle F5.
   - API: http://localhost:5181 · Web: https://localhost:7191

Usuarios de prueba:

| Rol | Correo | Contraseña |
|---|---|---|
| Administrador | `admin@medifast.cr` | `Admin12345` |
| Médico | `andrea.vargas@medifast.cr`, `carlos.jimenez@medifast.cr`, `maria.quesada@medifast.cr` | `Medico12345` |
| Paciente | se crea desde «Crear cuenta» | |

## Roles

- **Paciente**: consulta servicios y médicos, agenda, reprograma y cancela sus citas.
- **Médico**: ve su agenda y su semana, registra la asistencia de sus citas y bloquea horarios (vacaciones, congresos). Lo bloqueado deja de aparecer al agendar.
- **Administrador**: usuarios, catálogos, horarios, supervisión de citas y auditoría. En Catálogos > Médicos, el botón «Cuenta» le da acceso a un médico.

## Pruebas

```
dotnet test MediFast.Tests
```
