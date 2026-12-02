"""Pruebas contra una API real y una base SQLite vacía de pruebas (sin dependencias)."""
import json
import sys
import sqlite3
from pathlib import Path
from urllib.request import Request, urlopen
from urllib.error import HTTPError
from urllib.parse import quote

BASE = 'http://127.0.0.1:5050/api'
CHECKPOINT = Path(__file__).with_name('checkpoint-pruebas.json')

def request(method, path, data=None, expected=200):
    payload = json.dumps(data).encode() if data is not None else None
    req = Request(BASE + path, data=payload, method=method, headers={'Content-Type':'application/json'})
    try:
        response = urlopen(req, timeout=10)
    except HTTPError as error:
        response = error
    body = response.read().decode()
    assert response.status == expected, (method, path, expected, response.status, body)
    return json.loads(body) if body else None

def main():
    if '--persistencia' in sys.argv:
        saved=json.loads(CHECKPOINT.read_text())
        assert request('GET', '/usuarios/'+str(saved['usuario']['id'])) == saved['usuario']
        assert request('GET', '/tareas/'+str(saved['tarea']['id'])) == saved['tarea']
        print('OK: los registros permanecen después de reiniciar la API.')
        return

    assert request('GET','/usuarios') == [], 'Usar una base de pruebas vacía.'
    assert request('GET','/tareas') == []
    empty=request('GET','/dashboard')
    assert empty == {'totalTareas':0,'pendientes':0,'enProgreso':0,'finalizadas':0,'usuarioConMasTareas':None}
    request('POST','/usuarios', {'nombre':'  ', 'email':'ana@example.com'},400)
    request('POST','/usuarios', {'nombre':'Ana', 'email':'correo-invalido'},400)
    request('POST','/usuarios', {'nombre':'A'*101, 'email':'ana@example.com'},400)
    request('POST','/usuarios', {},400)
    ana=request('POST','/usuarios', {'nombre':' Ana Pérez ', 'email':'ANA@EXAMPLE.COM'},201)
    diego=request('POST','/usuarios', {'nombre':'Diego López', 'email':'diego@example.com'},201)
    assert ana['nombre']=='Ana Pérez' and ana['email']=='ana@example.com'
    assert ana['fechaAlta'] and ana['id'] > 0
    assert request('GET','/usuarios/'+str(ana['id'])) == ana
    request('GET','/usuarios/999999',expected=404)
    request('POST','/usuarios', {'nombre':'Otra Ana', 'email':'ana@example.com'},409)
    assert len(request('GET','/usuarios')) == 2
    assert request('GET','/dashboard')['usuarioConMasTareas'] is None

    dto={'titulo':'Diseñar pantalla de inicio','descripcion':'Preparar la estructura y la navegación.','estado':'Pendiente','usuarioAsignadoId':ana['id']}
    for change in [{'titulo':'  '},{'titulo':'A'*151},{'estado':''},{'estado':'Cancelada'},{'usuarioAsignadoId':0},{'usuarioAsignadoId':999999},{'descripcion':'x'*2001}]:
        request('POST','/tareas',dto|change,400)
    tarea=request('POST','/tareas',dto,201)
    segunda=request('POST','/tareas',dto|{'titulo':'Integrar servicio de usuarios','estado':'En Progreso','usuarioAsignadoId':diego['id']},201)
    assert tarea['usuarioAsignadoNombre']=='Ana Pérez' and tarea['fechaCreacion']
    assert request('GET','/tareas/'+str(tarea['id'])) == tarea
    empate=request('GET','/dashboard')
    assert empate['totalTareas']==2 and empate['pendientes']==1 and empate['enProgreso']==1
    assert empate['usuarioConMasTareas']['id']==ana['id'], 'Empate: gana el menor ID.'
    for estado in ['Pendiente','En Progreso','Finalizada']:
        filtradas=request('GET','/tareas/estado/'+quote(estado))
        assert all(t['estado']==estado for t in filtradas)
    request('GET','/tareas/estado/Cancelada',expected=400)
    request('GET','/tareas/999999',expected=404)
    request('PUT','/tareas/999999',dto,404)
    request('DELETE','/tareas/999999',expected=404)
    request('PUT','/tareas/'+str(tarea['id']),dto|{'usuarioAsignadoId':999999},400)
    request('PUT','/tareas/'+str(tarea['id']),dto|{'estado':'Cancelada'},400)
    assert request('GET','/tareas/'+str(tarea['id'])) == tarea
    actualizada=request('PUT','/tareas/'+str(tarea['id']),dto|{'titulo':'Revisar navegación','estado':'Finalizada','usuarioAsignadoId':diego['id']})
    assert actualizada['fechaCreacion']==tarea['fechaCreacion']
    assert actualizada['estado']=='Finalizada' and actualizada['usuarioAsignadoNombre']=='Diego López'
    assert request('GET','/dashboard')['usuarioConMasTareas']['cantidadTareas']==2
    request('DELETE','/tareas/'+str(segunda['id']),expected=204)
    request('GET','/tareas/'+str(segunda['id']),expected=404)
    assert request('GET','/dashboard')['totalTareas']==1
    request('DELETE','/tareas/'+str(tarea['id']),expected=204)
    assert request('GET','/dashboard') == empty

    if len(sys.argv)>1:
        db=sqlite3.connect(sys.argv[1])
        db.execute('PRAGMA foreign_keys=ON')
        assert db.execute('SELECT MigrationId FROM __EFMigrationsHistory').fetchone()[0]=='20261121000100_Inicial'
        try:
            db.execute("INSERT INTO Tareas(Titulo,Descripcion,FechaCreacion,Estado,UsuarioAsignadoId) VALUES('Prueba','','2026-11-21','Pendiente',999999)")
        except sqlite3.IntegrityError:
            db.rollback()
        else:
            raise AssertionError('La clave foránea debe rechazar un usuario inexistente.')
        try:
            db.execute("INSERT INTO Tareas(Titulo,Descripcion,FechaCreacion,Estado,UsuarioAsignadoId) VALUES('Prueba','','2026-11-21','Cancelada',?)",(ana['id'],))
        except sqlite3.IntegrityError:
            db.rollback()
        else:
            raise AssertionError('La base debe rechazar estados inválidos.')
        db.close()

    demo=request('POST','/tareas',dto,201)
    request('POST','/tareas',dto|{'titulo':'Integrar servicio de usuarios','estado':'En Progreso','usuarioAsignadoId':diego['id']},201)
    request('POST','/tareas',dto|{'titulo':'Documentar endpoints','descripcion':'Agregar ejemplos de solicitudes y respuestas.','estado':'Finalizada'},201)
    CHECKPOINT.write_text(json.dumps({'usuario':ana,'tarea':demo}),encoding='utf-8')
    print('OK: altas, consultas, edición, eliminación, filtros, validaciones, dashboard, migración e integridad SQLite.')

if __name__ == '__main__':
    main()
