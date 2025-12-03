# FSM-Based HVAC Safety Controller for GPU Server Rooms

Repository ini berisi implementasi desain digital **Sistem Kontrol Keamanan HVAC (Heating, Ventilation, and Air Conditioning)** berbasis *Finite State Machine* (FSM). Proyek ini dirancang untuk mensimulasikan penanganan kondisi lingkungan (suhu, kelembaban, tekanan, asap) pada ruang server GPU.

Proyek ini mencakup dua implementasi:

1.  **Hardware Description Language (HDL):** Menggunakan **Verilog** untuk simulasi logika level sirkuit/FPGA.
2.  **Software:** Menggunakan **C\# (.NET 8.0)** untuk simulasi logika level mikrokontroler/konsol.

## 📖 Konteks Proyek

Berdasarkan dokumen *paper* yang disertakan (`sadad (1).pdf`), proyek ini bertujuan untuk memodelkan sistem keselamatan dasar untuk pusat data. Sistem ini membaca 6 sensor biner (abstrak) dan mengendalikan 6 aktuator untuk menjaga kondisi operasi yang aman dalam 4 mode operasi (State).

### Input Sensor (S1 - S6)

| Sinyal | Nama Fisik | Logika '1' (Bahaya) | Logika '0' (Aman) |
| :--- | :--- | :--- | :--- |
| **S1** | Temperature | \> 27°C (Risiko Termal) | 18°C - 27°C |
| **S2** | Humidity | \< 40% atau \> 60% | 40% - 60% |
| **S3** | Diff. Pressure | \< 3 Pa atau \> 15 Pa | 3 Pa - 15 Pa |
| **S4** | Airflow Velocity | \< 0.5 m/s | 0.5 - 2.5 m/s |
| **S5** | Smoke Detector | Terdeteksi (\> 0.5%/m) | Tidak ada asap |
| **S6** | Power/ATS | Kegagalan Daya Utama | Daya Normal |

### Output Aktuator (A1 - A6)

| Sinyal | Perangkat | Fungsi saat Aktif (1) |
| :--- | :--- | :--- |
| **A1** | Fan Motor (VFD) | Kecepatan tinggi (High Speed) |
| **A2** | Air Damper | Membuka penuh (Fully Open) |
| **A3** | Chiller Comp. | Mode pendinginan maksimal |
| **A4** | Water Valve | Aliran air maksimal |
| **A5** | Humidifier | Menambah kelembaban |
| **A6** | ATS Switch | Pindah ke daya cadangan (Genset/UPS) |

### State FSM (Logika Kontrol)

Mesin memiliki 4 *state* dengan prioritas keselamatan:

1.  **NORMAL (00):** Semua sensor aman. Semua Aktuator OFF.
2.  **COOLING (01):** Risiko suhu/tekanan terdeteksi. Aktuator A1-A4 ON.
3.  **AUXILIARY (10):** Risiko ganda (Suhu + Kelembaban). Aktuator A1-A5 ON.
4.  **EMERGENCY (11):** Terdeteksi Asap (S5) atau Kegagalan Daya (S6). Semua Aktuator A1-A6 ON (Termasuk ATS).

-----

## 📂 Struktur Folder

  * **`EnvironmentalControlSystemCS/`**: Berisi source code implementasi C\# (.NET 8.0).
      * `Program.cs`: Logika utama FSM dan simulasi skenario konsol.
  * **`VerilogFSM/`**: Berisi source code implementasi Verilog.
      * `hvac_fsm.v`: Modul Verilog utama (FSM Logic).
      * `tb_hvac_fsm.v`: Testbench untuk simulasi waveform.
      * `hvac_waveform.vcd`: Hasil dump simulasi (untuk dibuka di GTKWave).

-----

## 🚀 Cara Menggunakan

### 1\. Menjalankan Simulasi C\# (.NET)

Simulasi ini akan menampilkan output teks berwarna di terminal untuk 6 skenario pengujian (Normal, Risiko Termal, Kebakaran, dll).

**Prasyarat:**

  * [.NET SDK 8.0](https://dotnet.microsoft.com/download) terinstal.

**Langkah-langkah:**

1.  Buka terminal dan masuk ke direktori proyek C\#:
    ```bash
    cd EnvironmentalControlSystemCS/EnvironmentalControlSystem
    ```
2.  Jalankan program:
    ```bash
    dotnet run
    ```

### 2\. Menjalankan Simulasi Verilog (Icarus Verilog)

Simulasi ini memverifikasi logika level gerbang (*gate level*) dan menghasilkan grafik gelombang waktu.

**Prasyarat:**

  * [Icarus Verilog](https://steveicarus.github.io/iverilog/) (untuk kompilasi).
  * [GTKWave](http://gtkwave.sourceforge.net/) (untuk melihat waveform).

**Langkah-langkah:**

1.  Buka terminal dan masuk ke direktori Verilog:
    ```bash
    cd VerilogFSM
    ```
2.  Kompilasi source code dan testbench:
    ```bash
    iverilog -o hvac_sim hvac_fsm.v tb_hvac_fsm.v
    ```
3.  Jalankan simulasi (ini akan membuat file `.vcd`):
    ```bash
    vvp hvac_sim
    ```
4.  Buka hasil simulasi di GTKWave:
    ```bash
    gtkwave hvac_waveform.vcd
    ```
    *(Di GTKWave, tarik sinyal `S1-S6`, `state_out`, dan `A1-A6` ke timeline untuk melihat transisi).*

-----

## 👨‍💻 Author & Referensi

**Penulis:** Rafi Sadad Ar-Rabbani
**Institusi:** Departemen Teknik Instrumentasi, Institut Teknologi Sepuluh Nopember (ITS).

Proyek ini dibuat sebagai studi kasus perancangan elektronika digital yang menghubungkan konsep gerbang logika, flip-flop, dan FSM dengan masalah kontrol industri nyata.

Referensi teknis mengacu pada standar *ASHRAE TC 9.9* untuk lingkungan data center.
