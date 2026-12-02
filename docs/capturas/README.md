# Capturas de la aplicación

El recorrido de Playwright guarda capturas PNG de usuarios, alta de usuario, tareas,
alta/edición de tarea y dashboard (escritorio y móvil). Se toman sobre Angular y la API real,
sin reemplazar la base de datos por respuestas simuladas.

En GitHub Actions, una ejecución exitosa en main incorpora las capturas al repositorio.
También quedan en el artefacto `pruebas-y-capturas` de esa ejecución.

Para regenerarlas localmente, usar una base de pruebas vacía, iniciar la API,
ejecutar `python scripts/probar_api.py backend/api.tareas/database/tareas.db` desde la raíz
y luego `npm test` desde frontend. No ejecutar sobre datos de uso personal.
