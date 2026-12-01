# BeniceSoft.Abp

BeniceSoft.Abp extends ABP with shared tools for .NET services, from authentication and EF Core to message queues and file handling.

[简体中文](./README.zh-CN.md) · [Integration guides](./docs/使用说明.md) · [Package catalog](./docs/包与版本.md)

## Find a guide

- [Host integration](./docs/宿主接入.md) covers the web pipeline, authentication and permissions, SDK HTTP calls, service discovery, Swagger, OpenTelemetry, and DingTalk OAuth.
- [Application services and core types](./docs/领域与应用服务.md) covers entities, DTOs, response and pagination models, JSON, ID generators, and the standalone HTTP client.
- [Data access](./docs/数据访问.md) covers EF Core providers, repositories, Bulk, QueryFuture, dynamic queries, and sharding.
- [Caching, coordination, and auditing](./docs/声明式能力.md) covers Redis, caching, distributed locks, rate limiting, operation logs, and entity change auditing.
- [Messaging and transactions](./docs/消息与事务.md) covers RabbitMQ work queues, reliable delivery, distributed events, and DTM TCC and Saga.
- [Files and email](./docs/文件与对象存储.md) covers Excel, PDF, object storage, and SMTP.

## Add a package

Add a NuGet `PackageReference` to the project that uses the package and set its version in the service's `Directory.Packages.props`. The [package catalog](./docs/包与版本.md) lists what each package does and how to register it.

For an example of module registration and middleware order, see [SampleHostModule.cs](./samples/BeniceSoft.Abp.Sample.Host/SampleHostModule.cs).

## License

[MIT](./LICENSE)
