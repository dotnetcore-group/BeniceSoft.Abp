# BeniceSoft.Abp

BeniceSoft.Abp 在 ABP 上提供业务服务常用的功能，包括认证、数据库访问、缓存、消息队列和文件处理。

[English](./README.md) · [使用说明](./docs/使用说明.md) · [包与版本](./docs/包与版本.md)

## 按用途查

- 配 Web 宿主、登录、权限、租户、服务发现、Swagger、OpenTelemetry 和钉钉登录。[宿主接入](./docs/宿主接入.md)
- 写实体、应用接口和分页查询，处理 JSON，生成 ID 或调用 HTTP 接口。[领域与应用服务](./docs/领域与应用服务.md)
- 配 EF Core 和仓储，批量写入，做动态查询或分库分表。[数据访问](./docs/数据访问.md)
- 用 Redis 做缓存、加锁或限流，记录操作日志或字段变更。[缓存、并发与审计](./docs/声明式能力.md)
- 用 RabbitMQ 跑后台任务，发分布式事件，处理 DTM TCC 和 Saga。[消息与事务](./docs/消息与事务.md)
- 导入导出 Excel、读 PDF 和条码、存取文件或发邮件。[文件、对象存储与邮件](./docs/文件与对象存储.md)

## 引用包

业务服务通过 NuGet `PackageReference` 引用框架，在本服务的 `Directory.Packages.props` 填版本。包名、模块和用途见[包与版本](./docs/包与版本.md)。宿主的模块和中间件如何注册，可看 [SampleHostModule.cs](./samples/BeniceSoft.Abp.Sample.Host/SampleHostModule.cs)。

## 许可证

[MIT](./LICENSE)
