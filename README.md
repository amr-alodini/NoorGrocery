# Noor Grocery API 🧾

واجهة برمجية (RESTful Web API) لإدارة فواتير بقالة النور، تم تطويرها باستخدام **ASP.NET Core 8** و**Entity Framework Core** و**SQL Server**.

يتيح المشروع إنشاء الفواتير واسترجاعها والبحث عنها حسب اسم العميل، بالإضافة إلى دعم تقسيم الصفحات (Pagination).

تتم جميع عمليات حساب الفواتير والتحقق من صحة المدخلات على جانب الخادم (Server-Side).

## المميزات (Features)

- إنشاء فاتورة تحتوي على عدة أصناف.
- استرجاع فاتورة باستخدام رقمها التعريفي (ID).
- استرجاع جميع الفواتير مع دعم Pagination.
- البحث عن الفواتير حسب اسم العميل.
- حساب المجموع الفرعي (Subtotal) والضريبة (Tax) والإجمالي (Total) تلقائيًا.
- تطبيق ضريبة بنسبة 15%.
- التحقق من صحة بيانات الفاتورة قبل حفظها.
- منع تكرار إنشاء الفواتير باستخدام `Idempotency-Key`.
- استخدام Entity Framework Core Code First Migrations.
- اختبارات وحدات آلية باستخدام xUnit.

## التقنيات المستخدمة (Technologies)

- C#
- ASP.NET Core Web API
- .NET 8
- Entity Framework Core
- SQL Server
- Code First Migrations
- xUnit
- Swagger / OpenAPI

## هيكل المشروع (Project Structure)

```text
noor_grocery/
│
├── NoorGrocery.Api/
│   ├── Controllers/
│   │   └── InvoicesController.cs
│   │
│   ├── DTOs/
│   │   ├── CreateInvoiceRequest.cs
│   │   └── InvoiceResponseDto.cs
│   │
│   ├── Data/
│   │   ├── AppDbContext.cs
│   │   └── Repositories/
│   │       ├── IInvoiceRepository.cs
│   │       └── InvoiceRepository.cs
│   │
│   ├── Migrations/
│   ├── Models/
│   │   ├── Invoice.cs
│   │   └── InvoiceItem.cs
│   │
│   ├── Services/
│   │   └── InvoiceCalculator.cs
│   │
│   ├── Properties/
│   ├── appsettings.json
│   ├── Program.cs
│   └── NoorGrocery.csproj
│
├── NoorGrocery.Tests/
│   ├── InvoiceCalculatorTests.cs
│   └── NoorGrocery.Tests.csproj
│
├── docs/
│   └── Images/
│
├── NoorGrocery.sln
├── .gitignore
└── README.md
```

## متطلبات التشغيل (Requirements)

قبل تشغيل المشروع، تأكد من تثبيت الأدوات التالية:

