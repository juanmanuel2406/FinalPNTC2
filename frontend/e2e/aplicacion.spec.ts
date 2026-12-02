import { test, expect } from '@playwright/test';
import { mkdirSync } from 'node:fs';

const capturas = '../docs/capturas';

test('recorrido completo con API real y capturas de la aplicación', async ({ page, request }) => {
  mkdirSync(capturas, { recursive: true });
  const errores: string[] = [];
  page.on('pageerror', error => errores.push(error.message));
  await page.goto('/usuarios/nuevo');
  await page.getByRole('button', { name: 'Guardar usuario' }).click();
  await expect(page.getByText('Ingresá un nombre de hasta')).toBeVisible();
  await expect(page.getByText('Ingresá un email válido.')).toBeVisible();
  await page.getByLabel('Nombre', { exact: true }).fill('Lucía Fernández');
  await page.getByLabel('Email', { exact: true }).fill('lucia@example.com');
  await page.screenshot({ path: `${capturas}/02-alta-usuario.png`, fullPage: true });
  await page.getByRole('button', { name: 'Guardar usuario' }).click();
  await expect(page).toHaveURL(/\/usuarios$/);
  await expect(page.getByRole('cell', { name: 'Lucía Fernández', exact: true })).toBeVisible();
  await page.screenshot({ path: `${capturas}/01-usuarios.png`, fullPage: true });
  await page.getByRole('link', { name: 'Ver usuario Lucía Fernández' }).click();
  await expect(page.getByRole('heading', { name: 'Lucía Fernández' })).toBeVisible();

  await page.goto('/tareas/nueva');
  await expect(page.getByLabel('Título', { exact: true })).toBeVisible();
  await page.getByRole('button', { name: 'Crear tarea', exact: true }).click();
  await expect(page.getByText('Ingresá un título de hasta')).toBeVisible();
  await expect(page.getByText('Seleccioná un usuario.')).toBeVisible();
  await page.getByLabel('Título', { exact: true }).fill('Preparar pruebas de integración');
  await page.getByLabel('Descripción', { exact: false }).fill('Verificar el alta de usuarios y el ciclo completo de tareas.');
  await page.getByLabel('Responsable', { exact: true }).selectOption({ label: 'Lucía Fernández (lucia@example.com)' });
  await page.getByLabel('Estado', { exact: true }).selectOption('En Progreso');
  await page.screenshot({ path: `${capturas}/04-alta-tarea.png`, fullPage: true });
  await page.getByRole('button', { name: 'Crear tarea', exact: true }).click();
  await expect(page).toHaveURL(/\/tareas$/);
  await expect(page.getByRole('row').filter({ hasText: 'Preparar pruebas de integración' })).toBeVisible();
  await page.screenshot({ path: `${capturas}/03-tareas.png`, fullPage: true });

  await page.getByRole('link', { name: 'Editar Preparar pruebas de integración', exact: true }).click();
  await expect(page.getByLabel('Título', { exact: true })).toHaveValue('Preparar pruebas de integración');
  await page.getByLabel('Estado', { exact: true }).selectOption('Finalizada');
  await page.screenshot({ path: `${capturas}/05-editar-tarea.png`, fullPage: true });
  await page.getByRole('button', { name: 'Guardar cambios' }).click();
  await expect(page).toHaveURL(/\/tareas$/);
  await page.getByLabel('Estado', { exact: true }).selectOption('Finalizada');
  const fila = page.getByRole('row').filter({ hasText: 'Preparar pruebas de integración' });
  await expect(fila).toBeVisible();
  await expect(fila.getByText('Finalizada', { exact: true })).toBeVisible();
  await expect(page.getByRole('row').filter({ hasText: 'Diseñar pantalla de inicio' })).toHaveCount(0);
  await page.reload();
  await expect(fila).toBeVisible();

  await page.goto('/dashboard');
  await expect(page.getByTestId('total-tareas')).toHaveText('4');
  await page.screenshot({ path: `${capturas}/06-dashboard.png`, fullPage: true });
  await page.setViewportSize({ width: 390, height: 844 });
  await page.screenshot({ path: `${capturas}/07-dashboard-movil.png`, fullPage: true });
  expect(await page.evaluate(() => document.documentElement.scrollWidth <= window.innerWidth)).toBe(true);
  await page.setViewportSize({ width: 1440, height: 1000 });

  await page.goto('/tareas');
  await page.getByRole('button', { name: 'Eliminar Preparar pruebas de integración', exact: true }).click();
  await page.getByRole('button', { name: 'Cancelar eliminación' }).click();
  await expect(fila).toBeVisible();
  await page.getByRole('button', { name: 'Eliminar Preparar pruebas de integración', exact: true }).click();
  await page.getByRole('button', { name: 'Confirmar eliminación', exact: true }).click();
  await expect(page.getByText('Tarea eliminada correctamente.')).toBeVisible();
  await expect(fila).toHaveCount(0);
  await page.goto('/dashboard');
  await expect(page.getByTestId('total-tareas')).toHaveText('3');

  await page.goto('/usuarios/nuevo');
  await page.getByLabel('Nombre', { exact: true }).fill('Usuario repetido');
  await page.getByLabel('Email', { exact: true }).fill('lucia@example.com');
  await page.getByRole('button', { name: 'Guardar usuario' }).click();
  await expect(page.getByRole('alert')).toContainText('Ya existe un usuario');
  await page.goto('/tareas/999999/editar');
  await expect(page.getByRole('alert')).toBeVisible();
  await expect(page.getByRole('button', { name: 'Guardar cambios' })).toHaveCount(0);
  expect(errores).toEqual([]);
});

test('el usuario puede reintentar una consulta fallida', async ({ page }) => {
  await page.route('**/api/usuarios', route => route.abort());
  await page.goto('/usuarios');
  await expect(page.getByRole('alert')).toContainText('No se pudo conectar');
  await page.unroute('**/api/usuarios');
  await page.getByRole('button', { name: 'Reintentar' }).click();
  await expect(page.getByRole('cell', { name: 'Ana Pérez', exact: true })).toBeVisible();
  await expect(page.getByRole('alert')).toHaveCount(0);
});
