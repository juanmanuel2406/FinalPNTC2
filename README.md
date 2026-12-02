# Gestor de tareas — Final PNT II

Aplicación para registrar usuarios, asignar tareas y consultar el avance del equipo.
Implementa los requisitos obligatorios del final integrador con Angular, ASP.NET Core Web API,
Entity Framework Core y SQLite. El extra opcional de autenticación JWT no está incluido.

## Requisitos

- .NET SDK 8 (no alcanza con instalar solamente el runtime).
- Node.js 22.12 o superior de la rama 22, y npm.
- Acceso a Internet en la primera instalación para restaurar paquetes NuGet y npm.
- Git, si se descarga mediante clonación.

No se necesita instalar un servidor de base de datos, configurar contraseñas ni editar rutas.

## Ejecutar

Descargar o clonar este repositorio y abrir dos terminales en su carpeta raíz.

**Terminal 1 — API**

```sh
dotnet restore backend/api.tareas/api.tareas.csproj
dotnet run --project backend/api.tareas
```

API: http://localhost:5050/api. Documentación interactiva: http://localhost:5050/swagger.
La primera ejecución aplica la migración `Inicial` y crea `backend/api.tareas/database/tareas.db`.
Las siguientes ejecuciones conservan los datos. La base comienza vacía a propósito.

**Terminal 2 — Angular**

```sh
cd frontend
npm ci
npm start
```

Abrir http://127.0.0.1:4200. Angular redirige las peticiones `/api` a la API mediante
`proxy.conf.json`. Ambos procesos deben permanecer abiertos. Para detenerlos, usar Ctrl+C.
Se incluye `package-lock.json` para instalar las versiones exactas con `npm ci`.
En Visual Studio puede abrirse `FinalPNTC2.sln`.

## Primer uso

1. En Usuarios, registrar una persona con nombre y email.
2. En Tareas, crear una actividad, elegir su responsable y su estado.
3. Editar la tarea para cambiar sus datos, responsable o estado.
4. Usar el selector de estado para filtrar el listado.
5. Consultar Dashboard para ver los totales y el usuario con más tareas.
6. Para eliminar una tarea, pulsar Eliminar y confirmar debajo del listado.

Cada usuario puede tener varias tareas y cada tarea requiere un usuario existente.
Los emails se guardan en minúsculas, sin espacios en los extremos, y no se pueden repetir.
Las fechas las genera la API en UTC. En caso de empate en el dashboard se muestra el usuario
con menor ID. Sin tareas, todos los contadores son cero y no hay usuario destacado.

## Organización del código

- `backend/api.tareas`: controladores, configuración, Swagger y arranque de la API.
- `backend/api.models`: entidades, DTOs y respuestas.
- `backend/api.services`: interfaces de repositorio, servicios, DbContext y migraciones.
- `frontend/src/app/components`: pantallas con sus archivos TypeScript y HTML separados.
- `frontend/src/app/services`: consumo HTTP de la API.
- `frontend/src/app/models`: interfaces de TypeScript.
- `frontend/src/app/shared`: validaciones y mensajes de error.
- `scripts/probar_api.py`: pruebas funcionales contra HTTP y SQLite reales.
- `frontend/e2e`: recorrido funcional y captura de pantallas con Playwright.

Se siguió la organización de BackHelpDesk: proyectos separados, inyección de dependencias,
interfaces en Repositories, implementación en servicios, DTOs, consultas asíncronas y EF Core.
El frontend mantiene componentes standalone, servicios y Angular Router, como en los proyectos
Angular locales del autor. Las rutas se ajustaron al enunciado, sin el prefijo `/v1`.

## Endpoints

| Método | Ruta | Resultado |
| --- | --- | --- |
| GET | /api/usuarios | Lista de usuarios |
| GET | /api/usuarios/{id} | Usuario por ID |
| POST | /api/usuarios | Alta de usuario |
| GET | /api/tareas | Todas las tareas |
| GET | /api/tareas/{id} | Tarea por ID, utilizada para editar |
| GET | /api/tareas/estado/{estado} | Tareas por estado |
| POST | /api/tareas | Alta de tarea |
| PUT | /api/tareas/{id} | Modificación de tarea |
| DELETE | /api/tareas/{id} | Eliminación de tarea |
| GET | /api/dashboard | Totales y usuario con más tareas |

Estados permitidos: `Pendiente`, `En Progreso` y `Finalizada`.
En la URL, el espacio se codifica como `%20`: `/api/tareas/estado/En%20Progreso`.
Las altas devuelven 201 con Location; las eliminaciones, 204; las validaciones, 400;
los registros inexistentes, 404; y un email repetido, 409.

Ejemplo de usuario:

```json
{ "nombre": "Ana Pérez", "email": "ana@example.com" }
```

Ejemplo de tarea (reemplazar el ID por el devuelto al crear el usuario):

```json
{
  "titulo": "Preparar documentación",
  "descripcion": "Documentar los endpoints de la aplicación.",
  "estado": "Pendiente",
  "usuarioAsignadoId": 1
}
```

Las validaciones se aplican tanto en Angular como en la API. SQLite asegura la clave foránea,
la unicidad del email y los estados válidos. No se aceptan nombres ni títulos con solo espacios.

## Migraciones

Se incluye la migración inicial, su diseñador y el snapshot del modelo.
La API ejecuta `Database.Migrate()` al iniciar. Para administrar migraciones manualmente,
ejecutar desde la raíz:

```sh
dotnet tool restore
dotnet ef database update --project backend/api.services --startup-project backend/api.tareas
dotnet ef migrations has-pending-model-changes --project backend/api.services --startup-project backend/api.tareas
```

Para una futura modificación del modelo:

```sh
dotnet ef migrations add NombreDelCambio --project backend/api.services --startup-project backend/api.tareas
```

El workflow también genera `docs/base-de-datos.sql` a partir de la migración.
No se usa `EnsureCreated()`, para mantener el historial de migraciones.

## Verificación y capturas

El workflow `.github/workflows/verificar.yml` compila ambos proyectos, verifica que el modelo
coincida con la migración, prueba los endpoints y la integridad de SQLite, recorre las pantallas
en un navegador y comprueba que los registros persistan después de reiniciar la API.
Los resultados están en la pestaña Actions del repositorio.

Las pruebas crean datos y requieren una base vacía de pruebas. No ejecutarlas sobre una base
con información que se quiera conservar. Para correrlas manualmente, iniciar la API con una
ruta SQLite diferente mediante la variable `ConnectionStrings__DefaultConnection`.
Por ejemplo, en PowerShell, antes de iniciar la API:

```powershell
$env:ConnectionStrings__DefaultConnection = 'Data Source=database/pruebas.db'
dotnet run --project backend/api.tareas
```

Desde otra terminal en la raíz:

```sh
python scripts/probar_api.py backend/api.tareas/database/pruebas.db
cd frontend
npx playwright install chromium
npm test
```

Las capturas se guardan en `docs/capturas`. En GitHub, una ejecución exitosa sobre main
las incorpora al repositorio y las conserva también en el artefacto `pruebas-y-capturas`.
Para repetir el recorrido, usar una nueva base vacía de pruebas; la base de trabajo normal
no debe eliminarse. Las capturas corresponden al sistema funcionando, no a diseños simulados.

## Compilación para entrega

```sh
dotnet build backend/api.tareas/api.tareas.csproj -c Release
cd frontend
npm run build
```

No subir `node_modules`, `bin`, `obj`, bases de datos de trabajo ni secretos.
La interfaz usa CSS propio y no requiere servicios externos, fuentes remotas ni cuentas de terceros.