1. [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
2. [SQL Server Express](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) أو أي إصدار آخر من SQL Server.
3. [SQL Server Management Studio (SSMS)](https://learn.microsoft.com/en-us/ssms/download-sql-server-management-studio-ssms)
4. [Visual Studio 2022](https://visualstudio.microsoft.com/) مع تثبيت ASP.NET and web development workload، أو استخدام .NET CLI.

## طريقة تشغيل المشروع (Getting Started)

### 1. تحميل المشروع (Clone Repository)

افتح Terminal ونفّذ الأمر التالي:

```bash
git clone https://github.com/YOUR_USERNAME/NoorGrocery.git
```

انتقل إلى مجلد المشروع:

```bash
cd NoorGrocery
```

استبدل `YOUR_USERNAME` باسم المستخدم الخاص بك على GitHub.

### 2. استعادة حزم NuGet (Restore Packages)

نفّذ الأمر التالي لاستعادة جميع الحزم المطلوبة:

```bash
dotnet restore
```

إذا لم تكن حزم Entity Framework Core موجودة في المشروع، يمكنك تثبيتها باستخدام الأوامر التالية:

```bash
dotnet add NoorGrocery.Api/NoorGrocery.csproj package Microsoft.EntityFrameworkCore.SqlServer --version 8.0.24
```

```bash
dotnet add NoorGrocery.Api/NoorGrocery.csproj package Microsoft.EntityFrameworkCore.Design --version 8.0.24
```

تثبيت أداة Entity Framework Core CLI:

```bash
dotnet tool install --global dotnet-ef --version 8.0.24
```

إذا كانت الأداة مثبتة مسبقًا:

```bash
dotnet tool update --global dotnet-ef --version 8.0.24
```

> ملاحظة: إذا كانت الحزم والأداة مثبتة بالفعل بالإصدارات المناسبة، فلا حاجة إلى إعادة تثبيتها.

### 3. إعداد SQL Server

تأكد من تشغيل خدمة SQL Server.

إذا كنت تستخدم SQL Server Express، فقد يكون اسم الخادم:

```text
localhost\SQLEXPRESS
```

اسم قاعدة البيانات المستخدمة:

```text
NoorGroceryDb
```

يمكنك التأكد من اتصال SQL Server باستخدام SSMS.

### 4. إعداد Connection String

افتح ملف:

```text
NoorGrocery.Api/appsettings.json
```

أضف أو حدّث إعدادات الاتصال بقاعدة البيانات:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=NoorGroceryDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

يستخدم هذا الاتصال Windows Authentication.

إذا كنت تستخدم SQL Server باسم مختلف، قم بتعديل قيمة `Server`.

مثال على SQL Server الافتراضي:

```text
Server=localhost;Database=NoorGroceryDb;Trusted_Connection=True;TrustServerCertificate=True;
```

تأكد من أن اسم الاتصال `DefaultConnection` مطابق للاسم المستخدم في `Program.cs`.

**تنبيه:** لا ترفع كلمات المرور أو بيانات الاتصال الحساسة إلى GitHub. استخدم User Secrets أو Environment Variables عند الحاجة.

### 5. إنشاء قاعدة البيانات (Database Migrations)

يستخدم المشروع أسلوب Code First، ويتم إنشاء وتحديث قاعدة البيانات باستخدام Entity Framework Core Migrations.

بما أن ملفات Migrations موجودة بالفعل في المشروع، يمكنك تطبيقها مباشرة.

باستخدام Visual Studio:

1. افتح ملف `NoorGrocery.sln`.
2. انتقل إلى Tools.
3. اختر NuGet Package Manager.
4. افتح Package Manager Console.
5. حدد مشروع API في Default project.
6. نفّذ الأمر التالي:

```powershell
Update-Database
```

أو باستخدام .NET CLI من المجلد الرئيسي:

```bash
dotnet ef database update --project NoorGrocery.Api/NoorGrocery.csproj --startup-project NoorGrocery.Api/NoorGrocery.csproj
```

سيقوم EF Core بتطبيق جميع الـ Migrations الموجودة وإنشاء قاعدة البيانات إذا لم تكن موجودة.

**ملاحظة:** لا تحتاج إلى إنشاء Migration جديدة عند تشغيل المشروع إذا كانت الـ Migrations المطلوبة موجودة بالفعل.

### 6. تشغيل المشروع (Run API)

لتشغيل المشروع باستخدام .NET CLI:

```bash
dotnet run --project NoorGrocery.Api/NoorGrocery.csproj
```

أو افتح المشروع في Visual Studio واجعل `NoorGrocery.Api` هو Startup Project، ثم اضغط F5 أو Ctrl + F5.

بعد تشغيل التطبيق، سيظهر عنوان URL الخاص به في Terminal.

افتح Swagger باستخدام الرابط الذي يظهر، وغالبًا يكون بالشكل التالي:

```text
https://localhost:PORT/swagger
```

استبدل `PORT` برقم المنفذ الفعلي.

## نقاط النهاية (API Endpoints)

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/Invoices` | إنشاء فاتورة جديدة |
| GET | `/api/Invoices/{id}` | استرجاع فاتورة باستخدام ID |
| GET | `/api/Invoices` | استرجاع الفواتير مع البحث وتقسيم الصفحات |

## إنشاء فاتورة (Create Invoice)

لإنشاء فاتورة جديدة، أرسل طلب POST يحتوي على اسم العميل وأصناف الفاتورة.

مثال على Request Body:

```json
{
  "customerName": "Ahmed",
  "items": [
    {
      "itemName": "Rice",
      "quantity": 2,
      "unitPrice": 500
    },
    {
      "itemName": "Milk",
      "quantity": 3,
      "unitPrice": 300
    }
  ]
}
```

يقوم الخادم بحساب جميع المبالغ تلقائيًا.

### مثال على حساب الفاتورة

| الصنف | الكمية | سعر الوحدة | الإجمالي |
|---|---:|---:|---:|
| Rice | 2 | 500 | 1,000 |
| Milk | 3 | 300 | 900 |
| **Subtotal** | | | **1,900** |

حساب الضريبة:

```text
Tax Rate = 15%

Tax Amount = 1,900 × 0.15
           = 285

Total = 1,900 + 285
      = 2,185 YER
```

لا يحتاج العميل إلى إرسال الإجمالي النهائي؛ فالخادم هو المسؤول عن جميع عمليات الحساب.

## منع تكرار الطلبات (Idempotency)

يتطلب إنشاء فاتورة جديدة إرسال ترويسة:

```http
Idempotency-Key: invoice-order-001
```

تساعد هذه الآلية على منع إنشاء فواتير مكررة عند إعادة إرسال نفس الطلب.

يجب أن يكون طول المفتاح بين 1 و100 حرف.

عند إعادة إرسال نفس طلب الفاتورة، يجب استخدام نفس قيمة `Idempotency-Key`.

## التحقق من صحة المدخلات (Input Validation)

يتحقق المشروع من صحة بيانات الفاتورة قبل حفظها.

أمثلة على المدخلات غير الصحيحة:

- عدم إرسال اسم العميل.
- إرسال فاتورة بدون أصناف.
- إدخال كمية سالبة.
- إدخال سعر وحدة غير صالح أو سالب.

في هذه الحالات، يقوم الخادم بإرجاع استجابة خطأ مناسبة دون حفظ الفاتورة.

## البحث وتقسيم الصفحات (Search & Pagination)

يدعم Endpoint الخاص باسترجاع الفواتير البحث حسب اسم العميل وتقسيم النتائج إلى صفحات.

مثال على استرجاع أول 10 فواتير:

```http
GET /api/Invoices?page=1&pageSize=10
```

مثال على البحث حسب اسم العميل:

```http
GET /api/Invoices?customerName=Ahmed&page=1&pageSize=10
```

يساعد Pagination على استرجاع البيانات على دفعات صغيرة بدلًا من استرجاع جميع الفواتير دفعة واحدة.

كما يمكن استخدام العدد الإجمالي للنتائج المطابقة لتحديد عدد الصفحات المتاحة.

## الاختبارات الآلية (Automated Tests)

يحتوي المشروع على مشروع اختبارات مستقل باستخدام xUnit.

تتحقق الاختبارات من صحة عمليات حساب الفاتورة، بما في ذلك:

- Subtotal
- Tax Amount
- Total

لتشغيل الاختبارات، نفّذ الأمر التالي من مجلد المشروع الرئيسي:

```bash
dotnet test
```

يقوم الأمر ببناء مشروع الاختبارات وتشغيل جميع الاختبارات وعرض نتائجها.

الحزم المستخدمة:

- xUnit
- Microsoft.NET.Test.Sdk
- coverlet.collector

## لقطات الشاشة (Screenshots)

توضح الصور التالية واجهة Swagger والعمليات الأساسية التي يدعمها المشروع.

### نظرة عامة على Swagger

![Swagger Overview](docs/Images/swagger-overview.jpg)

### إنشاء فاتورة (Create Invoice)

![Create Invoice](docs/Images/create-invoice.jpg)

### استرجاع الفواتير (Get Invoices)

![Get Invoices](docs/Images/get-invoices.jpg)

### التحقق من صحة المدخلات (Input Validation)

**التحقق من الكمية السالبة:**

![Negative Quantity Validation](docs/Images/get-invoices_lessthenzero.jpg)

**التحقق من اسم العميل:**

![Customer Name Validation](docs/Images/get-invoices_noName.jpg)

### البحث وتقسيم الصفحات (Search & Pagination)

![Search and Pagination](docs/Images/get-invoices_page_name.jpg)

### اختبارات الوحدات (Unit Testing)

![Unit Tests](docs/Images/unit-tests.jpg)

## ملاحظات (Notes)

- يتم إنشاء قاعدة البيانات وتحديثها باستخدام Entity Framework Core Migrations.
- تتم جميع عمليات حساب الفواتير على جانب الخادم.
- نسبة الضريبة المستخدمة هي 15%.
- العملة المستخدمة هي الريال اليمني (YER).
- يجب تضمين مجلد Migrations عند رفع المشروع إلى GitHub.
- لا تقم برفع بيانات الاتصال الحساسة أو كلمات المرور إلى المستودع.
