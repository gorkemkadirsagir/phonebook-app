# PhoneBookApp

ASP.NET Core MVC ile yazılmış, rol tabanlı yetkilendirme kullanan telefon rehberi.

![Kişi listesi](docs/ekran.png)

## Özellikler

- Kişi ekleme, düzenleme, silme ve detay görüntüleme
- Kişileri ekiplere ayırma (Aile, Arkadaşlar, İş)
- Çerez tabanlı giriş; **Admin** düzenler, **User** yalnızca görüntüler
- Sunucu tarafında form doğrulama

## Teknolojiler

C#, .NET 10, ASP.NET Core MVC, Entity Framework Core, SQL Server LocalDB, Bootstrap

## Çalıştırma

Giriş şifreleri kodda yer almaz. Önce kendi şifrelerinizi tanımlayın:

```powershell
dotnet user-secrets set "Auth:AdminPassword" "kendi-admin-sifreniz"
dotnet user-secrets set "Auth:UserPassword" "kendi-kullanici-sifreniz"
dotnet run
```

Uygulama http://localhost:5076 adresinde açılır. Kullanıcı adları `admin` ve `user` şeklindedir. Veritabanı ilk çalıştırmada oluşturulur.

Bu bir ders projesidir: kullanıcılar veritabanında değil, yapılandırmada tanımlıdır.
