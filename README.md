# ⛽ C# ile Nesne Yönelimli Akaryakıt İstasyonu Otomasyonu

Bu proje, temel Nesne Yönelimli Programlama (OOP) prensipleri kullanılarak geliştirilmiş bir akaryakıt istasyonu yönetim ve satış simülasyonu yazılımıdır. Proje; depo stok takibi, anlık fiyatlandırma ve satış süreçlerini merkezi bir mimari üzerinden yönetmek amacıyla tasarlanmıştır.

---

## 🚀 Projenin Amacı ve Temel Özellikleri

İstasyon yönetimindeki karmaşık süreçleri nesne tabanlı bir yapıda simüle etmek amacıyla geliştirilen bu sistem şu modülleri içerir:
* **Depo Yakıt Seviyesi Takibi:** İstasyondaki depoların güncel yakıt miktarlarını izler ve kritik seviye uyarıları üretir.
* **Dinamik Fiyatlandırma:** Yakıt türlerine göre litre fiyatlarının yönetimini sağlar.
* **Satış Simülasyonu:** Müşteri araçlarına yapılan yakıt dolum süreçlerini ve ödenecek tutarları hesaplar.

---

## 🛠️ Kullanılan Teknolojiler ve Mimari

* **Dil:** C# (.NET)
* **Yaklaşım:** Nesne Yönelimli Programlama (OOP)
* **Arayüz Tipi:** [Windows Forms App / Console Application - Hangisini kullandıysan buraya yaz]

### 💡 Uygulanan OOP Prensipleri

Projenin sürdürülebilir, genişletilebilir ve temiz bir kod mimarisine sahip olması için şu temel prensipler aktif olarak kullanılmıştır:

1. **Kapsülleme (Encapsulation):** Depolardaki yakıt miktarı, kasa bakiyesi gibi kritik veriler dışarıdan doğrudan müdahaleye kapatılmıştır. Bu verilere erişim ve güncelleme işlemleri sadece güvenli metotlar (get/set) üzerinden kontrollü bir şekilde gerçekleştirilir.
2. **Kalıtım (Inheritance):** Farklı yakıt türleri (Benzin, Dizel, LPG vb.) için ortak özellikleri barındıran temel bir `Yakit` sınıfı oluşturulmuş, alt yakıt sınıfları bu sınıftan miras alarak kod tekrarını önlemiştir.

---

## 💻 Kurulum ve Çalıştırma

Projeyi yerel bilgisayarınızda çalıştırmak için aşağıdaki adımları takip edebilirsiniz:

1. Bu depoyu klonlayın veya ZIP olarak indirin:
   ```bash
(https://github.com/kyedm/akaryak-t-projesi/tree/master/akaryak%C4%B1t%20projesi)
