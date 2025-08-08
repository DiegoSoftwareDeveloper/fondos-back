# FondosApi 🏦

API para la gestión de suscripciones a fondos voluntarios de pensiones (FPV) y fondos de inversión colectiva (FIC).  
Incluye funcionalidades de suscripción, cancelación, historial de transacciones y envío de notificaciones por email o SMS.

---

## 🧱 Arquitectura

- .NET 7 + Web API
- Arquitectura Hexagonal / Clean Architecture
- DynamoDB como base de datos NoSQL
- AWS SES y SNS para notificaciones
- ECS + Fargate para despliegue
- CloudFormation para IaC (infraestructura como código)
- Pruebas unitarias con xUnit + Moq

---

## 📦 Estructura del Proyecto

```bash
FondosApi/
├── FondosApi # Web API (Controllers, Program)
├── FondosApi.Application # Lógica de aplicación (interfaces, servicios)
├── FondosApi.Contracts # DTOs, Responses
├── FondosApi.Core # Dominios, interfaces puras
├── FondosApi.Infrastructure # Repositorios Dynamo, servicios AWS
├── FondosApi.Tests # Pruebas unitarias
├── infra.yml # Plantilla CloudFormation
├── DataSeed/ # Archivos para carga de datos
│ ├── fondos-seed.json
│ └── saldos-seed.json
├── README.md
```

---

## 🚀 Pasos para Desplegar la Aplicación


## 🧰 Instrucciones para correr el proyecto localmente

### 1. Clonar el repositorio

```bash
git clone https://github.com/DiegoSoftwareDeveloper/fondos-back.git
cd fondos-backend
```

### 2. Restaurar Dependencias

```bash
dotnet restore
```

### 3. Construcción del Proyecto

```bash
dotnet build
```

### 4. Ejecutar localmente

```bash
dotnet run --project FondosApi
```

### 5. Ejecutar pruebas

```bash
dotnet test
```

---

## 🛠️ Despliegue en AWS

### 1. Construir y subir imagen a ECR

### Login a ECR
```bash
aws ecr get-login-password --region <region> | docker login --username AWS --password-stdin <account-id>.dkr.ecr.<region>.amazonaws.com
```

### Build imagen
```bash
docker build -t fondos-api .
```

### Tag
```bash
docker tag fondos-api <account-id>.dkr.ecr.<region>.amazonaws.com/fondos-api:latest
```

### Push
```bash
docker push <account-id>.dkr.ecr.<region>.amazonaws.com/fondos-api:latest
```

### 2. Desplegar infraestructura

```bash
aws cloudformation deploy \
  --template-file infra.yml \
  --stack-name fondos-api-stack \
  --capabilities CAPABILITY_NAMED_IAM
```

---

## 🧪 Carga de Datos Inicial

### Fondos
```bash
aws dynamodb batch-write-item --request-items file://DataSeed/fondos-seed.json
```

### Saldo Inicial
```bash
aws dynamodb batch-write-item --request-items file://DataSeed/saldos-seed.json
```

---

## 📌 Consideraciones de negocio

Monto inicial: $500,000

Cada transacción tiene un ID único

El cliente puede suscribirse o retirarse de fondos

Si no hay saldo suficiente, se notifica el error

Se envía notificación por email o SMS dependiendo del canal

## 👤 Usuario único

Este sistema no requiere autenticación ni múltiples usuarios. El ID de usuario se asume fijo: "1"

## Autor

Diego Alejandro Barreto Lopez

[![linkedin](https://img.shields.io/badge/linkedin-0A66C2?style=for-the-badge&logo=linkedin&logoColor=white)](https://www.linkedin.com/in/diego-alejandro-barreto-l%C3%B3pez-4430b6185/)