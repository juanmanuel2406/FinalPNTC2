# Verificación realizada — 21/11/2026

## Resultados

- Las tres capas C# se compilaron sin errores ni advertencias con Roslyn y referencias .NET 8 locales.
- La API se ejecutó sobre ASP.NET Core 8.0.31 y Entity Framework Core 8.0.11.
- La migración Inicial creó la base SQLite desde cero.
- `Database.HasPendingModelChanges()` devolvió falso: el snapshot coincide con el modelo.
- El script SQL de entrega fue generado con `IMigrator.GenerateScript()`.
- El script `scripts/probar_api.py` finalizó correctamente contra HTTP y SQLite reales.
- `npm run build` finalizó correctamente: Angular 20.3.30 y builder 20.3.40.
- Playwright: 2 pruebas aprobadas en Microsoft Edge (motor Chromium), sin errores JavaScript.
- Se generaron y revisaron capturas de escritorio y móvil; se comprobó que el dashboard móvil no desborde horizontalmente.
- Después de detener e iniciar nuevamente la API, los registros mantuvieron sus valores.

## Alcance

Las pruebas cubren base vacía, altas, consulta por ID, emails duplicados, entradas inválidas,
asignación a usuarios inexistentes, edición, conservación de fecha de creación, eliminación,
filtros de estado, dashboard vacío y con empate, claves foráneas, estados válidos en SQLite,
formulario de alta, edición desde la interfaz, cancelación de eliminación, persistencia al recargar,
mensajes de error y reintento de conexión.

## Límite del entorno de verificación

Este equipo dispone del runtime y de componentes de compilación, pero no del SDK de .NET.
Por eso la compilación C# local utilizó Roslyn con las referencias y paquetes instalados;
no se ejecutó `dotnet build` ni una restauración NuGet limpia en esta sesión.
Se incluyó un workflow para repetir la compilación estándar, instalar dependencias desde cero
y ejecutar las mismas pruebas en GitHub Actions. Su ejecución queda pendiente de poder publicar
el repositorio: la conexión de GitHub rechazó escritura con 403 y Git no tenía credenciales disponibles.

El proyecto de entrega utiliza archivos csproj estándar; los auxiliares del entorno de
verificación no forman parte de la aplicación ni son necesarios para ejecutarla con el SDK.
