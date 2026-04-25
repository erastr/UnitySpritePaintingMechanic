# Unity_SpritePainting

<img width="288" height="437" alt="TeddyBearSample" src="https://github.com/user-attachments/assets/ef44b65d-4d29-4271-a14b-f3fd041a1260" />


# 🎨 Unity GPU-Based Layered Painting System

Bu proje; Unity içerisinde katmanlı yapıda bir **GPU tabanlı boyama mekanizması** sunar. 
Geleneksel CPU tabanlı yöntemlerin aksine, boyama süreçleri shader seviyesinde yürütülerek donanım hızlandırmasından faydalanılır ve bu sayede akıcı bir kullanıcı deneyimi hedeflenir.

---

## 🌟 Öne Çıkan Özellikler
- **GPU Hızlandırmalı İşlem:** Boyama hesaplamaları ekran kartı üzerinde gerçekleştirilir; bu yaklaşım özellikle kaynak tüketimi kritik olan senaryolarda performansa katkı sağlar.
- **Katmanlı (Layered) Mimari:** Spritesheet tabanlı yapı sayesinde her görsel parça bağımsız olarak ele alınabilir.
- **Hassas Maskeleme:** Boyama işlemi sırasında fırça darbelerinin komşu katmanlara veya istenmeyen alanlara taşmasını önleyen bir maskeleme sistemi içerir.
- **Async GPU Readback:** Veri kayıt işlemleri sırasında ana iş parçacığını (Main Thread) dondurmadan asenkron veri okuma yöntemleri kullanılır.

---

## 📋 Desteklenen Platformlar
Bu sistem aşağıdaki platformlar üzerinde test edilmiş veya uyumlu olacak şekilde mimari edilmiştir:
- ✅ **Android:** Test edildi ve optimize edildi.
- ✅ **PC (Windows/Mac):** Test edildi ve sorunsuz çalışmaktadır.
- ⚠️ **WebGL & iOS:** Mimari olarak uyumlu tasarlanmış olsa da henüz bu platformlarda kapsamlı testleri gerçekleştirilmemiştir.

---

## 🛠️ Kurulum ve Hazırlık

Projenin entegrasyonu için aşağıdaki adımlar önerilir:

### 1. Sprite Ayarları
Kullanılacak olan Spritesheet veya dokuların Unity **Inspector** panelinden şu şekilde yapılandırılması gerekir:
- **Mesh Type:** `Full Rect`
- **Read/Write:** `Enabled`

### 2. Sahne Kurulumu
- Boyanacak her katman için sahneye bir **SpriteRenderer** ekleyin.
- Görsel derinliği yönetmek adına **Sorting Order** değerlerini düzenleyin.
- Her katmana `PaintablePart.cs` scriptini ve ilgili bir **Collider2D** bileşenini tanımlayın.

### 3. Yönetim Birimleri
- Sahneye `PaintManager.cs` ve `PainterInput.cs` bileşenlerini içeren bir GameObject ekleyin.
- **PaintManager** üzerinden fırça boyutu, rengi ve boyanması istenmeyen "yasaklı renk" (forbidden color) eşiklerini belirleyin.

---

## 🏗️ Teknik Çalışma Mantığı
Sistem, kullanıcı girdilerini (`PainterInput`) alarak ilgili koordinatları `PaintablePart` üzerinden shader birimine iletir. Shader, gelen veriyi `RenderTexture` üzerinde anlık olarak işler. Katmanlı yapı sayesinde her bir sprite kendi UV koordinat alanında değerlendirilir, böylece boyama işlemi sadece hedeflenen alanla sınırlı kalır.

---


## 📝 Önemli Not ve Geri Bildirim
Bu proje, boyama mekaniğinin **GPU üzerinde koşturulması** hedeflenerek hazırlanmış teknik bir çalışmadır. Temel amaç, işlemlerin yükünü CPU'dan GPU'ya kaydırarak shader tabanlı bir çözüm üretmekti.
Mekanik şu anki haliyle stabil çalışsa da, performans açısından gidilebilecek farklı optimizasyon yolları veya daha verimli yaklaşımlar olabilir.

