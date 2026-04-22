# 🧬 Game of Life (C# Windows Forms)

Bu loyiha **Conway's Game of Life** algoritmini C# Windows Forms yordamida vizual tarzda amalga oshiradi.
O‘yin — bu hujayralar (cells) asosida ishlaydigan **sun’iy hayot simulyatsiyasi**.

---

## 📸 Preview

![Game Preview](preview.png)

---

## 🚀 Xususiyatlar

* 🟩 Interaktiv grid (kataklarni bosib yoqish/o‘chirish)
* ▶️ Start / ⏸ Stop tugmalari
* 🎲 Random generatsiya
* 🔄 Real-time yangilanish (Timer orqali)
* 🧠 Conway qoidalari asosida ishlash

---

## 🧠 Qoidalar (Game Rules)

Har bir hujayra 8 ta qo‘shniga ega:

1. 🟥 Tirik hujayra:

   * 2 yoki 3 qo‘shni → yashaydi
   * <2 → o‘ladi (underpopulation)
   * > 3 → o‘ladi (overpopulation)

2. ⬜ O‘lik hujayra:

   * aynan 3 qo‘shni → tiriladi (reproduction)

---

## 🛠 Texnologiyalar

* C#
* Windows Forms
* .NET

---

## ▶️ Ishga tushirish

1. Repository’ni clone qiling:

```bash
git clone https://github.com/USERNAME/GameOfLife.git
```

2. Visual Studio’da oching

3. Run qiling (F5)

---

## 🎮 Qanday ishlatiladi

* Katak ustiga bosib hujayrani yoqing/o‘chiring
* **Start** bosib simulyatsiyani boshlang
* **Stop** bilan to‘xtating
* **Random** bilan tasodifiy grid yarating

---

## 📂 Loyihaning tuzilishi

* `Form1.cs` → asosiy logika
* `OnPaint()` → grid chizish
* `UpdateGrid()` → keyingi avlodni hisoblash
* `Timer` → animatsiya

---

## 💡 Kelajakdagi yaxshilanishlar

* 🎨 Rangli hujayralar
* ⚡ Tezlikni sozlash (Speed control)
* 💾 Save / Load funksiyasi
* 🧩 Patternlar (Glider, Gun)

---

## 👨‍💻 Muallif

Sardor Jonimqulov

---

## ⭐ Qo‘llab-quvvatlash

Agar loyiha yoqsa ⭐ bosishni unutmang!
