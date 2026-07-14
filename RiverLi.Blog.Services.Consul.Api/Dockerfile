# =============================================================================
# Dockerfile — riverli-blog-consul (Consul 配置中心服务)
# =============================================================================
# 构建命令（在解决方案根目录执行）：
#   docker build -t riverli-blog-consul -f RiverLi.Blog.Services.Consul.Api/Dockerfile .
# 注意：本服务依赖 Application / Infrastructure / Domain 三层类库，
#       必须提前复制全部 .csproj 文件，否则 dotnet restore 会因缺少引用而失败
# =============================================================================

# ─── 阶段 1：构建环境 ───
FROM mcr.microsoft.com/dotnet/sdk:9.0-alpine AS build
WORKDIR /src

# ⚠️ 关键步骤：复制所有层项目的 .csproj 文件以支持 NuGet 依赖还原
# 顺序：先复制 Api 自身，再逐层复制其依赖的 Application / Infrastructure / Domain
COPY ["RiverLi.Blog.Services.Consul.Api/RiverLi.Blog.Services.Consul.Api.csproj", "RiverLi.Blog.Services.Consul.Api/"]
COPY ["RiverLi.Blog.Services.Consul.Application/RiverLi.Blog.Services.Consul.Application.csproj", "RiverLi.Blog.Services.Consul.Application/"]
COPY ["RiverLi.Blog.Services.Consul.Infrastructure/RiverLi.Blog.Services.Consul.Infrastructure.csproj", "RiverLi.Blog.Services.Consul.Infrastructure/"]
COPY ["RiverLi.Blog.Services.Consul.Domain/RiverLi.Blog.Services.Consul.Domain.csproj", "RiverLi.Blog.Services.Consul.Domain/"]

# 恢复全部 NuGet 依赖（包括 RiverLi.Blog.Infrastructure.Shared、MediatR、Consul 等）
RUN dotnet restore "RiverLi.Blog.Services.Consul.Api/RiverLi.Blog.Services.Consul.Api.csproj"

# 复制所有层项目源码
COPY . .

# 发布 Api 项目为 Release 模式的自包含部署包
WORKDIR "/src/RiverLi.Blog.Services.Consul.Api"
RUN dotnet publish "RiverLi.Blog.Services.Consul.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# ─── 阶段 2：极简运行环境 ───
FROM mcr.microsoft.com/dotnet/aspnet:9.0-alpine AS final
WORKDIR /app
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "RiverLi.Blog.Services.Consul.Api.dll"]
