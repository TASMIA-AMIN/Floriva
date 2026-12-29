# Floriva Member 2 — API + MVC (20টি Plant Demo Catalogue)

এই solution-এ ৪টি project আছে:

- **FlorivaAPI** — REST API: Products, Categories, Reviews, Inventory
- **FlorivaMVC** — Website UI: Home, Plant Collection, Plant Details, Categories, Inventory, Stock History, Report, Reviews
- **FlorivaBusinessLogic** — Service, Repository ও DTO
- **FlorivaDataAccess** — Entity Model, DbContext ও EF Core Migration

## ১. কী কী তৈরি আছে

- ২০টি আলাদা plant product এবং প্রতিটির জন্য আলাদা JPG ছবি
- ৫টি category: Indoor Plants, Flowering Plants, Succulents, Herbs, Fruit Plants
- প্রতিটি plant-এর বর্ণনা ও care instruction
- Demo nursery, demo customer, opening inventory ও stock-in history
- প্রতিটি plant-এর জন্য একটি sample review
- Product CRUD, image upload, approve/reject, category CRUD, review CRUD
- Inventory list, low-stock report, stock-in/stock-out/adjustment এবং transaction history
- API ও MVC আলাদা port-এ চলে এবং MVC HttpClient দিয়ে API call করে

## ২. দরকারি software

- Visual Studio 2022-এর এমন version যাতে **.NET 10 SDK** support করে
- SQL Server Express (`.\SQLEXPRESS`)
- NuGet restore-এর জন্য internet connection (প্রথমবার)

## ৩. ZIP Extract করে solution খোলা

1. ZIP-এর উপর Right click → **Extract All**।
2. Extract করা `FlorivaMember2` folder খুলুন।
3. `FlorivaMember2.sln` double-click করে Visual Studio-তে খুলুন।
4. Solution Explorer-এ চারটি project দেখা উচিত।
5. Solution-এর উপর Right click → **Restore NuGet Packages**।
6. Build → **Rebuild Solution**।

## ৪. Database তৈরি (গুরুত্বপূর্ণ)

এই package default-এ আলাদা clean database ব্যবহার করে: **FlorivaMember2CleanDb**। আগের database-এ `CK_Reviews_ExactlyOneTarget` নামে constraint থাকলেও নতুন database-এ duplicate-name error হবে না। পুরোনো database মুছে ফেলার দরকার নেই।

Visual Studio → Tools → NuGet Package Manager → Package Manager Console খুলুন।

Package Manager Console-এর **Default project** নির্বাচন করুন: `FlorivaDataAccess`.

তারপর চালান:

```powershell
Update-Database -Project FlorivaDataAccess -StartupProject FlorivaAPI
```

প্রথমে Solution Rebuild করুন, তারপর নিচের দুইটি command একটি একটি করে চালান:

```powershell
Add-Migration InitialDb -Project FlorivaDataAccess -StartupProject FlorivaAPI
Update-Database -Project FlorivaDataAccess -StartupProject FlorivaAPI
```

যদি `Update-Database` সফল হয়, SQL Server Object Explorer-এ `FlorivaMember2CleanDb` database তৈরি হবে।

## ৫. দুইটি project একসঙ্গে Run

1. Solution-এর উপর Right click → **Properties**।
2. **Startup Project** নির্বাচন করুন।
3. **Multiple startup projects** নির্বাচন করুন।
4. নিচের Action ঠিক করুন:

| Project | Action |
|---|---|
| FlorivaAPI | Start |
| FlorivaMVC | Start |
| FlorivaBusinessLogic | None |
| FlorivaDataAccess | None |

5. Apply → OK।
6. Visual Studio-তে F5 চাপুন।

## ৬. Browser address

- **MVC Website:** https://localhost:7002
- **API root:** https://localhost:7001
- **Products API:** https://localhost:7001/api/products
- **Categories API:** https://localhost:7001/api/categories
- **Reviews API:** https://localhost:7001/api/reviews
- **Inventory API:** https://localhost:7001/api/inventory
- **Low stock API:** https://localhost:7001/api/inventory/low-stock
- **Stock transactions API:** https://localhost:7001/api/inventory/transactions

MVC website-এ navigation menu থেকে Products, Categories, Inventory, Stock history, Report ও Reviews খুলুন। Plant card-এর **Details** button থেকে description ও care guide দেখুন।

## ৭. ২০টি Plant কোথায়

`FlorivaAPI/DataSeeder.cs`-এ ২০টি demo plant-এর data আছে। ছবি আছে:

`FlorivaMVC/wwwroot/images/plants/`

প্রথমবার API start হলে `SeedSampleData` true থাকায় database migration সম্পন্ন হওয়ার পর seeder category, demo nursery/customer, ২০টি plant, stock এবং review যোগ করে। একই database-এ API আবার চালালে duplicate product তৈরি না করে আগের demo product update করে।

## ৮. যদি সমস্যা হয়

- **MVC খুলছে কিন্তু product list ফাঁকা:** API project চলছে কি না দেখুন; `https://localhost:7001/api/products` খুলে JSON আসে কি না পরীক্ষা করুন।
- **Database error:** Section ৪ অনুযায়ী migration তৈরি করে Package Manager Console-এ `Update-Database -Project FlorivaDataAccess -StartupProject FlorivaAPI` চালান।
- **HTTPS certificate warning:** Visual Studio-তে API এবং MVC project দুটোই Development profile দিয়ে চালান; browser-এ localhost development certificate trust করুন।
- **Port already in use:** অন্য Visual Studio run বন্ধ করে আবার F5 দিন।
- **NuGet restore/build error:** Visual Studio-র Output → Build এবং Error List-এর সম্পূর্ণ error দেখুন।

> Note: এই archive-এ source ও assets staticভাবে পরীক্ষা করা হয়েছে। এই execution environment-এ .NET SDK নেই, তাই এখানে Visual Studio/SQL Server-এর বিরুদ্ধে প্রকৃত `dotnet build` বা runtime test চালানো সম্ভব হয়নি। আপনার PC-তে প্রথমবার চালানোর পর কোনো error এলে সম্পূর্ণ error text বা screenshot দিন।
