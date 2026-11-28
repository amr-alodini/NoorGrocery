# Noor Grocery API 🧾

RESTful Web API لإدارة فواتير بقالة النور، تم تطويره باستخدام **ASP.NET Core 8** و**Entity Framework Core** و**SQL Server**.

يتيح المشروع إنشاء الفواتير واسترجاعها والبحث عنها حسب اسم العميل، بالإضافة إلى دعم تقسيم الصفحات (Pagination).

تتم جميع عمليات حساب الفواتير والتحقق من صحة المدخلات على جانب الخادم (Server-Side).

---

## 📌 Features | المميزات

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

## 🛠️ Technologies | التقنيات المستخدمة

- C#
- ASP.NET Core Web API
- .NET 8
- Entity Framework Core
- SQL Server
- Code First Migrations
- xUnit
- Swagger / OpenAPI

## 📂 Project Structure | هيكل المشروع

```text
NoorGrocery/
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

## ⚙️ Requirements | متطلبات التشغيل

قبل تشغيل المشروع، تأكد من تثبيت الأدوات التالية:

1. [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
2. [SQL Server Express](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) أو أي إصدار آخر من SQL Server.
3. [SQL Server Management Studio (SSMS)](https://learn.microsoft.com/en-us/ssms/download-sql-server-management-studio-ssms)
4. [Visual Studio 2022](https://visualstudio.microsoft.com/) مع تثبيت ASP.NET and web development workload، أو استخدام .NET CLI.

## 🚀 Getting Started | طريقة تشغيل المشروع

### 1. Clone Repository | تحميل المشروع

افتح Terminal ونفّذ الأمر التالي:

```bash
git clone https://github.com/amr-alodini/NoorGrocery.git
```

انتقل إلى مجلد المشروع:

```bash
cd NoorGrocery
```

### 2. Restore NuGet Packages | استعادة الحزم

> **ملاحظة لمستخدمي الإنترنت في اليمن:** قد تحتاج إلى تشغيل VPN للوصول إلى خادم NuGet، وذلك حسب مزود خدمة الإنترنت.

جميع الحزم المطلوبة مضافة مسبقًا إلى المشروع، لذا يكفي تنفيذ الأمر التالي:

```bash
dotnet restore
```

### 3. Configure SQL Server | إعداد قاعدة البيانات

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

### 4. Configure Connection String | إعداد الاتصال

افتح الملف:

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

### 5. Database Migrations | إنشاء قاعدة البيانات

يستخدم المشروع أسلوب Code First، ويتم إنشاء وتحديث قاعدة البيانات باستخدام Entity Framework Core Migrations.

بما أن ملفات Migrations موجودة بالفعل في المشروع، يمكنك تطبيقها مباشرة.

**باستخدام Visual Studio:**

1. افتح ملف `NoorGrocery.sln`.
2. انتقل إلى Tools.
3. اختر NuGet Package Manager.
4. افتح Package Manager Console.
5. حدد مشروع API في Default project.
6. نفّذ الأمر التالي:

```powershell
Update-Database
```

سيقوم EF Core بتطبيق جميع الـ Migrations الموجودة وإنشاء قاعدة البيانات إذا لم تكن موجودة.

### 6. Run API | تشغيل المشروع

**باستخدام Visual Studio 2022:**

افتح ملف `NoorGrocery.sln`، وتأكد أن `NoorGrocery.Api` هو Startup Project، ثم اضغط `F5` أو `Ctrl + F5`.

سيعمل المشروع ويفتح Swagger تلقائيًا في المتصفح.

**باستخدام .NET CLI:**

نفّذ الأمر التالي من المجلد الرئيسي:

```bash
dotnet run --project NoorGrocery.Api/NoorGrocery.csproj
```

بعد التشغيل، سيظهر في Terminal عنوان مثل:

```text
Now listening on: https://localhost:XXXX
```

انسخ الرابط وأضف `/swagger` في نهايته:

```text
https://localhost:XXXX/swagger
```

---

## 📡 API Endpoints | نقاط النهاية

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/Invoices` | إنشاء فاتورة جديدة |
| GET | `/api/Invoices/{id}` | استرجاع فاتورة باستخدام ID |
| GET | `/api/Invoices` | استرجاع الفواتير مع البحث وتقسيم الصفحات |

