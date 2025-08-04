# MasterTrack API

API simple que actúa como proxy para consumir la API externa del CRM del cliente.

## Endpoints

### Autenticación
- `POST /api/crm/login` - Autenticarse con el sistema
- `POST /api/crm/logout` - Cerrar sesión

### Datos del Instalador
- `GET /api/crm/installer/me` - Obtener información del instalador autenticado
- `GET /api/crm/health` - Verificar estado de la API

## Ejemplo de uso

### 1. Login
```bash
curl -X POST http://localhost:5000/api/crm/login \
  -H "Content-Type: application/json" \
  -d '{
    "userType": "Installer",
    "identifier": "msias",
    "password": "passwordTest"
  }'
```

### 2. Obtener información del instalador
```bash
curl -X GET http://localhost:5000/api/crm/installer/me \
  -H "Authorization: Bearer TU_TOKEN_AQUI"
```

## Ejecutar

```bash
dotnet run
```

La API estará disponible en: `http://localhost:5000`

## Swagger

En desarrollo, puedes ver la documentación en: `http://localhost:5000/swagger` 