# .NET 10 改造工作区（进行中）

该目录用于逐步将后端从 Django/DRF 迁移到 ASP.NET Core（.NET 10）。

## 当前已落地

- 新建 `PveUi.Api` 基础工程（`net10.0`）。
- 已配置：
  - Controller 基础管线
  - Swagger（开发环境）
  - Health Checks（`/healthz`）
  - JWT Bearer 认证基础配置
- 提供首个探活接口：`GET /api/system/ping`

## 迁移策略

- 采用“并行运行 + 路由切流”的渐进迁移。
- 先迁移低风险域（system/rbac/audit/tasks 的只读和 CRUD），再迁移 PVE 写操作与 WebSocket 代理。

## 本地运行

```bash
cd dotnet/src/PveUi.Api
dotnet restore
dotnet run
```

启动后访问：

- Swagger: `http://localhost:5xxx/swagger`
- Health: `http://localhost:5xxx/healthz`
- Ping: `http://localhost:5xxx/api/system/ping`

> 注意：该目录目前是迁移骨架，尚未接入现有数据库与业务模型。