## 🧾 API Usage | استخدام الواجهة البرمجية

### 1. Swagger Overview | نظرة عامة

واجهة Swagger التي تتيح استعراض وتجربة نقاط النهاية (API Endpoints).

![Swagger Overview](docs/Images/swagger-overview.jpg)

### 2. Create Invoice | إنشاء فاتورة

لإنشاء فاتورة جديدة، أرسل طلب POST يحتوي على اسم العميل وأصناف الفاتورة.

**Request Body:**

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

![Create Invoice](docs/Images/create-invoice.jpg)

### 3. Invoice Calculation | حساب الفاتورة

مثال على حساب فاتورة تحتوي على صنفين:

| Item | Quantity | Unit Price | Total |
|---|---:|---:|---:|
| Rice | 2 | 500 | 1,000 |
| Milk | 3 | 300 | 900 |
| **Subtotal** | | | **1,900** |

**Tax Calculation:**

```text
Tax Rate = 15%

Tax Amount = 1,900 × 0.15
           = 285

Total = 1,900 + 285
      = 2,185 YER
```

لا يحتاج العميل إلى إرسال الإجمالي النهائي؛ فالخادم هو المسؤول عن جميع عمليات الحساب.

### 4. Get Invoices | استرجاع الفواتير

يمكن استرجاع الفواتير المخزنة في قاعدة البيانات باستخدام GET Request.

![Get Invoices](docs/Images/get-invoices.jpg)

### 5. Idempotency | منع تكرار الطلبات

يتطلب إنشاء فاتورة جديدة إرسال ترويسة:

```http
Idempotency-Key: invoice-order-001
```

تساعد هذه الآلية على منع إنشاء فواتير مكررة عند إعادة إرسال نفس الطلب.

يجب أن يكون طول المفتاح بين 1 و100 حرف.

عند إعادة إرسال نفس طلب الفاتورة، يجب استخدام نفس قيمة `Idempotency-Key`.

### 6. Input Validation | التحقق من صحة المدخلات

يتحقق المشروع من صحة بيانات الفاتورة قبل حفظها.

أمثلة على المدخلات غير الصحيحة:

- عدم إرسال اسم العميل.
- إرسال فاتورة بدون أصناف.
- إدخال كمية سالبة.
- إدخال سعر وحدة غير صالح أو سالب.

**Negative Quantity Validation:**

![Negative Quantity Validation](docs/Images/get-invoices_lessthenzero.jpg)

**Customer Name Validation:**

![Customer Name Validation](docs/Images/get-invoices_noName.jpg)

في هذه الحالات، يقوم الخادم بإرجاع استجابة خطأ مناسبة دون حفظ الفاتورة.

### 7. Search & Pagination | البحث وتقسيم الصفحات

يدعم Endpoint الخاص باسترجاع الفواتير البحث حسب اسم العميل وتقسيم النتائج إلى صفحات.

**استرجاع أول 10 فواتير:**

```http
GET /api/Invoices?page=1&pageSize=10
```

**البحث حسب اسم العميل:**

```http
GET /api/Invoices?customerName=Ahmed&page=1&pageSize=10
```

يساعد Pagination على استرجاع البيانات على دفعات صغيرة بدلًا من استرجاع جميع الفواتير دفعة واحدة.

كما يمكن استخدام العدد الإجمالي للنتائج المطابقة لتحديد عدد الصفحات المتاحة.

![Search and Pagination](docs/Images/get-invoices_page_name.jpg)

## 🧪 Automated Tests | الاختبارات الآلية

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

**Testing Packages:**

- xUnit
- Microsoft.NET.Test.Sdk
- coverlet.collector

![Unit Tests](docs/Images/unit-tests.jpg)
