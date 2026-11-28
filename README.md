# Noor Grocery API 🧾

واجهة برمجية (RESTful Web API) لإدارة فواتير بقالة النور، تم تطويرها باستخدام **ASP.NET Core 8** و**Entity Framework Core** و**SQL Server**.

يتيح المشروع إنشاء الفواتير واسترجاعها والبحث عنها حسب اسم العميل، بالإضافة إلى دعم تقسيم الصفحات (Pagination).

تتم جميع عمليات حساب الفواتير والتحقق من صحة المدخلات على جانب الخادم (Server-Side).

---

## 📌 المميزات (Features)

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

## 🛠️ التقنيات المستخدمة (Technologies)

- C#
- ASP.NET Core Web API
- .NET 8
- Entity Framework Core
- SQL Server
- Code First Migrations
- xUnit
- Swagger / OpenAPI

## 📂 هيكل المشروع (Project Structure)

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

## ⚙️ متطلبات التشغيل (Requirements)

قبل تشغيل المشروع، تأكد من تثبيت الأدوات التالية:

1. [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
2. [SQL Server Express](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) أو أي إصدار آخر من SQL Server.
3. [SQL Server Management Studio (SSMS)](https://learn.microsoft.com/en-us/ssms/download-sql-server-management-studio-ssms)
4. [Visual Studio 2022](https://visualstudio.microsoft.com/) مع تثبيت **ASP.NET and web development workload**.

---

## 🚀 طريقة تشغيل المشروع (Getting Started)

### 1. تحميل المشروع (Clone Repository)

افتح صفحة المشروع على GitHub:

[Noor Grocery API - GitHub Repository](https://github.com/amr-alodini/NoorGrocery)

اضغط على زر **Code** ثم اختر **Download ZIP**.

بعد تحميل المشروع، قم بفك ضغط الملف في المكان المناسب على جهازك.

### 2. فتح المشروع باستخدام Visual Studio

1. افتح مجلد المشروع بعد فك الضغط.
2. ابحث عن الملف `NoorGrocery.sln`.
3. افتح الملف باستخدام Visual Studio 2022.
4. انتظر حتى ينتهي Visual Studio من تحميل المشروع.

### 3. استعادة حزم NuGet (Restore Packages)

بعد فتح المشروع باستخدام Visual Studio:

1. من القائمة العلوية اختر **Tools**.
2. اختر **NuGet Package Manager**.
3. اضغط على **Manage NuGet Packages for Solution**.
4. تأكد من استعادة الحزم المطلوبة للمشروع.

يمكنك أيضًا الضغط بزر الفأرة الأيمن على Solution واختيار **Restore NuGet Packages**.

> **ملاحظة لمستخدمي الإنترنت في اليمن:** قد تحتاج إلى تشغيل VPN للوصول إلى خادم NuGet، وذلك حسب مزود خدمة الإنترنت.

### 4. إعداد SQL Server

تأكد من تثبيت وتشغيل SQL Server.

إذا كنت تستخدم SQL Server Express، فقد يكون اسم الخادم:

```text
localhost\SQLEXPRESS
```

اسم قاعدة البيانات المستخدمة:

```text
NoorGroceryDb
```

يمكنك التأكد من اتصال SQL Server باستخدام SQL Server Management Studio (SSMS).

### 5. إعداد Connection String

من داخل Solution Explorer، افتح الملف:

```text
NoorGrocery.Api/appsettings.json
```

تأكد من وجود إعدادات الاتصال التالية:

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

### 6. إنشاء قاعدة البيانات (Database Migrations)

يستخدم المشروع أسلوب Code First، ويتم إنشاء وتحديث قاعدة البيانات باستخدام Entity Framework Core Migrations.

بما أن ملفات Migrations موجودة بالفعل في المشروع، يمكنك تطبيقها مباشرة.

اتبع الخطوات التالية باستخدام Visual Studio:

1. من القائمة العلوية اختر **Tools**.
2. اختر **NuGet Package Manager**.
3. افتح **Package Manager Console**.
4. من القائمة المنسدلة **Default project** حدد مشروع `NoorGrocery.Api`.
5. تأكد أن المشروع الصحيح محدد.
6. نفّذ الأمر التالي:

```powershell
Update-Database
```

سيقوم Entity Framework Core بتطبيق جميع الـ Migrations الموجودة وإنشاء قاعدة البيانات إذا لم تكن موجودة.

### 7. تشغيل المشروع (Run API)

لتشغيل المشروع باستخدام Visual Studio 2022:

1. من **Solution Explorer** اضغط بزر الفأرة الأيمن على مشروع `NoorGrocery.Api`.
2. اختر **Set as Startup Project**.
3. تأكد أن المشروع أصبح مشروع التشغيل الرئيسي.
4. اضغط `F5` أو `Ctrl + F5` لتشغيل المشروع.

بعد التشغيل، سيتم فتح Swagger تلقائيًا في المتصفح، ويمكنك من خلاله تجربة جميع نقاط النهاية (API Endpoints).

---

## 📡 نقاط النهاية (API Endpoints)

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/Invoices` | إنشاء فاتورة جديدة |
| GET | `/api/Invoices/{id}` | استرجاع فاتورة باستخدام ID |
| GET | `/api/Invoices` | استرجاع الفواتير مع البحث وتقسيم الصفحات |

## 🧾 استخدام الواجهة البرمجية (API Usage)

### 1. نظرة عامة على Swagger

واجهة Swagger التي تتيح استعراض وتجربة نقاط النهاية (API Endpoints).

![Swagger Overview](docs/Images/swagger-overview.jpg)

### 2. إنشاء فاتورة (Create Invoice)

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

### 3. حساب الفاتورة (Invoice Calculation)

مثال على حساب فاتورة تحتوي على صنفين:

| الصنف | الكمية | سعر الوحدة | الإجمالي |
|---|---:|---:|---:|
| Rice | 2 | 500 | 1,000 |
| Milk | 3 | 300 | 900 |
| **Subtotal** | | | **1,900** |

**حساب الضريبة:**

```text
Tax Rate = 15%

Tax Amount = 1,900 × 0.15
           = 285

Total = 1,900 + 285
      = 2,185 YER
```

لا يحتاج العميل إلى إرسال الإجمالي النهائي؛ فالخادم هو المسؤول عن جميع عمليات الحساب.

### 4. استرجاع الفواتير (Get Invoices)

يمكن استرجاع الفواتير المخزنة في قاعدة البيانات باستخدام GET Request.

![Get Invoices](docs/Images/get-invoices.jpg)

### 5. منع تكرار الطلبات (Idempotency)

يتطلب إنشاء فاتورة جديدة إرسال ترويسة:

```http
Idempotency-Key: invoice-order-001
```

تساعد هذه الآلية على منع إنشاء فواتير مكررة عند إعادة إرسال نفس الطلب.

يجب أن يكون طول المفتاح بين 1 و100 حرف.

عند إعادة إرسال نفس طلب الفاتورة، يجب استخدام نفس قيمة `Idempotency-Key`.

### 6. التحقق من صحة المدخلات (Input Validation)

يتحقق المشروع من صحة بيانات الفاتورة قبل حفظها.

أمثلة على المدخلات غير الصحيحة:

- عدم إرسال اسم العميل.
- إرسال فاتورة بدون أصناف.
- إدخال كمية سالبة.
- إدخال سعر وحدة غير صالح أو سالب.

**التحقق من الكمية السالبة:**

![Negative Quantity Validation](docs/Images/get-invoices_lessthenzero.jpg)

**التحقق من اسم العميل:**

![Customer Name Validation](docs/Images/get-invoices_noName.jpg)

في هذه الحالات، يقوم الخادم بإرجاع استجابة خطأ مناسبة دون حفظ الفاتورة.

### 7. البحث وتقسيم الصفحات (Search & Pagination)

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

---

## 🧪 الاختبارات الآلية (Automated Tests)

يحتوي المشروع على مشروع اختبارات مستقل باستخدام xUnit.

تتحقق الاختبارات من صحة عمليات حساب الفاتورة، بما في ذلك:

- Subtotal
- Tax Amount
- Total

لتشغيل الاختبارات باستخدام Visual Studio:

1. افتح Solution Explorer.
2. من القائمة العلوية اختر **Test**.
3. اضغط على **Run All Tests**.
4. ستظهر نتائج الاختبارات في نافذة **Test Explorer**.

**الحزم المستخدمة:**

- xUnit
- Microsoft.NET.Test.Sdk
- coverlet.collector

![Unit Tests](docs/Images/unit-tests.jpg)

---
