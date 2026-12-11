# SRMS API — Smart Restaurant Management System

الواجهة الخلفية لنظام إدارة المطاعم الذكي. يوفر المستودع تطبيق ASP.NET Core API مقسّمًا إلى طبقات، ويستخدم SQL Server وEntity Framework Core. المشروع قيد التطوير.

الواجهة الأمامية موجودة في مستودع [SRMS-Frontend](https://github.com/Abdalluh11/SRMS-Frontend).

## الوظائف ومجالات العمل

يحتوي الكود على نماذج ووحدات API لمجالات منها:

- تسجيل الدخول والمستخدمون والأدوار والصلاحيات.
- الموظفون والأقسام والعملاء والموردون.
- المنتجات وأحجامها والمخزون ووحدات القياس.
- المطابخ وأقسامها والطلبات ونقاط البيع وطرق الدفع.
- البنوك وبعض عمليات رفع الملفات.

تختلف درجة اكتمال هذه الوحدات. مسارات الطلبات ما تزال قيد العمل، ولا ينبغي اعتبار كل كيان أو مجلد ميزة مكتملة.

## البنية

يتكوّن الحل `SRMS.Api/SRMS.Api.sln` من المشاريع التالية:

- `SRMS.Api`: تشغيل التطبيق، المتحكمات، وSignalR Hub.
- `SRMS.Core`: حالات الاستخدام وعمليات CQRS وMediatR والتحقق من البيانات.
- `SRMS.Data`: الكيانات وواجهات البيانات وDTOs.
- `SRMS.Infrustructure`: سياق EF Core والمستودعات والترحيلات وتهيئة البيانات.
- `SRMS.Service`: خدمات التطبيق ومصادقة المستخدمين.

## التقنيات

- C# وASP.NET Core على .NET 9.
- Entity Framework Core وSQL Server.
- ASP.NET Identity وJWT Bearer.
- MediatR وAutofac وAutoMapper وFluentValidation.
- SignalR وSwagger/OpenAPI.

## التشغيل المحلي

تحتاج إلى .NET 9 SDK وSQL Server تجريبي معزول.

1. أعدّ قاعدة بيانات تطوير، واضبط سلسلة الاتصال محليًا عبر User Secrets أو متغير البيئة `ConnectionStrings__DefaultConnection`. لا تحفظ كلمات المرور أو مفاتيح الاتصال في Git.
2. استعد الحزم وابنِ الحل من جذر المستودع:

   ```bash
   dotnet restore SRMS.Api/SRMS.Api.sln
   dotnet build SRMS.Api/SRMS.Api.sln
   ```

3. شغّل التطبيق باستخدام ملف الإعداد المحلي المناسب:

   ```bash
   dotnet run --project SRMS.Api/SRMS.Api.csproj
   ```

في إعداد التطوير المحلي، يوفّر التطبيق Swagger عادةً على `http://localhost:5172/swagger`.

> يستدعي التطبيق `UserSeeder` عند بدء التشغيل. استخدم قاعدة بيانات تطوير منفصلة؛ لا توجه التطبيق إلى قاعدة إنتاج أو قاعدة مشتركة أثناء التجربة.

## حالة التطوير

المشروع غير جاهز للإنتاج حاليًا. في `Program.cs`، تسجيل المتحكمات مرتبط ببيئة التطوير، واستدعاءا `UseAuthentication` و`UseAuthorization` معلّقان. كما أن متحكمي `OrdersController` و`MenuOrderController` غير مفعّلين في الحالة الحالية. يلزم إكمال هذه الإعدادات واختبار تدفقات API قبل النشر.

لا يتضمن الحل حاليًا مشروع اختبارات آلية مستقلًا. لم تُتحقق عملية البناء أو التشغيل ضمن إعداد هذا الملف.

## English summary

SRMS API is a layered ASP.NET Core 9 backend for a restaurant-management system. It uses EF Core with SQL Server, ASP.NET Identity, MediatR, and SignalR. The project is under development; order endpoints and parts of the authentication and production pipeline still need completion and testing.
