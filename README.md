# 地理空间数据库实现项目 (GeoSpatial Database Implementation)

## 项目简介

这是一个基于 ASP.NET Core MVC 的地理空间数据库项目，用于可视化和管理交通事故数据。项目使用 PostgreSQL + PostGIS 存储地理空间数据，并通过 Leaflet.js 在地图上展示事故位置。

## 技术栈

- **后端**: ASP.NET Core MVC (.NET 8.0)
- **数据库**: PostgreSQL + PostGIS
- **地理空间处理**: NetTopologySuite
- **前端地图**: Leaflet.js
- **UI框架**: Bootstrap

## 前置要求

1. **.NET 8.0 SDK** - [下载地址](https://dotnet.microsoft.com/download/dotnet/8.0)
2. **PostgreSQL** (建议 12+) - [下载地址](https://www.postgresql.org/download/)
3. **PostGIS 扩展** - 安装 PostgreSQL 后需要安装 PostGIS 扩展

## 安装步骤

### 1. 安装 PostgreSQL 和 PostGIS

- 下载并安装 PostgreSQL
- 安装 PostGIS 扩展（通常可以通过 PostgreSQL 的安装程序或包管理器安装）

### 2. 创建数据库

打开 PostgreSQL 命令行工具（psql）或使用 pgAdmin，执行以下命令：

```sql
-- 创建数据库
CREATE DATABASE crashdb;

-- 连接到数据库
\c crashdb

-- 启用 PostGIS 扩展
CREATE EXTENSION IF NOT EXISTS postgis;
```

### 3. 创建数据表

在 `crashdb` 数据库中执行以下 SQL 创建表结构：

```sql
CREATE TABLE collisions (
    id SERIAL PRIMARY KEY,
    latitude DOUBLE PRECISION,
    longitude DOUBLE PRECISION,
    location VARCHAR(255),
    municipality VARCHAR(255),
    crash_type VARCHAR(255),
    month VARCHAR(50),
    year INTEGER,
    crash_count INTEGER,
    geom GEOGRAPHY(Point, 4326)
);

-- 创建空间索引（可选，但建议）
CREATE INDEX idx_collisions_geom ON collisions USING GIST (geom);
```

### 4. 导入数据（可选）

如果你有 `Lower Mainland Crashes_data.csv` 文件，可以使用以下方法导入：

```sql
-- 使用 COPY 命令导入（需要调整列名和路径）
COPY collisions(latitude, longitude, location, municipality, crash_type, month, year, crash_count)
FROM 'C:\path\to\Lower Mainland Crashes_data.csv'
WITH (FORMAT csv, HEADER true, DELIMITER ',');
```

或者使用 pgAdmin 的导入工具导入 CSV 文件。

**注意**: 导入数据后，需要更新 `geom` 字段：

```sql
UPDATE collisions 
SET geom = ST_SetSRID(ST_MakePoint(longitude, latitude), 4326)::geography
WHERE longitude IS NOT NULL AND latitude IS NOT NULL;
```

### 5. 配置数据库连接

编辑 `CrashMapApi_Project/appsettings.json` 文件，确保数据库连接字符串正确：

```json
{
  "ConnectionStrings": {
    "CrashDb": "Host=localhost;Port=5432;Database=crashdb;Username=postgres;Password=你的密码"
  }
}
```

**⚠️ 安全提示**: 当前配置文件中包含明文密码，建议在生产环境中使用环境变量或密钥管理。

## 运行项目

### 方法 1: 使用 Visual Studio

1. 打开 `CrashMapApi_Project/CrashMapApi_Project.csproj`
2. 按 `F5` 或点击"运行"按钮

### 方法 2: 使用命令行

1. 打开终端/命令提示符
2. 导航到项目目录：

```bash
cd "CrashMapApi_Project"
```

3. 恢复 NuGet 包（如果需要）：

```bash
dotnet restore
```

4. 运行项目：

```bash
dotnet run
```

5. 项目启动后，在浏览器中访问：
   - HTTP: `http://localhost:5180`
   - 或查看终端输出的实际端口号

## 项目功能

### 主要页面

1. **首页** (`/`) - 项目介绍
2. **事故列表** (`/Collisions`) - 显示所有事故记录的列表
3. **地图视图** (`/Collisions/Map`) - 在地图上可视化事故位置
   - 支持按年份筛选（2020-2024）
   - 支持按月份筛选
   - 支持按事故类型筛选（Property Damage Only / Casualty）
   - 支持按位置筛选
   - 使用 Leaflet 标记聚类功能
4. **区域查询** (`/Collisions/Area`) - 按边界框查询事故
5. **CRUD 操作** - 创建、查看、编辑、删除事故记录

### API 端点

- `GET /Collisions/GetCrashes?year=2023` - 获取事故数据（GeoJSON 格式）
- `GET /Collisions/Area?year=2023&bbox=minLon,minLat,maxLon,maxLat` - 按区域查询

## 项目结构

```
CrashMapApi_Project/
├── Controllers/          # 控制器
│   ├── CollisionsController.cs
│   └── HomeController.cs
├── Models/              # 数据模型
│   ├── Collision.cs
│   └── CrashDbContext.cs
├── Views/               # 视图文件
│   ├── Collisions/      # 事故相关视图
│   └── Home/           # 首页视图
├── wwwroot/            # 静态文件
├── Program.cs          # 程序入口
└── appsettings.json    # 配置文件
```

## 常见问题

### 1. 数据库连接失败

- 确保 PostgreSQL 服务正在运行
- 检查 `appsettings.json` 中的连接字符串是否正确
- 确认数据库 `crashdb` 已创建
- 确认 PostGIS 扩展已安装

### 2. 找不到表或列

- 确保已执行创建表的 SQL 语句
- 检查表名和列名是否与代码中的一致（注意大小写）

### 3. 地图不显示

- 检查网络连接（Leaflet 需要从 CDN 加载）
- 打开浏览器开发者工具查看控制台错误

### 4. 端口被占用

- 修改 `Properties/launchSettings.json` 中的端口号
- 或使用 `dotnet run --urls "http://localhost:新端口号"`

## 开发说明

### 数据库迁移

如果需要使用 Entity Framework Core 迁移：

```bash
# 安装 EF Core 工具（如果未安装）
dotnet tool install --global dotnet-ef

# 创建迁移
dotnet ef migrations add InitialCreate

# 应用迁移
dotnet ef database update
```

## 许可证

个人项目 - 仅供学习使用


