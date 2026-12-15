<img width="2560" height="1370" alt="Ekran görüntüsü 2026-12-15 212718" src="https://github.com/user-attachments/assets/5e1ddf7c-80ce-402e-a808-de45c35fcdc7" /><img width="2560" height="1370" alt="Ekran görüntüsü 2026-12-15 212718" src="https://github.com/user-attachments/assets/6fdb1e63-f002-4fbf-b9fd-aa50b3d53f64" /># VeloMail

ASP.NET Core MVC ve ASP.NET Core Identity ile geliştirilmiş, veritabanı destekli kurumsal e-posta yönetim paneli. Doğrulama kodlu kayıt ve şifre sıfırlama süreçlerinden çoklu posta kutusu yönetimine, satır içi yanıt/iletme formlarından kişisel etiketlemeye kadar tüm süreçler tek bir split-view arayüz üzerinden yönetilir.

## 🚀 Kullanılan Teknolojiler

- **Backend:** ASP.NET Core MVC, Entity Framework Core (Code First), ASP.NET Core Identity
- **Veritabanı:** MSSQL
- **E-posta Altyapısı:** MailKit & MimeKit (SMTP / StartTLS, inline CSS HTML şablonları)
- **Frontend:** Bootstrap 5.3, Bootstrap Icons, Inter (font), Modüler CSS, Vanilla JavaScript
- **Mimari & Güvenlik:** ViewComponent tabanlı yerleşim yapısı, `WebEncoders` ile URL-güvenli token yönetimi, `RandomNumberGenerator` ile 6 haneli tek kullanımlık doğrulama kodu, kullanıcı bazlı soft-delete (`MessageUserStates`)

---

## 🔐 Kimlik Doğrulama & Hesap Güvenliği

Kullanıcı kayıt, doğrulama ve erişim kurtarma adımlarını kapsayan özel kimlik doğrulama arayüzü.

**Öne çıkan özellikler:**
- **Doğrulama Kodlu Kayıt:** Kayıt sonrası üretilen 6 haneli ve 3 dakika geçerli doğrulama kodu HTML e-posta şablonu ile iletilir; geri sayım sayacı ve yeniden gönderim koruması bulunur
- **Güvenli Giriş & Hesap Kilitleme:** "Beni hatırla" desteği ve art arda hatalı giriş denemelerinde otomatik geçici hesap kilitleme (`lockoutOnFailure`)
- **Şifre Sıfırlama Akışı:** E-posta adresine gönderilen tek kullanımlık şifreli sıfırlama bağlantısı üzerinden yeni şifre belirleme

**Giriş Ekranı**
<img width="2560" height="1370" alt="auth-1" src="" />

**Kayıt & Doğrulama Kodu**
<img width="2560" height="1370" alt="auth-2" src="" />

**Şifremi Unuttum & Şifre Sıfırlama**
<img width="2560" height="1370" alt="auth-3" src="" />

---

## 📬 E-posta Yönetim Paneli (Workspace)

Sol tarafta mesaj listesi, sağ tarafta okuma ve satır içi düzenleme alanı sunan split-view e-posta çalışma alanı.

**Öne çıkan özellikler:**
- **Çoklu Kutu Mimarisi:** Gelen Kutusu (`Inbox`), Gönderilenler (`Sendbox`), Taslaklar (`Draftbox`), Yıldızlı Mesajlar (`Starredbox`) ve Çöp Kutusu (`Trashbox`)
- **Satır İçi (Inline) İşlemler:** Sayfa değiştirmeden mesaj detayında hızlı yanıtlama, iletme ve taslak düzenleme
- **Gelişmiş Filtreleme & Toplu Seçim:** Okunmamış, yıldızlı, ekli veya alıcı durumuna göre sekme filtreleme, arama ve toplu işlem çubuğu (`mailbox-selection.js`)
- **Kişisel Etiketler & Kategoriler:** Kullanıcıya özel renkli etiket oluşturma, mesajları etiketleme ve yetkili kullanıcılar için kategori yönetimi
- **Canlı Bildirimler & Responsive Yerleşim:** Navbar üzerinde okunmamış mesaj bildirim menüsü, masaüstünde daraltılabilir (mini-rail) ve mobilde çekmece (off-canvas) destekli sidebar, özel toast bildirimleri

**Gelen Kutusu & Split-View**
<img width="2560" height="1370" alt="Ekran görüntüsü 2026-12-15 212621" src="https://github.com/user-attachments/assets/67d005a9-9fe3-496a-8af6-5042f094527b" />


**Gönderilenler**
<img width="2560" height="1370" alt="Ekran görüntüsü 2026-12-15 212816" src="https://github.com/user-attachments/assets/258bb184-0275-4b23-8109-d85852466a6f" />


**Taslaklar & Satır İçi Düzenleyici**
<img width="2560" height="1370" alt="Ekran görüntüsü 2026-12-15 212822" src="https://github.com/user-attachments/assets/205db7be-6656-425b-9e48-11fe45fabd47" />


**Yıldızlı Mesajlar**
<img width="2560" height="1370" alt="Ekran görüntüsü 2026-12-15 212838" src="https://github.com/user-attachments/assets/bb294e4d-f7f5-428e-a17c-ae1f0f919ecd" />

**Çöp Kutusu**
<img width="2560" height="1370" alt="Ekran görüntüsü 2026-12-15 212843" src="https://github.com/user-attachments/assets/1a3f132c-a438-4fb6-8bcd-259b03f5b87d" />


**Etiketler & Kategoriler**
<img width="2560" height="1370" alt="Ekran görüntüsü 2026-12-15 212846" src="https://github.com/user-attachments/assets/b153b62e-20af-4984-804d-256451b5b809" />


**Profil**
<img width="2560" height="1370" alt="Ekran görüntüsü 2026-12-15 212853" src="https://github.com/user-attachments/assets/9f44bd1a-5978-4ed9-b2af-18e442968bb0" />

---

## 📬 İletişim

Sorularınız veya geri bildirimleriniz için aşağıdaki kanallardan ulaşabilirsiniz.

[![LinkedIn](https://img.shields.io/badge/LinkedIn-0A66C2?style=for-the-badge&logo=linkedin&logoColor=white)](https://www.linkedin.com/in/berkaypehllivan)
[![Gmail](https://img.shields.io/badge/Gmail-D14836?style=for-the-badge&logo=gmail&logoColor=white)](mailto:berkaypehlivan75@gmail.com)
